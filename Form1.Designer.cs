namespace musterikayitsistemi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.panelSol = new System.Windows.Forms.Panel();
            this.panelBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAlt = new System.Windows.Forms.Label();
            this.panelForm = new System.Windows.Forms.Panel();
            this.lblSecAd = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.textAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.textSoyad = new System.Windows.Forms.TextBox();
            this.lblTel = new System.Windows.Forms.Label();
            this.texttel = new System.Windows.Forms.TextBox();
            this.lblPosta = new System.Windows.Forms.Label();
            this.textPosta = new System.Windows.Forms.TextBox();
            this.comboUzantı = new System.Windows.Forms.ComboBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.TextBilgi = new System.Windows.Forms.TextBox();
            this.panelButonlar = new System.Windows.Forms.Panel();
            this.buttonKaydet = new System.Windows.Forms.Button();
            this.buttonGuncelle = new System.Windows.Forms.Button();
            this.buttonSil = new System.Windows.Forms.Button();
            this.buttonTemizle = new System.Windows.Forms.Button();
            this.panelDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.panelSag = new System.Windows.Forms.Panel();
            this.panelArama = new System.Windows.Forms.Panel();
            this.textArama = new System.Windows.Forms.TextBox();
            this.lblAramaIcon = new System.Windows.Forms.Label();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.tablomusteri = new System.Windows.Forms.DataGridView();

            this.panelSol.SuspendLayout();
            this.panelBaslik.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.panelButonlar.SuspendLayout();
            this.panelDurum.SuspendLayout();
            this.panelSag.SuspendLayout();
            this.panelArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablomusteri)).BeginInit();
            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(1160, 660);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Form1";
            this.Text = "Müşteri Kayıt Sistemi";
            this.BackColor = System.Drawing.Color.FromArgb(15, 16, 18);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);

            this.panelSol.Location = new System.Drawing.Point(0, 0);
            this.panelSol.Size = new System.Drawing.Size(390, 660);
            this.panelSol.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            this.panelSol.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.panelSol.Controls.Add(this.panelBaslik);
            this.panelSol.Controls.Add(this.panelForm);
            this.panelSol.Controls.Add(this.panelButonlar);
            this.panelSol.Controls.Add(this.panelDurum);

            this.panelBaslik.Dock = System.Windows.Forms.DockStyle.None;
            this.panelBaslik.Location = new System.Drawing.Point(0, 0);
            this.panelBaslik.Size = new System.Drawing.Size(390, 78);
            this.panelBaslik.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            this.panelBaslik.Controls.Add(this.lblBaslik);
            this.panelBaslik.Controls.Add(this.lblAlt);

            this.lblBaslik.Text = "Müşteri Kayıt Sistemi";
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(240, 240, 242);
            this.lblBaslik.Location = new System.Drawing.Point(24, 16);
            this.lblBaslik.Size = new System.Drawing.Size(340, 30);
            this.lblBaslik.AutoSize = false;

            this.lblAlt.Text = "Müşteri Ekle";
            this.lblAlt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAlt.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblAlt.Location = new System.Drawing.Point(26, 48);
            this.lblAlt.Size = new System.Drawing.Size(340, 20);
            this.lblAlt.AutoSize = false;

            this.panelForm.Location = new System.Drawing.Point(0, 78);
            this.panelForm.Size = new System.Drawing.Size(390, 468);
            this.panelForm.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            this.panelForm.Controls.Add(this.lblSecAd);
            this.panelForm.Controls.Add(this.lblAd);
            this.panelForm.Controls.Add(this.textAd);
            this.panelForm.Controls.Add(this.lblSoyad);
            this.panelForm.Controls.Add(this.textSoyad);
            this.panelForm.Controls.Add(this.lblTel);
            this.panelForm.Controls.Add(this.texttel);
            this.panelForm.Controls.Add(this.lblPosta);
            this.panelForm.Controls.Add(this.textPosta);
            this.panelForm.Controls.Add(this.comboUzantı);
            this.panelForm.Controls.Add(this.lblBilgi);
            this.panelForm.Controls.Add(this.TextBilgi);

            this.lblSecAd.Text = "";
            this.lblSecAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecAd.ForeColor = System.Drawing.Color.FromArgb(79, 142, 247);
            this.lblSecAd.Location = new System.Drawing.Point(24, 8);
            this.lblSecAd.Size = new System.Drawing.Size(340, 20);
            this.lblSecAd.AutoSize = false;

            this.lblAd.Text = "AD";
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblAd.Location = new System.Drawing.Point(24, 34);
            this.lblAd.Size = new System.Drawing.Size(340, 16);
            this.lblAd.AutoSize = false;

            this.textAd.Location = new System.Drawing.Point(24, 54);
            this.textAd.Size = new System.Drawing.Size(340, 36);
            this.textAd.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textAd.TabIndex = 0;

            this.lblSoyad.Text = "SOYAD";
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblSoyad.Location = new System.Drawing.Point(24, 102);
            this.lblSoyad.Size = new System.Drawing.Size(340, 16);
            this.lblSoyad.AutoSize = false;

            this.textSoyad.Location = new System.Drawing.Point(24, 122);
            this.textSoyad.Size = new System.Drawing.Size(340, 36);
            this.textSoyad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textSoyad.TabIndex = 1;

            this.lblTel.Text = "TELEFON";
            this.lblTel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTel.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblTel.Location = new System.Drawing.Point(24, 170);
            this.lblTel.Size = new System.Drawing.Size(340, 16);
            this.lblTel.AutoSize = false;

            this.texttel.Location = new System.Drawing.Point(24, 190);
            this.texttel.Size = new System.Drawing.Size(340, 36);
            this.texttel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.texttel.TabIndex = 2;

            this.lblPosta.Text = "E-POSTA";
            this.lblPosta.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPosta.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblPosta.Location = new System.Drawing.Point(24, 238);
            this.lblPosta.Size = new System.Drawing.Size(340, 16);
            this.lblPosta.AutoSize = false;

            this.textPosta.Location = new System.Drawing.Point(24, 258);
            this.textPosta.Size = new System.Drawing.Size(182, 36);
            this.textPosta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.textPosta.TabIndex = 3;

            this.comboUzantı.Location = new System.Drawing.Point(212, 258);
            this.comboUzantı.Size = new System.Drawing.Size(152, 36);
            this.comboUzantı.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboUzantı.TabIndex = 4;
            this.comboUzantı.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUzantı.Items.AddRange(new object[] {
                "@gmail.com","@hotmail.com","@yahoo.com","@outlook.com",
                "@ege.edu.tr","@ogrenci.ege.edu.tr","@mail.ege.edu.tr"});

            this.lblBilgi.Text = "ŞİRKET BİLGİSİ";
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblBilgi.Location = new System.Drawing.Point(24, 306);
            this.lblBilgi.Size = new System.Drawing.Size(340, 16);
            this.lblBilgi.AutoSize = false;

            this.TextBilgi.Location = new System.Drawing.Point(24, 326);
            this.TextBilgi.Size = new System.Drawing.Size(340, 36);
            this.TextBilgi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TextBilgi.TabIndex = 5;

            this.panelButonlar.Location = new System.Drawing.Point(0, 546);
            this.panelButonlar.Size = new System.Drawing.Size(390, 72);
            this.panelButonlar.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            this.panelButonlar.Controls.Add(this.buttonKaydet);
            this.panelButonlar.Controls.Add(this.buttonGuncelle);
            this.panelButonlar.Controls.Add(this.buttonSil);
            this.panelButonlar.Controls.Add(this.buttonTemizle);

            this.buttonKaydet.Text = "Kaydet";
            this.buttonKaydet.Location = new System.Drawing.Point(16, 16);
            this.buttonKaydet.Size = new System.Drawing.Size(82, 40);
            this.buttonKaydet.TabIndex = 6;
            this.buttonKaydet.Click += new System.EventHandler(this.buttonKaydet_Click);

            this.buttonGuncelle.Text = "Güncelle";
            this.buttonGuncelle.Location = new System.Drawing.Point(106, 16);
            this.buttonGuncelle.Size = new System.Drawing.Size(82, 40);
            this.buttonGuncelle.TabIndex = 7;
            this.buttonGuncelle.Enabled = false;
            this.buttonGuncelle.Click += new System.EventHandler(this.buttonGuncelle_Click);

            this.buttonSil.Text = "Sil";
            this.buttonSil.Location = new System.Drawing.Point(196, 16);
            this.buttonSil.Size = new System.Drawing.Size(82, 40);
            this.buttonSil.TabIndex = 8;
            this.buttonSil.Enabled = false;
            this.buttonSil.Click += new System.EventHandler(this.buttonSil_Click);

            this.buttonTemizle.Text = "Temizle";
            this.buttonTemizle.Location = new System.Drawing.Point(286, 16);
            this.buttonTemizle.Size = new System.Drawing.Size(88, 40);
            this.buttonTemizle.TabIndex = 9;
            this.buttonTemizle.Click += new System.EventHandler(this.buttonTemizle_Click);

            this.panelDurum.Location = new System.Drawing.Point(0, 618);
            this.panelDurum.Size = new System.Drawing.Size(390, 42);
            this.panelDurum.BackColor = System.Drawing.Color.FromArgb(30, 32, 39);
            this.panelDurum.Controls.Add(this.lblDurum);

            this.lblDurum.Text = "Hazır.";
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(100, 103, 112);
            this.lblDurum.Location = new System.Drawing.Point(14, 12);
            this.lblDurum.Size = new System.Drawing.Size(360, 18);
            this.lblDurum.AutoSize = false;

            this.panelSag.Location = new System.Drawing.Point(391, 0);
            this.panelSag.Size = new System.Drawing.Size(769, 660);
            this.panelSag.BackColor = System.Drawing.Color.FromArgb(15, 16, 18);
            this.panelSag.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelSag.Controls.Add(this.panelArama);
            this.panelSag.Controls.Add(this.tablomusteri);

            this.panelArama.Location = new System.Drawing.Point(0, 0);
            this.panelArama.Size = new System.Drawing.Size(769, 54);
            this.panelArama.BackColor = System.Drawing.Color.FromArgb(22, 24, 28);
            this.panelArama.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.panelArama.Controls.Add(this.textArama);
            this.panelArama.Controls.Add(this.lblAramaIcon);
            this.panelArama.Controls.Add(this.lblKayitSayisi);

            this.lblAramaIcon.Text = "🔍";
            this.lblAramaIcon.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAramaIcon.Location = new System.Drawing.Point(12, 14);
            this.lblAramaIcon.Size = new System.Drawing.Size(26, 26);
            this.lblAramaIcon.AutoSize = false;

            this.textArama.Location = new System.Drawing.Point(40, 13);
            this.textArama.Size = new System.Drawing.Size(280, 28);
            this.textArama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textArama.ForeColor = System.Drawing.Color.FromArgb(180, 182, 188);
            this.textArama.BackColor = System.Drawing.Color.FromArgb(30, 32, 39);
            this.textArama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textArama.TextChanged += new System.EventHandler(this.textArama_TextChanged);

            this.lblKayitSayisi.Text = "0 kayıt";
            this.lblKayitSayisi.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(80, 83, 92);
            this.lblKayitSayisi.Location = new System.Drawing.Point(340, 17);
            this.lblKayitSayisi.Size = new System.Drawing.Size(120, 20);
            this.lblKayitSayisi.AutoSize = false;

            this.tablomusteri.Location = new System.Drawing.Point(0, 54);
            this.tablomusteri.Size = new System.Drawing.Size(769, 606);
            this.tablomusteri.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tablomusteri.AllowUserToAddRows = false;
            this.tablomusteri.AllowUserToResizeRows = false;
            this.tablomusteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablomusteri.ColumnHeadersHeight = 40;
            this.tablomusteri.RowTemplate.Height = 38;
            this.tablomusteri.MultiSelect = false;
            this.tablomusteri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablomusteri.RowHeadersVisible = false;
            this.tablomusteri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablomusteri.TabIndex = 10;
            this.tablomusteri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.tablomusteri.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tablomusteri_ColumnHeaderMouseClick);
            this.tablomusteri.AllowUserToOrderColumns = true;

            this.Controls.Add(this.panelSol);
            this.Controls.Add(this.panelSag);

            this.panelSol.ResumeLayout(false);
            this.panelBaslik.ResumeLayout(false);
            this.panelForm.ResumeLayout(false);
            this.panelButonlar.ResumeLayout(false);
            this.panelDurum.ResumeLayout(false);
            this.panelSag.ResumeLayout(false);
            this.panelArama.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tablomusteri)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSol;
        private System.Windows.Forms.Panel panelBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Label lblSecAd;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox textAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox textSoyad;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.TextBox texttel;
        private System.Windows.Forms.Label lblPosta;
        private System.Windows.Forms.TextBox textPosta;
        private System.Windows.Forms.ComboBox comboUzantı;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.TextBox TextBilgi;
        private System.Windows.Forms.Panel panelButonlar;
        private System.Windows.Forms.Button buttonKaydet;
        private System.Windows.Forms.Button buttonGuncelle;
        private System.Windows.Forms.Button buttonSil;
        private System.Windows.Forms.Button buttonTemizle;
        private System.Windows.Forms.Panel panelDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Panel panelSag;
        private System.Windows.Forms.Panel panelArama;
        private System.Windows.Forms.TextBox textArama;
        private System.Windows.Forms.Label lblAramaIcon;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView tablomusteri;
    }
}
