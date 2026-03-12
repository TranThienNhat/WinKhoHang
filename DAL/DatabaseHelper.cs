using System;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;

public class DatabaseHelper
{
    private readonly string _connectionString;

    /// <summary>
    /// Constructor: Chạy ngay khi lớp được khởi tạo.
    /// Tự động kiểm tra kết nối và in log ra Console.
    /// </summary>
    public DatabaseHelper()
    {
        try
        {
            // 1. Đọc chuỗi kết nối từ App.config
            var settings = ConfigurationManager.ConnectionStrings["MySqlConn"];
            if (settings == null)
            {
                PrintLog("❌ LỖI: Không tìm thấy 'MySqlConn' trong file App.config!", ConsoleColor.Red);
                return;
            }

            _connectionString = settings.ConnectionString;

            // 2. Kiểm tra sức khỏe kết nối (Health Check)
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                PrintLog("--- 🔍 Đang kiểm tra kết nối Database... ---", ConsoleColor.Cyan);
                conn.Open();

                PrintLog("✅ KẾT NỐI DATABASE THÀNH CÔNG!", ConsoleColor.Green);
                Console.WriteLine($"   📍 Server:   {conn.DataSource}");
                Console.WriteLine($"   📦 Database: {conn.Database}");
                Console.WriteLine("------------------------------------------");

                conn.Close();
            }
        }
        catch (MySqlException ex)
        {
            PrintLog("❌ KẾT NỐI DATABASE THẤT BẠI!", ConsoleColor.Red);
            Console.WriteLine($"   ⚠️ Mã lỗi SQL: {ex.Number}");
            Console.WriteLine($"   ⚠️ Nội dung:   {ex.Message}");
            Console.WriteLine("------------------------------------------");
        }
        catch (Exception ex)
        {
            PrintLog($"❌ LỖI HỆ THỐNG: {ex.Message}", ConsoleColor.Red);
        }
    }

    // --- HÀM CHUYÊN LẤY DỮ LIỆU (SELECT) ---
    public DataTable ExecuteQuery(string sql, MySqlParameter[]? parameters = null)
    {
        DataTable dt = new DataTable();
        try
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                PrintLog($"[QUERY] Thành công: {sql}", ConsoleColor.Gray);
            }
        }
        catch (Exception ex)
        {
            PrintLog($"❌ Lỗi SQL Query: {ex.Message}", ConsoleColor.Yellow);
        }
        return dt;
    }

    // --- HÀM CHUYÊN THỰC THI (INSERT, UPDATE, DELETE) ---
    public bool ExecuteNonQuery(string sql, MySqlParameter[]? parameters = null)
    {
        try
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    int rows = cmd.ExecuteNonQuery();
                    PrintLog($"[NON-QUERY] Thành công: {rows} dòng bị tác động", ConsoleColor.Blue);
                    return rows > 0;
                }
            }
        }
        catch (Exception ex)
        {
            PrintLog($"❌ Lỗi SQL Execute: {ex.Message}", ConsoleColor.Yellow);
            return false;
        }
    }

    private void PrintLog(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        Console.ResetColor();
    }
}