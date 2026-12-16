using System.Data;
using Microsoft.Data.SqlClient;
using RestoranAdisyon.Data;

namespace RestoranAdisyon.Forms
{
    public class MenuForm : Form
    {
        private readonly VeriTabani db = new VeriTabani();
        private readonly TextBox txtAra = new TextBox();
        private readonly TextBox txtAd = new TextBox();
        private readonly TextBox txtFiyat = new TextBox();
        private readonly ComboBox cmbTur = new ComboBox();
        private readonly Button btnEkle = new Button();
        private readonly Button btnGuncelle = new Button();
        private readonly Button btnSil = new Button();
        private readonly DataGridView tablo = new DataGridView();
        private int seciliId = 0;

        public MenuForm()
        {
            Text = "Menü Yönetimi";
            Size = new Size(760, 500);

            txtAra.SetBounds(12, 12, 720, 28);
            txtAra.PlaceholderText = "Yemek ara...";
            txtAra.TextChanged += (s, e) => Listele();

            txtAd.SetBounds(12, 48, 220, 28);
            txtAd.PlaceholderText = "Ürün adı";

            txtFiyat.SetBounds(240, 48, 120, 28);
            txtFiyat.PlaceholderText = "Fiyat (ör: 150)";

            cmbTur.SetBounds(368, 48, 140, 28);
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Items.AddRange(new object[] { "Yemek", "İçecek", "Tatlı" });
            cmbTur.SelectedIndex = 0;

            btnEkle.SetBounds(518, 48, 68, 28);
            btnEkle.Text = "Ekle";
            btnEkle.Click += (s, e) => Ekle();

            btnGuncelle.SetBounds(592, 48, 74, 28);
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.Click += (s, e) => Guncelle();

            btnSil.SetBounds(672, 48, 60, 28);
            btnSil.Text = "Sil";
            btnSil.Click += (s, e) => Sil();

            tablo.SetBounds(12, 86, 720, 360);
            tablo.ReadOnly = true;
            tablo.AllowUserToAddRows = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablo.CellClick += (s, e) => SatirSec(e.RowIndex);

            Controls.AddRange(new Control[]
            {
                txtAra, txtAd, txtFiyat, cmbTur,
                btnEkle, btnGuncelle, btnSil, tablo
            });

            Load += (s, e) => Listele();
        }

        private void Listele()
        {
            tablo.DataSource = db.ExecuteQuery(
                "SELECT MenuOgesiId, Ad, Fiyat, Tur FROM MenuOgeleri WHERE Ad LIKE @ara",
                new SqlParameter("@ara", "%" + txtAra.Text + "%"));
        }

        private void SatirSec(int satirIndex)
        {
            if (satirIndex < 0) return;
            DataGridViewRow row = tablo.Rows[satirIndex];
            seciliId = Convert.ToInt32(row.Cells["MenuOgesiId"].Value);
            txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
            txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString() ?? "";
            cmbTur.SelectedItem = row.Cells["Tur"].Value?.ToString() ?? "Yemek";
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || !decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Geçerli bir ürün adı ve fiyat gir.");
                return;
            }

            db.ExecuteNonQuery(
                "INSERT INTO MenuOgeleri (Ad, Fiyat, Tur) VALUES (@ad, @fiyat, @tur)",
                new SqlParameter("@ad", txtAd.Text.Trim()),
                new SqlParameter("@fiyat", fiyat),
                new SqlParameter("@tur", cmbTur.SelectedItem?.ToString() ?? "Yemek"));

            TemizleVeYenile();
        }

        private void Guncelle()
        {
            if (seciliId == 0 || !decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Önce listeden bir satır seç ve geçerli fiyat gir.");
                return;
            }

            db.ExecuteNonQuery(
                "UPDATE MenuOgeleri SET Ad = @ad, Fiyat = @fiyat, Tur = @tur WHERE MenuOgesiId = @id",
                new SqlParameter("@id", seciliId),
                new SqlParameter("@ad", txtAd.Text.Trim()),
                new SqlParameter("@fiyat", fiyat),
                new SqlParameter("@tur", cmbTur.SelectedItem?.ToString() ?? "Yemek"));

            TemizleVeYenile();
        }

        private void Sil()
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Önce listeden silinecek satırı seç.");
                return;
            }

            db.ExecuteNonQuery(
                "DELETE FROM MenuOgeleri WHERE MenuOgesiId = @id",
                new SqlParameter("@id", seciliId));

            TemizleVeYenile();
        }

        private void TemizleVeYenile()
        {
            seciliId = 0;
            txtAd.Clear();
            txtFiyat.Clear();
            Listele();
        }
    }
}