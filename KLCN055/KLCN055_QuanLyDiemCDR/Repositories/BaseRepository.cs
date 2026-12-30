using System;
using System.Configuration;
using System.Data.SqlClient;

namespace KLCN055_QuanLyDiemCDR.Repositories
{
    public class BusinessException : Exception
    {
        public BusinessException(string thongBao) : base(thongBao) { }
    }

    public abstract class BaseRepository
    {
        protected static string ConnStr =>
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        protected SqlConnection MoKetNoi()
        {
            var conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }
    }
}