using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.Globalization;

namespace musterikayitsistemi
{
    public partial class Form1 : Form
    {
        private string seciliAd = "", seciliSoyad = "", seciliEposta = "", seciliTelefon = "", seciliBilgi = "";

        private string sortKolon = "Ad";
        private bool   sortArtan = true;

        private int sayfaBoyutu = 20;
        private int mevcutSayfa = 0;
        private int toplamKayit = 0;

        private ContextMenuStrip sagTikMenu;

        private readonly Color C_INPUT_OK    = Color.FromArgb(22, 40, 22);
        private readonly Color C_INPUT_ERR   = Color.FromArgb(40, 18, 18);
        private readonly Color C_INPUT_NORM  = Color.FromArgb(30, 32, 39);

        private readonly Color C_BG       = Color.FromArgb(15,  16,  18);
        private readonly Color C_SURFACE  = Color.FromArgb(22,  24,  28);
        private readonly Color C_SURFACE2 = Color.FromArgb(30,  32,  39);
        private readonly Color C_SURFACE3 = Color.FromArgb(38,  40,  48);
        private readonly Color C_BORDER   = Color.FromArgb(42,  44,  52);
        private readonly Color C_TEXT     = Color.FromArgb(240, 240, 242);
        private readonly Color C_TEXT2    = Color.FromArgb(140, 143, 152);
        private readonly Color C_TEXT3    = Color.FromArgb(80,  83,  92);
        private readonly Color C_ACCENT   = Color.FromArgb(79,  142, 247);
        private readonly Color C_GREEN    = Color.FromArgb(52,  211, 153);
        private readonly Color C_RED      = Color.FromArgb(248, 113, 113);
        private readonly Color C_AMBER    = Color.FromArgb(251, 191, 36);

        public Form1()
        {
            InitializeComponent();
            TemaUygula();
            SagTikMenuOlustur();
            AnlikValidasyonBagla();
            KlavyeKisayollari();
        }

        private void TemaUygula()
        {
            foreach (TextBox txt in new[] { textAd, textSoyad, texttel, textPosta, TextBilgi, textArama })
            {
                txt.BackColor   = C_SURFACE2;
                txt.ForeColor   = C_TEXT;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            comboUzantı.BackColor = C_SURFACE2;
            comboUzantı.ForeColor = C_TEXT;
            comboUzantı.FlatStyle = FlatStyle.Flat;

            panelSol.Paint     += (s,e) => { using (var p = new System.Drawing.Pen(C_BORDER,1)) { e.Graphics.DrawLine(p, panelSol.Width-1, 0, panelSol.Width-1, panelSol.Height); } };
            panelBaslik.Paint  += (s,e) => { using (var p = new System.Drawing.Pen(C_BORDER,1)) { e.Graphics.DrawLine(p, 0, panelBaslik.Height-1, panelBaslik.Width, panelBaslik.Height-1); } };
            panelButonlar.Paint+= (s,e) => { using (var p = new System.Drawing.Pen(C_BORDER,1)) { e.Graphics.DrawLine(p, 0, 0, panelButonlar.Width, 0); } };
            panelArama.Paint   += (s,e) => { using (var p = new System.Drawing.Pen(C_BORDER,1)) { e.Graphics.DrawLine(p, 0, panelArama.Height-1, panelArama.Width, panelArama.Height-1); } };

            StilButon(buttonKaydet,   C_ACCENT,                    Color.FromArgb(58,120,220), Color.White);
            StilButon(buttonGuncelle, C_SURFACE3,                   C_BORDER,                  C_TEXT2);
            StilButon(buttonSil,      Color.FromArgb(60,28,28),     Color.FromArgb(80,40,40),  C_RED);
            StilButon(buttonTemizle,  C_SURFACE3,                   C_BORDER,                  C_TEXT2);

            tablomusteri.BackgroundColor = C_BG;
            tablomusteri.GridColor       = C_BORDER;
            tablomusteri.BorderStyle     = BorderStyle.None;
            tablomusteri.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablomusteri.ColumnHeadersBorderStyle  = DataGridViewHeaderBorderStyle.None;
            tablomusteri.EnableHeadersVisualStyles = false;
            tablomusteri.Cursor = Cursors.Hand;

            tablomusteri.ColumnHeadersDefaultCellStyle.BackColor         = C_SURFACE;
            tablomusteri.ColumnHeadersDefaultCellStyle.ForeColor         = C_TEXT3;
            tablomusteri.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            tablomusteri.ColumnHeadersDefaultCellStyle.Padding           = new Padding(12,0,0,0);
            tablomusteri.ColumnHeadersDefaultCellStyle.SelectionBackColor= C_SURFACE;
            tablomusteri.ColumnHeadersDefaultCellStyle.SelectionForeColor= C_TEXT3;

            tablomusteri.DefaultCellStyle.BackColor          = C_BG;
            tablomusteri.DefaultCellStyle.ForeColor          = C_TEXT2;
            tablomusteri.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30,65,120);
            tablomusteri.DefaultCellStyle.SelectionForeColor = C_TEXT;
            tablomusteri.DefaultCellStyle.Font               = new Font("Segoe UI",10F);
            tablomusteri.DefaultCellStyle.Padding            = new Padding(12,0,0,0);

            tablomusteri.AlternatingRowsDefaultCellStyle.BackColor          = C_SURFACE;
            tablomusteri.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(30,65,120);
            tablomusteri.AlternatingRowsDefaultCellStyle.SelectionForeColor = C_TEXT;
        }

