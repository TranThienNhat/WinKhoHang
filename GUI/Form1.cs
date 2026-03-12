using System;
using System.Windows.Forms;

namespace WinKhoHang
{
    public partial class Form1 : Form
    {
        SinhVienBUS svBus = new SinhVienBUS();

        public Form1()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int ma = int.Parse(txtMaSV.Text);
                string ten = txtHoTen.Text;
                string khoa = txtMaKhoa.Text;
                int nam = 2000;
                string que = "Chưa xác định";

                bool ketQua = svBus.ThemSinhVien(ma, ten, khoa, nam, que);

                if (ketQua)
                {
                    MessageBox.Show("Thêm sinh viên thành công!", "Thành công");
                    ClearInputs();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Mã sinh viên phải là số nguyên!", "Sai định dạng");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicate entry"))
                {
                    MessageBox.Show($"Lỗi: Mã số [{txtMaSV.Text}] đã tồn tại trong hệ thống!", "Trùng khóa");
                }
                else
                {
                    MessageBox.Show(ex.Message, "Thông báo lỗi");
                }
            }
        }
        private void ClearInputs()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtMaKhoa.Clear();
            txtMaSV.Focus();
        }
    }
}