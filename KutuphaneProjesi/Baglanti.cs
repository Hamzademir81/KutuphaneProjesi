using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp;

namespace KutuphaneProjesi
{
    public static class Baglanti
    {
        public static IFirebaseConfig config = new FirebaseConfig
        {
            AuthSecret = "9qd56owLZu5PozUldZanWz9FwmV2RE4b0fDkJMPb",
            BasePath = "https://kutuphaneotomasyonu-f73d9-default-rtdb.firebaseio.com/"
        };
        public static IFirebaseClient client = new FirebaseClient(config);
    }
}