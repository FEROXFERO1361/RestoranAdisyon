using System.Data;
using Microsoft.Data.SqlClient;
using RestoranAdisyon.Data;

namespace RestoranAdisyon.Forms
{
    public class YoneticiForm : Form
    {
        private readonly VeriTabani db = new VeriTabani();
        private readonly TabControl sekmeKontrol = new TabControl();

        private readonly TabPage pageMenu = new TabPage("Menü Yönetimi");
        private readonly TabPage pageGarson = new TabPage("Garson Yönetimi");
        private readonly TabPage pageCiro = new TabPage("Günlük Ciro & Gün Sonu");

        private readonly DataGridView tabloMenu = new DataGridView();
        private readonly TextBox txtUrunAd = new TextBox();
        private readonly ComboBox cmbUrunTur = new ComboBox();
        private readonly NumericUpDown numUrunFiyat = new NumericUpDown();
        private readonly Button btnUrunEkle = new Button();
        private readonly Button btnUrunGuncelle = new Button();
        private readonly Button btnUrunSil = new Button();

        private readonly DataGridView tabloGarson = new DataGridView();
        private readonly TextBox txtGarsonAd = new TextBox();
        private readonly Button btnGarsonEkle = new Button();
        private readonly Button btnGarsonSil = new Button();

        private readonly DateTimePicker dtpTarih = new DateTimePicker();
        private readonly Button btnRaporYenile = new Button();
        private readonly TabControl altCiroSekme = new TabControl();
        private readonly TabPage pageGunlukOzet = new TabPage("Günlük Ciro");
        private readonly TabPage pageTumCirolar = new TabPage("Cirolar");
        private readonly DataGridView tabloUrunCiro = new DataGridView();
        private readonly DataGridView tabloTarihCirolar = new DataGridView();
        private readonly Label lblGunlukToplam = new Label();
        private readonly Button btnGunSonuAl = new Button();
        private readonly Label lblGunSonuDurum = new Label();

        private int seciliMenuId = 0;
        private int seciliGarsonId = 0;
        private bool tarihKilitli = false;

        public YoneticiForm()
        {
            Text = "Restoran Yönetici Paneli";
            Size = new Size(940, 660);

            sekmeKontrol.SetBounds(12, 12, 900, 600);
            sekmeKontrol.TabPages.AddRange(new TabPage[] { pageMenu, pageGarson, pageCiro });

            MenuSekmesiniKur();
            GarsonSekmesiniKur();
            CiroSekmesiniKur();

            Controls.Add(sekmeKontrol);
            Load += (s, e) => TumVerileriYukle();
        }

        private void MenuSekmesiniKur()
        {
            Label lblAd = new Label { Text = "Ürün Adı:", Left = 14, Top = 18, Width = 75 };
            txtUrunAd.SetBounds(92, 15, 220, 28);

            Label lblTur = new Label { Text = "Tür:", Left = 325, Top = 18, Width = 40 };
            cmbUrunTur.SetBounds(368, 15, 140, 28);
            cmbUrunTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrunTur.Items.AddRange(new object[] { "Yemek", "Icecek", "Tatli" });
            cmbUrunTur.SelectedIndex = 0;

            Label lblFiyat = new Label { Text = "Fiyat (TL):", Left = 520, Top = 18, Width = 75 };
            numUrunFiyat.SetBounds(598, 15, 100, 28);
            numUrunFiyat.DecimalPlaces = 2;
            numUrunFiyat.Maximum = 100000;

            btnUrunEkle.SetBounds(14, 54, 120, 32);
            btnUrunEkle.Text = "Ürün Ekle";
            btnUrunEkle.Click += (s, e) => UrunEkle();

            btnUrunGuncelle.SetBounds(144, 54, 130, 32);
            btnUrunGuncelle.Text = "Seçileni Güncelle";
            btnUrunGuncelle.Click += (s, e) => UrunGuncelle();

            btnUrunSil.SetBounds(284, 54, 120, 32);
            btnUrunSil.Text = "Seçileni Sil";
            btnUrunSil.Click += (s, e) => UrunSil();

            tabloMenu.SetBounds(14, 98, 865, 450);
            tabloMenu.ReadOnly = true;
            tabloMenu.AllowUserToAddRows = false;
            tabloMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabloMenu.CellClick += (s, e) => MenuSatiriSec();

            pageMenu.Controls.AddRange(new Control[]
            {
                lblAd, txtUrunAd, lblTur, cmbUrunTur, lblFiyat, numUrunFiyat,
                btnUrunEkle, btnUrunGuncelle, btnUrunSil, tabloMenu
            });
        }

