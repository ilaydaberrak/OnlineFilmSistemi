using OnlineFilmSistemi;

class Program
{
    static void Main(string[] args)
    {
        // Sistem oluştur
        Sistem sistem = new Sistem();

        // Filmleri ekle
        sistem.FilmEkle(new Film(1, "Inception", 50m, 5));
        sistem.FilmEkle(new Film(2, "Interstellar", 60m, 6));
        sistem.FilmEkle(new Film(3, "The Matrix", 40m, 4, false)); // mevcut değil

        // Kullanıcı oluştur (biri abone, biri normal)
        Kullanici abone = new Kullanici(1, "Ahmet", 100m, true);
        Kullanici normal = new Kullanici(2, "Ayşe", 80m);

        // Abonelik kredisi satın al
        abone.KrediSatınAl(10, 30m); // 10 kredi, 30₺

        // Film listesi
        sistem.FilmleriListele();

        Console.WriteLine();

        // Normal kullanıcı film satın alır
        sistem.FilmSatınAl(normal, 1);

        // Abone film kiralar
        sistem.FilmKirala(abone, 2);

        // Mevcut olmayan filmi talep et
        sistem.FilmTalepEt(normal, "Avatar 3");

        Console.WriteLine();
        Console.WriteLine($"Abone bakiye: {abone.Bakiye}₺ | kredi: {abone.Kredi}");
        Console.WriteLine($"Normal bakiye: {normal.Bakiye}₺ | kredi: {normal.Kredi}");
    }
}

