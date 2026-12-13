namespace Akıllı_Otopark
{
    partial class Kullanıcı_Girişi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Kullanıcı_Girişi));
            this.GirisGrb = new System.Windows.Forms.GroupBox();
            this.SifreUntmLLB = new System.Windows.Forms.LinkLabel();
            this.GirisYapBtn = new System.Windows.Forms.Button();
            this.SifreGösterCB = new System.Windows.Forms.CheckBox();
            this.SifreTB = new System.Windows.Forms.TextBox();
            this.KullaniciAdiTB = new System.Windows.Forms.TextBox();
            this.SifreLbl = new System.Windows.Forms.Label();
            this.KullaniciAdiLbl = new System.Windows.Forms.Label();
            this.TipTarifeGrb = new System.Windows.Forms.GroupBox();
            this.TarifeGuncelleBtn = new System.Windows.Forms.Button();
            this.TipTarifeDGW = new System.Windows.Forms.DataGridView();
            this.AracTipiCMB = new System.Windows.Forms.ComboBox();
            this.SarjUcretiTB = new System.Windows.Forms.TextBox();
            this.ParkUcretiTB = new System.Windows.Forms.TextBox();
            this.SarjUcretiLbl = new System.Windows.Forms.Label();
            this.ParkUcretiLbl = new System.Windows.Forms.Label();
            this.AracTipiLbl = new System.Windows.Forms.Label();
            this.GirisPnl = new System.Windows.Forms.Panel();
            this.GirisLbl = new System.Windows.Forms.Label();
            this.GirisGrb.SuspendLayout();
            this.TipTarifeGrb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TipTarifeDGW)).BeginInit();
            this.GirisPnl.SuspendLayout();
            this.SuspendLayout();
            // 
            // GirisGrb
            // 
            this.GirisGrb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.GirisGrb.Controls.Add(this.SifreUntmLLB);
            this.GirisGrb.Controls.Add(this.GirisYapBtn);
            this.GirisGrb.Controls.Add(this.SifreGösterCB);
            this.GirisGrb.Controls.Add(this.SifreTB);
            this.GirisGrb.Controls.Add(this.KullaniciAdiTB);
            this.GirisGrb.Controls.Add(this.SifreLbl);
            this.GirisGrb.Controls.Add(this.KullaniciAdiLbl);
            this.GirisGrb.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GirisGrb.Location = new System.Drawing.Point(12, 92);
            this.GirisGrb.Name = "GirisGrb";
            this.GirisGrb.Size = new System.Drawing.Size(535, 525);
            this.GirisGrb.TabIndex = 0;
            this.GirisGrb.TabStop = false;
            this.GirisGrb.Text = "Personel Girişi";
            // 
            // SifreUntmLLB
            // 
            this.SifreUntmLLB.ActiveLinkColor = System.Drawing.Color.Black;
            this.SifreUntmLLB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SifreUntmLLB.AutoSize = true;
            this.SifreUntmLLB.BackColor = System.Drawing.Color.Transparent;
            this.SifreUntmLLB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SifreUntmLLB.DisabledLinkColor = System.Drawing.Color.Transparent;
            this.SifreUntmLLB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreUntmLLB.LinkColor = System.Drawing.Color.Black;
            this.SifreUntmLLB.Location = new System.Drawing.Point(306, 326);
            this.SifreUntmLLB.Name = "SifreUntmLLB";
            this.SifreUntmLLB.Size = new System.Drawing.Size(191, 32);
            this.SifreUntmLLB.TabIndex = 6;
            this.SifreUntmLLB.TabStop = true;
            this.SifreUntmLLB.Text = "Şifremi Unuttum";
            this.SifreUntmLLB.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.SifreUntmLLB_LinkClicked);
            // 
            // GirisYapBtn
            // 
            this.GirisYapBtn.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.GirisYapBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GirisYapBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GirisYapBtn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GirisYapBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.GirisYapBtn.Location = new System.Drawing.Point(34, 410);
            this.GirisYapBtn.Name = "GirisYapBtn";
            this.GirisYapBtn.Size = new System.Drawing.Size(465, 75);
            this.GirisYapBtn.TabIndex = 5;
            this.GirisYapBtn.Text = "Giriş Yap";
            this.GirisYapBtn.UseVisualStyleBackColor = false;
            this.GirisYapBtn.Click += new System.EventHandler(this.GirisYapBtn_Click);
            // 
            // SifreGösterCB
            // 
            this.SifreGösterCB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SifreGösterCB.AutoSize = true;
            this.SifreGösterCB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SifreGösterCB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreGösterCB.Location = new System.Drawing.Point(34, 322);
            this.SifreGösterCB.Name = "SifreGösterCB";
            this.SifreGösterCB.Size = new System.Drawing.Size(182, 36);
            this.SifreGösterCB.TabIndex = 4;
            this.SifreGösterCB.Text = "Şifreyi Göster";
            this.SifreGösterCB.UseVisualStyleBackColor = true;
            this.SifreGösterCB.CheckedChanged += new System.EventHandler(this.SifreGösterCB_CheckedChanged);
            // 
            // SifreTB
            // 
            this.SifreTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SifreTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SifreTB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreTB.Location = new System.Drawing.Point(33, 252);
            this.SifreTB.Name = "SifreTB";
            this.SifreTB.Size = new System.Drawing.Size(464, 39);
            this.SifreTB.TabIndex = 3;
            this.SifreTB.UseSystemPasswordChar = true;
            // 
            // KullaniciAdiTB
            // 
            this.KullaniciAdiTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.KullaniciAdiTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.KullaniciAdiTB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KullaniciAdiTB.Location = new System.Drawing.Point(33, 123);
            this.KullaniciAdiTB.Name = "KullaniciAdiTB";
            this.KullaniciAdiTB.Size = new System.Drawing.Size(464, 39);
            this.KullaniciAdiTB.TabIndex = 2;
            // 
            // SifreLbl
            // 
            this.SifreLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SifreLbl.AutoSize = true;
            this.SifreLbl.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreLbl.Location = new System.Drawing.Point(27, 200);
            this.SifreLbl.Name = "SifreLbl";
            this.SifreLbl.Size = new System.Drawing.Size(79, 38);
            this.SifreLbl.TabIndex = 1;
            this.SifreLbl.Text = "Şifre:";
            // 
            // KullaniciAdiLbl
            // 
            this.KullaniciAdiLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.KullaniciAdiLbl.AutoSize = true;
            this.KullaniciAdiLbl.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KullaniciAdiLbl.Location = new System.Drawing.Point(28, 74);
            this.KullaniciAdiLbl.Name = "KullaniciAdiLbl";
            this.KullaniciAdiLbl.Size = new System.Drawing.Size(175, 38);
            this.KullaniciAdiLbl.TabIndex = 0;
            this.KullaniciAdiLbl.Text = "Kullanıcı Adı:";
            // 
            // TipTarifeGrb
            // 
            this.TipTarifeGrb.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TipTarifeGrb.Controls.Add(this.TarifeGuncelleBtn);
            this.TipTarifeGrb.Controls.Add(this.TipTarifeDGW);
            this.TipTarifeGrb.Controls.Add(this.AracTipiCMB);
            this.TipTarifeGrb.Controls.Add(this.SarjUcretiTB);
            this.TipTarifeGrb.Controls.Add(this.ParkUcretiTB);
            this.TipTarifeGrb.Controls.Add(this.SarjUcretiLbl);
            this.TipTarifeGrb.Controls.Add(this.ParkUcretiLbl);
            this.TipTarifeGrb.Controls.Add(this.AracTipiLbl);
            this.TipTarifeGrb.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TipTarifeGrb.Location = new System.Drawing.Point(566, 92);
            this.TipTarifeGrb.Name = "TipTarifeGrb";
            this.TipTarifeGrb.Size = new System.Drawing.Size(1008, 780);
            this.TipTarifeGrb.TabIndex = 1;
            this.TipTarifeGrb.TabStop = false;
            this.TipTarifeGrb.Text = "Araç Tipi ve Tarife Güncelleme";
            // 
            // TarifeGuncelleBtn
            // 
            this.TarifeGuncelleBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TarifeGuncelleBtn.BackColor = System.Drawing.Color.CornflowerBlue;
            this.TarifeGuncelleBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TarifeGuncelleBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TarifeGuncelleBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TarifeGuncelleBtn.Location = new System.Drawing.Point(20, 305);
            this.TarifeGuncelleBtn.Name = "TarifeGuncelleBtn";
            this.TarifeGuncelleBtn.Size = new System.Drawing.Size(973, 64);
            this.TarifeGuncelleBtn.TabIndex = 8;
            this.TarifeGuncelleBtn.Text = "Tarifeyi Güncelle";
            this.TarifeGuncelleBtn.UseVisualStyleBackColor = false;
            this.TarifeGuncelleBtn.Click += new System.EventHandler(this.TarifeGuncelleBtn_Click);
            // 
            // TipTarifeDGW
            // 
            this.TipTarifeDGW.AllowUserToAddRows = false;
            this.TipTarifeDGW.AllowUserToDeleteRows = false;
            this.TipTarifeDGW.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TipTarifeDGW.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TipTarifeDGW.BackgroundColor = System.Drawing.SystemColors.ScrollBar;
            this.TipTarifeDGW.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TipTarifeDGW.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TipTarifeDGW.Location = new System.Drawing.Point(20, 389);
            this.TipTarifeDGW.Name = "TipTarifeDGW";
            this.TipTarifeDGW.ReadOnly = true;
            this.TipTarifeDGW.RowHeadersWidth = 62;
            this.TipTarifeDGW.RowTemplate.Height = 28;
            this.TipTarifeDGW.Size = new System.Drawing.Size(973, 373);
            this.TipTarifeDGW.TabIndex = 7;
            // 
            // AracTipiCMB
            // 
            this.AracTipiCMB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AracTipiCMB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AracTipiCMB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AracTipiCMB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AracTipiCMB.FormattingEnabled = true;
            this.AracTipiCMB.Location = new System.Drawing.Point(157, 74);
            this.AracTipiCMB.Name = "AracTipiCMB";
            this.AracTipiCMB.Size = new System.Drawing.Size(429, 46);
            this.AracTipiCMB.TabIndex = 6;
            // 
            // SarjUcretiTB
            // 
            this.SarjUcretiTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.SarjUcretiTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SarjUcretiTB.Location = new System.Drawing.Point(529, 234);
            this.SarjUcretiTB.Name = "SarjUcretiTB";
            this.SarjUcretiTB.Size = new System.Drawing.Size(464, 45);
            this.SarjUcretiTB.TabIndex = 5;
            // 
            // ParkUcretiTB
            // 
            this.ParkUcretiTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ParkUcretiTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ParkUcretiTB.Location = new System.Drawing.Point(27, 234);
            this.ParkUcretiTB.Name = "ParkUcretiTB";
            this.ParkUcretiTB.Size = new System.Drawing.Size(464, 45);
            this.ParkUcretiTB.TabIndex = 4;
            // 
            // SarjUcretiLbl
            // 
            this.SarjUcretiLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SarjUcretiLbl.AutoSize = true;
            this.SarjUcretiLbl.Location = new System.Drawing.Point(522, 170);
            this.SarjUcretiLbl.Name = "SarjUcretiLbl";
            this.SarjUcretiLbl.Size = new System.Drawing.Size(290, 38);
            this.SarjUcretiLbl.TabIndex = 2;
            this.SarjUcretiLbl.Text = "Saatlik Şarj Ücreti (TL):";
            // 
            // ParkUcretiLbl
            // 
            this.ParkUcretiLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ParkUcretiLbl.AutoSize = true;
            this.ParkUcretiLbl.Location = new System.Drawing.Point(20, 170);
            this.ParkUcretiLbl.Name = "ParkUcretiLbl";
            this.ParkUcretiLbl.Size = new System.Drawing.Size(297, 38);
            this.ParkUcretiLbl.TabIndex = 1;
            this.ParkUcretiLbl.Text = "Saatlik Park Ücreti (TL):\r\n";
            // 
            // AracTipiLbl
            // 
            this.AracTipiLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AracTipiLbl.AutoSize = true;
            this.AracTipiLbl.Location = new System.Drawing.Point(20, 74);
            this.AracTipiLbl.Name = "AracTipiLbl";
            this.AracTipiLbl.Size = new System.Drawing.Size(131, 38);
            this.AracTipiLbl.TabIndex = 0;
            this.AracTipiLbl.Text = "Araç Tipi:";
            // 
            // GirisPnl
            // 
            this.GirisPnl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GirisPnl.BackColor = System.Drawing.Color.ForestGreen;
            this.GirisPnl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.GirisPnl.Controls.Add(this.GirisLbl);
            this.GirisPnl.Location = new System.Drawing.Point(0, 0);
            this.GirisPnl.Name = "GirisPnl";
            this.GirisPnl.Size = new System.Drawing.Size(1586, 85);
            this.GirisPnl.TabIndex = 2;
            // 
            // GirisLbl
            // 
            this.GirisLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GirisLbl.AutoSize = true;
            this.GirisLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GirisLbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.GirisLbl.Location = new System.Drawing.Point(12, 20);
            this.GirisLbl.Name = "GirisLbl";
            this.GirisLbl.Size = new System.Drawing.Size(488, 45);
            this.GirisLbl.TabIndex = 0;
            this.GirisLbl.Text = "🪫Otopark ve Şarj Takip Sistemi";
            this.GirisLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Kullanıcı_Girişi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1586, 884);
            this.Controls.Add(this.GirisPnl);
            this.Controls.Add(this.TipTarifeGrb);
            this.Controls.Add(this.GirisGrb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Kullanıcı_Girişi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Girişi";
            this.Load += new System.EventHandler(this.Kullanıcı_Girişi_Load);
            this.GirisGrb.ResumeLayout(false);
            this.GirisGrb.PerformLayout();
            this.TipTarifeGrb.ResumeLayout(false);
            this.TipTarifeGrb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TipTarifeDGW)).EndInit();
            this.GirisPnl.ResumeLayout(false);
            this.GirisPnl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GirisGrb;
        private System.Windows.Forms.GroupBox TipTarifeGrb;
        private System.Windows.Forms.Panel GirisPnl;
        private System.Windows.Forms.Button GirisYapBtn;
        private System.Windows.Forms.CheckBox SifreGösterCB;
        private System.Windows.Forms.TextBox SifreTB;
        private System.Windows.Forms.TextBox KullaniciAdiTB;
        private System.Windows.Forms.Label SifreLbl;
        private System.Windows.Forms.Label KullaniciAdiLbl;
        private System.Windows.Forms.ComboBox AracTipiCMB;
        private System.Windows.Forms.TextBox SarjUcretiTB;
        private System.Windows.Forms.TextBox ParkUcretiTB;
        private System.Windows.Forms.Label SarjUcretiLbl;
        private System.Windows.Forms.Label ParkUcretiLbl;
        private System.Windows.Forms.Label AracTipiLbl;
        private System.Windows.Forms.Button TarifeGuncelleBtn;
        private System.Windows.Forms.DataGridView TipTarifeDGW;
        private System.Windows.Forms.Label GirisLbl;
        private System.Windows.Forms.LinkLabel SifreUntmLLB;
    }
}