        private void GarsonSekmesiniKur()
        {
            Label lblGarson = new Label { Text = "Ad Soyad:", Left = 14, Top = 18, Width = 75 };
            txtGarsonAd.SetBounds(92, 15, 250, 28);

            btnGarsonEkle.SetBounds(354, 14, 130, 30);
            btnGarsonEkle.Text = "Garson Ekle";
            btnGarsonEkle.Click += (s, e) => GarsonEkle();

            btnGarsonSil.SetBounds(494, 14, 130, 30);
            btnGarsonSil.Text = "Seçileni Sil";
            btnGarsonSil.Click += (s, e) => GarsonSil();

            tabloGarson.SetBounds(14, 58, 865, 490);
            tabloGarson.ReadOnly = true;
            tabloGarson.AllowUserToAddRows = false;
            tabloGarson.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloGarson.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabloGarson.CellClick += (s, e) => GarsonSatiriSec();

            pageGarson.Controls.AddRange(new Control[]
            {
                lblGarson, txtGarsonAd, btnGarsonEkle, btnGarsonSil, tabloGarson
            });
        }

        private void CiroSekmesiniKur()
        {
            Label lblTarih = new Label { Text = "İşlem Tarihi:", Left = 14, Top = 18, Width = 80 };
            dtpTarih.SetBounds(98, 15, 165, 28);
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Value = DateTime.Today;
            dtpTarih.ValueChanged += (s, e) =>
            {
                if (!tarihKilitli)
                    CiroRaporlariniYukle();
            };

            btnRaporYenile.SetBounds(274, 15, 110, 28);
            btnRaporYenile.Text = "Yenile";
            btnRaporYenile.Click += (s, e) => CiroRaporlariniYukle();

            altCiroSekme.SetBounds(14, 52, 865, 435);
            altCiroSekme.TabPages.AddRange(new TabPage[] { pageGunlukOzet, pageTumCirolar });

            tabloUrunCiro.SetBounds(10, 10, 840, 345);
            tabloUrunCiro.ReadOnly = true;
            tabloUrunCiro.AllowUserToAddRows = false;
            tabloUrunCiro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloUrunCiro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblGunlukToplam.SetBounds(10, 362, 840, 32);
            lblGunlukToplam.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            lblGunlukToplam.Text = "Seçili Gün Toplam Ciro: 0,00 TL";

            pageGunlukOzet.Controls.AddRange(new Control[] { tabloUrunCiro, lblGunlukToplam });

            tabloTarihCirolar.SetBounds(10, 10, 840, 385);
            tabloTarihCirolar.ReadOnly = true;
            tabloTarihCirolar.AllowUserToAddRows = false;
            tabloTarihCirolar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloTarihCirolar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            pageTumCirolar.Controls.Add(tabloTarihCirolar);

            btnGunSonuAl.SetBounds(14, 498, 175, 44);
            btnGunSonuAl.Font = new Font(Font.FontFamily, 10, FontStyle.Bold);
            btnGunSonuAl.Text = "Gün Sonu Al";
            btnGunSonuAl.Click += (s, e) => GunSonuAl();

            lblGunSonuDurum.SetBounds(200, 498, 680, 44);
            lblGunSonuDurum.Font = new Font(Font.FontFamily, 10, FontStyle.Bold);
            lblGunSonuDurum.Text = $"Aktif Gün: {DateTime.Today:dd.MM.yyyy}";

            pageCiro.Controls.AddRange(new Control[]
            {
                lblTarih, dtpTarih, btnRaporYenile, altCiroSekme,
                btnGunSonuAl, lblGunSonuDurum
            });
        }

        private void TumVerileriYukle()
        {
            MenuyuYukle();
            GarsonlariYukle();
            CiroRaporlariniYukle();
        }

        private void MenuyuYukle()
        {
            tabloMenu.DataSource = db.ExecuteQuery(
                "SELECT MenuOgesiId, Ad, Tur, Fiyat FROM MenuOgeleri ORDER BY Tur, Ad");
        }

