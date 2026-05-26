using System;

class BankKonto
{

    private string wlasciciel;
    private double saldo;


    public BankKonto(string wlasciciel, double saldoPoczatkowe)
    {
        this.wlasciciel = wlasciciel;
        saldo = saldoPoczatkowe;
    }


    public void Wplata(double kwota)
    {
        saldo += kwota;
    }

  
    public void Wyplata(double kwota)
    {
        if (kwota <= saldo)
        {
            saldo -= kwota;
        }
        else
        {
            Console.WriteLine("Brak wystarczających środków!");
        }
    }


    public void WyswietlSaldo()
    {
        Console.WriteLine("Właściciel: " + wlasciciel);
        Console.WriteLine("Saldo: " + saldo);
    }
}

class Program
{
    static void Main()
    {
       
        BankKonto konto = new BankKonto("Jan Kowalski", 1000);

        
        konto.Wplata(500);
        konto.Wyplata(300);

        
        konto.WyswietlSaldo();
    }
}