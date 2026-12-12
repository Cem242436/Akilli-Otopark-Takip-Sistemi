using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Akıllı_Otopark
{
    public partial class Kullanıcı_Girişi : Form
    {
        string baglantiCumlesi = "Server=localhost;Database=otoparksarjdb;Uid=root;Pwd=admin;";

        public Kullanıcı_Girişi()
        {
            InitializeComponent();
        }

        private void Kullanıcı_Girişi_Load(object sender, EventArgs e)
        {
            TarifeleriGetir();
        }

        // Araç tiplerini ve ücretleri tabloya + combobox'a çek
        private void TarifeleriGetir()
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT AracTipiID, TipAdi, SaatlikParkUcreti, SaatlikSarjUcreti FROM aractipleri", baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    TipTarifeDGW.DataSource = dt;

                    AracTipiCMB.DataSource = dt;
                    AracTipiCMB.DisplayMember = "TipAdi";
                    AracTipiCMB.ValueMember = "AracTipiID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tarifeler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SifreGösterCB_CheckedChanged(object sender, EventArgs e)
        {
            if (SifreGösterCB.Checked)
            {
                SifreTB.UseSystemPasswordChar = false;
            }
            else
            {
                SifreTB.UseSystemPasswordChar = true;
            }
                
        }

        private void SifreUntmLLB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Şifre işlemleri için yöneticiniz ile iletişime geçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TarifeGuncelleBtn_Click(object sender, EventArgs e)
        {
            if (AracTipiCMB.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir araç tipi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ondalıklı girişlerde nokta/virgül hatasını önle
            double parkUcret, sarjUcret;
            if (!double.TryParse(ParkUcretiTB.Text.Replace(".", ","), out parkUcret) ||
                !double.TryParse(SarjUcretiTB.Text.Replace(".", ","), out sarjUcret))
            {
                MessageBox.Show("Ücret alanlarına geçerli sayı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (parkUcret < 0 || sarjUcret < 0)
            {
                MessageBox.Show("Ücretler negatif olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int aracTipiID = Convert.ToInt32(AracTipiCMB.SelectedValue);

                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "UPDATE aractipleri SET SaatlikParkUcreti=@park, SaatlikSarjUcreti=@sarj WHERE AracTipiID=@id";
                    MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@park", parkUcret);
                    komut.Parameters.AddWithValue("@sarj", sarjUcret);
                    komut.Parameters.AddWithValue("@id", aracTipiID);
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Tarife güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TarifeleriGetir(); // Tabloyu yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GirisYapBtn_Click(object sender, EventArgs e)
        {
            if (KullaniciAdiTB.Text.Trim() == "" || SifreTB.Text.Trim() == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiCumlesi))
                {
                    string sorgu = "SELECT PersonelID, AdSoyad FROM personeller WHERE KullaniciAdi=@kadi AND Sifre=@sifre";
                    MySqlDataAdapter da = new MySqlDataAdapter(sorgu, baglanti);
                    da.SelectCommand.Parameters.AddWithValue("@kadi", KullaniciAdiTB.Text.Trim());
                    da.SelectCommand.Parameters.AddWithValue("@sifre", SifreTB.Text.Trim());

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Giriş yapan personelin bilgilerini diğer forma gönder
                        int personelID = Convert.ToInt32(dt.Rows[0]["PersonelID"]);
                        string personelAd = dt.Rows[0]["AdSoyad"].ToString();

                        Araç_Girişi_ve_Ücret_Hesaplama frm = new Araç_Girişi_ve_Ücret_Hesaplama(personelID, personelAd);
                        frm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}