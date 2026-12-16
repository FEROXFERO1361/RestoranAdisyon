using System.Data;
using Microsoft.Data.SqlClient;
using RestoranAdisyon.Data;

namespace RestoranAdisyon.Forms
{
    public class AdisyonForm : Form
    {
        private readonly VeriTabani db = new VeriTabani();
        private readonly int masaId;
        private readonly string masaBaslik;

        private readonly Label lblGarson = new Label();
        private readonly ComboBox cmbGarson = new ComboBox();
        private readonly ComboBox cmbUrun = new ComboBox();
        private readonly NumericUpDown numAdet = new NumericUpDown();
        private readonly Button btnEkle = new Button();
        private readonly Button btnSil = new Button();
        private readonly Button btnArtir = new Button();
        private readonly Button btnAzalt = new Button();
        private readonly DataGridView tabloKalem = new DataGridView();

        private readonly Label lblAraToplam = new Label();
        private readonly Label lblIndirimOran = new Label();
        private readonly NumericUpDown numIndirimYuzde = new NumericUpDown();
        private readonly Label lblServisOran = new Label();
        private readonly NumericUpDown numServisYuzde = new NumericUpDown();
        private readonly Label lblOdemeTuru = new Label();
        private readonly ComboBox cmbOdemeTuru = new ComboBox();
        private readonly Label lblGenelToplam = new Label();
        private readonly Button btnHesapKapat = new Button();

        private int aktifAdisyonId = 0;
        private decimal guncelToplam = 0;
        private decimal genelToplam = 0;
        private bool yukleniyor = false;

        public AdisyonForm(int seciliMasaId, string baslik)
        {
            masaId = seciliMasaId;
            masaBaslik = baslik;

            Text = $"Adisyon - {masaBaslik}";
            Size = new Size(800, 620);

            lblGarson.SetBounds(12, 14, 60, 24);
            lblGarson.Text = "Garson:";

            cmbGarson.SetBounds(76, 12, 220, 28);
            cmbGarson.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGarson.SelectedIndexChanged += (s, e) => GarsonGuncelle();

            cmbUrun.SetBounds(12, 50, 320, 28);
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;

            numAdet.SetBounds(340, 50, 65, 28);
            numAdet.Minimum = 1;
            numAdet.Maximum = 100;
            numAdet.Value = 1;

            btnEkle.SetBounds(413, 50, 105, 28);
            btnEkle.Text = "Sipariş Ekle";
            btnEkle.Click += (s, e) => SiparisEkle();

            btnArtir.SetBounds(524, 50, 42, 28);
            btnArtir.Text = "+1";
            btnArtir.Click += (s, e) => KalemAdetDegistir(1);

            btnAzalt.SetBounds(570, 50, 42, 28);
            btnAzalt.Text = "-1";
            btnAzalt.Click += (s, e) => KalemAdetDegistir(-1);

            btnSil.SetBounds(618, 50, 140, 28);
            btnSil.Text = "Seçileni Sil";
            btnSil.Click += (s, e) => KalemSil();

            tabloKalem.SetBounds(12, 88, 760, 310);
            tabloKalem.ReadOnly = true;
            tabloKalem.AllowUserToAddRows = false;
            tabloKalem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabloKalem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblAraToplam.SetBounds(12, 410, 360, 28);
            lblAraToplam.Font = new Font(Font.FontFamily, 11, FontStyle.Bold);
            lblAraToplam.Text = "Ara Toplam: 0,00 TL";

            lblIndirimOran.SetBounds(12, 446, 110, 24);
            lblIndirimOran.Text = "İndirim (%):";

            numIndirimYuzde.SetBounds(124, 444, 75, 28);
            numIndirimYuzde.DecimalPlaces = 1;
            numIndirimYuzde.Increment = 5;
            numIndirimYuzde.Minimum = 0;
            numIndirimYuzde.Maximum = 100;
            numIndirimYuzde.ValueChanged += (s, e) => TutarlariHesapla();

            lblServisOran.SetBounds(215, 446, 105, 24);
            lblServisOran.Text = "Servis (%):";

            numServisYuzde.SetBounds(322, 444, 75, 28);
            numServisYuzde.DecimalPlaces = 1;
            numServisYuzde.Increment = 5;
            numServisYuzde.Minimum = 0;
            numServisYuzde.Maximum = 100;
            numServisYuzde.ValueChanged += (s, e) => TutarlariHesapla();

            lblOdemeTuru.SetBounds(415, 446, 85, 24);
            lblOdemeTuru.Text = "Ödeme:";

            cmbOdemeTuru.SetBounds(502, 444, 150, 28);
            cmbOdemeTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "Yemek Kartı" });
            cmbOdemeTuru.SelectedIndex = 0;

