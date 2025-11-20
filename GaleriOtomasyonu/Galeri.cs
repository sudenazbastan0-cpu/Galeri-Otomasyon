using Microsoft.VisualBasic;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Formats.Asn1;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;


namespace GaleriOtomasyonu;

internal class Galeri
{
    public List<Araba> Arabalar = new List<Araba>();
    
    public int plakaBulAmac;
    
   
    public int toplamArabaSayisi
    {
        get
        {
            return this.Arabalar.Count;
        }
    }

    public int kiradakiArabaSayisi
    {
        get
        {
            int count = 0;
            foreach (Araba item in Arabalar)
            {
                if (item.Durum == "Kirada")
                {
                    count++;
                }
            }
            return count;
        }
    }
    public int bekleyenArabaSayisi
    {
        get
        {
            int count = 0;
            foreach (Araba item in Arabalar)
            {
                if (item.Durum == "Galeride")
                {
                    count++;
                }
            }
            return count;
        }
    }

    public int toplamArabaKiralamaSuresi
    {
        get
        {
            int toplam = 0;

            foreach (Araba item in Arabalar)
            {
                toplam += item.ToplamKiralanmaSuresi;
            }

            return toplam;
        }
    }

    public int toplamArabaKiralamaAdedi
    {
        get
        {
            int toplam = 0;
            foreach (Araba item in Arabalar)
            {
                toplam += item.KiralamaSayisi;
            }
            return toplam;
        }
    }
    public Araba ArabaKiraSureleri = new Araba();
    public int Ciro
    {
        get
        {
            int toplamCiro = 0;
            
            foreach (Araba item in Arabalar)
            {
                for(int i = 0; i < item.KiralamaSureleri.Count; i++)
                {
                    toplamCiro += item.KiralamaSureleri[i] * item.KiralamaBedeli;
                }
            }
            return toplamCiro;
        }
    }

    public bool PlakaFormatiGecerliMi(string plaka)
    {
        string pattern = @"^(\d{2})\s?[A-Z]{1,3}\s?\d{2,5}$";
        return Regex.IsMatch(plaka, pattern);
    }
   

    public Araba ArabaOzellik = new Araba();

    public string PlakaBul(int methodYon)
    {
        while (true)
        {
            if (methodYon == 1)
            {
                System.Console.Write("Kiralanacak arabanın plakası: ");
                string? plaka = Console.ReadLine()?.ToUpper().Trim() ?? "";

                if (plaka == "X")
                {
                    return "X";
                }

                if (!PlakaFormatiGecerliMi(plaka))
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }

                char[] karakterler = plaka.ToCharArray();
                Araba? temp = null;

                if (karakterler.Length == 7 || karakterler.Length == 8)
                {
                    foreach (Araba item in Arabalar)
                    {
                        if (item.Plaka == plaka)
                        {
                            temp = item;
                            break;
                        }
                    }

                    if (temp == null)
                    {
                        Console.WriteLine("Galeriye ait bu plakada bir araba yok.");
                        continue;
                    }

                    if (temp.Durum == "Kirada")
                    {
                        Console.WriteLine("Araba şu anda kirada. Farklı araba seçiniz.");
                        continue;
                    }

                    if (temp.Durum == "Galeride")
                    {
                        return temp.Plaka ?? "";
                    }
                }
                else
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }
            }
            else if (methodYon == 2)
            {
                System.Console.Write("Teslim alınacak arabanın plakası: ");
                string? plaka = Console.ReadLine()?.ToUpper().Trim() ?? "";

                if (plaka == "X")
                {
                    return "X";
                }

                if (!PlakaFormatiGecerliMi(plaka))
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }

