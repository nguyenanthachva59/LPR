namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Quan_Ly_Doanh_Thu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // ======= FIELDS (Controls) =======
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXuatCSV;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabNgay;
        private System.Windows.Forms.TabPage tabThang;

        // Theo ngày
        private System.Windows.Forms.TableLayoutPanel tlpNgay;
        private System.Windows.Forms.DataGridView dgvNgay;
        private System.Windows.Forms.Label lblTongNgay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNgay;

        // Theo tháng
        private System.Windows.Forms.TableLayoutPanel tlpThang;
        private System.Windows.Forms.Panel panelThangTop;
        private System.Windows.Forms.DataGridView dgvThang;
        private System.Windows.Forms.Label lblTongThang;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartThang;

        // Status
        private System.Windows.Forms.Label lblTrangThai;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  UI layout + components.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            panelTop = new Panel();
            flowTop = new FlowLayoutPanel();
            txtTim = new TextBox();
            btnTim = new Button();
            flowRight = new FlowLayoutPanel();
            btnXuatCSV = new Button();
            tabControl1 = new TabControl();
            tabNgay = new TabPage();
            tlpNgay = new TableLayoutPanel();
            panelNgayTop = new Panel();
            flowNgay = new FlowLayoutPanel();
            dtpNgay = new DateTimePicker();
            btnTaiNgay = new Button();
            dgvNgay = new DataGridView();
            lblTongNgay = new Label();
            chartNgay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tabThang = new TabPage();
            tlpThang = new TableLayoutPanel();
            panelThangTop = new Panel();
            dgvThang = new DataGridView();
            lblTongThang = new Label();
            chartThang = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblTrangThai = new Label();
            btnTaiThang = new Button();
            cbThang = new ComboBox();
            cbNam = new ComboBox();
            panelTop.SuspendLayout();
            flowTop.SuspendLayout();
            flowRight.SuspendLayout();
            tabControl1.SuspendLayout();
            tabNgay.SuspendLayout();
            tlpNgay.SuspendLayout();
            panelNgayTop.SuspendLayout();
            flowNgay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNgay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartNgay).BeginInit();
            tabThang.SuspendLayout();
            tlpThang.SuspendLayout();
            panelThangTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartThang).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(flowTop);
            panelTop.Controls.Add(flowRight);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(10, 8, 10, 8);
            panelTop.Size = new Size(1100, 48);
            panelTop.TabIndex = 1;
            // 
            // flowTop
            // 
            flowTop.Controls.Add(txtTim);
            flowTop.Controls.Add(btnTim);
            flowTop.Dock = DockStyle.Fill;
            flowTop.Location = new Point(10, 8);
            flowTop.Name = "flowTop";
            flowTop.Size = new Size(960, 32);
            flowTop.TabIndex = 0;
            flowTop.WrapContents = false;
            // 
            // txtTim
            // 
            txtTim.Anchor = AnchorStyles.Left;
            txtTim.Location = new Point(3, 3);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Tìm mã vé / biển số...";
            txtTim.Size = new Size(280, 27);
            txtTim.TabIndex = 0;
            // 
            // btnTim
            // 
            btnTim.AutoSize = true;
            btnTim.Location = new Point(294, 0);
            btnTim.Margin = new Padding(8, 0, 0, 0);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(75, 30);
            btnTim.TabIndex = 1;
            btnTim.Text = "Tìm";
            // 
            // flowRight
            // 
            flowRight.Controls.Add(btnXuatCSV);
            flowRight.Dock = DockStyle.Right;
            flowRight.FlowDirection = FlowDirection.RightToLeft;
            flowRight.Location = new Point(970, 8);
            flowRight.Name = "flowRight";
            flowRight.Size = new Size(120, 32);
            flowRight.TabIndex = 1;
            // 
            // btnXuatCSV
            // 
            btnXuatCSV.Anchor = AnchorStyles.Right;
            btnXuatCSV.AutoSize = true;
            btnXuatCSV.Location = new Point(38, 3);
            btnXuatCSV.Name = "btnXuatCSV";
            btnXuatCSV.Size = new Size(79, 30);
            btnXuatCSV.TabIndex = 0;
            btnXuatCSV.Text = "Xuất CSV";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabNgay);
            tabControl1.Controls.Add(tabThang);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 48);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1100, 624);
            tabControl1.TabIndex = 0;
            // 
            // tabNgay
            // 
            tabNgay.Controls.Add(tlpNgay);
            tabNgay.Location = new Point(4, 29);
            tabNgay.Name = "tabNgay";
            tabNgay.Size = new Size(1092, 591);
            tabNgay.TabIndex = 0;
            tabNgay.Text = "Theo ngày";
            // 
            // tlpNgay
            // 
            tlpNgay.ColumnCount = 1;
            tlpNgay.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpNgay.Controls.Add(panelNgayTop, 0, 0);
            tlpNgay.Controls.Add(dgvNgay, 0, 1);
            tlpNgay.Controls.Add(lblTongNgay, 0, 2);
            tlpNgay.Controls.Add(chartNgay, 0, 3);
            tlpNgay.Dock = DockStyle.Fill;
            tlpNgay.Location = new Point(0, 0);
            tlpNgay.Name = "tlpNgay";
            tlpNgay.RowCount = 4;
            tlpNgay.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpNgay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNgay.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpNgay.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            tlpNgay.Size = new Size(1092, 591);
            tlpNgay.TabIndex = 0;
            // 
            // panelNgayTop
            // 
            panelNgayTop.Controls.Add(flowNgay);
            panelNgayTop.Dock = DockStyle.Fill;
            panelNgayTop.Location = new Point(3, 3);
            panelNgayTop.Name = "panelNgayTop";
            panelNgayTop.Padding = new Padding(10, 6, 10, 6);
            panelNgayTop.Size = new Size(1086, 38);
            panelNgayTop.TabIndex = 0;
            // 
            // flowNgay
            // 
            flowNgay.Controls.Add(dtpNgay);
            flowNgay.Controls.Add(btnTaiNgay);
            flowNgay.Dock = DockStyle.Left;
            flowNgay.Location = new Point(10, 6);
            flowNgay.Name = "flowNgay";
            flowNgay.Size = new Size(234, 26);
            flowNgay.TabIndex = 0;
            flowNgay.WrapContents = false;
            // 
            // dtpNgay
            // 
            dtpNgay.Format = DateTimePickerFormat.Short;
            dtpNgay.Location = new Point(3, 3);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(140, 27);
            dtpNgay.TabIndex = 0;
            // 
            // btnTaiNgay
            // 
            btnTaiNgay.AutoSize = true;
            btnTaiNgay.Location = new Point(154, 0);
            btnTaiNgay.Margin = new Padding(8, 0, 0, 0);
            btnTaiNgay.Name = "btnTaiNgay";
            btnTaiNgay.Size = new Size(75, 30);
            btnTaiNgay.TabIndex = 1;
            btnTaiNgay.Text = "Tải";
            // 
            // dgvNgay
            // 
            dgvNgay.AllowUserToAddRows = false;
            dgvNgay.AllowUserToDeleteRows = false;
            dgvNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNgay.ColumnHeadersHeight = 29;
            dgvNgay.Dock = DockStyle.Fill;
            dgvNgay.Location = new Point(3, 47);
            dgvNgay.Name = "dgvNgay";
            dgvNgay.ReadOnly = true;
            dgvNgay.RowHeadersWidth = 51;
            dgvNgay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNgay.Size = new Size(1086, 293);
            dgvNgay.TabIndex = 1;
            // 
            // lblTongNgay
            // 
            lblTongNgay.Dock = DockStyle.Fill;
            lblTongNgay.Location = new Point(3, 343);
            lblTongNgay.Name = "lblTongNgay";
            lblTongNgay.Padding = new Padding(10, 0, 0, 0);
            lblTongNgay.Size = new Size(1086, 28);
            lblTongNgay.TabIndex = 2;
            lblTongNgay.Text = "Tổng doanh thu:";
            lblTongNgay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chartNgay
            // 
            chartArea1.Name = "areaNgay";
            chartNgay.ChartAreas.Add(chartArea1);
            chartNgay.Dock = DockStyle.Fill;
            legend1.Name = "legendNgay";
            chartNgay.Legends.Add(legend1);
            chartNgay.Location = new Point(3, 374);
            chartNgay.Name = "chartNgay";
            chartNgay.Size = new Size(1086, 214);
            chartNgay.TabIndex = 3;
            // 
            // tabThang
            // 
            tabThang.Controls.Add(tlpThang);
            tabThang.Location = new Point(4, 29);
            tabThang.Name = "tabThang";
            tabThang.Size = new Size(1092, 591);
            tabThang.TabIndex = 1;
            tabThang.Text = "Theo tháng";
            // 
            // tlpThang
            // 
            tlpThang.ColumnCount = 1;
            tlpThang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tlpThang.Controls.Add(panelThangTop, 0, 0);
            tlpThang.Controls.Add(dgvThang, 0, 1);
            tlpThang.Controls.Add(lblTongThang, 0, 2);
            tlpThang.Controls.Add(chartThang, 0, 3);
            tlpThang.Dock = DockStyle.Fill;
            tlpThang.Location = new Point(0, 0);
            tlpThang.Name = "tlpThang";
            tlpThang.RowCount = 4;
            tlpThang.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpThang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThang.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpThang.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            tlpThang.Size = new Size(1092, 591);
            tlpThang.TabIndex = 0;
            // 
            // panelThangTop
            // 
            panelThangTop.Controls.Add(cbNam);
            panelThangTop.Controls.Add(cbThang);
            panelThangTop.Controls.Add(btnTaiThang);
            panelThangTop.Dock = DockStyle.Fill;
            panelThangTop.Location = new Point(3, 3);
            panelThangTop.Name = "panelThangTop";
            panelThangTop.Padding = new Padding(10, 6, 10, 6);
            panelThangTop.Size = new Size(1086, 38);
            panelThangTop.TabIndex = 0;
            // 
            // dgvThang
            // 
            dgvThang.AllowUserToAddRows = false;
            dgvThang.AllowUserToDeleteRows = false;
            dgvThang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThang.ColumnHeadersHeight = 29;
            dgvThang.Dock = DockStyle.Fill;
            dgvThang.Location = new Point(3, 47);
            dgvThang.Name = "dgvThang";
            dgvThang.ReadOnly = true;
            dgvThang.RowHeadersWidth = 51;
            dgvThang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThang.Size = new Size(1086, 293);
            dgvThang.TabIndex = 1;
            // 
            // lblTongThang
            // 
            lblTongThang.Dock = DockStyle.Fill;
            lblTongThang.Location = new Point(3, 343);
            lblTongThang.Name = "lblTongThang";
            lblTongThang.Padding = new Padding(10, 0, 0, 0);
            lblTongThang.Size = new Size(1086, 28);
            lblTongThang.TabIndex = 2;
            lblTongThang.Text = "Tổng doanh thu:";
            lblTongThang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chartThang
            // 
            chartArea2.Name = "areaThang";
            chartThang.ChartAreas.Add(chartArea2);
            chartThang.Dock = DockStyle.Fill;
            legend2.Name = "legendThang";
            chartThang.Legends.Add(legend2);
            chartThang.Location = new Point(3, 374);
            chartThang.Name = "chartThang";
            chartThang.Size = new Size(1086, 214);
            chartThang.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            lblTrangThai.BorderStyle = BorderStyle.FixedSingle;
            lblTrangThai.Dock = DockStyle.Bottom;
            lblTrangThai.Location = new Point(0, 672);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Padding = new Padding(10, 0, 0, 0);
            lblTrangThai.Size = new Size(1100, 28);
            lblTrangThai.TabIndex = 2;
            lblTrangThai.Text = "Sẵn sàng.";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTaiThang
            // 
            btnTaiThang.AutoSize = true;
            btnTaiThang.Location = new Point(205, 4);
            btnTaiThang.Name = "btnTaiThang";
            btnTaiThang.Size = new Size(90, 30);
            btnTaiThang.TabIndex = 4;
            btnTaiThang.Text = "Tải";
            // 
            // cbThang
            // 
            cbThang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbThang.Location = new Point(109, 6);
            cbThang.Name = "cbThang";
            cbThang.Size = new Size(90, 28);
            cbThang.TabIndex = 3;
            // 
            // cbNam
            // 
            cbNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNam.Location = new Point(3, 6);
            cbNam.Name = "cbNam";
            cbNam.Size = new Size(100, 28);
            cbNam.TabIndex = 1;
            // 
            // Quan_Ly_Doanh_Thu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(tabControl1);
            Controls.Add(panelTop);
            Controls.Add(lblTrangThai);
            Name = "Quan_Ly_Doanh_Thu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý doanh thu";
            Load += Quan_Ly_Doanh_Thu_Load;
            panelTop.ResumeLayout(false);
            flowTop.ResumeLayout(false);
            flowTop.PerformLayout();
            flowRight.ResumeLayout(false);
            flowRight.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabNgay.ResumeLayout(false);
            tlpNgay.ResumeLayout(false);
            panelNgayTop.ResumeLayout(false);
            flowNgay.ResumeLayout(false);
            flowNgay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNgay).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartNgay).EndInit();
            tabThang.ResumeLayout(false);
            tlpThang.ResumeLayout(false);
            panelThangTop.ResumeLayout(false);
            panelThangTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartThang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowTop;
        private FlowLayoutPanel flowRight;
        private Panel panelNgayTop;
        private FlowLayoutPanel flowNgay;
        private DateTimePicker dtpNgay;
        private Button btnTaiNgay;
        private ComboBox cbNam;
        private ComboBox cbThang;
        private Button btnTaiThang;
    }
}
