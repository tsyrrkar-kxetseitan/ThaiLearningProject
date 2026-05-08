// ScriptService.asmx.cs
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Services;

namespace ThaiLearning.WebServiceApp
{
    [WebService(Namespace = "http://thai-learning.local/",
                Description = "Thai script data: consonants, vowels, tones")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ScriptService : WebService
    {
        [WebMethod(Description = "Get all consonants")]
        public List<Consonant> GetConsonants()
        {
            var list = new List<Consonant>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM Consonants ORDER BY Id", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new Consonant
                        {
                            Id = (int)reader["Id"],
                            Symbol = reader["Symbol"].ToString(),
                            Name = reader["Name"].ToString(),
                            Class = reader["Class"].ToString(),
                            Sound = reader["Sound"].ToString(),
                            IPA = reader["IPA"].ToString(),
                            Meaning = reader["Meaning"].ToString()
                        });
                }
            }
            return list;
        }

        [WebMethod(Description = "Get all vowels")]
        public List<Vowel> GetVowels()
        {
            var list = new List<Vowel>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM Vowels ORDER BY Id", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new Vowel
                        {
                            Id = (int)reader["Id"],
                            Symbol = reader["Symbol"].ToString(),
                            Name = reader["Name"].ToString(),
                            Type = reader["Type"].ToString(),
                            Length = reader["Length"].ToString(),
                            IPA = reader["IPA"].ToString()
                        });
                }
            }
            return list;
        }

        [WebMethod(Description = "Get tone marks")]
        public List<ToneMark> GetToneMarks()
        {
            var list = new List<ToneMark>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM ToneMarks ORDER BY Id", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new ToneMark
                        {
                            Id = (int)reader["Id"],
                            Symbol = reader["Symbol"].ToString(),
                            Name = reader["Name"].ToString(),
                            ToneName = reader["ToneName"].ToString()
                        });
                }
            }
            return list;
        }

        [WebMethod(Description = "Get tone rules")]
        public List<ToneRule> GetToneRules()
        {
            var list = new List<ToneRule>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT * FROM ToneRules ORDER BY Id", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new ToneRule
                        {
                            Id = (int)reader["Id"],
                            ConsonantClass = reader["ConsonantClass"].ToString(),
                            ToneMark = reader["ToneMark"].ToString(),
                            LiveSyllable = (bool)reader["LiveSyllable"],
                            ResultingTone = reader["ResultingTone"].ToString(),
                            Example = reader["Example"].ToString()
                        });
                }
            }
            return list;
        }
    }

    // Data transfer objects
    public class Consonant { public int Id; public string Symbol, Name, Class, Sound, IPA, Meaning; }
    public class Vowel { public int Id; public string Symbol, Name, Type, Length, IPA; }
    public class ToneMark { public int Id; public string Symbol, Name, ToneName; }
    public class ToneRule { public int Id; public string ConsonantClass, ToneMark, ResultingTone, Example; public bool LiveSyllable; }
}