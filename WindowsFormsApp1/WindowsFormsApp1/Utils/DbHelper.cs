//using System.Data;
//using System.Data.SqlClient;

//namespace WindowsFormsApp1.Utils
//{
//    public static class DbHelper
//    {
//        private static readonly string ConnectionString =
//            @"Data Source=.;Initial Catalog=Autopark;Integrated Security=True";

//        public static DataTable Query(string sql)
//        {
//            using (var con = new SqlConnection(ConnectionString))
//            using (var cmd = new SqlCommand(sql, con))
//            using (var da = new SqlDataAdapter(cmd))
//            {
//                var dt = new DataTable();
//                da.Fill(dt);
//                return dt;
//            }
//        }

//        public static int Execute(string sql)
//        {
//            using (var con = new SqlConnection(ConnectionString))
//            using (var cmd = new SqlCommand(sql, con))
//            {
//                con.Open();
//                return cmd.ExecuteNonQuery();
//            }
//        }
//    }
//}
