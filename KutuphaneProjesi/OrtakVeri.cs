using System;

namespace KutuphaneProjesi
{
    // Başına 'abstract' ekledik.
    // ARTIK KURAL ŞU: "OrtakVeri"den doğrudan nesne üretilemez, 
    // sadece Kitap gibi sınıflar ona mirasçı olabilir.
    public abstract class OrtakVeri
    {
        public string ID { get; set; }
        public DateTime KayitTarihi { get; set; }
    }
}