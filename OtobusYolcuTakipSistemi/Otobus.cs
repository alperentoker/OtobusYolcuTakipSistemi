namespace OtobusYolcuTakipSistemi;

public class Otobus
{
    private const int Kapasite = 50;
    private LinkedList<Yolcu> _yolcuListesi;
    private LinkedList<Yolcu> _beklemeListesi;

    public Otobus()
    {
        _yolcuListesi = new LinkedList<Yolcu>();
        _beklemeListesi = new LinkedList<Yolcu>();
        Console.WriteLine("50 kişi kapasiteli otobüs sefe başladı. ");
    }
    
    public void BinisYap(Yolcu yolcu)
    {
        Console.WriteLine($"-> {yolcu} otobüse binmek istiyor.");
        if (_yolcuListesi.Count < Kapasite)
        {
            _yolcuListesi.AddLast(yolcu);
            Console.WriteLine($"-> {yolcu} otobüse bindi. Mevcut yolcu sayısı: {_yolcuListesi.Count}");
            
        }
        else
        {
            _beklemeListesi.AddLast(yolcu);
            Console.WriteLine($"! Otobüs dolu! {yolcu} bekleme listesine eklendi. Bekleyen sayısı: {_beklemeListesi.Count}");
        }
    }

    public void InisYap(Yolcu yolcu)
    {
        Console.WriteLine($"<- {yolcu} otobüsten inmek istiyor.");
        
        bool indiMi = _yolcuListesi.Remove(yolcu);
        if (indiMi)
        {
            Console.WriteLine($"- {yolcu} otobüsten indi. Mevcut yolcu sayısı: {_yolcuListesi.Count}");
            if (_beklemeListesi.Count > 0)
            {
                Console.WriteLine("! Bekleme listesinden yolcu alınıyor...");
                if (_beklemeListesi.First != null)
                {
                    Yolcu siradakiYolcu = _beklemeListesi.First.Value;
                    _beklemeListesi.RemoveFirst();
                    BinisYap(siradakiYolcu);
                }
            }
        }
        else
        {
            Console.WriteLine($"HATA: {yolcu} otobüste bulunamadı!");
        }
    }
    public void DurumuGoster()
    {
        Console.WriteLine($"\n--- Otobüs Durumu ---");
        Console.WriteLine($"Mevcut Yolcu Sayısı: {_yolcuListesi.Count}/{Kapasite}");
        Console.WriteLine("Yolcular:");
        if (_yolcuListesi.Any())
        {
            foreach (var yolcu in _yolcuListesi)
            {
                Console.WriteLine($" - {yolcu} (İniş: {yolcu.InisDuragi})");
            }
        }
        else
        {
             Console.WriteLine("  (Otobüs Boş)");
        }
        
        Console.WriteLine($"Bekleme Listesi: {_beklemeListesi.Count}");
        if (_beklemeListesi.Any())
        {
            foreach (var bekleyen in _beklemeListesi)
            {
                Console.WriteLine($" - {bekleyen}");
            }
        }
        Console.WriteLine("---------------------\n");
    }
    
    public List<Yolcu> InecekYolculariBul(string durakAdi)
    {
        return _yolcuListesi.Where(y => y.InisDuragi.Trim().Equals(durakAdi.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    }
}