        private void StilButon(Button btn, Color bg, Color hover, Color fg)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderColor        = hover;
            btn.FlatAppearance.BorderSize         = 1;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
        }

        private void SagTikMenuOlustur()
        {
            sagTikMenu = new ContextMenuStrip();
            sagTikMenu.BackColor  = Color.FromArgb(28, 30, 36);
            sagTikMenu.ForeColor  = C_TEXT;
            sagTikMenu.Font       = new Font("Segoe UI", 9.5F);
            sagTikMenu.RenderMode = ToolStripRenderMode.System;

            var duzenle = new ToolStripMenuItem("✏  Düzenle");
            var sil     = new ToolStripMenuItem("🗑  Sil");
            var sep     = new ToolStripSeparator();
            var epKopya = new ToolStripMenuItem("📋  E-postayı Kopyala");
            var telKopya= new ToolStripMenuItem("📋  Telefonu Kopyala");

            duzenle.ForeColor  = C_TEXT;
            sil.ForeColor      = C_RED;
            epKopya.ForeColor  = C_TEXT2;
            telKopya.ForeColor = C_TEXT2;

            duzenle.Click  += (s,e) => {
                if (tablomusteri.CurrentRow == null) return;
                var row = tablomusteri.CurrentRow;
                textAd.Text    = row.Cells["Ad"]?.Value?.ToString()      ?? "";
                textSoyad.Text = row.Cells["Soyad"]?.Value?.ToString()   ?? "";
                TextBilgi.Text = row.Cells["Bilgi"]?.Value?.ToString()   ?? "";
                texttel.Text   = row.Cells["Telefon"]?.Value?.ToString() ?? "";
                string ep = row.Cells["Eposta"]?.Value?.ToString() ?? "";
                if (ep.Contains("@")) { int at = ep.LastIndexOf('@'); textPosta.Text = ep.Substring(0, at); comboUzantı.Text = ep.Substring(at); }
                else { textPosta.Text = ep; comboUzantı.Text = ""; }
                seciliAd = textAd.Text; seciliSoyad = textSoyad.Text;
                seciliBilgi = TextBilgi.Text; seciliTelefon = texttel.Text; seciliEposta = ep;
                lblAlt.Text = "Kaydı Düzenle";
                lblSecAd.Text = string.Format("✦  {0} {1} seçildi", seciliAd, seciliSoyad);
                buttonGuncelle.Enabled = true; buttonSil.Enabled = true;
                StilButon(buttonGuncelle, Color.FromArgb(20,48,90), Color.FromArgb(30,65,120), C_ACCENT);
                StilButon(buttonSil, Color.FromArgb(60,28,28), Color.FromArgb(90,40,40), C_RED);
                SetDurum(string.Format("{0} {1} - formu düzenleyip Güncelle'ye basın.", seciliAd, seciliSoyad), Durum.Bilgi);
                textAd.Focus();
            };
            sil.Click      += (s,e) => buttonSil_Click(s, e);
            epKopya.Click  += (s,e) => { if (!string.IsNullOrEmpty(seciliEposta)) Clipboard.SetText(seciliEposta); SetDurum("E-posta kopyalandı.", Durum.Basari); };
            telKopya.Click += (s,e) => { if (!string.IsNullOrEmpty(seciliTelefon)) Clipboard.SetText(seciliTelefon); SetDurum("Telefon kopyalandı.", Durum.Basari); };

            sagTikMenu.Items.AddRange(new ToolStripItem[] { duzenle, sil, sep, epKopya, telKopya });
            tablomusteri.ContextMenuStrip = sagTikMenu;
        }

