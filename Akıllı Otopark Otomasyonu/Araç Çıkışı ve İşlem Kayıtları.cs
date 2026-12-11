using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Akıllı_Otopark
{
    public partial class Araç_Çıkışı_ve_İşlem_Kayıtları : Form
    {
        string baglantiCumlesi = "Server=localhost;Database=otoparksarjdb;Uid=root;Pwd=admin;";
        int aktifPersonelID = 1;
        string aktifPersonelAd = "";

        public Araç_Çıkışı_ve_İşlem_Kayıtları(int personelID = 1, string personelAd = "")
        {
            InitializeComponent();
            aktifPersonelID = personelID;
            aktifPersonelAd = personelAd;
        }

        private void Araç_Çıkışı_ve_İşlem_Kayıtları_Load(object sender, EventArgs e)
        {
            VerileriGetir();
        }

        // İşlem geçmişini ve dolu soketleri listele
        private void VerileriGetir()
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    MySqlDataAdapter daKayitlar = new MySqlDataAdapter("SELECT * FROM islemler ORDER BY IslemID DESC", baglanti);
                    DataTable dtKayitlar = new DataTable();
                    daKayitlar.Fill(dtKayitlar);
                    TumKayıtlarDGW.DataSource = dtKayitlar;

                    MySqlDataAdapter daDolu = new MySqlDataAdapter("SELECT PeronID, CONCAT(PeronAdi, ' (', Plaka, ')') AS GorunenAd FROM peronlar WHERE Durum='Dolu'", baglanti);
                    DataTable dtDolu = new DataTable();
                    daDolu.Fill(dtDolu);

                    SoketSecCMB.DataSource = dtDolu;
                    SoketSecCMB.DisplayMember = "GorunenAd";
                    SoketSecCMB.ValueMember = "PeronID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SoketBosaltBtn_Click(object sender, EventArgs e)
        {
            if (SoketSecCMB.SelectedValue == null)
            {
                MessageBox.Show("Boşaltılacak soket yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int peronID = Convert.ToInt32(SoketSecCMB.SelectedValue);
            string notMetni = CikisNotuTB.Text.Trim() == "" ? "Çıkış yapıldı" : CikisNotuTB.Text.Trim();

            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    // İlgili soketteki son işleme çıkış notu ekle
                    string notSql = "UPDATE islemler SET CikisNotu=@not WHERE PeronID=@pid ORDER BY IslemID DESC LIMIT 1";
                    MySqlCommand cmdNot = new MySqlCommand(notSql, baglanti);
                    cmdNot.Parameters.AddWithValue("@not", notMetni);
                    cmdNot.Parameters.AddWithValue("@pid", peronID);
                    cmdNot.ExecuteNonQuery();

                    // Soketi tekrar boşa çıkar
                    string bosaltSql = "UPDATE peronlar SET Durum='Boş', Plaka='' WHERE PeronID=@pid";
                    MySqlCommand cmdBosalt = new MySqlCommand(bosaltSql, baglanti);
                    cmdBosalt.Parameters.AddWithValue("@pid", peronID);
                    cmdBosalt.ExecuteNonQuery();
                }

                MessageBox.Show("Soket boşaltıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CikisNotuTB.Clear();
                VerileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KayitSilBtn_Click(object sender, EventArgs e)
        {
            if (TumKayıtlarDGW.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int islemID = Convert.ToInt32(TumKayıtlarDGW.CurrentRow.Cells["IslemID"].Value);
            string plaka = TumKayıtlarDGW.CurrentRow.Cells["Plaka"].Value.ToString();

            DialogResult onay = MessageBox.Show(plaka + " plakalı kaydı silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    // Kayıt bir sokete bağlıysa önce soket ID'sini al
                    MySqlCommand cmdBul = new MySqlCommand("SELECT PeronID FROM islemler WHERE IslemID=@id", baglanti);
                    cmdBul.Parameters.AddWithValue("@id", islemID);
                    object peronObj = cmdBul.ExecuteScalar();

                    MySqlCommand cmdSil = new MySqlCommand("DELETE FROM islemler WHERE IslemID=@id", baglanti);
                    cmdSil.Parameters.AddWithValue("@id", islemID);
                    cmdSil.ExecuteNonQuery();

                    // Bağlı soket varsa dolu kalmasın diye boşa çek
                    if (peronObj != null && peronObj != DBNull.Value)
                    {
                        MySqlCommand cmdPeron = new MySqlCommand("UPDATE peronlar SET Durum='Boş', Plaka='' WHERE PeronID=@pid", baglanti);
                        cmdPeron.Parameters.AddWithValue("@pid", Convert.ToInt32(peronObj));
                        cmdPeron.ExecuteNonQuery();
                    }
                }

                VerileriGetir();
                MessageBox.Show("Kayıt silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AracGirisDonusBtn_Click(object sender, EventArgs e)
        {
            Araç_Girişi_ve_Ücret_Hesaplama frm = new Araç_Girişi_ve_Ücret_Hesaplama(aktifPersonelID, aktifPersonelAd);
            frm.Show();
            this.Hide();
        }

        private void GirisDonusBtn2_Click(object sender, EventArgs e)
        {
            Kullanıcı_Girişi frm = new Kullanıcı_Girişi();
            frm.Show();
            this.Hide();
        }
    }
}