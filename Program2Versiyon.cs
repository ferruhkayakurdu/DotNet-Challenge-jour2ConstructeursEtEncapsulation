public class voiture
{
    public int id { get; set; }
    public string  Marque { get; set; }
}
Voiture voiture1 = new Voiture();
voiture1.Marque = "Renault";

Voiture voiture2 = voiture1; 

voiture2.Marque = "BMW";
Console.WriteLine(voiture1.Marque);