        private void AnlikValidasyonBagla()
        {
            textAd.TextChanged    += (s,e) => ValidasyonRenk(textAd,    AdGecerliMi(textAd.Text));
            textSoyad.TextChanged += (s,e) => ValidasyonRenk(textSoyad, AdGecerliMi(textSoyad.Text));
            texttel.TextChanged   += (s,e) => ValidasyonRenk(texttel,   TelGecerliMi(texttel.Text));
            textPosta.TextChanged += (s,e) => ValidasyonRenk(textPosta, textPosta.Text.Length > 0);
            TextBilgi.TextChanged += (s,e) => ValidasyonRenk(TextBilgi, TextBilgi.Text.Trim().Length > 0);
        }

        private bool AdGecerliMi(string v)
        {
            v = v.Trim();
            if (v.Length < 2) return false;
            if (!v.All(c => char.IsLetter(c) || c == ' ')) return false;
            if (!Regex.IsMatch(v, @"[aeıioöuüAEIİOÖUÜ]")) return false;
            if (Regex.IsMatch(v, @"(.)\1{2,}")) return false;
            return true;
        }

        private bool TelGecerliMi(string v)
        {
            string t = v.Trim();
            if (t.StartsWith("0") && t.Length == 11) t = t.Substring(1);
            return t.Length == 10 && long.TryParse(t, out long n) && n >= 1000000000L && n <= 5999999999L;
        }

