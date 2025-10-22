// File: Forms/Thong_Ke_Bao_Cao.Designer.cs
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Thong_Ke_Bao_Cao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();
            ChartArea chartArea2 = new ChartArea();
            Legend legend2 = new Legend();
            Series series2 = new Series();
            panelFilters = new Panel();
            btnThangNay = new Button();
            btnTuanNay = new Button();
            btnHomNay = new Button();
            btnXemBaoCao = new Button();
            dtpTo = new DateTimePicker();
            label2 = new Label();
            dtpFrom = new DateTimePicker();
            label1 = new Label();
            panelKPIs = new Panel();
            tlpKPIs = new TableLayoutPanel();
            lblXeTrongBai = new Label();
            label9 = new Label();
            lblSoVeThangMoi = new Label();
            label7 = new Label();
            lblDoanhThuThang = new Label();
            label5 = new Label();
            lblTongDoanhThu = new Label();
            label3 = new Label();
            panelMain = new Panel();
            tlpMainContent = new TableLayoutPanel();
            gbDoanhThu = new GroupBox();
            dgvDoanhThu = new DataGridView();
            chartDoanhThu = new Chart();
            gbLuotXe = new GroupBox();
            dgvLuotXe = new DataGridView();
            chartLuotXe = new Chart();
            panelFilters.SuspendLayout();
            panelKPIs.SuspendLayout();
            tlpKPIs.SuspendLayout();
            panelMain.SuspendLayout();
            tlpMainContent.SuspendLayout();
            gbDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDoanhThu).BeginInit();
            gbLuotXe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLuotXe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartLuotXe).BeginInit();
            SuspendLayout();
            // 
            // panelFilters
            // 
            panelFilters.BackColor = SystemColors.ControlLightLight;
            panelFilters.Controls.Add(btnThangNay);
            panelFilters.Controls.Add(btnTuanNay);
            panelFilters.Controls.Add(btnHomNay);
            panelFilters.Controls.Add(btnXemBaoCao);
            panelFilters.Controls.Add(dtpTo);
            panelFilters.Controls.Add(label2);
            panelFilters.Controls.Add(dtpFrom);
            panelFilters.Controls.Add(label1);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 0);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1182, 50);
            panelFilters.TabIndex = 0;
            // 
            // btnThangNay
            // 
            btnThangNay.Location = new Point(820, 10);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(111, 29);
            btnThangNay.TabIndex = 7;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = true;
            // 
            // btnTuanNay
            // 
            btnTuanNay.Location = new Point(703, 10);
            btnTuanNay.Name = "btnTuanNay";
            btnTuanNay.Size = new Size(111, 29);
            btnTuanNay.TabIndex = 6;
            btnTuanNay.Text = "Tuần này";
            btnTuanNay.UseVisualStyleBackColor = true;
            // 
            // btnHomNay
            // 
            btnHomNay.Location = new Point(586, 10);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(111, 29);
            btnHomNay.TabIndex = 5;
            btnHomNay.Text = "Hôm nay";
            btnHomNay.UseVisualStyleBackColor = true;
            // 
            // btnXemBaoCao
            // 
            btnXemBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXemBaoCao.Location = new Point(429, 10);
            btnXemBaoCao.Name = "btnXemBaoCao";
            btnXemBaoCao.Size = new Size(130, 29);
            btnXemBaoCao.TabIndex = 4;
            btnXemBaoCao.Text = "Xem Báo Cáo";
            btnXemBaoCao.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(234, 11);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(170, 27);
            dtpTo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(200, 15);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 2;
            label2.Text = " đến";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(24, 11);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(170, 27);
            dtpFrom.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(2, 15);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // panelKPIs
            // 
            panelKPIs.BackColor = SystemColors.Control;
            panelKPIs.Controls.Add(tlpKPIs);
            panelKPIs.Dock = DockStyle.Top;
            panelKPIs.Location = new Point(0, 50);
            panelKPIs.Name = "panelKPIs";
            panelKPIs.Padding = new Padding(5);
            panelKPIs.Size = new Size(1182, 90);
            panelKPIs.TabIndex = 1;
            // 
            // tlpKPIs
            // 
            tlpKPIs.ColumnCount = 4;
            tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKPIs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKPIs.Controls.Add(lblXeTrongBai, 3, 1);
            tlpKPIs.Controls.Add(label9, 3, 0);
            tlpKPIs.Controls.Add(lblSoVeThangMoi, 2, 1);
            tlpKPIs.Controls.Add(label7, 2, 0);
            tlpKPIs.Controls.Add(lblDoanhThuThang, 1, 1);
            tlpKPIs.Controls.Add(label5, 1, 0);
            tlpKPIs.Controls.Add(lblTongDoanhThu, 0, 1);
            tlpKPIs.Controls.Add(label3, 0, 0);
            tlpKPIs.Dock = DockStyle.Fill;
            tlpKPIs.Location = new Point(5, 5);
            tlpKPIs.Name = "tlpKPIs";
            tlpKPIs.RowCount = 2;
            tlpKPIs.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tlpKPIs.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tlpKPIs.Size = new Size(1172, 80);
            tlpKPIs.TabIndex = 0;
            // 
            // lblXeTrongBai
            // 
            lblXeTrongBai.Dock = DockStyle.Fill;
            lblXeTrongBai.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblXeTrongBai.ForeColor = Color.Indigo;
            lblXeTrongBai.Location = new Point(882, 32);
            lblXeTrongBai.Name = "lblXeTrongBai";
            lblXeTrongBai.Size = new Size(287, 48);
            lblXeTrongBai.TabIndex = 7;
            lblXeTrongBai.Text = "0";
            lblXeTrongBai.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.Dock = DockStyle.Fill;
            label9.Location = new Point(882, 0);
            label9.Name = "label9";
            label9.Size = new Size(287, 32);
            label9.TabIndex = 6;
            label9.Text = "XE ĐANG TRONG BÃI";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSoVeThangMoi
            // 
            lblSoVeThangMoi.Dock = DockStyle.Fill;
            lblSoVeThangMoi.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblSoVeThangMoi.ForeColor = Color.RoyalBlue;
            lblSoVeThangMoi.Location = new Point(589, 32);
            lblSoVeThangMoi.Name = "lblSoVeThangMoi";
            lblSoVeThangMoi.Size = new Size(287, 48);
            lblSoVeThangMoi.TabIndex = 5;
            lblSoVeThangMoi.Text = "0";
            lblSoVeThangMoi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(589, 0);
            label7.Name = "label7";
            label7.Size = new Size(287, 32);
            label7.TabIndex = 4;
            label7.Text = "SỐ VÉ THÁNG MỚI";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDoanhThuThang
            // 
            lblDoanhThuThang.Dock = DockStyle.Fill;
            lblDoanhThuThang.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblDoanhThuThang.ForeColor = Color.DarkOrange;
            lblDoanhThuThang.Location = new Point(296, 32);
            lblDoanhThuThang.Name = "lblDoanhThuThang";
            lblDoanhThuThang.Size = new Size(287, 48);
            lblDoanhThuThang.TabIndex = 3;
            lblDoanhThuThang.Text = "0";
            lblDoanhThuThang.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(296, 0);
            label5.Name = "label5";
            label5.Size = new Size(287, 32);
            label5.TabIndex = 2;
            label5.Text = "DOANH THU VÉ THÁNG";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.Dock = DockStyle.Fill;
            lblTongDoanhThu.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.ForestGreen;
            lblTongDoanhThu.Location = new Point(3, 32);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(287, 48);
            lblTongDoanhThu.TabIndex = 1;
            lblTongDoanhThu.Text = "0 VNĐ";
            lblTongDoanhThu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(287, 32);
            label3.TabIndex = 0;
            label3.Text = "DOANH THU VÉ LƯỢT";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(tlpMainContent);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 140);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(5);
            panelMain.Size = new Size(1182, 513);
            panelMain.TabIndex = 2;
            // 
            // tlpMainContent
            // 
            tlpMainContent.ColumnCount = 2;
            tlpMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMainContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMainContent.Controls.Add(gbDoanhThu, 0, 0);
            tlpMainContent.Controls.Add(gbLuotXe, 1, 0);
            tlpMainContent.Dock = DockStyle.Fill;
            tlpMainContent.Location = new Point(5, 5);
            tlpMainContent.Name = "tlpMainContent";
            tlpMainContent.RowCount = 1;
            tlpMainContent.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMainContent.Size = new Size(1172, 503);
            tlpMainContent.TabIndex = 0;
            // 
            // gbDoanhThu
            // 
            gbDoanhThu.Controls.Add(chartDoanhThu);
            gbDoanhThu.Controls.Add(dgvDoanhThu);
            gbDoanhThu.Dock = DockStyle.Fill;
            gbDoanhThu.Location = new Point(3, 3);
            gbDoanhThu.Name = "gbDoanhThu";
            gbDoanhThu.Size = new Size(580, 497);
            gbDoanhThu.TabIndex = 0;
            gbDoanhThu.TabStop = false;
            gbDoanhThu.Text = "Thống Kê Doanh Thu";
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.AllowUserToDeleteRows = false;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Dock = DockStyle.Bottom;
            dgvDoanhThu.Location = new Point(3, 335);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.RowHeadersVisible = false;
            dgvDoanhThu.RowHeadersWidth = 51;
            dgvDoanhThu.Size = new Size(574, 159);
            dgvDoanhThu.TabIndex = 1;
            // 
            // chartDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            chartDoanhThu.ChartAreas.Add(chartArea1);
            chartDoanhThu.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartDoanhThu.Legends.Add(legend1);
            chartDoanhThu.Location = new Point(3, 23);
            chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDoanhThu.Series.Add(series1);
            chartDoanhThu.Size = new Size(574, 471);
            chartDoanhThu.TabIndex = 0;
            chartDoanhThu.Text = "chart1";
            // 
            // gbLuotXe
            // 
            gbLuotXe.Controls.Add(chartLuotXe);
            gbLuotXe.Controls.Add(dgvLuotXe);
            gbLuotXe.Dock = DockStyle.Fill;
            gbLuotXe.Location = new Point(589, 3);
            gbLuotXe.Name = "gbLuotXe";
            gbLuotXe.Size = new Size(580, 497);
            gbLuotXe.TabIndex = 1;
            gbLuotXe.TabStop = false;
            gbLuotXe.Text = "Thống Kê Lượt Gửi Xe";
            // 
            // dgvLuotXe
            // 
            dgvLuotXe.AllowUserToAddRows = false;
            dgvLuotXe.AllowUserToDeleteRows = false;
            dgvLuotXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLuotXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLuotXe.Dock = DockStyle.Bottom;
            dgvLuotXe.Location = new Point(3, 335);
            dgvLuotXe.Name = "dgvLuotXe";
            dgvLuotXe.ReadOnly = true;
            dgvLuotXe.RowHeadersVisible = false;
            dgvLuotXe.RowHeadersWidth = 51;
            dgvLuotXe.Size = new Size(574, 159);
            dgvLuotXe.TabIndex = 1;
            // 
            // chartLuotXe
            // 
            chartArea2.Name = "ChartArea1";
            chartLuotXe.ChartAreas.Add(chartArea2);
            chartLuotXe.Dock = DockStyle.Fill;
            legend2.Name = "Legend1";
            chartLuotXe.Legends.Add(legend2);
            chartLuotXe.Location = new Point(3, 23);
            chartLuotXe.Name = "chartLuotXe";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartLuotXe.Series.Add(series2);
            chartLuotXe.Size = new Size(574, 471);
            chartLuotXe.TabIndex = 0;
            chartLuotXe.Text = "chart2";
            // 
            // Thong_Ke_Bao_Cao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 653);
            Controls.Add(panelMain);
            Controls.Add(panelKPIs);
            Controls.Add(panelFilters);
            MinimumSize = new Size(1200, 700);
            Name = "Thong_Ke_Bao_Cao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo Cáo & Thống Kê";
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelKPIs.ResumeLayout(false);
            tlpKPIs.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            tlpMainContent.ResumeLayout(false);
            gbDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDoanhThu).EndInit();
            gbLuotXe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLuotXe).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartLuotXe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFilters;
        private Panel panelKPIs;
        private Panel panelMain;
        private Label label1;
        private Label label2;
        private DateTimePicker dtpFrom;
        private Button btnThangNay;
        private Button btnTuanNay;
        private Button btnHomNay;
        private Button btnXemBaoCao;
        private DateTimePicker dtpTo;
        private TableLayoutPanel tlpKPIs;
        private Label label3;
        private Label lblTongDoanhThu;
        private Label lblXeTrongBai;
        private Label label9;
        private Label lblSoVeThangMoi;
        private Label label7;
        private Label lblDoanhThuThang;
        private Label label5;
        private TableLayoutPanel tlpMainContent;
        private GroupBox gbDoanhThu;
        private GroupBox gbLuotXe;
        private DataGridView dgvDoanhThu;
        private Chart chartDoanhThu;
        private DataGridView dgvLuotXe;
        private Chart chartLuotXe;
    }
}