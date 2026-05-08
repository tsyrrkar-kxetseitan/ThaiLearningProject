// UserService.asmx.cs
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.Services;

namespace ThaiLearning.WebServiceApp
{
    [WebService(Namespace = "http://thai-learning.local/",
                Description = "User authentication and profile management")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class UserService : WebService
    {
        [WebMethod(Description = "Register a new user")]
        public string Register(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email)
                || string.IsNullOrWhiteSpace(password))
                return "Invalid data: all fields are required.";

            if (!IsValidEmail(email))
                return "Invalid email format.";

            if (!IsValidPassword(password))
                return "Password must be at least 8 characters with at least one letter and one digit.";

            using (var conn = DbHelper.GetConnection())
            {
                var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Email = @Email OR Username = @Username", conn);
                checkCmd.Parameters.AddWithValue("@Email", email);
                checkCmd.Parameters.AddWithValue("@Username", username);
                if ((int)checkCmd.ExecuteScalar() > 0)
                    return "User already exists.";

                var hash = ComputeSha256(password);
                var cmd = new SqlCommand(
                    "INSERT INTO Users (Username, Email, PasswordHash, CreatedAt) VALUES (@U, @E, @P, GETDATE())", conn);
                cmd.Parameters.AddWithValue("@U", username);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@P", hash);
                cmd.ExecuteNonQuery();
            }
            return "User registered successfully.";
        }

        [WebMethod(Description = "Authenticate a user and return profile data")]
        public UserProfile Login(string email, string password)
        {
            var hash = ComputeSha256(password);
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand(
                    "SELECT Id, Username, Email, CreatedAt, WordsSearched, TextsRead, PatternsLearned FROM Users WHERE Email = @E AND PasswordHash = @P", conn);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@P", hash);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserProfile
                        {
                            Id = (int)reader["Id"],
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            CreatedAt = (DateTime)reader["CreatedAt"],
                            WordsSearched = (int)reader["WordsSearched"],
                            TextsRead = (int)reader["TextsRead"],
                            PatternsLearned = (int)reader["PatternsLearned"]
                        };
                    }
                }
            }
            return null; // authentication failed
        }

        [WebMethod(Description = "Update user statistics")]
        public void UpdateStats(int userId, int wordsSearched, int textsRead, int patternsLearned)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand(
                    "UPDATE Users SET WordsSearched = @W, TextsRead = @T, PatternsLearned = @P WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@W", wordsSearched);
                cmd.Parameters.AddWithValue("@T", textsRead);
                cmd.Parameters.AddWithValue("@P", patternsLearned);
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        [WebMethod(Description = "Delete a user account")]
        public void DeleteUser(int userId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("DELETE FROM Users WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        private bool IsValidEmail(string email)
        {
            try { var addr = new System.Net.Mail.MailAddress(email); return addr.Address == email; }
            catch { return false; }
        }

        private bool IsValidPassword(string password)
        {
            if (password.Length < 8) return false;
            bool hasLetter = false, hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }
            return hasLetter && hasDigit;
        }

        private string ComputeSha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }

    [Serializable]
    public class UserProfile
    {
        public int Id;
        public string Username;
        public string Email;
        public DateTime CreatedAt;
        public int WordsSearched;
        public int TextsRead;
        public int PatternsLearned;
    }
}