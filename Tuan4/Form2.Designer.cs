namespace Tuan4
{
    partial class Form2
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMSNV = new TextBox();
            txtTen = new TextBox();
            txtLuong = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(172, 56);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 3;
            label1.Text = "MSNV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(172, 131);
            label2.Name = "label2";
            label2.Size = new Size(107, 20);
            label2.TabIndex = 4;
            label2.Text = "Ten Nhan Vien:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(172, 199);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 5;
            label3.Text = "luong co ban:";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(296, 49);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(298, 27);
            txtMSNV.TabIndex = 6;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(296, 131);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(298, 27);
            txtTen.TabIndex = 7;
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(296, 196);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(298, 27);
            txtLuong.TabIndex = 8;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(329, 259);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(94, 29);
            btnDongY.TabIndex = 9;
            btnDongY.Text = "Dong y";
            btnDongY.UseVisualStyleBackColor = true;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.DialogResult = DialogResult.Cancel;
            btnBoQua.Location = new Point(469, 259);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(94, 29);
            btnBoQua.TabIndex = 10;
            btnBoQua.Text = "Bo qua";
            btnBoQua.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AcceptButton = btnDongY;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBoQua;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtLuong);
            Controls.Add(txtTen);
            Controls.Add(txtMSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Nhan Vien";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ttxtMSNV;
        private TextBox txtTen;
        private TextBox txtLuong;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button bbtnDongY;
        private Button bbtnBoQua;
        private TextBox txtMSNV;
        private Button btnDongY;
        private Button btnBoQua;
    }
}