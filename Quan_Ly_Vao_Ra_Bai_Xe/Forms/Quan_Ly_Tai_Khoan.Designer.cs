//
using System.Drawing;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Quan_Ly_Tai_Khoan
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvquanlytaikhoan;
        private Button btnthem;
        private Button btnxoa;
        private Button btnsua; // SỬA LỖI: Thêm nút Sửa vào đây
        private Button btnlammoi; // CẢI TIẾN: Thêm nút Làm mới
        private TextBox tbtaikhoan;
        private TextBox tbmatkhau;
        private Label label1;
        private Label label2;
        private ComboBox cbbphanquyen;
        private Label label3;
        private TextBox tbhoten;
        private Label label4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvquanlytaikhoan = new System.Windows.Forms.DataGridView();
            this.btnthem = new System.Windows.Forms.Button();
            this.btnxoa = new System.Windows.Forms.Button();
            this.tbtaikhoan = new System.Windows.Forms.TextBox();
            this.tbmatkhau = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbphanquyen = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbhoten = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnsua = new System.Windows.Forms.Button();
            this.btnlammoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvquanlytaikhoan)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvquanlytaikhoan
            // 
            this.dgvquanlytaikhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvquanlytaikhoan.Location = new System.Drawing.Point(34, 44);
            this.dgvquanlytaikhoan.Name = "dgvquanlytaikhoan";
            this.dgvquanlytaikhoan.RowHeadersWidth = 51;
            this.dgvquanlytaikhoan.Size = new System.Drawing.Size(586, 220);
            this.dgvquanlytaikhoan.TabIndex = 0;
            // 
            // btnthem
            // 
            this.btnthem.Location = new System.Drawing.Point(673, 85);
            this.btnthem.Name = "btnthem";
            this.btnthem.Size = new System.Drawing.Size(94, 29);
            this.btnthem.TabIndex = 1;
            this.btnthem.Text = "Thêm";
            this.btnthem.UseVisualStyleBackColor = true;
            // 
            // btnxoa
            // 
            this.btnxoa.Location = new System.Drawing.Point(673, 165);
            this.btnxoa.Name = "btnxoa";
            this.btnxoa.Size = new System.Drawing.Size(94, 29);
            this.btnxoa.TabIndex = 3;
            this.btnxoa.Text = "Xóa";
            this.btnxoa.UseVisualStyleBackColor = true;
            // 
            // tbtaikhoan
            // 
            this.tbtaikhoan.Location = new System.Drawing.Point(168, 309);
            this.tbtaikhoan.Name = "tbtaikhoan";
            this.tbtaikhoan.Size = new System.Drawing.Size(150, 27);
            this.tbtaikhoan.TabIndex = 4;
            // 
            // tbmatkhau
            // 
            this.tbmatkhau.Location = new System.Drawing.Point(324, 309);
            this.tbmatkhau.Name = "tbmatkhau";
            this.tbmatkhau.Size = new System.Drawing.Size(150, 27);
            this.tbmatkhau.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(168, 286);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Tài khoản";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(324, 286);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Mật khẩu";
            // 
            // cbbphanquyen
            // 
            this.cbbphanquyen.FormattingEnabled = true;
            this.cbbphanquyen.Location = new System.Drawing.Point(480, 309);
            this.cbbphanquyen.Name = "cbbphanquyen";
            this.cbbphanquyen.Size = new System.Drawing.Size(180, 28);
            this.cbbphanquyen.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(480, 286);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Phân quyền";
            // 
            // tbhoten
            // 
            this.tbhoten.Location = new System.Drawing.Point(12, 309);
            this.tbhoten.Name = "tbhoten";
            this.tbhoten.Size = new System.Drawing.Size(150, 27);
            this.tbhoten.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 286);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Họ Tên";
            // 
            // btnsua
            // 
            this.btnsua.Location = new System.Drawing.Point(673, 125);
            this.btnsua.Name = "btnsua";
            this.btnsua.Size = new System.Drawing.Size(94, 29);
            this.btnsua.TabIndex = 12;
            this.btnsua.Text = "Sửa";
            this.btnsua.UseVisualStyleBackColor = true;
            // 
            // btnlammoi
            // 
            this.btnlammoi.Location = new System.Drawing.Point(673, 44);
            this.btnlammoi.Name = "btnlammoi";
            this.btnlammoi.Size = new System.Drawing.Size(94, 29);
            this.btnlammoi.TabIndex = 13;
            this.btnlammoi.Text = "Làm mới";
            this.btnlammoi.UseVisualStyleBackColor = true;
            // 
            // Quan_Ly_Tai_Khoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnlammoi);
            this.Controls.Add(this.btnsua);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbhoten);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbphanquyen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbmatkhau);
            this.Controls.Add(this.tbtaikhoan);
            this.Controls.Add(this.btnxoa);
            this.Controls.Add(this.btnthem);
            this.Controls.Add(this.dgvquanlytaikhoan);
            this.Name = "Quan_Ly_Tai_Khoan";
            this.Text = "Quản lý tài khoản";
            this.Load += new System.EventHandler(this.Quan_Ly_Tai_Khoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvquanlytaikhoan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}