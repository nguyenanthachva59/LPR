namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Nhat_Ky_He_Thong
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
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cbblog = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbhuong = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbloaive = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbloaixe = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbtimkiem = new System.Windows.Forms.TextBox();
            this.chkOnlyAlert = new System.Windows.Forms.CheckBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.dgvlog = new System.Windows.Forms.DataGridView();
            this.tg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sukien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bienso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ve = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loaixe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nhanvien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alert = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ptbanh = new System.Windows.Forms.PictureBox();
            this.gbFilters.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvlog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbanh)).BeginInit();
            this.SuspendLayout();
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.tlpFilters);
            this.gbFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbFilters.Location = new System.Drawing.Point(10, 10);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Padding = new System.Windows.Forms.Padding(10);
            this.gbFilters.Size = new System.Drawing.Size(1379, 190);
            this.gbFilters.TabIndex = 0;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Bộ lọc và Tìm kiếm";
            // 
            // tlpFilters
            // 
            this.tlpFilters.ColumnCount = 6;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpFilters.Controls.Add(this.label1, 0, 0);
            this.tlpFilters.Controls.Add(this.dateTimePicker1, 1, 0);
            this.tlpFilters.Controls.Add(this.label2, 0, 1);
            this.tlpFilters.Controls.Add(this.dateTimePicker2, 1, 1);
            this.tlpFilters.Controls.Add(this.label3, 2, 0);
            this.tlpFilters.Controls.Add(this.cbblog, 3, 0);
            this.tlpFilters.Controls.Add(this.label4, 2, 1);
            this.tlpFilters.Controls.Add(this.cbbhuong, 3, 1);
            this.tlpFilters.Controls.Add(this.label5, 4, 0);
            this.tlpFilters.Controls.Add(this.cbbloaive, 5, 0);
            this.tlpFilters.Controls.Add(this.label6, 4, 1);
            this.tlpFilters.Controls.Add(this.cbbloaixe, 5, 1);
            this.tlpFilters.Controls.Add(this.label7, 0, 2);
            this.tlpFilters.Controls.Add(this.tbtimkiem, 1, 2);
            this.tlpFilters.Controls.Add(this.chkOnlyAlert, 2, 2);
            this.tlpFilters.Controls.Add(this.flowLayoutPanel1, 0, 3);
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilters.Location = new System.Drawing.Point(10, 28);
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.RowCount = 4;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFilters.Size = new System.Drawing.Size(1359, 112);
            this.tlpFilters.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ ngày";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(71, 3);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(359, 27);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Đến ngày";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(71, 37);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(359, 27);
            this.dateTimePicker2.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(436, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Loại log";
            // 
            // cbblog
            // 
            this.cbblog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbblog.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbblog.FormattingEnabled = true;
            this.cbblog.Location = new System.Drawing.Point(505, 3);
            this.cbblog.Name = "cbblog";
            this.cbblog.Size = new System.Drawing.Size(359, 28);
            this.cbblog.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(436, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Hướng";
            // 
            // cbbhuong
            // 
            this.cbbhuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbhuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbhuong.FormattingEnabled = true;
            this.cbbhuong.Location = new System.Drawing.Point(505, 37);
            this.cbbhuong.Name = "cbbhuong";
            this.cbbhuong.Size = new System.Drawing.Size(359, 28);
            this.cbbhuong.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(870, 7);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Loại vé";
            // 
            // cbbloaive
            // 
            this.cbbloaive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbloaive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbloaive.FormattingEnabled = true;
            this.cbbloaive.Location = new System.Drawing.Point(932, 3);
            this.cbbloaive.Name = "cbbloaive";
            this.cbbloaive.Size = new System.Drawing.Size(360, 28);
            this.cbbloaive.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(870, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 20);
            this.label6.TabIndex = 10;
            this.label6.Text = "Loại xe";
            // 
            // cbbloaixe
            // 
            this.cbbloaixe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbloaixe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbloaixe.FormattingEnabled = true;
            this.cbbloaixe.Location = new System.Drawing.Point(932, 37);
            this.cbbloaixe.Name = "cbbloaixe";
            this.cbbloaixe.Size = new System.Drawing.Size(360, 28);
            this.cbbloaixe.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 75);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Tìm kiếm";
            // 
            // tbtimkiem
            // 
            this.tbtimkiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tbtimkiem.Location = new System.Drawing.Point(79, 72);
            this.tbtimkiem.Name = "tbtimkiem";
            this.tbtimkiem.Size = new System.Drawing.Size(359, 27);
            this.tbtimkiem.TabIndex = 13;
            // 
            // chkOnlyAlert
            // 
            this.chkOnlyAlert.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkOnlyAlert.AutoSize = true;
            this.tlpFilters.SetColumnSpan(this.chkOnlyAlert, 2);
            this.chkOnlyAlert.Location = new System.Drawing.Point(444, 73);
            this.chkOnlyAlert.Name = "chkOnlyAlert";
            this.chkOnlyAlert.Size = new System.Drawing.Size(126, 24);
            this.chkOnlyAlert.TabIndex = 14;
            this.chkOnlyAlert.Text = "Chỉ bất thường";
            this.chkOnlyAlert.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            this.tlpFilters.SetColumnSpan(this.flowLayoutPanel1, 6);
            this.flowLayoutPanel1.Controls.Add(this.btnLoad);
            this.flowLayoutPanel1.Controls.Add(this.btnClearFilter);
            this.flowLayoutPanel1.Controls.Add(this.btnExport);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 105);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1353, 34);
            this.flowLayoutPanel1.TabIndex = 15;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(3, 3);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(120, 29);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Tải dữ liệu";
            this.btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.Location = new System.Drawing.Point(129, 3);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(120, 29);
            this.btnClearFilter.TabIndex = 1;
            this.btnClearFilter.Text = "Xóa bộ lọc";
            this.btnClearFilter.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(255, 3);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 29);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Xuất Excel";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(10, 160);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.dgvlog);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.ptbanh);
            this.splitContainerMain.Size = new System.Drawing.Size(1379, 589);
            this.splitContainerMain.SplitterDistance = 1000;
            this.splitContainerMain.TabIndex = 1;
            // 
            // dgvlog
            // 
            this.dgvlog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvlog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tg,
            this.loai,
            this.sukien,
            this.bienso,
            this.ve,
            this.loaixe,
            this.nhanvien,
            this.phien,
            this.phi,
            this.alert});
            this.dgvlog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvlog.Location = new System.Drawing.Point(0, 0);
            this.dgvlog.Name = "dgvlog";
            this.dgvlog.RowHeadersWidth = 51;
            this.dgvlog.Size = new System.Drawing.Size(1000, 589);
            this.dgvlog.TabIndex = 0;
            // 
            // tg
            // 
            this.tg.HeaderText = "Thời gian";
            this.tg.MinimumWidth = 6;
            this.tg.Name = "tg";
            this.tg.Width = 125;
            // 
            // ... (các cột còn lại giữ nguyên) ...
            //
            // 
            // ptbanh
            // 
            this.ptbanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptbanh.Location = new System.Drawing.Point(0, 0);
            this.ptbanh.Name = "ptbanh";
            this.ptbanh.Size = new System.Drawing.Size(375, 589);
            this.ptbanh.TabIndex = 0;
            this.ptbanh.TabStop = false;
            // 
            // Nhat_Ky_He_Thong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1399, 759);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.gbFilters);
            this.Name = "Nhat_Ky_He_Thong";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Nhật ký hệ thống";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.gbFilters.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.tlpFilters.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvlog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbanh)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbFilters;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.DataGridView dgvlog;
        private System.Windows.Forms.PictureBox ptbanh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbblog;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbbhuong;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbbloaive;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbloaixe;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbtimkiem;
        private System.Windows.Forms.CheckBox chkOnlyAlert;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridViewTextBoxColumn tg;
        private System.Windows.Forms.DataGridViewTextBoxColumn loai;
        private System.Windows.Forms.DataGridViewTextBoxColumn sukien;
        private System.Windows.Forms.DataGridViewTextBoxColumn bienso;
        private System.Windows.Forms.DataGridViewTextBoxColumn ve;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaixe;
        private System.Windows.Forms.DataGridViewTextBoxColumn nhanvien;
        private System.Windows.Forms.DataGridViewTextBoxColumn phien;
        private System.Windows.Forms.DataGridViewTextBoxColumn phi;
        private System.Windows.Forms.DataGridViewTextBoxColumn alert;
    }
}