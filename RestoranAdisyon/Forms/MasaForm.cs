using System.Data;
using Microsoft.Data.SqlClient;
using RestoranAdisyon.Data;

namespace RestoranAdisyon.Forms
{
    public class MasaForm : Form
    {
        private readonly VeriTabani db = new VeriTabani();
        private readonly FlowLayoutPanel masaPaneli = new FlowLayoutPanel();
        private readonly Button btnMenuyeGit = new Button();
        private readonly Button btnYenile = new Button();
        private readonly Button btnGunlukCiro = new Button();
        private readonly Button btnYonetici = new Button();

        public MasaForm()
        {
            Text = "Masa Durumları";
            Size = new Size(920, 560);

            btnMenuyeGit.SetBounds(12, 12, 155, 34);
            btnMenuyeGit.Text = "Menü Ekranını Aç";
            btnMenuyeGit.Click += (s, e) => new MenuForm().Show();

            btnYenile.SetBounds(175, 12, 100, 34);
            btnYenile.Text = "Yenile";
            btnYenile.Click += (s, e) => MasalariYukle();

            btnGunlukCiro.SetBounds(624, 12, 125, 34);
            btnGunlukCiro.Text = "Günlük Ciro";
            btnGunlukCiro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGunlukCiro.Click += (s, e) =>
            {
                using RaporForm raporForm = new RaporForm();
                raporForm.FormClosed += (sender, args) => MasalariYukle();
                raporForm.ShowDialog();
            };

            btnYonetici.SetBounds(757, 12, 135, 34);
            btnYonetici.Text = "Yönetici";
            btnYonetici.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYonetici.Click += (s, e) => YoneticisiAc();

            masaPaneli.SetBounds(12, 56, 880, 450);
            masaPaneli.AutoScroll = true;
            masaPaneli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            masaPaneli.BackColor = Color.FromArgb(245, 245, 245);

            Controls.AddRange(new Control[]
            {
                btnMenuyeGit, btnYenile, btnGunlukCiro, btnYonetici, masaPaneli
            });

            Load += (s, e) => MasalariYukle();
        }

        private void YoneticisiAc()
        {
            using Form pinForm = new Form
            {
                Text = "Yönetici Girişi",
                Size = new Size(300, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lbl = new Label { Text = "Yönetici PIN (1234):", Left = 16, Top = 16, Width = 240 };
            TextBox txtPin = new TextBox { Left = 16, Top = 42, Width = 250, PasswordChar = '*' };
            Button btnGiris = new Button { Text = "Giriş", Left = 186, Top = 76, Width = 80 };
            btnGiris.Click += (s, e) =>
            {
                if (txtPin.Text.Trim() == "1234")
                {
                    pinForm.DialogResult = DialogResult.OK;
                    pinForm.Close();
                }
                else
                {
                    MessageBox.Show("Hatalı yönetici PIN kodu.");
                }
            };
            pinForm.AcceptButton = btnGiris;
            pinForm.Controls.AddRange(new Control[] { lbl, txtPin, btnGiris });

            if (pinForm.ShowDialog(this) == DialogResult.OK)
            {
                using YoneticiForm yoneticiForm = new YoneticiForm();
                yoneticiForm.FormClosed += (sender, args) => MasalariYukle();
                yoneticiForm.ShowDialog();
            }
        }

        private void MasalariYukle()
        {
            try
            {
                masaPaneli.Controls.Clear();

                DataTable masalar = db.ExecuteQuery(
                    @"SELECT m.MasaId, m.MasaNo, m.Kapasite, m.Dolu,
                             g.AdSoyad AS GarsonAdSoyad
                      FROM Masalar m
                      OUTER APPLY (
                          SELECT TOP 1 a.GarsonId
                          FROM Adisyonlar a
                          WHERE a.MasaId = m.MasaId AND a.KapanisZamani IS NULL
                          ORDER BY a.AdisyonId DESC
                      ) acik
                      LEFT JOIN Garsonlar g ON acik.GarsonId = g.GarsonId
                      ORDER BY m.MasaId");

                foreach (DataRow satir in masalar.Rows)
                {
                    int masaId = Convert.ToInt32(satir["MasaId"]);
                    string masaNo = satir["MasaNo"]?.ToString() ?? $"Masa {masaId}";
                    string kapasite = satir["Kapasite"]?.ToString() ?? "";
                    bool doluMu = satir["Dolu"] != DBNull.Value && Convert.ToInt32(satir["Dolu"]) != 0;
                    string garsonAdi = satir["GarsonAdSoyad"]?.ToString() ?? "";

                    string durumMetni = doluMu
                        ? (string.IsNullOrWhiteSpace(garsonAdi) ? "Dolu" : $"Dolu ({garsonAdi})")
                        : "Boş";

                    Button btn = new Button
                    {
                        Width = 170,
                        Height = 100,
                        Margin = new Padding(10),
                        Text = $"Masa {masaNo} ({kapasite} kişilik)\n{durumMetni}",
                        BackColor = doluMu ? Color.IndianRed : Color.SeaGreen,
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };

                    btn.Click += (s, e) =>
                    {
                        var form = new AdisyonForm(masaId, $"Masa {masaNo}");
                        form.FormClosed += (sender, args) => MasalariYukle();
                        form.Show();
                    };

                    masaPaneli.Controls.Add(btn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masalar yüklenirken hata oluştu:\n" + ex.Message);
            }
        }
    }
}