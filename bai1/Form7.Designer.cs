namespace bai1
{
    partial class Form7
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
            this.tvThuMuc = new System.Windows.Forms.TreeView();
            this.pnHienThi = new System.Windows.Forms.Panel();
            this.rtbNoiDung = new System.Windows.Forms.RichTextBox();
            this.picHinh = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnHienThi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHinh)).BeginInit();
            this.SuspendLayout();
            // 
            // tvThuMuc
            // 
            this.tvThuMuc.Location = new System.Drawing.Point(12, 12);
            this.tvThuMuc.Name = "tvThuMuc";
            this.tvThuMuc.Size = new System.Drawing.Size(221, 426);
            this.tvThuMuc.TabIndex = 0;
            this.tvThuMuc.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.tvThuMuc_BeforeExpand_1);
            this.tvThuMuc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvThuMuc_AfterSelect);
            this.tvThuMuc.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvThuMuc_NodeMouseDoubleClick_1);
            // 
            // pnHienThi
            // 
            this.pnHienThi.Controls.Add(this.picHinh);
            this.pnHienThi.Controls.Add(this.rtbNoiDung);
            this.pnHienThi.Location = new System.Drawing.Point(239, 23);
            this.pnHienThi.Name = "pnHienThi";
            this.pnHienThi.Size = new System.Drawing.Size(549, 415);
            this.pnHienThi.TabIndex = 1;
            // 
            // rtbNoiDung
            // 
            this.rtbNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbNoiDung.Location = new System.Drawing.Point(0, 0);
            this.rtbNoiDung.Name = "rtbNoiDung";
            this.rtbNoiDung.Size = new System.Drawing.Size(549, 415);
            this.rtbNoiDung.TabIndex = 0;
            this.rtbNoiDung.Text = "";
            // 
            // picHinh
            // 
            this.picHinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picHinh.Location = new System.Drawing.Point(0, 0);
            this.picHinh.Name = "picHinh";
            this.picHinh.Size = new System.Drawing.Size(549, 415);
            this.picHinh.TabIndex = 1;
            this.picHinh.TabStop = false;
            this.picHinh.Click += new System.EventHandler(this.picHinh_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(271, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(77, 16);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "File Content";
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnHienThi);
            this.Controls.Add(this.tvThuMuc);
            this.Name = "Form7";
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Form7_Load_1);
            this.pnHienThi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView tvThuMuc;
        private System.Windows.Forms.Panel pnHienThi;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picHinh;
        private System.Windows.Forms.RichTextBox rtbNoiDung;
    }
}