namespace OnlineFilmSistemi
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public decimal Bakiye { get; set; } // Para ile film satın almak için
        public int Kredi { get; set; } // Aboneler için kiralama kredisi
        public bool AboneMi { get; set; }

        public Kullanici(int id, string ad, decimal bakiye, bool aboneMi = false)
        {
            Id = id;
            Ad = ad;
            Bakiye = bakiye;
            AboneMi = aboneMi;
            Kredi = 0;
        }

        public void KrediSatınAl(int miktar, decimal fiyat)
        {
            if (Bakiye >= fiyat)
            {
                Bakiye -= fiyat;
                Kredi += miktar;
                Console.WriteLine($"{miktar} kredi satın alındı. Yeni kredi: {Kredi}");
            }
            else
            {
                Console.WriteLine("Yeterli bakiye yok!");
            }
        }
    }
}
