using System;

namespace KutuphaneProjesi
{
    // Kitap sınıfından miras alıyor
    public class NadirEser : Kitap
    {
        // Kitap sınıfındaki metodu "Eziyoruz" (Override)
        public override double GecikmeHesapla(int gunSayisi)
        {
            // Nadir eserlerin cezası günlük 10 TL olsun (Polymorphism farkı)
            return gunSayisi * 10.0;
        }
    }
}