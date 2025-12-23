using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace KutuphaneProjesi
{
    public partial class FormEmanet : Form
    {
        public FormEmanet() { InitializeComponent(); }

        // Form Yüklenirken (Load)
        private async void FormEmanet_Load(object sender, EventArgs e)
        {
            // Üyeleri Getir
            var r1 = await Baglanti.client.GetAsync("Uyeler");
            if (r1.Body != "null")
            {
                var d1 = JsonConvert.DeserializeObject<Dictionary<string, Uye>>(r1.Body);
                List<Uye> l1 = new List<Uye>();
                foreach (var item in d1) l1.Add(item.Value);
                cmbUye.DataSource = l1;
                cmbUye.DisplayMember = "AdSoyad";
                cmbUye.ValueMember = "Id";
            }

            // Kitapları Getir
            var r2 = await Baglanti.client.GetAsync("Kitaplar");
            if (r2.Body != "null")
            {
                var d2 = JsonConvert.DeserializeObject<Dictionary<string, Kitap>>(r2.Body);
                List<Kitap> l2 = new List<Kitap>();
                foreach (var item in d2) l2.Add(item.Value);
                cmbKitap.DataSource = l2;
                cmbKitap.DisplayMember = "Ad";
                cmbKitap.ValueMember = "Id";
            }
            Listele();
        }

        // EMANET VER
        private async void btnVer_Click(object sender, EventArgs e)
        {
            Kitap secilenKitap = (Kitap)cmbKitap.SelectedItem;
            Uye secilenUye = (Uye)cmbUye.SelectedItem;

            if (secilenKitap == null || secilenUye == null) { MessageBox.Show("Seçim yapın!"); return; }
            if (secilenKitap.StokVar == false) { MessageBox.Show("Bu kitap başkasında!"); return; }

            Emanet em = new Emanet
            {
                KitapId = secilenKitap.Id,
                KitapAd = secilenKitap.Ad,
                UyeId = secilenUye.Id,
                UyeAd = secilenUye.AdSoyad
            };

            await Baglanti.client.SetAsync("Emanetler/" + em.Id, em);

            // Stok güncelle
            secilenKitap.StokVar = false;
            await Baglanti.client.UpdateAsync("Kitaplar/" + secilenKitap.Id, secilenKitap);

            MessageBox.Show("Emanet Verildi");
            Listele();
        }

        // İADE AL
        private async void btnAl_Click(object sender, EventArgs e)
        {
            if (gridEmanet.CurrentRow == null) return;
            Emanet secilen = (Emanet)gridEmanet.CurrentRow.DataBoundItem;

            if (secilen.IadeEdildi) { MessageBox.Show("Zaten iade edilmiş!"); return; }

            // Emaneti kapat
            secilen.IadeEdildi = true;
            await Baglanti.client.UpdateAsync("Emanetler/" + secilen.Id, secilen);

            // Kitap stoğunu geri aç
            var r = await Baglanti.client.GetAsync("Kitaplar/" + secilen.KitapId);
            if (r.Body != "null")
            {
                Kitap k = r.ResultAs<Kitap>();
                k.StokVar = true;
                await Baglanti.client.UpdateAsync("Kitaplar/" + k.Id, k);
            }

            MessageBox.Show("İade Alındı");
            Listele();
        }

        private async void Listele()
        {
            var r = await Baglanti.client.GetAsync("Emanetler");
            if (r.Body != "null")
            {
                var d = JsonConvert.DeserializeObject<Dictionary<string, Emanet>>(r.Body);
                List<Emanet> l = new List<Emanet>();
                foreach (var i in d) l.Add(i.Value);
                gridEmanet.DataSource = l;
            }
        }
    }
}