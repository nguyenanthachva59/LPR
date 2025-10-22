using Microsoft.Data.SqlClient;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class SqlHelper
    {
        public static string ConnectionString =
            "Data Source=LAPTOP-U2DSRG79;Initial Catalog=I_ParkingDB;Integrated Security=True;" +
            "Encrypt=True;TrustServerCertificate=True;Application Name=QuanLyBaiXe;Pooling=True";

        public static SqlConnection GetOpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
