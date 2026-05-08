// GrammarService.asmx.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Services;

namespace ThaiLearning.WebServiceApp
{
    [WebService(Namespace = "http://thai-learning.local/",
                Description = "Thai grammar patterns")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class GrammarService : WebService
    {
        [WebMethod(Description = "Get all grammar patterns")]
        public List<GrammarPattern> GetAllPatterns()
        {
            return QueryPatterns(null, null);
        }

        [WebMethod(Description = "Get patterns filtered by level and/or category")]
        public List<GrammarPattern> GetFilteredPatterns(string level, string category)
        {
            return QueryPatterns(level, category);
        }

        private List<GrammarPattern> QueryPatterns(string level, string category)
        {
            var list = new List<GrammarPattern>();
            string sql = "SELECT * FROM GrammarPatterns WHERE 1=1";
            if (!string.IsNullOrEmpty(level)) sql += " AND Level = @Level";
            if (!string.IsNullOrEmpty(category)) sql += " AND Category = @Category";
            sql += " ORDER BY Level, Category, Id";

            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(level)) cmd.Parameters.AddWithValue("@Level", level);
                if (!string.IsNullOrEmpty(category)) cmd.Parameters.AddWithValue("@Category", category);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new GrammarPattern
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            Structure = reader["Structure"].ToString(),
                            Description = reader["Description"].ToString(),
                            Level = reader["Level"].ToString(),
                            Category = reader["Category"].ToString(),
                            ExampleThai = reader["ExampleThai"].ToString(),
                            ExampleTrans = reader["ExampleTrans"].ToString(),
                            ExampleIPA = reader["ExampleIPA"].ToString()
                        });
                }
            }
            return list;
        }
    }

    [Serializable]
    public class GrammarPattern
    {
        public int Id;
        public string Title, Structure, Description, Level, Category, ExampleThai, ExampleTrans, ExampleIPA;
    }
}