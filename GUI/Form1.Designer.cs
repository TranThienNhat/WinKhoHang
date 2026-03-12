namespace WinKhoHang
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Khai báo các Control
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblMakhoa;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtMaKhoa;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvSinhVien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblMakhoa = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtMaKhoa = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 9);
            this.lblTitle.Text = "QUẢN LÝ SINH VIÊN";

            // lblMaSV, txtMaSV
            this.lblMaSV.Location = new System.Drawing.Point(30, 60);
            this.lblMaSV.Text = "Mã SV:";
            this.txtMaSV.Location = new System.Drawing.Point(100, 57);
            this.txtMaSV.Size = new System.Drawing.Size(150, 23);

            // lblHoTen, txtHoTen
            this.lblHoTen.Location = new System.Drawing.Point(30, 100);
            this.lblHoTen.Text = "Họ Tên:";
            this.txtHoTen.Location = new System.Drawing.Point(100, 97);
            this.txtHoTen.Size = new System.Drawing.Size(150, 23);

            // lblMakhoa, txtMaKhoa
            this.lblMakhoa.Location = new System.Drawing.Point(30, 140);
            this.lblMakhoa.Text = "Mã Khoa:";
            this.txtMaKhoa.Location = new System.Drawing.Point(100, 137);
            this.txtMaKhoa.Size = new System.Drawing.Size(150, 23);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(100, 180);
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "LƯU VÀO DATABASE";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // dgvSinhVien
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinhVien.Location = new System.Drawing.Point(280, 57);
            this.dgvSinhVien.Size = new System.Drawing.Size(480, 300);

            // Form1
            this.ClientSize = new System.Drawing.Size(784, 381);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtMaKhoa);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.txtMaSV);
            this.Controls.Add(this.lblMakhoa);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.lblMaSV);
            this.Controls.Add(this.lblTitle);
            this.Text = "Test Flow GUI-BUS-DAL";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}