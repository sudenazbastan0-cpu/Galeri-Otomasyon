using System.ComponentModel.Design;
namespace GaleriOtomasyonu;

class Program
{
    static Galeri OtoGaleri = new Galeri();
    static void Main(string[] args)
    {

        OtoGaleri.SahteVeri();
        App();

    }

    static void App()
    {
        Menu();

        while (true)

        {
            switch (SecimAl())
            {
                case "1":
                case "K":
                    OtoGaleri.ArabaKirala();
                    break;
                case "2":
                case "T":
                    OtoGaleri.ArabaTeslimAl();
                    break;
                case "3":
                case "R":
                    OtoGaleri.KiradakiArabalar();
                    break;
                case "4":
                case "M":
                    OtoGaleri.GaleridekiArabalar();
                    break;
                case "5":
                case "A":
                    OtoGaleri.TumArabalariListele();
                    break;
                case "6":
                case "I":
                    OtoGaleri.KiralamaIptal();
                    break;
                case "7":
                case "Y":
                    OtoGaleri.ArabaEkle();
                    break;
                case "8":
                case "S":
                    OtoGaleri.ArabaSil();
                    break;
                case "9":
                case "G":
                    OtoGaleri.GaleriBilgiler();
                    break;
                default:
                    break;

            }
        }

        static void Menu()
        {
            System.Console.WriteLine("Galeri Otomasyon");
            System.Console.WriteLine("1- Araba Kirala (K)");
            System.Console.WriteLine("2- Araba Teslim Al (T)");
            System.Console.WriteLine("3- Kiradaki Arabaları Listele (R)");
            System.Console.WriteLine("4- Galerideki Arabaları Listele (M)");
            System.Console.WriteLine("5- Tüm Arabaları Listele (A)");
            System.Console.WriteLine("6- Kiralama İptali (I)");
            System.Console.WriteLine("7- Araba Ekle (Y)");
            System.Console.WriteLine("8- Araba Sil (S)");
            System.Console.WriteLine("9- Bilgileri Göster (G)"); 
        }


        static string SecimAl()
        {
            String karakter = "123456789KTRMAIYSG";
            int sayac = 0;



            while (true)
            {
                sayac++;
                int sayi;
                System.Console.WriteLine();
                Console.Write("Seçiminiz:");
                
                string? giris = Console.ReadLine()?.ToUpper().Trim() ?? "";
                bool deger = int.TryParse(giris, out sayi);

                if (deger)
                {
                    if (karakter.Contains(giris))
                        return giris;

                }
                else
                {
                    if (giris.Length == 1 && karakter.Contains(giris))
                        return giris;

                }

                if (sayac == 10)
                {
                    Console.WriteLine("Üzgünüm, sizi anlayamıyorum. Program sonlandırılıyor...");
                    Environment.Exit(0);
                }

                Console.WriteLine("Hatalı iişlem gerçekleştirildi. Tekrar deneyin.");
                
            }

        }

        


    }


}

 
















