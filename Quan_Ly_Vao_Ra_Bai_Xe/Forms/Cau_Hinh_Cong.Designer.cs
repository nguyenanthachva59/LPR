namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    partial class Cau_Hinh_Cong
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

        #endregion

        private System.Windows.Forms.ComboBox cbbGate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtCurrentGate;

        private void InitializeComponent()
        {
            this.cbbGate = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblSelect = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtCurrentGate = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblCurrent
            // 
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(40, 40);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(137, 20);
            this.lblCurrent.Text = "Cổng đang cấu hình:";
            // 
            // txtCurrentGate
            // 
            this.txtCurrentGate.Location = new System.Drawing.Point(200, 37);
            this.txtCurrentGate.ReadOnly = true;
            this.txtCurrentGate.Size = new System.Drawing.Size(250, 27);
            // 
            // lblSelect
            // 
            this.lblSelect.AutoSize = true;
            this.lblSelect.Location = new System.Drawing.Point(40, 95);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(115, 20);
            this.lblSelect.Text = "Chọn cổng mới:";
            // 
            // cbbGate
            // 
            this.cbbGate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbGate.Location = new System.Drawing.Point(200, 92);
            this.cbbGate.Size = new System.Drawing.Size(250, 28);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 150);
            this.btnSave.Size = new System.Drawing.Size(180, 40);
            this.btnSave.Text = "Lưu cấu hình";
            // 
            // Cau_Hinh_Cong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 230);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.txtCurrentGate);
            this.Controls.Add(this.lblSelect);
            this.Controls.Add(this.cbbGate);
            this.Controls.Add(this.btnSave);
            this.Name = "Cau_Hinh_Cong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cấu Hình Cổng";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}