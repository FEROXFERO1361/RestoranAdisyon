using System.Data;
using Microsoft.Data.SqlClient;
using RestoranAdisyon.Data;

namespace RestoranAdisyon.Forms
{
    public class RaporForm : Form
    {
        private readonly VeriTabani db = new VeriTabani();

        private readonly Label lblTarih = new Label();
        private readonly DateTimePicker dtpTarih = new DateTimePicker();
        private readonly Button btnGetir = new Button();

        private readonly TabControl tabRapor = new TabControl();
        private readonly TabPage pageGunlukCiro = new TabPage();
        private readonly TabPage pageCirolar = new TabPage();

        private readonly DataGridView tabloUrunCiro = new DataGridView();
        private readonly Label lblToplamCiro = new Label();

        private readonly DataGridView tabloTarihCirolar = new DataGridView();

        private readonly Button btnGunSonuAl = new Button();
        private readonly Label lblGunSonuOzeti = new Label();

        private bool tarihGuncelleniyor = false;

        public RaporForm()
        {
            Text = "Günlük Ciro ve Gün Sonu";
            Size = new Size(880, 620);

            lblTarih.SetBounds(12, 16, 80, 24);
            lblTarih.Text = "Seçili Tarih:";

            dtpTarih.SetBounds(96, 14, 175, 28);
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.CustomFormat = "dd.MM.yyyy";
            dtpTarih.Value = DateTime.Today;
            dtpTarih.ValueChanged += (s, e) =>
            {
                if (!tarihGuncelleniyor)
                    RaporlariYenile();
            };

            btnGetir.SetBounds(282, 14, 120, 28);
            btnGetir.Text = "Tarihi Getir";
            btnGetir.Click += (s, e) => RaporlariYenile();

            tabRapor.SetBounds(12, 52, 840, 420);

            pageGunlukCiro.Text = "Günlük Ciro";
            pageCirolar.Text = "Cirolar";

            tabloUrunCiro.SetBounds(10, 10, 815, 325);
            tabloUrunCiro.ReadOnly = true;
            tabloUrunCiro.AllowUserToAddRows = false;
            tabloUrunCiro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloUrunCiro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblToplamCiro.SetBounds(10, 342, 815, 34);
            lblToplamCiro.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);
            lblToplamCiro.Text = $"{DateTime.Today:dd.MM.yyyy} Toplam Ciro: 0,00 TL";

            pageGunlukCiro.Controls.AddRange(new Control[]
            {
                tabloUrunCiro, lblToplamCiro
            });

            tabloTarihCirolar.SetBounds(10, 10, 815, 365);
            tabloTarihCirolar.ReadOnly = true;
            tabloTarihCirolar.AllowUserToAddRows = false;
            tabloTarihCirolar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloTarihCirolar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            pageCirolar.Controls.Add(tabloTarihCirolar);

            tabRapor.TabPages.AddRange(new TabPage[]
            {
                pageGunlukCiro, pageCirolar
            });

            btnGunSonuAl.SetBounds(12, 488, 175, 44);
            btnGunSonuAl.Font = new Font(Font.FontFamily, 10, FontStyle.Bold);
            btnGunSonuAl.Text = "Gün Sonu Al";
            btnGunSonuAl.Click += (s, e) => GunSonuAl();

            lblGunSonuOzeti.SetBounds(200, 488, 652, 44);
            lblGunSonuOzeti.Font = new Font(Font.FontFamily, 10, FontStyle.Bold);
            lblGunSonuOzeti.Text = $"Aktif İşlem Günü: {DateTime.Today:dd.MM.yyyy}";

            Controls.AddRange(new Control[]
            {
                lblTarih, dtpTarih, btnGetir,
                tabRapor,
                btnGunSonuAl, lblGunSonuOzeti
            });

            Load += (s, e) => RaporlariYenile();
        }

