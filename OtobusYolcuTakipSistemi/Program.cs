namespace OtobusYolcuTakipSistemi;

class Program
{
    static void Main()
    {
        Console.WriteLine("****** Şehir İçi Otobüs Simülasyonu Başladı ******\n");
        Otobus otobus = new Otobus();
        var duraklar = new List<string> { "Universite", "Carsi", "Terminal", "Hastane", "Son Durak" };
        var tumYolcular = new List<Yolcu>
        {
            new Yolcu("Elif", "Yilmaz", "K201", "Universite", "Carsi"),
            new Yolcu("Ahmet", "Cakar", "K202", "Universite", "Terminal"),
            new Yolcu("Merve", "Demir", "K203", "Universite", "Hastane"),
            new Yolcu("Mustafa", "Sahin", "K204", "Universite", "Son Durak"),
            new Yolcu("Zeynep", "Celik", "K205", "Universite", "Terminal"),
            new Yolcu("Ali", "Ozturk", "K206", "Universite", "Hastane"),
            new Yolcu("Ayse", "Aydin", "K207", "Universite", "Son Durak"),
            new Yolcu("Hasan", "Yildiz", "K208", "Universite", "Carsi"),
            new Yolcu("Fatma", "Dogan", "K209", "Universite", "Terminal"),
            new Yolcu("Emre", "Arslan", "K210", "Universite", "Hastane"),
            new Yolcu("Selin", "Kilic", "K211", "Universite", "Son Durak"),
            new Yolcu("Ismail", "Koc", "K212", "Universite", "Terminal"),
            new Yolcu("Yasemin", "Kurt", "K213", "Universite", "Hastane"),
            new Yolcu("Burak", "Ozdemir", "K214", "Universite", "Son Durak"),
            new Yolcu("Ebru", "Polat", "K215", "Universite", "Carsi"),
            new Yolcu("Furkan", "Aksoy", "K216", "Universite", "Terminal"),
            new Yolcu("Gamze", "Baris", "K217", "Universite", "Hastane"),
            new Yolcu("Hakan", "Cetin", "K218", "Universite", "Son Durak"),
            new Yolcu("Irem", "Das", "K219", "Universite", "Terminal"),
            new Yolcu("Kemal", "Can", "K220", "Universite", "Hastane"),
            new Yolcu("Leyla", "Korkmaz", "K221", "Universite", "Son Durak"),
            new Yolcu("Murat", "Sari", "K222", "Universite", "Carsi"),
            new Yolcu("Nese", "Tekin", "K223", "Universite", "Terminal"),
            new Yolcu("Okan", "Uysal", "K224", "Universite", "Hastane"),
            new Yolcu("Pelin", "Vural", "K225", "Universite", "Son Durak"),
            new Yolcu("Riza", "Yavuz", "K226", "Universite", "Terminal"),
            new Yolcu("Seda", "Zorlu", "K227", "Universite", "Hastane"),
            new Yolcu("Tarkan", "Ucar", "K228", "Universite", "Son Durak"),
            new Yolcu("Vildan", "Ates", "K229", "Universite", "Terminal"),
            new Yolcu("Yusuf", "Bilgin", "K230", "Universite", "Hastane"),
            new Yolcu("Zehra", "Erol", "K231", "Universite", "Son Durak"),
            new Yolcu("Adem", "Gunes", "K232", "Universite", "Carsi"),
            new Yolcu("Beren", "Su", "K233", "Universite", "Terminal"),
            new Yolcu("Cem", "Deniz", "K234", "Universite", "Hastane"),
            new Yolcu("Derya", "Gezgin", "K235", "Universite", "Son Durak"),
            new Yolcu("Efe", "Karaca", "K301", "Carsi", "Terminal"),
            new Yolcu("Fidan", "Uzun", "K302", "Carsi", "Hastane"),
            new Yolcu("Gokhan", "Aslan", "K303", "Carsi", "Son Durak"),
            new Yolcu("Hale", "Jale", "K304", "Carsi", "Terminal"),
            new Yolcu("Ilker", "Ince", "K305", "Carsi", "Hastane"),
            new Yolcu("Jale", "Soylu", "K306", "Carsi", "Son Durak"),
            new Yolcu("Kazim", "Kartal", "K307", "Carsi", "Terminal"),
            new Yolcu("Leman", "Cakir", "K308", "Carsi", "Hastane"),
            new Yolcu("Metehan", "Ozer", "K309", "Carsi", "Son Durak"),
            new Yolcu("Nalan", "Peker", "K310", "Carsi", "Terminal"),
            new Yolcu("Ozan", "Tufan", "K311", "Carsi", "Hastane"),
            new Yolcu("Pinar", "Duman", "K312", "Carsi", "Son Durak"),
            new Yolcu("Recep", "Sancak", "K313", "Carsi", "Terminal"),
            new Yolcu("Sule", "Yener", "K314", "Carsi", "Hastane"),
            new Yolcu("Tolga", "Tunc", "K315", "Carsi", "Son Durak"),
            new Yolcu("Ufuk", "Beyaz", "K316", "Carsi", "Terminal"),
            new Yolcu("Volkan", "Yesil", "K317", "Carsi", "Hastane"),
            new Yolcu("Yagmur", "Mavi", "K318", "Carsi", "Son Durak"),
            new Yolcu("Zafer", "Siyah", "K319", "Carsi", "Terminal"),
            new Yolcu("Asli", "Guler", "K320", "Carsi", "Hastane"),
            new Yolcu("Bade", "Ipek", "K321", "Carsi", "Son Durak"),
            new Yolcu("Cihan", "Akin", "K322", "Carsi", "Terminal"),
            new Yolcu("Didem", "Sanli", "K323", "Carsi", "Hastane"),
            new Yolcu("Erman", "Kisa", "K324", "Carsi", "Son Durak"),
            new Yolcu("Fusun", "Ege", "K325", "Carsi", "Terminal"),
            new Yolcu("Gaye", "Mutlu", "K401", "Terminal", "Hastane"),
            new Yolcu("Hulusi", "Kentmen", "K402", "Terminal", "Son Durak"),
            new Yolcu("Iffet", "Gozlugil", "K403", "Terminal", "Hastane"),
            new Yolcu("Jeyan", "Tözüm", "K404", "Terminal", "Son Durak"),
            new Yolcu("Kerem", "Alisik", "K405", "Terminal", "Hastane"),
        };
        

        otobus.DurumuGoster();

        foreach (var durak in duraklar)
        {
            Console.WriteLine($"\n<<<<< OTOBÜS {durak.ToUpper()} DURAĞINA GELDİ >>>>>\n");

            List<Yolcu> inecekler = otobus.InecekYolculariBul(durak);
            if (inecekler.Count == 0)
            {
                Console.WriteLine("Bu durakta inecek yolcu yok.");
            }
            else
            {
                foreach (var yolcu in inecekler.ToList())
                {
                    otobus.InisYap(yolcu);
                }
            }
            Console.WriteLine(); 
            var binecekler = tumYolcular.Where(y => y.BinisDuragi.Trim().Equals(durak.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            
            if (binecekler.Count == 0)
            {
                Console.WriteLine("Bu durakta binecek yolcu yok.");
            }
            else
            {
                foreach (var yolcu in binecekler)
                {
                    otobus.BinisYap(yolcu);
                }
            }

            otobus.DurumuGoster();
            Console.WriteLine("--------------------------------------------------");
        }

        Console.WriteLine("\n****** Simülasyon Tamamlandı ******");
    }
}