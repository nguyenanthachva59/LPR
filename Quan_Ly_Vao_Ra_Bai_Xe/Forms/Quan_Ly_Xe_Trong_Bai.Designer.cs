namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Quan_Ly_Xe_Trong_Bai
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Khai báo các control sẽ dùng trên form
        private System.Windows.Forms.DataGridView dgvXeTrongBai;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.Label lblTongSoXe;
        private System.Windows.Forms.PictureBox ptbAnhVao;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Panel topPanel;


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
            dgvXeTrongBai = new DataGridView();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            lblTongSoXe = new Label();
            ptbAnhVao = new PictureBox();
            splitContainer = new SplitContainer();
            topPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvXeTrongBai).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ptbAnhVao).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            topPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dgvXeTrongBai
            // 
            dgvXeTrongBai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXeTrongBai.Dock = DockStyle.Fill;
            dgvXeTrongBai.Location = new Point(0, 0);
            dgvXeTrongBai.Margin = new Padding(3, 4, 3, 4);
            dgvXeTrongBai.Name = "dgvXeTrongBai";
            dgvXeTrongBai.RowHeadersWidth = 51;
            dgvXeTrongBai.Size = new Size(826, 688);
            dgvXeTrongBai.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(200, 18);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 27);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(415, 18);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(200, 27);
            txtTimKiem.TabIndex = 2;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(320, 19);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(89, 20);
            lblTimKiem.TabIndex = 2;
            lblTimKiem.Text = "Tìm biển số:";
            // 
            // lblTongSoXe
            // 
            lblTongSoXe.AutoSize = true;
            lblTongSoXe.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongSoXe.Location = new Point(10, 19);
            lblTongSoXe.Name = "lblTongSoXe";
            lblTongSoXe.Size = new Size(102, 20);
            lblTongSoXe.TabIndex = 0;
            lblTongSoXe.Text = "Tổng số xe: 0";
            // 
            // ptbAnhVao
            // 
            ptbAnhVao.Location = new Point(3, 4);
            ptbAnhVao.Margin = new Padding(3, 4, 3, 4);
            ptbAnhVao.Name = "ptbAnhVao";
            ptbAnhVao.Size = new Size(191, 182);
            ptbAnhVao.SizeMode = PictureBoxSizeMode.Zoom;
            ptbAnhVao.TabIndex = 0;
            ptbAnhVao.TabStop = false;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 62);
            splitContainer.Margin = new Padding(3, 4, 3, 4);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(dgvXeTrongBai);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(ptbAnhVao);
            splitContainer.Size = new Size(1024, 688);
            splitContainer.SplitterDistance = 826;
            splitContainer.TabIndex = 0;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(lblTongSoXe);
            topPanel.Controls.Add(btnLamMoi);
            topPanel.Controls.Add(lblTimKiem);
            topPanel.Controls.Add(txtTimKiem);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Margin = new Padding(3, 4, 3, 4);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(5, 6, 5, 6);
            topPanel.Size = new Size(1024, 62);
            topPanel.TabIndex = 1;
            // 
            // Quan_Ly_Xe_Trong_Bai
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 750);
            Controls.Add(splitContainer);
            Controls.Add(topPanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Quan_Ly_Xe_Trong_Bai";
            Text = "Quan_Ly_Xe_Trong_Bai";
            ((System.ComponentModel.ISupportInitialize)dgvXeTrongBai).EndInit();
            ((System.ComponentModel.ISupportInitialize)ptbAnhVao).EndInit();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}