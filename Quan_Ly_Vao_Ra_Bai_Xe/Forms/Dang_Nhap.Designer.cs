namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Dang_Nhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            taikhoan = new TextBox();
            matkhau = new TextBox();
            label2 = new Label();
            label3 = new Label();
            checkBox1 = new CheckBox();
            btnDangNhap = new Button();
            SuspendLayout();
            // 
            // taikhoan
            // 
            taikhoan.Location = new Point(297, 200);
            taikhoan.Name = "taikhoan";
            taikhoan.Size = new Size(203, 27);
            taikhoan.TabIndex = 0;
            // 
            // matkhau
            // 
            matkhau.Location = new Point(297, 265);
            matkhau.Name = "matkhau";
            matkhau.Size = new Size(203, 27);
            matkhau.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 207);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 3;
            label2.Text = "Tài Khoản";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(219, 272);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 4;
            label3.Text = "Mật Khẩu";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(297, 298);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(162, 24);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Tự động đăng nhập";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Location = new Point(354, 328);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(94, 29);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // Dang_Nhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDangNhap);
            Controls.Add(checkBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(matkhau);
            Controls.Add(taikhoan);
            Name = "Dang_Nhap";
            Text = "Đăng Nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox taikhoan;
        private TextBox matkhau;
        private Label label2;
        private Label label3;
        private CheckBox checkBox1;
        private Button btnDangNhap;
    }
}