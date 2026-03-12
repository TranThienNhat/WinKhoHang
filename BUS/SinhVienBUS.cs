using System.Data;
using MySql.Data.MySqlClient;

public class SinhVienBUS
{
    private DatabaseHelper dal = new DatabaseHelper();

    public bool ThemSinhVien(int ma, string ten, string khoa, int nam, string que)
    {
        if (string.IsNullOrEmpty(ten) || ten.Length < 2)
        {
            throw new Exception("Lỗi Logic: Họ tên sinh viên quá ngắn (tối thiểu 2 ký tự).");
        }

        string sql = "INSERT INTO sinhvien (masv, hotensv, makhoa, namsinh, quequan) " +
                     "VALUES (@ma, @ten, @khoa, @nam, @que)";

        MySqlParameter[] pars = {
        new MySqlParameter("@ma", ma),
        new MySqlParameter("@ten", ten),
        new MySqlParameter("@khoa", khoa),
        new MySqlParameter("@nam", nam),
        new MySqlParameter("@que", que)
    };

        return dal.ExecuteNonQuery(sql, pars);
    }
}