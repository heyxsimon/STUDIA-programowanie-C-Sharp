namespace Lista.Models;

public class Film
{
    public string Tytul { get; set; } = "";
    public string Rodzaj { get; set; } = "";
    public string Gatunek { get; set; } = "";
    public string Platforma { get; set; } = "";
    public int RokPremiery { get; set; }
    public bool Obejrzane { get; set; } 
    public DateTime? DataObejrzenia { get; set; }
    public int Ocena { get; set; }
    public string Opinia { get; set; } = "";

}