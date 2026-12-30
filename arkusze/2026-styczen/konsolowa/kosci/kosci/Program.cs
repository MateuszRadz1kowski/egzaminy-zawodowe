using System;
Console.WriteLine("Wpisz wartosc kośći od 1 do 6");
int wartoscKosci = Int32.Parse(Console.ReadLine());

Kosci kosc1 = new Kosci(wartoscKosci);
Console.Write("Informacje o klasie kosc1\n");
Console.WriteLine($"Liczba instancji klasy: {Kosci.liczbaInstancji}");
Console.WriteLine($"Wyrzucona ilosc oczek: <int>{kosc1.liczbaOczek}, <string>{kosc1.zwrocWartoscKosci()}");
Console.WriteLine($"Nazwa pliku odpowiadajacego wyrzuconej liczbie oczek: {kosc1.tablicaKosci[kosc1.indeksGrafikiWylosowanegoOczka]}\n\n");

Kosci kosc2 = new Kosci();
Console.Write("Informacje o klasie kosc2\n");
Console.WriteLine($"Liczba instancji klasy: {Kosci.liczbaInstancji}");
Console.WriteLine($"Wyrzucona ilosc oczek: <int>{kosc2.liczbaOczek}, <string>{kosc2.zwrocWartoscKosci()}");
Console.WriteLine($"Nazwa pliku odpowiadajacego wyrzuconej liczbie oczek: {kosc2.tablicaKosci[kosc2.indeksGrafikiWylosowanegoOczka]}\n");

class Kosci
{
    public static int liczbaInstancji;
    public string[] tablicaKosci = { "kosc1.png", "kosc2.png", "kosc3.png", "kosc4.png", "kosc5.png", "kosc6.png" };
    public int liczbaOczek;
    public int indeksGrafikiWylosowanegoOczka;
    public bool koscCzyDostepna;

    public Kosci(int wartoscKosci)
    {
        if (wartoscKosci != 1 && wartoscKosci != 2 && wartoscKosci != 3 && wartoscKosci != 4 && wartoscKosci != 5 && wartoscKosci != 6)
        {
            wartoscKosci = 0;
        }
        liczbaOczek = wartoscKosci;
        if (liczbaOczek == 1) { indeksGrafikiWylosowanegoOczka = 0; }
        else if (liczbaOczek == 2) { indeksGrafikiWylosowanegoOczka = 1; }
        else if (liczbaOczek == 3) { indeksGrafikiWylosowanegoOczka = 2; }
        else if (liczbaOczek == 4) { indeksGrafikiWylosowanegoOczka = 3; }
        else if (liczbaOczek == 5) { indeksGrafikiWylosowanegoOczka = 4; }
        else if (liczbaOczek == 6) { indeksGrafikiWylosowanegoOczka = 5; }
        koscCzyDostepna = true;
        liczbaInstancji++;
    }

    public Kosci()
    {
        Random random = new Random();
        int wartoscKosci = random.Next(1,7);

        liczbaOczek = wartoscKosci;
        if (liczbaOczek == 1) { indeksGrafikiWylosowanegoOczka = 0; }
        else if (liczbaOczek == 2) { indeksGrafikiWylosowanegoOczka = 1; }
        else if (liczbaOczek == 3) { indeksGrafikiWylosowanegoOczka = 2; }
        else if (liczbaOczek == 4) { indeksGrafikiWylosowanegoOczka = 3; }
        else if (liczbaOczek == 5) { indeksGrafikiWylosowanegoOczka = 4; }
        else if (liczbaOczek == 6) { indeksGrafikiWylosowanegoOczka = 5; }
        koscCzyDostepna = true;
        liczbaInstancji++;
    }

    public void rzucKoscia()    
    {
        if (koscCzyDostepna)
        {
            Random random = new Random();
            int wartoscKosci = random.Next(1, 7);

            this.liczbaOczek = wartoscKosci;
            if (this.liczbaOczek == 0) this.indeksGrafikiWylosowanegoOczka = 0;
            else if (this.liczbaOczek == 1) this.indeksGrafikiWylosowanegoOczka = 1;
            else if (this.liczbaOczek == 2) this.indeksGrafikiWylosowanegoOczka = 2;
            else if (this.liczbaOczek == 3) this.indeksGrafikiWylosowanegoOczka = 3;
            else if (this.liczbaOczek == 4) this.indeksGrafikiWylosowanegoOczka = 4;
            else if (this.liczbaOczek == 5) this.indeksGrafikiWylosowanegoOczka = 5;
            else if (this.liczbaOczek == 6) this.indeksGrafikiWylosowanegoOczka = 6;
        }
    }

    public void zablokujKosc()
    {
        this.koscCzyDostepna = false;
    }

    public string zwrocWartoscKosci()
    {
        if (this.liczbaOczek == 1) return "jeden";
        else if (this.liczbaOczek == 2) return "dwa";
        else if (this.liczbaOczek == 3) return "trzy";
        else if (this.liczbaOczek == 4) return "cztery";
        else if (this.liczbaOczek == 5) return "pięć";
        else if (this.liczbaOczek == 6) return "sześć";
        return "";
    }
}