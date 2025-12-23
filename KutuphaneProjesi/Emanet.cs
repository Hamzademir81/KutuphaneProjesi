namespace KutuphaneProjesi
{
    public class Emanet : OrtakVeri
    {
        public string KitapId { get; set; }
        public string KitapAd { get; set; }
        public string UyeId { get; set; }
        public string UyeAd { get; set; }
        public bool IadeEdildi { get; set; } = false;
        public string Id { get; internal set; }
    }
}