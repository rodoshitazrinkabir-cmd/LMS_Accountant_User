using System.Data;
using System.Data.SqlClient;

namespace LMS
{
    static class DB
    {
        // apnar server name onujayi ei line change korben
        static string cs = @"Data Source=TKR6\SQLEXPRESS;Initial Catalog=LibraryDB;Integrated Security=True;";

        // values jabe @a, @b, @c ... er order a
        static SqlCommand Cmd(string query, SqlConnection conn, object[] v)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            for (int i = 0; i < v.Length; i++) cmd.Parameters.AddWithValue("@" + (char)('a' + i), v[i]);
            return cmd;
        }
        public static DataTable Get(string query, params object[] v)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter(Cmd(query, conn, v)).Fill(dt);
                return dt;
            }
        }
        public static int Run(string query, params object[] v)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                return Cmd(query, conn, v).ExecuteNonQuery();
            }
        }
    }
}