        private void ValidasyonRenk(TextBox txt, bool gecerli)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
                txt.BackColor = C_INPUT_NORM;
            else
                txt.BackColor = gecerli ? C_INPUT_OK : C_INPUT_ERR;
        }

        private void KlavyeKisayollari()
        {
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S) { buttonKaydet_Click(s, e); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Escape)         { buttonTemizle_Click(s, e); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Delete && buttonSil.Enabled) { buttonSil_Click(s, e); e.SuppressKeyPress = true; }
                if (e.Control && e.KeyCode == Keys.U && buttonGuncelle.Enabled) { buttonGuncelle_Click(s, e); e.SuppressKeyPress = true; }
            };
        }

        private enum Durum { Normal, Basari, Uyari, Hata, Bilgi }

        private void SetDurum(string mesaj, Durum tip = Durum.Normal)
        {
            switch (tip)
            {
                case Durum.Basari: panelDurum.BackColor = Color.FromArgb(18,40,30);  lblDurum.ForeColor = C_GREEN;  break;
                case Durum.Uyari:  panelDurum.BackColor = Color.FromArgb(40,36,18);  lblDurum.ForeColor = C_AMBER;  break;
                case Durum.Hata:   panelDurum.BackColor = Color.FromArgb(42,20,20);  lblDurum.ForeColor = C_RED;    break;
                case Durum.Bilgi:  panelDurum.BackColor = Color.FromArgb(18,28,48);  lblDurum.ForeColor = C_ACCENT; break;
                default:           panelDurum.BackColor = C_SURFACE2;                lblDurum.ForeColor = C_TEXT3;  break;
            }
            lblDurum.Text = mesaj;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            VerileriYukle();
            SetDurum("Hazır  ·  Ctrl+S: Kaydet  ·  Ctrl+U: Güncelle  ·  Del: Sil  ·  Esc: Temizle");
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            int h = this.ClientSize.Height, w = this.ClientSize.Width;
            panelSol.Height    = h;
            panelDurum.Top     = h - 42;
            panelDurum.Width   = 390;
            panelButonlar.Top  = h - 42 - 72;
            panelForm.Height   = h - 78 - 72 - 42;
            panelSag.Location  = new Point(390, 0);
            panelSag.Size      = new Size(w - 390, h);
            panelArama.Width   = panelSag.Width;
            if (panelSayfa != null) { panelSayfa.Width = panelSag.Width; panelSayfa.Top = panelSag.Height - 40; }
            tablomusteri.Width  = panelSag.Width;
            tablomusteri.Height = panelSag.Height - 54 - 40;
        }

        private void VerileriYukle(string filtre = "")
        {
            if (!System.IO.File.Exists("musteriler.xml"))
            {
                tablomusteri.DataSource = null;
                lblKayitSayisi.Text = "0 kayıt";
                SayfaGuncelle(0);
                return;
            }

            XDocument doc = XDocument.Load("musteriler.xml");
            var liste = doc.Descendants("Musteri").Select(m => new
            {
                Ad      = m.Element("Ad")?.Value      ?? "",
                Soyad   = m.Element("Soyad")?.Value   ?? "",
                Bilgi   = m.Element("Bilgi")?.Value   ?? "",
                Telefon = m.Element("Telefon")?.Value ?? "",
                Eposta  = m.Element("Eposta")?.Value  ?? ""
            }).ToList();

            if (!string.IsNullOrWhiteSpace(filtre))
            {
                string f = filtre.ToLower();
                liste = liste.Where(m =>
                    (m.Ad + " " + m.Soyad).ToLower().Contains(f) ||
                    m.Eposta.ToLower().Contains(f) ||
                    m.Bilgi.ToLower().Contains(f)  ||
                    m.Telefon.Contains(f)).ToList();
            }

            liste = sortArtan
                ? liste.OrderBy(m => m.GetType().GetProperty(sortKolon)?.GetValue(m)?.ToString()).ToList()
                : liste.OrderByDescending(m => m.GetType().GetProperty(sortKolon)?.GetValue(m)?.ToString()).ToList();

            toplamKayit = liste.Count;
            SayfaGuncelle(toplamKayit);

            var sayfa = liste.Skip(mevcutSayfa * sayfaBoyutu).Take(sayfaBoyutu).ToList();

            tablomusteri.DataSource = sayfa;
            lblKayitSayisi.Text = $"{toplamKayit} kayıt";

            if (tablomusteri.Columns.Count > 0)
            {
                var basliklar = new Dictionary<string, string>
                {
                    {"Ad","AD "},{"Soyad","SOYAD "},{"Bilgi","ŞİRKET "},{"Telefon","TELEFON "},{"Eposta","E-POSTA "}
                };
                foreach (var kv in basliklar)
                    if (tablomusteri.Columns[kv.Key] != null)
                    {
                        string ok = tablomusteri.Columns[kv.Key].Name == sortKolon ? (sortArtan ? "↑" : "↓") : "";
                        tablomusteri.Columns[kv.Key].HeaderText = kv.Value + ok;
                    }
            }
        }

        private Panel panelSayfa;
        private Button btnOnceki, btnSonraki;
        private Label lblSayfa;

        private void SayfaKontrolleriOlustur()
        {
            if (panelSayfa != null) return;

            panelSayfa = new Panel
            {
                Location  = new Point(0, panelSag.Height - 40),
                Size      = new Size(panelSag.Width, 40),
                BackColor = C_SURFACE,
                Anchor    = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            panelSayfa.Paint += (s,e) => { using (var p = new System.Drawing.Pen(C_BORDER,1)) { e.Graphics.DrawLine(p, 0, 0, panelSayfa.Width, 0); } };

            btnOnceki = new Button { Text = "← Önceki", Size = new Size(90, 28), Location = new Point(12, 6), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F), BackColor = C_SURFACE2, ForeColor = C_TEXT2, Cursor = Cursors.Hand };
            btnOnceki.FlatAppearance.BorderColor = C_BORDER;
            btnOnceki.Click += (s,e) => { if (mevcutSayfa > 0) { mevcutSayfa--; VerileriYukle(textArama.Text); } };

            btnSonraki = new Button { Text = "Sonraki →", Size = new Size(90, 28), Location = new Point(110, 6), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F), BackColor = C_SURFACE2, ForeColor = C_TEXT2, Cursor = Cursors.Hand };
            btnSonraki.FlatAppearance.BorderColor = C_BORDER;
            btnSonraki.Click += (s,e) => { if ((mevcutSayfa + 1) * sayfaBoyutu < toplamKayit) { mevcutSayfa++; VerileriYukle(textArama.Text); } };

            lblSayfa = new Label { AutoSize = false, Size = new Size(200, 28), Location = new Point(210, 10), Font = new Font("Consolas", 8.5F), ForeColor = C_TEXT3, BackColor = Color.Transparent };

            panelSayfa.Controls.AddRange(new Control[] { btnOnceki, btnSonraki, lblSayfa });
            panelSag.Controls.Add(panelSayfa);

            tablomusteri.Height = panelSag.Height - 54 - 40;
        }

        private void SayfaGuncelle(int toplam)
        {
            SayfaKontrolleriOlustur();
            int toplamSayfa = (int)Math.Ceiling(toplam / (double)sayfaBoyutu);
            if (toplamSayfa == 0) toplamSayfa = 1;
            if (mevcutSayfa >= toplamSayfa) mevcutSayfa = toplamSayfa - 1;
            lblSayfa.Text      = $"Sayfa {mevcutSayfa + 1} / {toplamSayfa}  ({toplam} kayıt)";
            btnOnceki.Enabled  = mevcutSayfa > 0;
            btnSonraki.Enabled = (mevcutSayfa + 1) * sayfaBoyutu < toplam;
            btnOnceki.ForeColor  = btnOnceki.Enabled  ? C_ACCENT : C_TEXT3;
            btnSonraki.ForeColor = btnSonraki.Enabled ? C_ACCENT : C_TEXT3;
        }

        private void textArama_TextChanged(object sender, EventArgs e)
        {
            mevcutSayfa = 0;
            VerileriYukle(textArama.Text);
        }

        private void tablomusteri_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string kolon = tablomusteri.Columns[e.ColumnIndex].Name;
            if (kolon == sortKolon) sortArtan = !sortArtan;
            else { sortKolon = kolon; sortArtan = true; }
            mevcutSayfa = 0;
            VerileriYukle(textArama.Text);
        }

        private bool VeriDogrula()
        {
            textAd.Text    = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textAd.Text.Trim().ToLower());
            textSoyad.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textSoyad.Text.Trim().ToLower());

            if (string.IsNullOrEmpty(textAd.Text) || string.IsNullOrEmpty(textSoyad.Text) ||
                string.IsNullOrEmpty(TextBilgi.Text) || string.IsNullOrEmpty(texttel.Text) ||
                string.IsNullOrEmpty(textPosta.Text))
            { SetDurum("Lütfen tüm alanları doldurun.", Durum.Uyari); return false; }

            if (!AdGecerliMi(textAd.Text))
            { SetDurum("Geçerli bir ad girin (en az 2 harf, sesli harf içermeli).", Durum.Uyari); return false; }

            if (!AdGecerliMi(textSoyad.Text))
            { SetDurum("Geçerli bir soyad girin (en az 2 harf, sesli harf içermeli).", Durum.Uyari); return false; }

            string kAd = textAd.Text.ToLower(), kSoyad = textSoyad.Text.ToLower();
            if (Regex.IsMatch(kAd, @"asd|qwe|zxc") || Regex.IsMatch(kSoyad, @"asd|qwe|zxc"))
            { SetDurum("Geçersiz isim girişi.", Durum.Uyari); return false; }

            if (!TelGecerliMi(texttel.Text))
            { SetDurum("Geçerli telefon girin (05XXXXXXXXX veya 5XXXXXXXXX).", Durum.Uyari); return false; }

            string t = texttel.Text.Trim();
            if (t.StartsWith("0") && t.Length == 11) texttel.Text = t.Substring(1);

            string posta = textPosta.Text.Trim().Contains("@")
                ? textPosta.Text.Trim()
                : textPosta.Text.Trim() + comboUzantı.Text.Trim();

            if (!Regex.IsMatch(posta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            { SetDurum("Geçerli bir e-posta adresi girin.", Durum.Uyari); return false; }

            return true;
        }

        private bool MusteriVarMi(string haricEposta = null, string haricTelefon = null)
        {
            if (!System.IO.File.Exists("musteriler.xml")) return false;
            XDocument doc = XDocument.Load("musteriler.xml");
            string yeniPosta = textPosta.Text.Trim().Contains("@") ? textPosta.Text.Trim() : textPosta.Text.Trim() + comboUzantı.Text.Trim();
            string yeniTel   = texttel.Text.Trim();
            bool varMi = doc.Descendants("Musteri").Any(m =>
            {
                bool ayniTel   = m.Element("Telefon")?.Value == yeniTel;
                bool ayniPosta = m.Element("Eposta")?.Value  == yeniPosta;
                bool haric     = m.Element("Eposta")?.Value  == haricEposta && m.Element("Telefon")?.Value == haricTelefon;
                return (ayniTel || ayniPosta) && !haric;
            });
            if (varMi) SetDurum("Bu telefon veya e-posta zaten kayıtlı.", Durum.Uyari);
            return varMi;
        }

        private void AlanlariTemizle()
        {
            textAd.Clear(); textSoyad.Clear(); TextBilgi.Clear(); texttel.Clear(); textPosta.Clear(); comboUzantı.Text = "";
            foreach (TextBox t in new[] { textAd, textSoyad, texttel, textPosta, TextBilgi })
                t.BackColor = C_INPUT_NORM;
            seciliAd = seciliSoyad = seciliEposta = seciliTelefon = seciliBilgi = "";
            lblAlt.Text  = "Müşteri Ekle";
            lblSecAd.Text = "";
            buttonGuncelle.Enabled = false;
            buttonSil.Enabled      = false;
            StilButon(buttonGuncelle, C_SURFACE3, C_BORDER, C_TEXT2);
            StilButon(buttonSil, Color.FromArgb(60,28,28), Color.FromArgb(80,40,40), C_RED);
        }

        private void buttonKaydet_Click(object sender, EventArgs e)
        {
            if (!VeriDogrula() || MusteriVarMi()) return;
            XDocument doc; XElement root;
            if (System.IO.File.Exists("musteriler.xml")) { doc = XDocument.Load("musteriler.xml"); root = doc.Element("Musteriler"); }
            else { doc = new XDocument(); root = new XElement("Musteriler"); doc.Add(root); }
            try
            {
                string posta = textPosta.Text.Trim().Contains("@") ? textPosta.Text.Trim() : textPosta.Text.Trim() + comboUzantı.Text.Trim();
                root.Add(new XElement("Musteri",
                    new XElement("Ad",      textAd.Text.Trim()),
                    new XElement("Soyad",   textSoyad.Text.Trim()),
                    new XElement("Bilgi",   TextBilgi.Text.Trim()),
                    new XElement("Telefon", texttel.Text.Trim()),
                    new XElement("Eposta",  posta)));
                doc.Save("musteriler.xml");
                SetDurum($"{textAd.Text} {textSoyad.Text} kaydedildi.", Durum.Basari);
                AlanlariTemizle(); mevcutSayfa = 0; VerileriYukle(textArama.Text);
            }
            catch { SetDurum("Kayıt sırasında hata oluştu.", Durum.Hata); }
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists("musteriler.xml") || string.IsNullOrEmpty(seciliEposta))
            { SetDurum("Silmek için tablodan bir kayıt seçin.", Durum.Uyari); return; }

            var onay = MessageBox.Show($"{seciliAd} {seciliSoyad} silinsin mi?", "Kaydı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (onay != DialogResult.Yes) return;

            XDocument doc = XDocument.Load("musteriler.xml");
            XElement m = doc.Descendants("Musteri").FirstOrDefault(x =>
                x.Element("Ad")?.Value == seciliAd && x.Element("Soyad")?.Value == seciliSoyad &&
                x.Element("Telefon")?.Value == seciliTelefon && x.Element("Eposta")?.Value == seciliEposta);
            if (m != null) { m.Remove(); doc.Save("musteriler.xml"); SetDurum($"{seciliAd} {seciliSoyad} silindi.", Durum.Basari); AlanlariTemizle(); VerileriYukle(textArama.Text); }
            else SetDurum("Kayıt bulunamadı.", Durum.Hata);
        }

        private void buttonGuncelle_Click(object sender, EventArgs e)
        {
            if (!VeriDogrula()) return;
            if (string.IsNullOrEmpty(seciliEposta)) { SetDurum("Güncellemek için tablodan bir kayıt seçin.", Durum.Uyari); return; }
            if (MusteriVarMi(seciliEposta, seciliTelefon)) return;

            XDocument doc = XDocument.Load("musteriler.xml");
            XElement m = doc.Descendants("Musteri").FirstOrDefault(x =>
                x.Element("Ad")?.Value == seciliAd && x.Element("Soyad")?.Value == seciliSoyad &&
                x.Element("Telefon")?.Value == seciliTelefon && x.Element("Eposta")?.Value == seciliEposta);
            if (m != null)
            {
                string posta = textPosta.Text.Trim().Contains("@") ? textPosta.Text.Trim() : textPosta.Text.Trim() + comboUzantı.Text.Trim();
                m.Element("Ad").Value = textAd.Text.Trim(); m.Element("Soyad").Value = textSoyad.Text.Trim();
                m.Element("Bilgi").Value = TextBilgi.Text.Trim(); m.Element("Telefon").Value = texttel.Text.Trim();
                m.Element("Eposta").Value = posta;
                doc.Save("musteriler.xml");
                SetDurum($"{textAd.Text} {textSoyad.Text} güncellendi.", Durum.Basari);
                AlanlariTemizle(); VerileriYukle(textArama.Text);
            }
            else SetDurum("Kayıt bulunamadı.", Durum.Hata);
        }

        private void buttonTemizle_Click(object sender, EventArgs e) { AlanlariTemizle(); SetDurum("Form temizlendi."); }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = tablomusteri.Rows[e.RowIndex];

            textAd.Text    = row.Cells["Ad"]?.Value?.ToString()      ?? "";
            textSoyad.Text = row.Cells["Soyad"]?.Value?.ToString()   ?? "";
            TextBilgi.Text = row.Cells["Bilgi"]?.Value?.ToString()   ?? "";
            texttel.Text   = row.Cells["Telefon"]?.Value?.ToString() ?? "";

            string eposta = row.Cells["Eposta"]?.Value?.ToString() ?? "";
            if (eposta.Contains("@")) { int at = eposta.LastIndexOf('@'); textPosta.Text = eposta.Substring(0, at); comboUzantı.Text = eposta.Substring(at); }
            else { textPosta.Text = eposta; comboUzantı.Text = ""; }

            seciliAd = textAd.Text; seciliSoyad = textSoyad.Text;
            seciliBilgi = TextBilgi.Text; seciliTelefon = texttel.Text; seciliEposta = eposta;

            lblAlt.Text    = "Kaydı Düzenle";
            lblSecAd.Text  = $"✦  {seciliAd} {seciliSoyad} seçildi";
            buttonGuncelle.Enabled = true;
            buttonSil.Enabled      = true;
            StilButon(buttonGuncelle, Color.FromArgb(20,48,90), Color.FromArgb(30,65,120), C_ACCENT);
            StilButon(buttonSil, Color.FromArgb(60,28,28), Color.FromArgb(90,40,40), C_RED);
            SetDurum($"{seciliAd} {seciliSoyad} seçildi — Ctrl+U: Güncelle  ·  Del: Sil", Durum.Bilgi);
        }
    }
}
