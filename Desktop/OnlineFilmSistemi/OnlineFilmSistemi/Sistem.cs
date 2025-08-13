namespace OnlineFilmSistemi
{
    public class Sistem
    {
        public List<Film> Filmler { get; set; } = new List<Film>();

        public void FilmEkle(Film film)
        {
            Filmler.Add(film);
        }

        public void FilmleriListele()
        {
            Console.WriteLine("=== Film Listesi ===");
            foreach (var film in Filmler)
            {
                Console.WriteLine($"{film.Id} - {film.Ad} | Fiyat: {film.Fiyat}₺ | Kredi: {film.KrediBedeli} | {(film.MevcutMu ? "Mevcut" : "Mevcut Değil")}");
            }
        }

        public void FilmSatınAl(Kullanici kullanici, int filmId)
        {
            var film = Filmler.FirstOrDefault(f => f.Id == filmId);
            if (film == null)
            {
                Console.WriteLine("Film bulunamadı.");
                return;
            }

            if (!film.MevcutMu)
            {
                Console.WriteLine("Film mevcut değil, talep edebilirsiniz.");
                return;
            }

            if (kullanici.Bakiye >= film.Fiyat)
            {
                kullanici.Bakiye -= film.Fiyat;
                Console.WriteLine($"{kullanici.Ad}, '{film.Ad}' filmini satın aldı.");
            }
            else
            {
                Console.WriteLine("Yeterli bakiye yok!");
            }
        }

        public void FilmKirala(Kullanici kullanici, int filmId)
        {
            var film = Filmler.FirstOrDefault(f => f.Id == filmId);
            if (film == null)
            {
                Console.WriteLine("Film bulunamadı.");
                return;
            }

            if (!film.MevcutMu)
            {
                Console.WriteLine("Film mevcut değil, talep edebilirsiniz.");
                return;
            }

            if (!kullanici.AboneMi)
            {
                Console.WriteLine("Sadece aboneler film kiralayabilir.");
                return;
            }

            if (kullanici.Kredi >= film.KrediBedeli)
            {
                kullanici.Kredi -= film.KrediBedeli;
                Console.WriteLine($"{kullanici.Ad}, '{film.Ad}' filmini kiraladı.");
            }
            else
            {
                Console.WriteLine("Yeterli kredi yok!");
            }
        }

        public void FilmTalepEt(Kullanici kullanici, string filmAdi)
        {
            Console.WriteLine($"{kullanici.Ad}, '{filmAdi}' filmini talep etti.");
        }
    }
}
