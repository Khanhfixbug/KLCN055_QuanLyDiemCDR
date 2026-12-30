using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Data
{
    public static class DbHelper
    {
        public static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString; }
        }

        /// <summary>
        /// Lỗi nghiệp vụ (THROW số &gt;= 50000) đi qua nguyên vẹn. Lỗi ràng buộc CSDL thô
        /// (trùng khóa, khóa ngoại...) được đổi thành thông điệp tiếng Việt dễ hiểu thay vì
        /// để lộ câu lỗi SQL gốc ra màn hình — tránh tình trạng "bấm Thêm/Sửa bị trùng mã
        /// mà không thấy thông báo gì rõ ràng".
        /// </summary>
        private static Exception DichLoi(SqlException ex)
        {
            if (ex.Number >= 50000) return ex; // THROW nghiệp vụ: giữ nguyên thông điệp
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    return new BusinessException("Dữ liệu bị trùng (mã/khóa đã tồn tại). Vui lòng kiểm tra lại giá trị vừa nhập.");
                case 547:
                    return new BusinessException("Không thể thực hiện: dữ liệu này đang được dùng ở nơi khác trong hệ thống.");
                case 515:
                    return new BusinessException("Thiếu thông tin bắt buộc. Vui lòng nhập đầy đủ rồi thử lại.");
                case 8152:
                case 2628:
                    return new BusinessException("Giá trị nhập quá dài so với quy định. Vui lòng rút ngắn lại.");
                default:
                    return new BusinessException("Lỗi hệ thống khi thao tác với cơ sở dữ liệu. Vui lòng thử lại.");
            }
        }

        public static DataTable Proc(string tenSp, params SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(ConnStr))
                using (var cm = new SqlCommand(tenSp, cn))
                {
                    cm.CommandType = CommandType.StoredProcedure;
                    if (ps != null) cm.Parameters.AddRange(ps);
                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cm)) da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex) { throw DichLoi(ex); }
        }

        public static DataSet ProcDataSet(string tenSp, params SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(ConnStr))
                using (var cm = new SqlCommand(tenSp, cn))
                {
                    cm.CommandType = CommandType.StoredProcedure;
                    if (ps != null) cm.Parameters.AddRange(ps);
                    var ds = new DataSet();
                    using (var da = new SqlDataAdapter(cm)) da.Fill(ds);
                    return ds;
                }
            }
            catch (SqlException ex) { throw DichLoi(ex); }
        }

        public static DataTable Sql(string lenh, params SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(ConnStr))
                using (var cm = new SqlCommand(lenh, cn))
                {
                    if (ps != null) cm.Parameters.AddRange(ps);
                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cm)) da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex) { throw DichLoi(ex); }
        }

        public static void Exec(string tenSp, params SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(ConnStr))
                using (var cm = new SqlCommand(tenSp, cn))
                {
                    cm.CommandType = CommandType.StoredProcedure;
                    if (ps != null) cm.Parameters.AddRange(ps);
                    cn.Open();
                    cm.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) { throw DichLoi(ex); }
        }

        // tiện ích chống DBNull khi map DTO
        public static object O(object v) { return v ?? DBNull.Value; }
        public static string S(object o) { return (o == null || o == DBNull.Value) ? null : o.ToString(); }
        public static int? I(object o) { return (o == null || o == DBNull.Value) ? (int?)null : Convert.ToInt32(o); }
        public static bool B(object o) { return !(o == null || o == DBNull.Value) && Convert.ToBoolean(o); }
    }
}