        private void MenuSatiriSec()
        {
            if (tabloMenu.CurrentRow == null) return;
            seciliMenuId = Convert.ToInt32(tabloMenu.CurrentRow.Cells["MenuOgesiId"].Value);
            txtUrunAd.Text = tabloMenu.CurrentRow.Cells["Ad"].Value?.ToString() ?? "";
            string tur = tabloMenu.CurrentRow.Cells["Tur"].Value?.ToString() ?? "Yemek";
            if (cmbUrunTur.Items.Contains(tur))
                cmbUrunTur.SelectedItem = tur;
            numUrunFiyat.Value = Convert.ToDecimal(tabloMenu.CurrentRow.Cells["Fiyat"].Value);
        }

        private void UrunEkle()
        {
            if (string.IsNullOrWhiteSpace(txtUrunAd.Text)) return;
            db.ExecuteNonQuery(
                "INSERT INTO MenuOgeleri (Ad, Tur, Fiyat) VALUES (@ad, @tur, @fiyat)",
                new SqlParameter("@ad", txtUrunAd.Text.Trim()),
                new SqlParameter("@tur", cmbUrunTur.SelectedItem?.ToString() ?? "Yemek"),
                new SqlParameter("@fiyat", numUrunFiyat.Value));
            txtUrunAd.Clear();
            numUrunFiyat.Value = 0;
            MenuyuYukle();
        }

        private void UrunGuncelle()
        {
            if (seciliMenuId == 0 || string.IsNullOrWhiteSpace(txtUrunAd.Text)) return;
            db.ExecuteNonQuery(
                "UPDATE MenuOgeleri SET Ad = @ad, Tur = @tur, Fiyat = @fiyat WHERE MenuOgesiId = @id",
                new SqlParameter("@ad", txtUrunAd.Text.Trim()),
                new SqlParameter("@tur", cmbUrunTur.SelectedItem?.ToString() ?? "Yemek"),
                new SqlParameter("@fiyat", numUrunFiyat.Value),
                new SqlParameter("@id", seciliMenuId));
            MenuyuYukle();
        }

        private void UrunSil()
        {
            if (seciliMenuId == 0) return;
            try
            {
                db.ExecuteNonQuery(
                    "DELETE FROM MenuOgeleri WHERE MenuOgesiId = @id",
                    new SqlParameter("@id", seciliMenuId));
                seciliMenuId = 0;
                txtUrunAd.Clear();
                MenuyuYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu ürün geçmiş adisyonlarda kullanıldığı için silinemedi:\n" + ex.Message);
            }
        }

