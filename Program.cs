using System;
using System.Collections.Generic;

class Compte
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public double Solde { get; set; }
}

class Transaction
{
    public int Id { get; set; }
    public string Type { get; set; }
    public double Montant { get; set; }
    public DateTime Date { get; set; }
    public int IdCompte { get; set; }
}

class Program
{
    static List<Compte> comptes = new List<Compte>();
    static List<Transaction> transactions = new List<Transaction>();
    static int idCompte = 1;
    static int idTransaction = 1;

    static void Main()
    {
        InitialiserDonnees();

        int choix;
        do
        {
            Console.WriteLine("\n1 Ajouter Compte");
            Console.WriteLine("2 Lister Comptes");
            Console.WriteLine("3 Depot");
            Console.WriteLine("4 Retrait");
            Console.WriteLine("5 Lister Transactions");
            Console.WriteLine("6 Quitter");
            Console.Write("Choix : ");
            choix = int.Parse(Console.ReadLine());

            if (choix == 1) AjouterCompte();
            if (choix == 2) ListerComptes();
            if (choix == 3) Depot();
            if (choix == 4) Retrait();
            if (choix == 5) ListerTransactions();

        } while (choix != 6);
    }

    static void InitialiserDonnees()
    {
        comptes.Add(new Compte { Id = idCompte++, Nom = "Aliou", Solde = 50000 });
        comptes.Add(new Compte { Id = idCompte++, Nom = "Fatou", Solde = 75000 });

        transactions.Add(new Transaction { Id = idTransaction++, Type = "Depot", Montant = 20000, Date = DateTime.Now, IdCompte = 1 });
        transactions.Add(new Transaction { Id = idTransaction++, Type = "Retrait", Montant = 10000, Date = DateTime.Now, IdCompte = 2 });
    }

    static void AjouterCompte()
    {
        Console.Write("Nom : ");
        string nom = Console.ReadLine();
        Console.Write("Solde initial : ");
        double solde = double.Parse(Console.ReadLine());

        comptes.Add(new Compte { Id = idCompte++, Nom = nom, Solde = solde });
        Console.WriteLine("Compte ajouté");
    }

    static void ListerComptes()
    {
        foreach (var c in comptes)
        {
            Console.WriteLine(c.Id + " " + c.Nom + " " + c.Solde + " FCFA");
        }
    }

    static void Depot()
    {
        Console.Write("Id Compte : ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Montant : ");
        double montant = double.Parse(Console.ReadLine());

        foreach (var c in comptes)
        {
            if (c.Id == id)
            {
                c.Solde += montant;
                transactions.Add(new Transaction { Id = idTransaction++, Type = "Depot", Montant = montant, Date = DateTime.Now, IdCompte = id });
                Console.WriteLine("Depot effectué");
                return;
            }
        }
    }

    static void Retrait()
    {
        Console.Write("Id Compte : ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Montant : ");
        double montant = double.Parse(Console.ReadLine());

        foreach (var c in comptes)
        {
            if (c.Id == id && c.Solde >= montant)
            {
                c.Solde -= montant;
                transactions.Add(new Transaction { Id = idTransaction++, Type = "Retrait", Montant = montant, Date = DateTime.Now, IdCompte = id });
                Console.WriteLine("Retrait effectué");
                return;
            }
        }

        Console.WriteLine("Solde insuffisant");
    }

    static void ListerTransactions()
    {
        foreach (var t in transactions)
        {
            Console.WriteLine(t.Id + " " + t.Type + " " + t.Montant + " FCFA " + t.Date + " Compte " + t.IdCompte);
        }
    }
}
