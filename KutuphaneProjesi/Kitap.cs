namespace KutuphaneProjesi
{
    public class Kitap : OrtakVeri // Miras Alma
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string Sayfa { get; set; }
        public bool StokVar { get; set; } = true;
        public string Id { get; internal set; }
        public object KitapAdi { get; internal set; }

        public virtual double GecikmeHesapla(int gunSayisi)
        {
            // Normal kitaplar için günlük 1 TL ceza
            return gunSayisi * 1.0;
        }
    }
    }
