// CoursesService.asmx.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Services;

namespace ThaiLearning.WebServiceApp
{
    [WebService(Namespace = "http://thai-learning.local/",
                Description = "Language courses and reading texts")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CoursesService : WebService
    {
        [WebMethod(Description = "Get all courses")]
        public List<Course> GetAllCourses()
        {
            return QueryCourses(null, null);
        }

        [WebMethod(Description = "Get courses filtered by level and/or topic")]
        public List<Course> GetFilteredCourses(string level, string topic)
        {
            return QueryCourses(level, topic);
        }

        private List<Course> QueryCourses(string level, string topic)
        {
            var list = new List<Course>();
            string sql = "SELECT * FROM Courses WHERE 1=1";
            if (!string.IsNullOrEmpty(level)) sql += " AND Level = @Level";
            if (!string.IsNullOrEmpty(topic)) sql += " AND Topic = @Topic";
            sql += " ORDER BY Level, Topic, Id";

            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(level)) cmd.Parameters.AddWithValue("@Level", level);
                if (!string.IsNullOrEmpty(topic)) cmd.Parameters.AddWithValue("@Topic", topic);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new Course
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Level = reader["Level"].ToString(),
                            Topic = reader["Topic"].ToString(),
                            ThaiText = reader["ThaiText"].ToString(),
                            EnglishText = reader["EnglishText"].ToString(),
                            Vocabulary = reader["Vocabulary"].ToString()
                        });
                }
            }
            return list;
        }
    }

    [Serializable]
    public class Course
    {
        public int Id;
        public string Title, Level, Topic, ThaiText, EnglishText, Vocabulary;
    }
}