        private void GarsonlariYukle()
        {
            tabloGarson.DataSource = db.ExecuteQuery(
                @"SELECT g.GarsonId, g.AdSoyad,
                         COUNT(a.AdisyonId) AS KapananAdisyon,
                         COALESCE(SUM(a.Toplam), 0) AS ToplamCiro
                  FROM Garsonlar g
                  LEFT JOIN Adisyonlar a ON g.GarsonId = a.GarsonId AND a.KapanisZamani IS NOT NULL
                  GROUP BY g.GarsonId, g.AdSoyad
                  ORDER BY g.GarsonId");
        }

        private void GarsonSatiriSec()
        {
            if (tabloGarson.CurrentRow == null) return;
            seciliGarsonId = Convert.ToInt32(tabloGarson.CurrentRow.Cells["GarsonId"].Value);
            txtGarsonAd.Text = tabloGarson.CurrentRow.Cells["AdSoyad"].Value?.ToString() ?? "";
        }

        private void GarsonEkle()
        {
            if (string.IsNullOrWhiteSpace(txtGarsonAd.Text)) return;
            db.ExecuteNonQuery(
                "INSERT INTO Garsonlar (AdSoyad) VALUES (@ad)",
                new SqlParameter("@ad", txtGarsonAd.Text.Trim()));
            txtGarsonAd.Clear();
            GarsonlariYukle();
        }

        private void GarsonSil()
        {
            if (seciliGarsonId == 0) return;
            try
            {
                db.ExecuteNonQuery(
                    "DELETE FROM Garsonlar WHERE GarsonId = @id",
                    new SqlParameter("@id", seciliGarsonId));
                seciliGarsonId = 0;
                txtGarsonAd.Clear();
                GarsonlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu garsona bağlı adisyon kayıtları bulunduğu için silinemedi:\n" + ex.Message);
            }
        }

        private void CiroRaporlariniYukle()
        {
            DateTime seciliTarih = dtpTarih.Value.Date;
            DateTime sonrakiGun = seciliTarih.AddDays(1);

            tabloUrunCiro.DataSource = db.ExecuteQuery(
                @"SELECT m.Ad AS Urun, m.Tur,
                         SUM(ak.Adet) AS SatilanAdet,
                         SUM(ak.Adet * ak.BirimFiyat) AS UrunCirosu
                  FROM AdisyonKalemleri ak
                  INNER JOIN Adisyonlar a ON ak.AdisyonId = a.AdisyonId
                  INNER JOIN MenuOgeleri m ON ak.MenuOgesiId = m.MenuOgesiId
                  WHERE a.KapanisZamani IS NOT NULL
                    AND a.KapanisZamani >= @baslangic
                    AND a.KapanisZamani < @bitis
                  GROUP BY m.Ad, m.Tur
                  ORDER BY UrunCirosu DESC",
                new SqlParameter("@baslangic", seciliTarih),
                new SqlParameter("@bitis", sonrakiGun));

            DataTable toplamTablo = db.ExecuteQuery(
                @"SELECT COALESCE(SUM(Toplam), 0) AS GunlukToplam
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                    AND KapanisZamani >= @baslangic
                    AND KapanisZamani < @bitis",
                new SqlParameter("@baslangic", seciliTarih),
                new SqlParameter("@bitis", sonrakiGun));

            decimal toplam = toplamTablo.Rows.Count > 0 && toplamTablo.Rows[0]["GunlukToplam"] != DBNull.Value
                ? Convert.ToDecimal(toplamTablo.Rows[0]["GunlukToplam"])
                : 0m;

            lblGunlukToplam.Text = $"{seciliTarih:dd.MM.yyyy} Toplam Ciro: {toplam:N2} TL";

            tabloTarihCirolar.DataSource = db.ExecuteQuery(
                @"SELECT CAST(KapanisZamani AS DATE) AS Tarih,
                         COUNT(*) AS AdisyonSayisi,
                         SUM(Toplam) AS GunlukCiro
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                  GROUP BY CAST(KapanisZamani AS DATE)
                  ORDER BY Tarih DESC");
        }

        private void GunSonuAl()
        {
            DateTime kapananGun = dtpTarih.Value.Date;
            DateTime yeniGun = kapananGun.AddDays(1);

            DataTable ozet = db.ExecuteQuery(
                @"SELECT COUNT(*) AS AdisyonSayisi,
                         COALESCE(SUM(Toplam), 0) AS ToplamCiro
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                    AND KapanisZamani >= @baslangic
                    AND KapanisZamani < @bitis",
                new SqlParameter("@baslangic", kapananGun),
                new SqlParameter("@bitis", yeniGun));

            int adet = ozet.Rows.Count > 0 && ozet.Rows[0]["AdisyonSayisi"] != DBNull.Value
                ? Convert.ToInt32(ozet.Rows[0]["AdisyonSayisi"])
                : 0;
            decimal ciro = ozet.Rows.Count > 0 && ozet.Rows[0]["ToplamCiro"] != DBNull.Value
                ? Convert.ToDecimal(ozet.Rows[0]["ToplamCiro"])
                : 0m;

            MessageBox.Show(
                $"Gün Sonu Alındı ({kapananGun:dd.MM.yyyy})\n" +
                $"Kapanan Adisyon: {adet}\n" +
                $"Toplam Ciro: {ciro:N2} TL\n\n" +
                $"Sonraki güne geçiliyor: {yeniGun:dd.MM.yyyy}",
                "Gün Sonu");

            tarihKilitli = true;
            dtpTarih.Value = yeniGun;
            tarihKilitli = false;

            lblGunSonuDurum.Text =
                $"Kapanan Gün ({kapananGun:dd.MM.yyyy}): {ciro:N2} TL | Yeni Gün: {yeniGun:dd.MM.yyyy}";

            CiroRaporlariniYukle();
        }
    }
}