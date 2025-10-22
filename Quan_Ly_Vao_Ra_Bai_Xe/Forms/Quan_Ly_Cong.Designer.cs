namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Quan_Ly_Cong
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvGates;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbHuong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numSoCong;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbLoaiXe;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTenHienThi;
        private System.Windows.Forms.CheckBox chkHoatDong;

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
            dgvGates = new DataGridView();
            panelTop = new Panel();
            txtMaCong = new TextBox();
            label5 = new Label();
            chkHoatDong = new CheckBox();
            txtTenHienThi = new TextBox();
            label4 = new Label();
            cbbLoaiXe = new ComboBox();
            label3 = new Label();
            numSoCong = new NumericUpDown();
            label2 = new Label();
            cbbHuong = new ComboBox();
            label1 = new Label();
            panelButtons = new FlowLayoutPanel();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGates).BeginInit();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoCong).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvGates
            // 
            dgvGates.AllowUserToAddRows = false;
            dgvGates.AllowUserToDeleteRows = false;
            dgvGates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGates.Dock = DockStyle.Fill;
            dgvGates.Location = new Point(0, 140);
            dgvGates.MultiSelect = false;
            dgvGates.Name = "dgvGates";
            dgvGates.RowHeadersWidth = 51;
            dgvGates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGates.Size = new Size(800, 265);
            dgvGates.TabIndex = 0;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(txtMaCong);
            panelTop.Controls.Add(label5);
            panelTop.Controls.Add(chkHoatDong);
            panelTop.Controls.Add(txtTenHienThi);
            panelTop.Controls.Add(label4);
            panelTop.Controls.Add(cbbLoaiXe);
            panelTop.Controls.Add(label3);
            panelTop.Controls.Add(numSoCong);
            panelTop.Controls.Add(label2);
            panelTop.Controls.Add(cbbHuong);
            panelTop.Controls.Add(label1);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 140);
            panelTop.TabIndex = 1;
            // 
            // txtMaCong
            // 
            txtMaCong.Location = new Point(365, 57);
            txtMaCong.Name = "txtMaCong";
            txtMaCong.Size = new Size(150, 27);
            txtMaCong.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(295, 60);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 9;
            label5.Text = "Mã cổng:";
            // 
            // chkHoatDong
            // 
            chkHoatDong.AutoSize = true;
            chkHoatDong.Location = new Point(540, 58);
            chkHoatDong.Name = "chkHoatDong";
            chkHoatDong.Size = new Size(103, 24);
            chkHoatDong.TabIndex = 8;
            chkHoatDong.Text = "Hoạt động";
            chkHoatDong.UseVisualStyleBackColor = true;
            // 
            // txtTenHienThi
            // 
            txtTenHienThi.Location = new Point(125, 96);
            txtTenHienThi.Name = "txtTenHienThi";
            txtTenHienThi.Size = new Size(390, 27);
            txtTenHienThi.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 100);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 6;
            label4.Text = "Tên hiển thị:";
            // 
            // cbbLoaiXe
            // 
            cbbLoaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbLoaiXe.FormattingEnabled = true;
            cbbLoaiXe.Location = new Point(125, 56);
            cbbLoaiXe.Name = "cbbLoaiXe";
            cbbLoaiXe.Size = new Size(151, 28);
            cbbLoaiXe.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 60);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 4;
            label3.Text = "Loại xe:";
            // 
            // numSoCong
            // 
            numSoCong.Location = new Point(365, 16);
            numSoCong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoCong.Name = "numSoCong";
            numSoCong.Size = new Size(150, 27);
            numSoCong.TabIndex = 3;
            numSoCong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(295, 20);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 2;
            label2.Text = "Số cổng:";
            // 
            // cbbHuong
            // 
            cbbHuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbHuong.FormattingEnabled = true;
            cbbHuong.Location = new Point(125, 16);
            cbbHuong.Name = "cbbHuong";
            cbbHuong.Size = new Size(151, 28);
            cbbHuong.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Hướng:";
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 405);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(10, 5, 10, 5);
            panelButtons.Size = new Size(800, 45);
            panelButtons.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(13, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(139, 8);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Lưu thay đổi";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(265, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa cổng";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // Quan_Ly_Cong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvGates);
            Controls.Add(panelButtons);
            Controls.Add(panelTop);
            Name = "Quan_Ly_Cong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Danh Sách Cổng";
            ((System.ComponentModel.ISupportInitialize)dgvGates).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoCong).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TextBox txtMaCong;
        private Label label5;
    }
}