                char[] karakterler = plaka.ToCharArray();
                Araba? temp = null;
                if (karakterler.Length == 7 || karakterler.Length == 8)
                {
                    foreach (Araba item in Arabalar)
                    {
                        if (item.Plaka == plaka)
                        {
                            temp = item;
                            break;
                        }
                    }

                    if (temp == null)
                    {
                        Console.WriteLine("Galeriye ait bu plakada bir araba yok.");
                        continue;
                    }

                    if (temp.Durum == "Galeride")
                    {
                        Console.WriteLine("Hatalı giriş yapıldı. Araba zaten galeride.");
                        continue;
                    }

                    if (temp.Durum == "Kirada")
                    {
                        return temp.Plaka ?? "";
                    }
                }
                else
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }
            }
            else if (methodYon == 3)
            {
                System.Console.Write("Kiralaması iptal edilecek arabanın plakası: ");
                string? plaka = Console.ReadLine()?.ToUpper().Trim() ?? "";

                if (plaka == "X")
                {
                    return "X";
                }

                if (!PlakaFormatiGecerliMi(plaka))
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }

                char[] karakterler = plaka.ToCharArray();
                Araba? temp = null;
                if (karakterler.Length == 7 || karakterler.Length == 8)
                {
                    foreach (Araba item in Arabalar)
                    {
                        if (item.Plaka == plaka)
                        {
                            temp = item;
                            break;
                        }
                    }

                    if (temp == null)
                    {
                        Console.WriteLine("Galeriye ait bu plakada bir araba yok.");
                        continue;
                    }

                    if (temp.Durum == "Galeride")
                    {
                        Console.WriteLine("Hatalı giriş yapıldı. Araba zaten galeride.");
                        continue;
                    }

                    if (temp.Durum == "Kirada")
                    {
                        return temp.Plaka ?? "";
                    }
                }
                else
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }
            }
            else if (methodYon == 4)
            {
                System.Console.Write("Plaka: ");
                string? plaka = Console.ReadLine()?.ToUpper().Trim() ?? "";

                if (plaka == "X")
                {
                    return "X";
                }

                if (!PlakaFormatiGecerliMi(plaka))
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }

                char[] karakterler = plaka.ToCharArray();
                Araba? temp = null;
                if (karakterler.Length == 7 || karakterler.Length == 8)
                {
                    foreach (Araba item in Arabalar)
                    {
                        if (item.Plaka == plaka)
                        {
                            temp = item;
                            break;
                        }
                    }

                    if (temp == null)
                    {
                        return plaka;
                    }

                    if (temp.Plaka == plaka)
                    {
                        Console.WriteLine("Aynı plakada araba mevcut. Girdiğiniz plakayı kontrol edin.");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }
            } 
            else if (methodYon == 5)
            {
                System.Console.Write("Silinecek arabanın plakası: ");
                string? plaka = Console.ReadLine()?.ToUpper().Trim() ?? "";

                if (plaka == "X")
                {
                    return "X";
                }

                if (!PlakaFormatiGecerliMi(plaka))
                {
                    Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                    continue;
                }

                char[] karakterler = plaka.ToCharArray();
                Araba? temp = null;

                if (karakterler.Length == 7 || karakterler.Length == 8)
                    {
                        foreach (Araba item in Arabalar)
                        {
                            if (item.Plaka == plaka)
                            {
                                temp = item;
                                break;
                            }
                        }

                        if (temp == null)
                        {
                            Console.WriteLine("Galeriye ait bu plakada bir araba yok.");
                            continue;
                        }

                        if (temp.Durum == "Kirada")
                        {
                            Console.WriteLine("Araba kirada olduğu için silme işlemi gerçekleştirilemedi.");
                            continue;
                        }

                        if (temp.Durum == "Galeride")
                        {
                            return plaka;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Bu şekilde plaka girişi yapamazsınız. Tekrar deneyin.");
                        continue;
                    }
                }      
            }
        }

    public void ArabaKirala()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Araba Kirala-");
        System.Console.WriteLine();
        plakaBulAmac = 1;
        string plaka = PlakaBul(plakaBulAmac);
        
        if (plaka == "X")
        {
            return;
        }

        while (true)
        {
            System.Console.Write("Kiralanma süresi: ");
            string? kSuresi = Console.ReadLine()?.ToUpper().Trim() ?? "";
            
            if (kSuresi == "X")
            {
                return;
            }

            bool deger = int.TryParse(kSuresi, out int sayi);

            if (deger)
            {
                System.Console.WriteLine(plaka + " plakalı araba " + kSuresi + " saatliğine kiralandı.");

                foreach (Araba item in Arabalar)
                {
                    if (item.Plaka == plaka)
                    {
                        item.Durum = "Kirada";
                        item.KiralamaSayisi++;
                        item.KiralamaSureleri.Add(sayi);
                    }
                }
                break;

            }
            else
            {
                System.Console.WriteLine("Giriş tanımlanamadı. Tekrar deneyin.");
                continue;
            }
        }


    }
    
    public void ArabaTeslimAl()
    {   
        System.Console.WriteLine("");
        System.Console.WriteLine("-Araba Teslim Al-");
        System.Console.WriteLine();
        plakaBulAmac = 2;
        string plaka = PlakaBul(plakaBulAmac);
        
        if (plaka == "X")
        {
            return;
        }
        
        System.Console.WriteLine();
        System.Console.WriteLine("Araba galeride beklemeye alındı.");
        foreach(Araba item in Arabalar)
        {
            if(item.Plaka == plaka)
            {
                item.Durum = "Galeride";
            }
        }

    }

    public void TumArabalariListele()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Tüm Arabalar-");
        System.Console.WriteLine();


        System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", "Plaka", "Marka", "K. Bedeli", "Araba Tipi", "K. Sayısı", "Durum"));
        System.Console.WriteLine(new string('-', 70));


        foreach (Araba item in Arabalar)
        {
            System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", item.Plaka, item.Marka, item.KiralamaBedeli, item.AracTipi, item.KiralamaSayisi, item.Durum));
        }
    }

    public void KiradakiArabalar()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Kiradaki Arabalar-");
        System.Console.WriteLine();

        System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", "Plaka", "Marka", "K. Bedeli", "Araba Tipi", "K. Sayısı", "Durum"));
        System.Console.WriteLine(new string('-', 70));


        foreach (Araba item in Arabalar)
        {   
            if(item.Durum == "Kirada")
            {
                System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", item.Plaka, item.Marka, item.KiralamaBedeli, item.AracTipi, item.KiralamaSayisi, item.Durum));
            }
            
        }
    }

    public void GaleridekiArabalar()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Galerideki Arabalar-");
        System.Console.WriteLine();

        System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", "Plaka", "Marka", "K. Bedeli", "Araba Tipi", "K. Sayısı", "Durum"));
        System.Console.WriteLine(new string('-', 70));


        foreach (Araba item in Arabalar)
        {
            if(item.Durum == "Galeride")
            {
                System.Console.WriteLine(string.Format("{0,-10} {1,-10} {2,-10} {3,-12} {4,-12} {5,-10}", item.Plaka, item.Marka, item.KiralamaBedeli, item.AracTipi, item.KiralamaSayisi, item.Durum));
            }
        }
    }

    public void KiralamaIptal()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Kiralama İptali-");
        System.Console.WriteLine();
        plakaBulAmac = 3;
        string plaka = PlakaBul(plakaBulAmac);
        
        if (plaka == "X")
        {
            return;
        }
        
        System.Console.WriteLine();
        System.Console.WriteLine("İptal gerçekleştirildi.");
        foreach (Araba item in Arabalar)
        {
            if (item.Plaka == plaka)
            {
                item.Durum = "Galeride";
                item.KiralamaSayisi--;
            }
        }
    }
    
    public void ArabaEkle()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("-Araba Ekle-");
        System.Console.WriteLine();
        plakaBulAmac = 4;
        string plaka = PlakaBul(plakaBulAmac);
        
        if (plaka == "X")
        {
            return;
        }
        
        Araba yeniAraba = new Araba();
        yeniAraba.Plaka = plaka;
        yeniAraba.Durum = "Galeride";
        yeniAraba.KiralamaSayisi = 0;
        

        while (true)
        {
            System.Console.Write("Marka: ");
            string? marka = Console.ReadLine()?.ToUpper().Trim() ?? "";
            
            if (marka == "X")
            {
                return;
            }

            bool deger = int.TryParse(marka, out int sayi);

            if (deger == false)
            {
                yeniAraba.Marka = marka;
                break;
            }
            else
            {
                System.Console.WriteLine("Giriş tanımlanamadı. Tekrar deneyin. ");
                continue;
            }
        }

        while (true)
        {
            System.Console.Write("Kiralama Bedeli: ");
            string? kBedeli = Console.ReadLine()?.ToUpper().Trim() ?? "";
            
            if (kBedeli == "X")
            {
                return;
            }

            bool deger = int.TryParse(kBedeli, out int sayi);

            if (deger)
            {
                yeniAraba.KiralamaBedeli = sayi;
                break;
            }
            else
            {
                System.Console.WriteLine("Giriş tanımlanamadı. Tekrar deneyin. ");
                continue;
            }
        }

        System.Console.WriteLine("Araba Tipi: ");
        System.Console.WriteLine("SUV için 1");
        System.Console.WriteLine("Hatchback için 2");
        System.Console.WriteLine("Sedan için 3");
        while (true)
        {
            System.Console.Write("Araba Tipi: ");
            string? aTipi = Console.ReadLine()?.ToUpper().Trim() ?? "";
            
            if (aTipi == "X")
            {
                return;
            }

            bool deger = int.TryParse(aTipi, out int sayi);

            if (deger)
            {
                if (sayi == 1 || sayi == 2 || sayi == 3)
                {
                    switch (sayi)
                    {
                        case 1:
                            System.Console.WriteLine();
                            System.Console.WriteLine("Araba başarılı bir şekilde eklendi.");
                            yeniAraba.AracTipi = "SUV";
                            break;
                        case 2:
                            System.Console.WriteLine();
                            System.Console.WriteLine("Araba başarılı bir şekilde eklendi.");
                            yeniAraba.AracTipi = "Hatchback";
                            break;
                        case 3:
                            System.Console.WriteLine();
                            System.Console.WriteLine("Araba başarılı bir şekilde eklendi.");
                            yeniAraba.AracTipi = "Sedan";
                            break;                       
                    }
                }
                else
                {
                    System.Console.WriteLine("Giriş tanımlanamadı. Tekrar deneyin. ");
                    continue;
                }
                break;
            }
            else
            {
                System.Console.WriteLine("Giriş tanımlanamadı. Tekrar deneyin. ");
                continue;
            }


        }
        Arabalar.Add(yeniAraba);
    }

    public void ArabaSil()
    {
        System.Console.WriteLine("");
        System.Console.WriteLine("-Araba Sil-");
        System.Console.WriteLine();
        plakaBulAmac = 5;
        string plaka = PlakaBul(plakaBulAmac);
        
        if (plaka == "X")
        {
            return;
        }
        
        System.Console.WriteLine();
        
        Araba? silinecekAraba = null;
        foreach(Araba item in Arabalar)
        {
            if(item.Plaka == plaka)
            {
                silinecekAraba = item;
                break;
            }
        }
        
        if(silinecekAraba != null)
        {
            Arabalar.Remove(silinecekAraba);
            System.Console.WriteLine("Araba silindi.");
        }
    }
    public void GaleriBilgiler()
    {   
        
        System.Console.WriteLine();
        System.Console.WriteLine("Toplam Araba Sayısı: " + toplamArabaSayisi);
        System.Console.WriteLine("Kiradaki Araba Sayısı: " + kiradakiArabaSayisi);
        System.Console.WriteLine("Bekleyen Araba Sayısı: " + bekleyenArabaSayisi);
        System.Console.WriteLine("Toplam araba kiralama süresi: " + toplamArabaKiralamaSuresi);
        System.Console.WriteLine("Toplam araba kiralama adedi: " + toplamArabaKiralamaAdedi);
        System.Console.WriteLine("Ciro: " + Ciro);
        
    }

    public void SahteVeri()
    {
        Araba a1 = new Araba();
        a1.Plaka = "48PV135";
        a1.Marka = "Citroen";
        a1.KiralamaBedeli = 2000;
        a1.AracTipi = "Sedan";
        a1.KiralamaSureleri = new List<int> { 20 };
        a1.KiralamaSayisi = 1;
        a1.Durum = "Kirada";
        Arabalar.Add(a1);

   
        Araba a2 = new Araba();
        a2.Plaka = "05ACE203";
        a2.Marka = "Honda";
        a2.KiralamaBedeli = 2400;
        a2.AracTipi = "Sedan";
        a2.KiralamaSayisi = 0;
        a2.Durum = "Kirada";
        Arabalar.Add(a2);

        Araba a3 = new Araba();
        a3.Plaka = "34TC256";
        a3.Marka = "Mercedes";
        a3.KiralamaBedeli = 4000;
        a3.AracTipi = "Hatchpack";
        a3.KiralamaSayisi = 0;
        a3.Durum = "Galeride";
        Arabalar.Add(a3);

        Araba a4 = new Araba();
        a4.Plaka = "05MVZ43";
        a4.Marka = "Hyundai";
        a4.KiralamaBedeli = 2200;
        a4.AracTipi = "Sedan";
        a4.KiralamaSayisi = 0;
        a4.Durum = "Galeride";
        Arabalar.Add(a4);

    }

}



