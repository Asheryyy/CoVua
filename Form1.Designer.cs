namespace covua
{
    partial class frmGiaoDienDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiaoDienDangNhap));
            this.txtTK = new System.Windows.Forms.TextBox();
            this.txtMK = new System.Windows.Forms.TextBox();
            this.btnĐK = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.btnĐN = new System.Windows.Forms.Button();
            this.chkNho = new System.Windows.Forms.CheckBox();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.btnQMK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtTK
            // 
            this.txtTK.BackColor = System.Drawing.SystemColors.Menu;
            this.txtTK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTK.Location = new System.Drawing.Point(260, 130);
            this.txtTK.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTK.Multiline = true;
            this.txtTK.Name = "txtTK";
            this.txtTK.Size = new System.Drawing.Size(301, 32);
            this.txtTK.TabIndex = 2;
            this.txtTK.Text = "Tên Người Dùng";
            this.txtTK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTK.TextChanged += new System.EventHandler(this.txtTK_TextChanged);
            // 
            // txtMK
            // 
            this.txtMK.BackColor = System.Drawing.SystemColors.Menu;
            this.txtMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMK.Location = new System.Drawing.Point(260, 199);
            this.txtMK.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMK.Multiline = true;
            this.txtMK.Name = "txtMK";
            this.txtMK.Size = new System.Drawing.Size(301, 32);
            this.txtMK.TabIndex = 3;
            this.txtMK.Text = "Mật Khẩu";
            this.txtMK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnĐK
            // 
            this.btnĐK.BackColor = System.Drawing.Color.White;
            this.btnĐK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnĐK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnĐK.ForeColor = System.Drawing.Color.Black;
            this.btnĐK.Location = new System.Drawing.Point(345, 487);
            this.btnĐK.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnĐK.Name = "btnĐK";
            this.btnĐK.Size = new System.Drawing.Size(389, 42);
            this.btnĐK.TabIndex = 4;
            this.btnĐK.Text = "Đăng kí - và bắt đầu chơi cờ ngay";
            this.btnĐK.UseVisualStyleBackColor = false;
            this.btnĐK.Click += new System.EventHandler(this.btnĐK_Click);
            // 
            // lblName
            // 
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.MediumSeaGreen;
            this.lblName.Location = new System.Drawing.Point(323, 21);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(152, 76);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "Chess";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // btnĐN
            // 
            this.btnĐN.BackColor = System.Drawing.Color.Lime;
            this.btnĐN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnĐN.Location = new System.Drawing.Point(298, 348);
            this.btnĐN.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnĐN.Name = "btnĐN";
            this.btnĐN.Size = new System.Drawing.Size(229, 40);
            this.btnĐN.TabIndex = 7;
            this.btnĐN.Text = "Đăng Nhập";
            this.btnĐN.UseVisualStyleBackColor = false;
            this.btnĐN.Click += new System.EventHandler(this.btnĐN_Click);
            // 
            // chkNho
            // 
            this.chkNho.AutoSize = true;
            this.chkNho.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNho.Location = new System.Drawing.Point(185, 262);
            this.chkNho.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkNho.Name = "chkNho";
            this.chkNho.Size = new System.Drawing.Size(96, 24);
            this.chkNho.TabIndex = 8;
            this.chkNho.Text = "Nhớ Tôi";
            this.chkNho.UseVisualStyleBackColor = true;
            this.chkNho.CheckedChanged += new System.EventHandler(this.chkNho_CheckedChanged);
            // 
            // lblGoiY
            // 
            this.lblGoiY.BackColor = System.Drawing.Color.Transparent;
            this.lblGoiY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGoiY.ForeColor = System.Drawing.Color.White;
            this.lblGoiY.Location = new System.Drawing.Point(180, 496);
            this.lblGoiY.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(161, 33);
            this.lblGoiY.TabIndex = 9;
            this.lblGoiY.Text = "Mới Đến?";
            this.lblGoiY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnQMK
            // 
            this.btnQMK.BackColor = System.Drawing.Color.Transparent;
            this.btnQMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQMK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQMK.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnQMK.Location = new System.Drawing.Point(516, 249);
            this.btnQMK.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnQMK.Name = "btnQMK";
            this.btnQMK.Size = new System.Drawing.Size(200, 49);
            this.btnQMK.TabIndex = 10;
            this.btnQMK.Text = "Quên Mật Khẩu";
            this.btnQMK.UseVisualStyleBackColor = false;
            this.btnQMK.Click += new System.EventHandler(this.btnQMK_Click);
            // 
            // frmGiaoDienDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(807, 562);
            this.Controls.Add(this.btnQMK);
            this.Controls.Add(this.lblGoiY);
            this.Controls.Add(this.chkNho);
            this.Controls.Add(this.btnĐN);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnĐK);
            this.Controls.Add(this.txtMK);
            this.Controls.Add(this.txtTK);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmGiaoDienDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao Diện Đăng Nhập";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtTK;
        private System.Windows.Forms.TextBox txtMK;
        private System.Windows.Forms.Button btnĐK;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnĐN;
        private System.Windows.Forms.CheckBox chkNho;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.Button btnQMK;
    }
}