            lblGenelToplam.SetBounds(12, 486, 480, 34);
            lblGenelToplam.Font = new Font(Font.FontFamily, 13, FontStyle.Bold);
            lblGenelToplam.Text = "Genel Toplam: 0,00 TL";

            btnHesapKapat.SetBounds(592, 486, 180, 38);
            btnHesapKapat.Text = "Hesabı Kapat";
            btnHesapKapat.Click += (s, e) => HesabiKapat();

            Controls.AddRange(new Control[]
            {
                lblGarson, cmbGarson,
                cmbUrun, numAdet, btnEkle, btnArtir, btnAzalt, btnSil,
                tabloKalem,
                lblAraToplam, lblIndirimOran, numIndirimYuzde,
                lblServisOran, numServisYuzde, lblOdemeTuru, cmbOdemeTuru,
                lblGenelToplam, btnHesapKapat
            });

            Load += (s, e) => EkranYukle();
        }

        private void EkranYukle()
        {
            yukleniyor = true;

            DataTable garsonlar = db.ExecuteQuery(
                "SELECT GarsonId, AdSoyad FROM Garsonlar ORDER BY AdSoyad");
            cmbGarson.DataSource = garsonlar;
            cmbGarson.DisplayMember = "AdSoyad";
            cmbGarson.ValueMember = "GarsonId";

            DataTable urunler = db.ExecuteQuery(
                "SELECT MenuOgesiId, Ad, Fiyat FROM MenuOgeleri ORDER BY Ad");

            urunler.Columns.Add("Gorunen", typeof(string), "Ad + ' (' + Fiyat + ' TL)'");
            cmbUrun.DataSource = urunler;
            cmbUrun.DisplayMember = "Gorunen";
            cmbUrun.ValueMember = "MenuOgesiId";

            AdisyonGetirVeyaOlustur();
            KalemleriYukle();

            yukleniyor = false;
        }

        private void AdisyonGetirVeyaOlustur()
        {
            DataTable mevcut = db.ExecuteQuery(
                @"SELECT TOP 1 AdisyonId, GarsonId FROM Adisyonlar
                  WHERE MasaId = @masaId AND KapanisZamani IS NULL
                  ORDER BY AdisyonId DESC",
                new SqlParameter("@masaId", masaId));

            if (mevcut.Rows.Count > 0)
            {
                aktifAdisyonId = Convert.ToInt32(mevcut.Rows[0]["AdisyonId"]);
                if (mevcut.Rows[0]["GarsonId"] != DBNull.Value)
                {
                    cmbGarson.SelectedValue = Convert.ToInt32(mevcut.Rows[0]["GarsonId"]);
                }
                return;
            }

            int garsonId = cmbGarson.SelectedValue != null
                ? Convert.ToInt32(cmbGarson.SelectedValue)
                : 1;

            DataTable yeni = db.ExecuteQuery(
                @"INSERT INTO Adisyonlar (MasaId, GarsonId, AcilisZamani, KapanisZamani, OdemeTuru, Toplam)
                  OUTPUT INSERTED.AdisyonId
                  VALUES (@masaId, @garsonId, GETDATE(), NULL, 'Nakit', 0)",
                new SqlParameter("@masaId", masaId),
                new SqlParameter("@garsonId", garsonId));

            aktifAdisyonId = Convert.ToInt32(yeni.Rows[0]["AdisyonId"]);

            db.ExecuteNonQuery(
                "UPDATE Masalar SET Dolu = 1 WHERE MasaId = @masaId",
                new SqlParameter("@masaId", masaId));
        }

        private void GarsonGuncelle()
        {
            if (yukleniyor || aktifAdisyonId == 0 || cmbGarson.SelectedValue == null) return;

            int garsonId = Convert.ToInt32(cmbGarson.SelectedValue);
            db.ExecuteNonQuery(
                "UPDATE Adisyonlar SET GarsonId = @garsonId WHERE AdisyonId = @adisyonId",
                new SqlParameter("@garsonId", garsonId),
                new SqlParameter("@adisyonId", aktifAdisyonId));
        }

        private void KalemleriYukle()
        {
            DataTable kalemler = db.ExecuteQuery(
                @"SELECT ak.KalemId, m.Ad AS Urun, m.Tur, ak.Adet, ak.BirimFiyat,
                         (ak.Adet * ak.BirimFiyat) AS Tutar
                  FROM AdisyonKalemleri ak
                  INNER JOIN MenuOgeleri m ON ak.MenuOgesiId = m.MenuOgesiId
                  WHERE ak.AdisyonId = @adisyonId",
                new SqlParameter("@adisyonId", aktifAdisyonId));

            tabloKalem.DataSource = kalemler;

            guncelToplam = 0;
            foreach (DataRow row in kalemler.Rows)
            {
                guncelToplam += Convert.ToDecimal(row["Tutar"]);
            }

            TutarlariHesapla();
        }

        private void TutarlariHesapla()
        {
            decimal indirimOrani = numIndirimYuzde.Value;
            decimal servisOrani = numServisYuzde.Value;

            decimal indirimTutari = guncelToplam * (indirimOrani / 100m);
            decimal indirimSonrasi = guncelToplam - indirimTutari;
            decimal servisTutari = indirimSonrasi * (servisOrani / 100m);

            genelToplam = indirimSonrasi + servisTutari;
            if (genelToplam < 0) genelToplam = 0;

            lblAraToplam.Text = $"Ara Toplam: {guncelToplam:N2} TL";
            lblGenelToplam.Text =
                $"Genel Toplam: {genelToplam:N2} TL  (İndirim: -{indirimTutari:N2} TL | Servis: +{servisTutari:N2} TL)";
        }

        private void SiparisEkle()
        {
            if (cmbUrun.SelectedValue == null) return;
            int menuOgesiId = Convert.ToInt32(cmbUrun.SelectedValue);
            int adet = Convert.ToInt32(numAdet.Value);

            DataTable fiyatTablo = db.ExecuteQuery(
                "SELECT Fiyat FROM MenuOgeleri WHERE MenuOgesiId = @menuId",
                new SqlParameter("@menuId", menuOgesiId));

            decimal birimFiyat = fiyatTablo.Rows.Count > 0
                ? Convert.ToDecimal(fiyatTablo.Rows[0]["Fiyat"])
                : 0;

            DataTable mevcutKalem = db.ExecuteQuery(
                @"SELECT TOP 1 KalemId, Adet FROM AdisyonKalemleri
                  WHERE AdisyonId = @adisyonId AND MenuOgesiId = @menuId",
                new SqlParameter("@adisyonId", aktifAdisyonId),
                new SqlParameter("@menuId", menuOgesiId));

            if (mevcutKalem.Rows.Count > 0)
            {
                int kalemId = Convert.ToInt32(mevcutKalem.Rows[0]["KalemId"]);
                db.ExecuteNonQuery(
                    "UPDATE AdisyonKalemleri SET Adet = Adet + @adet WHERE KalemId = @id",
                    new SqlParameter("@adet", adet),
                    new SqlParameter("@id", kalemId));
            }
            else
            {
                db.ExecuteNonQuery(
                    @"INSERT INTO AdisyonKalemleri (AdisyonId, MenuOgesiId, Adet, BirimFiyat)
                      VALUES (@adisyonId, @menuId, @adet, @fiyat)",
                    new SqlParameter("@adisyonId", aktifAdisyonId),
                    new SqlParameter("@menuId", menuOgesiId),
                    new SqlParameter("@adet", adet),
                    new SqlParameter("@fiyat", birimFiyat));
            }

            KalemleriYukle();
        }

        private void KalemAdetDegistir(int degisim)
        {
            if (tabloKalem.CurrentRow == null) return;
            int kalemId = Convert.ToInt32(tabloKalem.CurrentRow.Cells["KalemId"].Value);
            int mevcutAdet = Convert.ToInt32(tabloKalem.CurrentRow.Cells["Adet"].Value);
            int yeniAdet = mevcutAdet + degisim;

            if (yeniAdet <= 0)
            {
                db.ExecuteNonQuery(
                    "DELETE FROM AdisyonKalemleri WHERE KalemId = @id",
                    new SqlParameter("@id", kalemId));
            }
            else
            {
                db.ExecuteNonQuery(
                    "UPDATE AdisyonKalemleri SET Adet = @adet WHERE KalemId = @id",
                    new SqlParameter("@adet", yeniAdet),
                    new SqlParameter("@id", kalemId));
            }

            KalemleriYukle();
        }

        private void KalemSil()
        {
            if (tabloKalem.CurrentRow == null) return;
            int kalemId = Convert.ToInt32(tabloKalem.CurrentRow.Cells["KalemId"].Value);

            db.ExecuteNonQuery(
                "DELETE FROM AdisyonKalemleri WHERE KalemId = @id",
                new SqlParameter("@id", kalemId));

            KalemleriYukle();
        }

        private void HesabiKapat()
        {
            string odemeTuru = cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit";

            db.ExecuteNonQuery(
                @"UPDATE Adisyonlar
                  SET KapanisZamani = GETDATE(), Toplam = @toplam, OdemeTuru = @odemeTuru
                  WHERE AdisyonId = @adisyonId",
                new SqlParameter("@toplam", genelToplam),
                new SqlParameter("@odemeTuru", odemeTuru),
                new SqlParameter("@adisyonId", aktifAdisyonId));

            db.ExecuteNonQuery(
                "UPDATE Masalar SET Dolu = 0 WHERE MasaId = @masaId",
                new SqlParameter("@masaId", masaId));

            MessageBox.Show($"Hesap kapatıldı ({odemeTuru}) - Tahsilat: {genelToplam:N2} TL");
            Close();
        }
    }
}