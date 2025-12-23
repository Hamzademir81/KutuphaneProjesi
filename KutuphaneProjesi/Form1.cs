using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;

namespace KutuphaneProjesi
{
    public partial class Form1 : Form
    {
        // 1. DEĞİŞİKLİK BURADA:
        // Burada sadece değişkenleri tanımlıyoruz, içini doldurmuyoruz.
        // "new FirebaseConfig" kısmını buradan sildik.
        IFirebaseConfig config;
        IFirebaseClient client;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 2. DEĞİŞİKLİK BURADA:
            // Config ayarlarını ve bağlantıyı Form Yüklenirken (Load) yapıyoruz.
            // Böylece Tasarım ekranı açılırken hata vermez.
            config = new FirebaseConfig
            {
                AuthSecret = "9qd56owLZu5PozUldZanWz9FwmV2RE4b0fDkJMPb",
                BasePath = "https://kutuphaneotomasyonu-f73d9-default-rtdb.firebaseio.com/"
            };

            client = new FireSharp.FirebaseClient(config);

            if (client != null)
            {
                // Bağlantı başarılıysa uyarı vermesine gerek yok.
            }
            else
            {
                MessageBox.Show("Bağlantı Başarısız");
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtKullanici.Text == "admin" && txtSifre.Text == "1453")
            {
                FormAnaMenu frm = new FormAnaMenu();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Resim Yükleme Butonu
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation = openFileDialog1.FileName;
        }

        private void btnPolimorfizm_Click(object sender, EventArgs e)
        {
            // 1. Normal Kitap Nesnesi
            Kitap normalKitap = new Kitap();
            normalKitap.KitapAdi = "Çalıkuşu";

            // 2. Nadir Eser Nesnesi (Polymorphism burada!)
            Kitap ozelKitap = new NadirEser();
            ozelKitap.KitapAdi = "Nutuk (1927 Baskı)";

            int gecikme = 5; // 5 gün gecikmiş

            // Aynı metodu çağırıyoruz ama sonuçlar farklı çıkacak
            double ceza1 = normalKitap.GecikmeHesapla(gecikme);
            double ceza2 = ozelKitap.GecikmeHesapla(gecikme);

            MessageBox.Show(
                $"Kitap: {normalKitap.KitapAdi} -> Ceza: {ceza1} TL\n" +
                $"Kitap: {ozelKitap.KitapAdi} -> Ceza: {ceza2} TL\n\n" +
                "Polymorphism sayesinde aynı metot farklı sonuç üretti!",
                "Polymorphism Testi"
            );
        }

    }
}