        private void RaporlariYenile()
        {
            GunlukUrunCiroYukle();
            TumGunCirolariniYukle();
        }

        private void GunlukUrunCiroYukle()
        {
            DateTime seciliTarih = dtpTarih.Value.Date;
            DateTime sonrakiGun = seciliTarih.AddDays(1);

            DataTable urunCiro = db.ExecuteQuery(
                @"SELECT m.Ad AS Urun, m.Tur,
                         SUM(ak.Adet) AS ToplamAdet,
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

            tabloUrunCiro.DataSource = urunCiro;

            DataTable ciroTablo = db.ExecuteQuery(
                @"SELECT COALESCE(SUM(Toplam), 0) AS GunlukToplam
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                    AND KapanisZamani >= @baslangic
                    AND KapanisZamani < @bitis",
                new SqlParameter("@baslangic", seciliTarih),
                new SqlParameter("@bitis", sonrakiGun));

            decimal toplamCiro = ciroTablo.Rows.Count > 0 && ciroTablo.Rows[0]["GunlukToplam"] != DBNull.Value
                ? Convert.ToDecimal(ciroTablo.Rows[0]["GunlukToplam"])
                : 0m;

            lblToplamCiro.Text = $"{seciliTarih:dd.MM.yyyy} Toplam Ciro: {toplamCiro:N2} TL";
        }

        private void TumGunCirolariniYukle()
        {
            DataTable tarihCirolari = db.ExecuteQuery(
                @"SELECT CAST(KapanisZamani AS DATE) AS Tarih,
                         COUNT(*) AS KapananAdisyon,
                         SUM(Toplam) AS GunlukCiro
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                  GROUP BY CAST(KapanisZamani AS DATE)
                  ORDER BY Tarih DESC");

            tabloTarihCirolar.DataSource = tarihCirolari;
        }

        private void GunSonuAl()
        {
            DateTime kapananGun = dtpTarih.Value.Date;
            DateTime sonrakiGunBaslangic = kapananGun.AddDays(1);

            DataTable ozetTablo = db.ExecuteQuery(
                @"SELECT COUNT(*) AS AdisyonSayisi,
                         COALESCE(SUM(Toplam), 0) AS ToplamCiro
                  FROM Adisyonlar
                  WHERE KapanisZamani IS NOT NULL
                    AND KapanisZamani >= @baslangic
                    AND KapanisZamani < @bitis",
                new SqlParameter("@baslangic", kapananGun),
                new SqlParameter("@bitis", sonrakiGunBaslangic));

            int adisyonSayisi = ozetTablo.Rows.Count > 0 && ozetTablo.Rows[0]["AdisyonSayisi"] != DBNull.Value
                ? Convert.ToInt32(ozetTablo.Rows[0]["AdisyonSayisi"])
                : 0;

            decimal toplamCiro = ozetTablo.Rows.Count > 0 && ozetTablo.Rows[0]["ToplamCiro"] != DBNull.Value
                ? Convert.ToDecimal(ozetTablo.Rows[0]["ToplamCiro"])
                : 0m;

            MessageBox.Show(
                $"Gün Sonu Alındı ({kapananGun:dd.MM.yyyy})\n" +
                $"Kapanan Adisyon: {adisyonSayisi}\n" +
                $"Toplam Ciro: {toplamCiro:N2} TL\n\n" +
                $"Yeni iş günü ({sonrakiGunBaslangic:dd.MM.yyyy}) başlatılıyor.",
                "Gün Sonu Özeti");

            tarihGuncelleniyor = true;
            dtpTarih.Value = sonrakiGunBaslangic;
            tarihGuncelleniyor = false;

            lblGunSonuOzeti.Text =
                $"Son Gün Sonu ({kapananGun:dd.MM.yyyy}): {toplamCiro:N2} TL | Yeni Tarih: {sonrakiGunBaslangic:dd.MM.yyyy}";

            RaporlariYenile();
        }
    }
}