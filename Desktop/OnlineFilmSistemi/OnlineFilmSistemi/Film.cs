namespace OnlineFilmSistemi
{
    public class Film
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public int KrediBedeli { get; set; }
        public bool MevcutMu { get; set; }

        public Film(int id, string ad, decimal fiyat, int krediBedeli, bool mevcutMu = true)
        {
            Id = id;
            Ad = ad;
            Fiyat = fiyat;
            KrediBedeli = krediBedeli;
            MevcutMu = mevcutMu;
        }
    }
}