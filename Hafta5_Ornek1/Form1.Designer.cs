namespace Hafta5_Ornek1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDongu = new Button();
            txtsayi1 = new TextBox();
            txtSayi2 = new TextBox();
            lblSayi1 = new Label();
            lblsayi2 = new Label();
            lblSonuc = new Label();
            btnTopla = new Button();
            cmbSecim = new ComboBox();
            btn_Islem2 = new Button();
            checkBox1 = new CheckBox();
            chbRenk = new CheckBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnDongu
            // 
            btnDongu.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            btnDongu.ForeColor = Color.Red;
            btnDongu.Location = new Point(579, 12);
            btnDongu.Name = "btnDongu";
            btnDongu.Size = new Size(98, 45);
            btnDongu.TabIndex = 0;
            btnDongu.Text = "Döngü";
            btnDongu.UseVisualStyleBackColor = true;
            btnDongu.Click += btnDongu_Click;
            // 
            // txtsayi1
            // 
            txtsayi1.Location = new Point(145, 62);
            txtsayi1.Name = "txtsayi1";
            txtsayi1.Size = new Size(100, 23);
            txtsayi1.TabIndex = 1;
            txtsayi1.TextChanged += txtsayi1_TextChanged;
            // 
            // txtSayi2
            // 
            txtSayi2.Location = new Point(145, 91);
            txtSayi2.Name = "txtSayi2";
            txtSayi2.Size = new Size(100, 23);
            txtSayi2.TabIndex = 2;
            txtSayi2.TextChanged += txtSayi2_TextChanged;
            // 
            // lblSayi1
            // 
            lblSayi1.AutoSize = true;
            lblSayi1.Location = new Point(78, 62);
            lblSayi1.Name = "lblSayi1";
            lblSayi1.Size = new Size(36, 15);
            lblSayi1.TabIndex = 3;
            lblSayi1.Text = "sayı 1";
            // 
            // lblsayi2
            // 
            lblsayi2.AutoSize = true;
            lblsayi2.Location = new Point(78, 94);
            lblsayi2.Name = "lblsayi2";
            lblsayi2.Size = new Size(36, 15);
            lblsayi2.TabIndex = 4;
            lblsayi2.Text = "sayı 2";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSonuc.Location = new Point(145, 176);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(65, 25);
            lblSonuc.TabIndex = 5;
            lblSonuc.Text = "sonuc";
            lblSonuc.Visible = false;
            // 
            // btnTopla
            // 
            btnTopla.Location = new Point(282, 62);
            btnTopla.Name = "btnTopla";
            btnTopla.Size = new Size(122, 23);
            btnTopla.TabIndex = 6;
            btnTopla.Text = "İşlem Yap - IF";
            btnTopla.UseVisualStyleBackColor = true;
            btnTopla.Click += btnTopla_Click;
            // 
            // cmbSecim
            // 
            cmbSecim.FormattingEnabled = true;
            cmbSecim.Items.AddRange(new object[] { "+", "-", "*", "/", "%" });
            cmbSecim.Location = new Point(145, 133);
            cmbSecim.Name = "cmbSecim";
            cmbSecim.Size = new Size(121, 23);
            cmbSecim.TabIndex = 7;
            // 
            // btn_Islem2
            // 
            btn_Islem2.Location = new Point(282, 94);
            btn_Islem2.Name = "btn_Islem2";
            btn_Islem2.Size = new Size(168, 23);
            btn_Islem2.TabIndex = 8;
            btn_Islem2.Text = "İşlem Yap - SWİTCH";
            btn_Islem2.UseVisualStyleBackColor = true;
            btn_Islem2.Click += btn_Islem2_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Red;
            checkBox1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            checkBox1.ForeColor = SystemColors.ButtonHighlight;
            checkBox1.Location = new Point(282, 164);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(214, 49);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Gizle/Göster";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // chbRenk
            // 
            chbRenk.AutoSize = true;
            chbRenk.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            chbRenk.Location = new Point(279, 220);
            chbRenk.Name = "chbRenk";
            chbRenk.Size = new Size(127, 36);
            chbRenk.TabIndex = 10;
            chbRenk.Text = "Renk Ata";
            chbRenk.UseVisualStyleBackColor = true;
            chbRenk.CheckedChanged += chbRenk_CheckedChanged;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(285, 132);
            button1.Name = "button1";
            button1.Size = new Size(165, 23);
            button1.TabIndex = 11;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnTopla_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(chbRenk);
            Controls.Add(checkBox1);
            Controls.Add(btn_Islem2);
            Controls.Add(cmbSecim);
            Controls.Add(btnTopla);
            Controls.Add(lblSonuc);
            Controls.Add(lblsayi2);
            Controls.Add(lblSayi1);
            Controls.Add(txtSayi2);
            Controls.Add(txtsayi1);
            Controls.Add(btnDongu);
            Name = "Form1";
            Text = "Ornek 1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDongu;
        private TextBox txtsayi1;
        private TextBox txtSayi2;
        private Label lblSayi1;
        private Label lblsayi2;
        private Label lblSonuc;
        private Button btnTopla;
        private ComboBox cmbSecim;
        private Button btn_Islem2;
        private CheckBox checkBox1;
        private CheckBox chbRenk;
        private Button button1;
    }
}