// DbHelper.cs
using System;
using System.Data.SqlClient;

namespace ThaiLearning.WebServiceApp
{
    public static class DbHelper
    {
        public static string ConnectionString =>
     @"Server=(LocalDB)\MSSQLLocalDB;Database=ThaiLearningDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}