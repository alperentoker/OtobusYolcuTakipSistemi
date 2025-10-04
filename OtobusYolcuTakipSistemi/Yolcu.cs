namespace OtobusYolcuTakipSistemi;

public class Yolcu
{
    public string Ad { get; set; }
    public string Soyad { get; set; }
    public string KartNumarasi { get; set; }
    public string BinisDuragi { get; set; }
    public string InisDuragi { get; set; }

    public Yolcu(string ad, string soyad, string kartNumarasi, string binisDuragi, string inisDuragi)
    {
        Ad = ad;
        Soyad = soyad;
        KartNumarasi = kartNumarasi;
        BinisDuragi = binisDuragi;
        InisDuragi = inisDuragi;
    }
    
    public override string ToString()
    {
        return $"{Ad} {Soyad} ({KartNumarasi})";
    }
}