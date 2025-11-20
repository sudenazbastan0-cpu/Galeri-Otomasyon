using System.ComponentModel.Design;

namespace GaleriOtomasyonu;

internal class Araba
{
    public string? Plaka { get; set; }
    public string? Marka { get; set; }
    public int KiralamaBedeli { get; set; }
    public string? AracTipi { get; set; }
    public int KiralamaSayisi{ get; set; }
    public string? Durum { get; set; }

    public List<int> KiralamaSureleri  { get; set; } = new List<int>();
    

    public int ToplamKiralanmaSuresi
        {
            get
            {
                return this.KiralamaSureleri.Sum();
            }
        }
 




 




}



