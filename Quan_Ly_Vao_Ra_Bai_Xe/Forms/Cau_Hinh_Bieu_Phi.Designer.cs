using System.Drawing;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Cau_Hinh_Bieu_Phi
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cbbLoaiXe;
        private NumericUpDown numGia;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvBieuPhi;
        private Label label1;
        private Label label3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;

        private Panel panelbieuphitheokhunggio;
        private NumericUpDown numgiakg;
        private Label label8;
        private ComboBox cbbloaixekg;
        private Label label6;
        private Label label5;
        private Label label4;
        private DateTimePicker dtpto;
        private DateTimePicker dtpfrom;
        private DataGridView dataGridView1;
        private Button btnxoakg;
        private Button btnsuakg;
        private Button btnthemkg;

        private Panel panelbieuphitheogio;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            panelbieuphitheogio = new Panel();
            label1 = new Label();
            cbbLoaiXe = new ComboBox();
            label3 = new Label();
            numGia = new NumericUpDown();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvBieuPhi = new DataGridView();
            panelbieuphitheokhunggio = new Panel();
            label4 = new Label();
            cbbloaixekg = new ComboBox();
            label8 = new Label();
            numgiakg = new NumericUpDown();
            label5 = new Label();
            dtpfrom = new DateTimePicker();
            label6 = new Label();
            dtpto = new DateTimePicker();
            btnthemkg = new Button();
            btnsuakg = new Button();
            btnxoakg = new Button();
            dataGridView1 = new DataGridView();
            panelbieuphitheogio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBieuPhi).BeginInit();
            panelbieuphitheokhunggio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numgiakg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Checked = true;
            radioButton2.Location = new Point(30, 15);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(148, 24);
            radioButton2.TabIndex = 0;
            radioButton2.TabStop = true;
            radioButton2.Text = "Cấu hình vé tháng";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += RadioChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(220, 15);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(188, 24);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.Text = "Biểu phí theo khung giờ";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += RadioChanged;
            // 
            // panelbieuphitheogio
            // 
            panelbieuphitheogio.BorderStyle = BorderStyle.FixedSingle;
            panelbieuphitheogio.Controls.Add(label1);
            panelbieuphitheogio.Controls.Add(cbbLoaiXe);
            panelbieuphitheogio.Controls.Add(label3);
            panelbieuphitheogio.Controls.Add(numGia);
            panelbieuphitheogio.Controls.Add(btnThem);
            panelbieuphitheogio.Controls.Add(btnSua);
            panelbieuphitheogio.Controls.Add(btnXoa);
            panelbieuphitheogio.Controls.Add(dgvBieuPhi);
            panelbieuphitheogio.Location = new Point(20, 50);
            panelbieuphitheogio.Name = "panelbieuphitheogio";
            panelbieuphitheogio.Size = new Size(460, 480);
            panelbieuphitheogio.TabIndex = 2;
            // 
            // label1
            // 
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(80, 23);
            label1.TabIndex = 0;
            label1.Text = "Loại xe:";
            // 
            // cbbLoaiXe
            // 
            cbbLoaiXe.Items.AddRange(new object[] { "Xe Máy", "Ô Tô", "Xe Tải" });
            cbbLoaiXe.Location = new Point(100, 16);
            cbbLoaiXe.Name = "cbbLoaiXe";
            cbbLoaiXe.Size = new Size(160, 28);
            cbbLoaiXe.TabIndex = 1;
            // 
            // label3
            // 
            label3.Location = new Point(12, 98);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 4;
            label3.Text = "Giá (VNĐ):";
            // 
            // numGia
            // 
            numGia.Location = new Point(100, 94);
            numGia.Maximum = new decimal(new int[] { 200000000, 0, 0, 0 });
            numGia.Name = "numGia";
            numGia.Size = new Size(160, 27);
            numGia.TabIndex = 5;
            numGia.ThousandsSeparator = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(300, 16);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 30);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(300, 54);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 30);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(300, 94);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 30);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvBieuPhi
            // 
            dgvBieuPhi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBieuPhi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBieuPhi.Location = new Point(12, 150);
            dgvBieuPhi.MultiSelect = false;
            dgvBieuPhi.Name = "dgvBieuPhi";
            dgvBieuPhi.ReadOnly = true;
            dgvBieuPhi.RowHeadersWidth = 51;
            dgvBieuPhi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBieuPhi.Size = new Size(428, 310);
            dgvBieuPhi.TabIndex = 9;
            dgvBieuPhi.CellClick += DgvBieuPhi_CellClick;
            // 
            // panelbieuphitheokhunggio
            // 
            panelbieuphitheokhunggio.BorderStyle = BorderStyle.FixedSingle;
            panelbieuphitheokhunggio.Controls.Add(label4);
            panelbieuphitheokhunggio.Controls.Add(cbbloaixekg);
            panelbieuphitheokhunggio.Controls.Add(label8);
            panelbieuphitheokhunggio.Controls.Add(numgiakg);
            panelbieuphitheokhunggio.Controls.Add(label5);
            panelbieuphitheokhunggio.Controls.Add(dtpfrom);
            panelbieuphitheokhunggio.Controls.Add(label6);
            panelbieuphitheokhunggio.Controls.Add(dtpto);
            panelbieuphitheokhunggio.Controls.Add(btnthemkg);
            panelbieuphitheokhunggio.Controls.Add(btnsuakg);
            panelbieuphitheokhunggio.Controls.Add(btnxoakg);
            panelbieuphitheokhunggio.Controls.Add(dataGridView1);
            panelbieuphitheokhunggio.Location = new Point(20, 50);
            panelbieuphitheokhunggio.Name = "panelbieuphitheokhunggio";
            panelbieuphitheokhunggio.Size = new Size(460, 480);
            panelbieuphitheokhunggio.TabIndex = 3;
            // 
            // label4
            // 
            label4.Location = new Point(12, 20);
            label4.Name = "label4";
            label4.Size = new Size(80, 23);
            label4.TabIndex = 0;
            label4.Text = "Loại xe:";
            // 
            // cbbloaixekg
            // 
            cbbloaixekg.Items.AddRange(new object[] { "Xe Máy", "Ô Tô", "Xe Tải" });
            cbbloaixekg.Location = new Point(100, 16);
            cbbloaixekg.Name = "cbbloaixekg";
            cbbloaixekg.Size = new Size(140, 28);
            cbbloaixekg.TabIndex = 1;
            // 
            // label8
            // 
            label8.Location = new Point(255, 20);
            label8.Name = "label8";
            label8.Size = new Size(90, 23);
            label8.TabIndex = 2;
            label8.Text = "Giá (VNĐ):";
            // 
            // numgiakg
            // 
            numgiakg.Location = new Point(351, 16);
            numgiakg.Maximum = new decimal(new int[] { 200000000, 0, 0, 0 });
            numgiakg.Name = "numgiakg";
            numgiakg.Size = new Size(89, 27);
            numgiakg.TabIndex = 3;
            numgiakg.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.Location = new Point(12, 58);
            label5.Name = "label5";
            label5.Size = new Size(80, 23);
            label5.TabIndex = 4;
            label5.Text = "Từ";
            // 
            // dtpfrom
            // 
            dtpfrom.Format = DateTimePickerFormat.Time;
            dtpfrom.Location = new Point(100, 54);
            dtpfrom.Name = "dtpfrom";
            dtpfrom.ShowUpDown = true;
            dtpfrom.Size = new Size(140, 27);
            dtpfrom.TabIndex = 5;
            // 
            // label6
            // 
            label6.Location = new Point(255, 58);
            label6.Name = "label6";
            label6.Size = new Size(80, 23);
            label6.TabIndex = 6;
            label6.Text = "Đến";
            // 
            // dtpto
            // 
            dtpto.Format = DateTimePickerFormat.Time;
            dtpto.Location = new Point(340, 54);
            dtpto.Name = "dtpto";
            dtpto.ShowUpDown = true;
            dtpto.Size = new Size(100, 27);
            dtpto.TabIndex = 7;
            // 
            // btnthemkg
            // 
            btnthemkg.Location = new Point(12, 94);
            btnthemkg.Name = "btnthemkg";
            btnthemkg.Size = new Size(120, 30);
            btnthemkg.TabIndex = 8;
            btnthemkg.Text = "Thêm";
            btnthemkg.UseVisualStyleBackColor = true;
            btnthemkg.Click += Btnthemkg_Click;
            // 
            // btnsuakg
            // 
            btnsuakg.Location = new Point(170, 94);
            btnsuakg.Name = "btnsuakg";
            btnsuakg.Size = new Size(120, 30);
            btnsuakg.TabIndex = 9;
            btnsuakg.Text = "Sửa";
            btnsuakg.UseVisualStyleBackColor = true;
            btnsuakg.Click += Btnsuakg_Click;
            // 
            // btnxoakg
            // 
            btnxoakg.Location = new Point(320, 94);
            btnxoakg.Name = "btnxoakg";
            btnxoakg.Size = new Size(120, 30);
            btnxoakg.TabIndex = 10;
            btnxoakg.Text = "Xoá";
            btnxoakg.UseVisualStyleBackColor = true;
            btnxoakg.Click += Btnxoakg_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 150);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(428, 310);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += DataGridView1_CellClick;
            // 
            // Cau_Hinh_Bieu_Phi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 560);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(panelbieuphitheogio);
            Controls.Add(panelbieuphitheokhunggio);
            Name = "Cau_Hinh_Bieu_Phi";
            Text = "Cấu hình biểu phí";
            panelbieuphitheogio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBieuPhi).EndInit();
            panelbieuphitheokhunggio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numgiakg).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }
    }
}