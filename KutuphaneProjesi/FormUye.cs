using FireSharp.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace KutuphaneProjesi
{
    public partial class FormUye : Form
    {
        public FormUye()
        {
            InitializeComponent();
        }

        private async void btnUyeKaydet_Click(object sender, EventArgs e)
        {
            // Önce ID oluşturuyoruz
            string id = Guid.NewGuid().ToString();

            Uye u = new Uye
            {
                Id = id,  // ID'yi burada atıyoruz
                AdSoyad = txtAdSoyad.Text,
                Tel = txtTel.Text
            };

            // 'client' yerine 'Baglanti.client' kullanıyoruz
            await Baglanti.client.SetAsync("Uyeler/" + u.Id, u);
            MessageBox.Show("Üye Kaydedildi");

            // Temizlik
            txtAdSoyad.Clear();
            txtTel.Clear();
        }

        private async void btnUyeListele_Click_1(object sender, EventArgs e)
        {
            try
            {
                // DÜZELTME 1: client -> Baglanti.client
                FirebaseResponse response = await Baglanti.client.GetAsync("Uyeler");

                // Firebase "null" stringi veya null değeri dönebilir, kontrol edelim
                if (response.Body == "null" || response.Body == null)
                {
                    MessageBox.Show("Kayıtlı üye bulunamadı.");
                    gridUye.DataSource = null; // Tabloyu temizle
                    return;
                }

                // DÜZELTME 2: JSON verisini Dictionary'ye çeviriyoruz
                Dictionary<string, Uye> result = response.ResultAs<Dictionary<string, Uye>>();

                if (result != null)
                {
                    List<Uye> uyeListesi = new List<Uye>();

                    foreach (var item in result)
                    {
                        Uye uye = item.Value;
                        // DÜZELTME 3: Key'i (ID'yi) nesneye geri yüklüyoruz. 
                        // Uye sınıfınızda property adının 'Id' olduğunu varsayıyorum.
                        uye.Id = item.Key;

                        uyeListesi.Add(uye);
                    }

                    gridUye.DataSource = uyeListesi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        } // Metot sonu
    } // Class sonu
} // Namespace sonu



