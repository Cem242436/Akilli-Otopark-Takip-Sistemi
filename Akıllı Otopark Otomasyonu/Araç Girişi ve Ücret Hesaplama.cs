using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Akıllı_Otopark
{
    public partial class Araç_Girişi_ve_Ücret_Hesaplama : Form
    {
        string baglantiCumlesi = "Server=localhost;Database=otoparksarjdb;Uid=root;Pwd=admin;";
        int aktifPersonelID = 1;
        string aktifPersonelAd = "";

        public Araç_Girişi_ve_Ücret_Hesaplama(int personelID, string personelAd = "")
        {
            InitializeComponent();
            aktifPersonelID = personelID;
            aktifPersonelAd = personelAd;
        }

        private void Araç_Girişi_ve_Ücret_Hesaplama_Load(object sender, EventArgs e)
        {
            SarjİstenmiyorRB.Checked = true;
            SarjSınırıAsıldıLbl.Visible = false;

            ListeleriYukle();
            SoketDurumlariniGuncelle();
        }

        private void ListeleriYukle()
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    // Araç tipleri
                    MySqlDataAdapter daArac = new MySqlDataAdapter("SELECT AracTipiID, TipAdi FROM aractipleri", baglanti);
                    DataTable dtArac = new DataTable();
                    daArac.Fill(dtArac);

                    AracTipiKayıtCMB.DataSource = dtArac;
                    AracTipiKayıtCMB.DisplayMember = "TipAdi";
                    AracTipiKayıtCMB.ValueMember = "AracTipiID";

                    // Sadece boş olan soketler
                    MySqlDataAdapter daPeron = new MySqlDataAdapter("SELECT PeronID, PeronAdi FROM peronlar WHERE Durum='Boş' ORDER BY PeronID", baglanti);
                    DataTable dtPeron = new DataTable();
                    daPeron.Fill(dtPeron);

                    ParkYeriCMB.DataSource = dtPeron;
                    ParkYeriCMB.DisplayMember = "PeronAdi";
                    ParkYeriCMB.ValueMember = "PeronID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sağ taraftaki soket panellerini veritabanına göre renklendir
        private void SoketDurumlariniGuncelle()
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT PeronID, PeronAdi, Durum FROM peronlar ORDER BY PeronID", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    Label[] etiketler = {
                        AC1Lbl, AC2Lbl, AC3Lbl, AC4Lbl, AC5Lbl, AC6Lbl, AC7Lbl,
                        DC1Lbl, DC2Lbl, DC3Lbl, DC4Lbl, DC5Lbl, DC6Lbl, DC7Lbl
                    };

                    for (int i = 0; i < dt.Rows.Count && i < etiketler.Length; i++)
                    {
                        string ad = dt.Rows[i]["PeronAdi"].ToString();
                        string durum = dt.Rows[i]["Durum"].ToString();

                        if (durum == "Dolu")
                        {
                            etiketler[i].BackColor = Color.IndianRed;
                            etiketler[i].Text = ad + ": Dolu";
                        }
                        else
                        {
                            etiketler[i].BackColor = Color.MediumSeaGreen;
                            etiketler[i].Text = ad + ": Boş";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soket durumları güncellenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AracTipiKayıtCMB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (AracTipiKayıtCMB.SelectedIndex == 0 || AracTipiKayıtCMB.SelectedIndex == 1)
            {
                // Binek ve SUV araçlarda şarj seçeneklerini kilitle
                MevcutSarjTB.Enabled = false;
                SarjTipiGrb.Enabled = false;
                SarjİstenmiyorRB.Checked = true;
                ParkYeriCMB.Enabled = false;
                ParkYeriCMB.SelectedIndex = -1;
            }
            else if (AracTipiKayıtCMB.SelectedIndex == 2 || AracTipiKayıtCMB.SelectedIndex == 3)
            {
                // Hibrit ve Elektrikli için şarj seçeneklerini aç
                MevcutSarjTB.Enabled = true;
                SarjTipiGrb.Enabled = true;
                ParkYeriCMB.Enabled = true;
                if (ParkYeriCMB.Items.Count > 0)
                {
                    ParkYeriCMB.SelectedIndex = 0;
                }
            }
        }

        private void AracKayıtBtn_Click(object sender, EventArgs e)
        {
            if (PlakaTB.Text.Trim() == "")
            {
                MessageBox.Show("Plaka giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double saat;
            if (!double.TryParse(KalısSüreTB.Text.Replace(".", ","), out saat) || saat <= 0)
            {
                MessageBox.Show("Geçerli bir kalış süresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AracTipiKayıtCMB.SelectedValue == null)
            {
                MessageBox.Show("Araç tipi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string plaka = PlakaTB.Text.Trim().ToUpper();
            int aracTipiID = Convert.ToInt32(AracTipiKayıtCMB.SelectedValue);
            bool sarjliArac = (AracTipiKayıtCMB.SelectedIndex == 2 || AracTipiKayıtCMB.SelectedIndex == 3);

            int peronID = 0;
            string soketAdi = "";

            if (sarjliArac)
            {
                if (ParkYeriCMB.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen boş bir soket seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (SarjİstenmiyorRB.Checked)
                {
                    MessageBox.Show("AC veya DC şarj tipi seçmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                peronID = Convert.ToInt32(ParkYeriCMB.SelectedValue);
                soketAdi = ParkYeriCMB.Text;

                // Hibrit araçlar DC kullanamaz
                if (AracTipiKayıtCMB.SelectedIndex == 2 && (DCSarjRb.Checked || soketAdi.StartsWith("DC")))
                {
                    MessageBox.Show("Hibrit araçlar DC hızlı şarj kullanamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int mevcutSarj = 0;
            if (sarjliArac)
            {
                if (!int.TryParse(MevcutSarjTB.Text.Trim(), out mevcutSarj) || mevcutSarj < 0 || mevcutSarj >= 100)
                {
                    MessageBox.Show("Mevcut şarj 0 ile 99 arasında olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    // Seçili aracın saatlik tarifesini çek
                    MySqlDataAdapter daFiyat = new MySqlDataAdapter("SELECT SaatlikParkUcreti, SaatlikSarjUcreti FROM aractipleri WHERE AracTipiID=@id", baglanti);
                    daFiyat.SelectCommand.Parameters.AddWithValue("@id", aracTipiID);
                    DataTable dtFiyat = new DataTable();
                    daFiyat.Fill(dtFiyat);

                    double saatlikPark = Convert.ToDouble(dtFiyat.Rows[0]["SaatlikParkUcreti"]);
                    double saatlikSarj = Convert.ToDouble(dtFiyat.Rows[0]["SaatlikSarjUcreti"]);

                    double parkTutar = saat * saatlikPark;
                    double sarjTutar = 0;
                    int enSonSarj = 0;

                    if (sarjliArac)
                    {
                        // DC saatte %50, AC %20 doldurur
                        int artis = DCSarjRb.Checked ? 50 : 20;
                        enSonSarj = Convert.ToInt32(mevcutSarj + (saat * artis));

                        // DC şarjda %50 fiyat farkı uygula
                        double carpan = DCSarjRb.Checked ? 1.50 : 1.0;
                        sarjTutar = saat * saatlikSarj * carpan;

                        // %100'ü aşarsa soket işgal ücreti (+50 TL) ekle
                        if (enSonSarj > 100)
                        {
                            enSonSarj = 100;
                            sarjTutar += 50;
                            SarjSınırıAsıldıLbl.Text = "Şarj %100 sınırını aştı! (+50 TL)";
                            SarjSınırıAsıldıLbl.ForeColor = Color.Black;
                            SarjSınırıAsıldıLbl.Visible = true;
                            SarjSınırıAsıldıLbl.BringToFront();
                        }
                        else
                        {
                            SarjSınırıAsıldıLbl.Visible = false;
                        }
                    }
                    else
                    {
                        // Binek veya SUV kaydı yapıldığında önceki uyarıyı kapat
                        SarjSınırıAsıldıLbl.Visible = false;
                    }

                    // Ek hizmet ücretleri
                    double ekTutar = 0;
                    if (İcDısYıkamaCB.Checked) ekTutar += 700;
                    if (ValeCB.Checked) ekTutar += 500;
                    if (KabloKiralamaCB.Checked) ekTutar += 150;

                    double toplamTutar = parkTutar + sarjTutar + ekTutar;
                    OdenecekTutarLbl.Text = "Toplam Tutar: " + toplamTutar.ToString("N2") + " TL";

                    // Kayıttan önce soketin hala boş olduğunu doğrula
                    if (sarjliArac)
                    {
                        MySqlCommand cmdKontrol = new MySqlCommand("SELECT Durum FROM peronlar WHERE PeronID=@pid", baglanti);
                        cmdKontrol.Parameters.AddWithValue("@pid", peronID);
                        string durum = cmdKontrol.ExecuteScalar().ToString().Trim();

                        if (durum == "Dolu")
                        {
                            MessageBox.Show("Seçtiğiniz soket dolu, başka soket seçin.", "Soket Dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            ListeleriYukle();
                            return;
                        }
                    }

                    // İşlemi veritabanına kaydet
                    string insertSql = "INSERT INTO islemler (AracTipiID, PeronID, PersonelID, Plaka, Saat, EskiSarj, YeniSarj, Tutar) VALUES (@aracId, @peronId, @persId, @plaka, @saat, @eskiSarj, @yeniSarj, @tutar)";
                    MySqlCommand cmdEkle = new MySqlCommand(insertSql, baglanti);
                    cmdEkle.Parameters.AddWithValue("@aracId", aracTipiID);

                    if (sarjliArac)
                        cmdEkle.Parameters.AddWithValue("@peronId", peronID);
                    else
                        cmdEkle.Parameters.AddWithValue("@peronId", DBNull.Value);

                    cmdEkle.Parameters.AddWithValue("@persId", aktifPersonelID);
                    cmdEkle.Parameters.AddWithValue("@plaka", plaka);
                    cmdEkle.Parameters.AddWithValue("@saat", saat);
                    cmdEkle.Parameters.AddWithValue("@eskiSarj", mevcutSarj);
                    cmdEkle.Parameters.AddWithValue("@yeniSarj", enSonSarj);
                    cmdEkle.Parameters.AddWithValue("@tutar", toplamTutar);
                    cmdEkle.ExecuteNonQuery();

                    // Seçilen soketi dolu olarak işaretle
                    if (sarjliArac)
                    {
                        MySqlCommand cmdPeron = new MySqlCommand("UPDATE peronlar SET Durum='Dolu', Plaka=@plaka WHERE PeronID=@pid", baglanti);
                        cmdPeron.Parameters.AddWithValue("@plaka", plaka);
                        cmdPeron.Parameters.AddWithValue("@pid", peronID);
                        cmdPeron.ExecuteNonQuery();
                    }
                }

                SoketDurumlariniGuncelle();
                ListeleriYukle();
                MessageBox.Show("Kayıt tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AracCıkısSayfaBtn_Click(object sender, EventArgs e)
        {
            Araç_Çıkışı_ve_İşlem_Kayıtları frm = new Araç_Çıkışı_ve_İşlem_Kayıtları(aktifPersonelID, aktifPersonelAd);
            frm.Show();
            this.Hide();
        }

        private void GirisDonusBtn_Click(object sender, EventArgs e)
        {
            Kullanıcı_Girişi frm = new Kullanıcı_Girişi();
            frm.Show();
            this.Hide();
        }
    }
}