using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace KutuphaneProjesi
{
    public partial class FormKitap : Form
    {
        public FormKitap()
        {
            InitializeComponent();
        }

        // KAYDETME İŞLEMİ
        private async void btnKaydet_Click(object sender, EventArgs e)
            
        {
            // ID oluşturma işlemini burada garantiye alıyoruz
            string yeniId = Guid.NewGuid().ToString();

            Kitap k = new Kitap
            {
                Id = yeniId, // ID'yi burada atıyoruz ki Firebase'deki Key ile nesne içindeki ID aynı olsun
                Ad = txtAd.Text,
                Yazar = txtYazar.Text,
                Sayfa = txtSayfa.Text
            };

            // SetAsync kullanırken ID'yi path olarak veriyoruz
            await Baglanti.client.SetAsync("Kitaplar/" + k.Id, k);

            MessageBox.Show("Kitap Başarıyla Kaydedildi");

            // Kayıttan sonra textboxları temizlemek iyi bir pratiktir
            txtAd.Clear();
            txtYazar.Clear();
            txtSayfa.Clear();
        }

        // LİSTELEME İŞLEMİ
        private async void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                var res = await Baglanti.client.GetAsync("Kitaplar");

                // Firebase boşsa "null" stringi dönebilir, kontrol edelim
                if (res.Body != "null" && res.Body != null)
                {
                    // Dictionary olarak deserialize ediyoruz (Key: string, Value: Kitap)
                    var dic = JsonConvert.DeserializeObject<Dictionary<string, Kitap>>(res.Body);

                    if (dic != null)
                    {
                        List<Kitap> liste = new List<Kitap>();

                        foreach (var item in dic)
                        {
                            // Firebase'den gelen key ile nesne içindeki ID'yi eşitlemek (opsiyonel ama güvenli)
                            var kitap = item.Value;
                            kitap.Id = item.Key;
                            liste.Add(kitap);
                        }

                        gridKitap.DataSource = liste;
                    }
                    else
                    {
                        MessageBox.Show("Veri formatı uyuşmazlığı.");
                    }
                }
                else
                {
                    // Veritabanı boşsa grid'i temizle
                    gridKitap.DataSource = null;
                    MessageBox.Show("Listelenecek kitap bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }
    }
}