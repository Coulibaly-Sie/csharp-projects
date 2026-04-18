using System;
using System.Collections.Generic;
using System.Linq;

class Transaction
{
    public double Montant { get; set; }
    public string Categorie { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }

    public Transaction(double montant, string categorie, string description, DateTime date)
    {
        Montant = montant;
        Categorie = categorie;
        Description = description;
        Date = date;
    }
}

class GestionnaireBudget
{
    private List<Transaction> transactions = new List<Transaction>();

    public void AjouterTransaction(double montant, string categorie, string description)
    {
        transactions.Add(new Transaction(montant, categorie, description, DateTime.Now));
        Console.WriteLine("Transaction ajoutée.");
    }

    public double CalculerSolde()
    {
        return transactions.Sum(t => t.Montant);
    }

    public void AfficherDepensesParCategorie()
    {
        var groupes = transactions
            .Where(t => t.Montant < 0)
            .GroupBy(t => t.Categorie)
            .Select(g => new { Categorie = g.Key, Total = g.Sum(t => t.Montant) });

        Console.WriteLine("\n--- Dépenses par catégorie ---");
        foreach (var g in groupes)
            Console.WriteLine($"  {g.Categorie}: {g.Total:F2} €");
    }

    public void AfficherRapportMensuel()
    {
        int mois = DateTime.Now.Month;
        int annee = DateTime.Now.Year;

        var mensuel = transactions.Where(t => t.Date.Month == mois && t.Date.Year == annee).ToList();

        Console.WriteLine($"\n--- Rapport {mois}/{annee} ---");
        if (mensuel.Count == 0)
        {
            Console.WriteLine("Aucune transaction ce mois-ci.");
            return;
        }

        foreach (var t in mensuel)
        {
            string signe = t.Montant >= 0 ? "+" : "";
            Console.WriteLine($"  [{t.Date:dd/MM}] {t.Categorie,-15} {signe}{t.Montant:F2} € - {t.Description}");
        }

        double revenus = mensuel.Where(t => t.Montant > 0).Sum(t => t.Montant);
        double depenses = mensuel.Where(t => t.Montant < 0).Sum(t => t.Montant);
        Console.WriteLine($"\n  Revenus   : +{revenus:F2} €");
        Console.WriteLine($"  Dépenses  : {depenses:F2} €");
        Console.WriteLine($"  Solde mois: {revenus + depenses:F2} €");
    }

    public void AfficherToutesTransactions()
    {
        if (transactions.Count == 0)
        {
            Console.WriteLine("Aucune transaction enregistrée.");
            return;
        }
        Console.WriteLine("\n--- Toutes les transactions ---");
        foreach (var t in transactions)
        {
            string signe = t.Montant >= 0 ? "+" : "";
            Console.WriteLine($"  [{t.Date:dd/MM/yyyy}] {t.Categorie,-15} {signe}{t.Montant:F2} € - {t.Description}");
        }
        Console.WriteLine($"\n  Solde total: {CalculerSolde():F2} €");
    }
}

class Program
{
    static void Main(string[] args)
    {
        var gestionnaire = new GestionnaireBudget();

        // Quelques données de démonstration
        gestionnaire.AjouterTransaction(2500, "Salaire", "Salaire mars");
        gestionnaire.AjouterTransaction(-850, "Loyer", "Loyer appartement");
        gestionnaire.AjouterTransaction(-120, "Alimentation", "Courses semaine 1");
        gestionnaire.AjouterTransaction(-45.50, "Transport", "Abonnement bus");
        gestionnaire.AjouterTransaction(-30, "Loisirs", "Cinema + restau");
        gestionnaire.AjouterTransaction(200, "Freelance", "Mission web dev");

        bool continuer = true;
        while (continuer)
        {
            Console.WriteLine("\n========= Budget Perso =========");
            Console.WriteLine("1. Ajouter une transaction");
            Console.WriteLine("2. Voir le solde");
            Console.WriteLine("3. Dépenses par catégorie");
            Console.WriteLine("4. Rapport mensuel");
            Console.WriteLine("5. Toutes les transactions");
            Console.WriteLine("0. Quitter");
            Console.Write("Choix: ");

            string choix = Console.ReadLine();
            switch (choix)
            {
                case "1":
                    Console.Write("Montant (négatif = dépense): ");
                    double montant = double.Parse(Console.ReadLine());
                    Console.Write("Catégorie: ");
                    string cat = Console.ReadLine();
                    Console.Write("Description: ");
                    string desc = Console.ReadLine();
                    gestionnaire.AjouterTransaction(montant, cat, desc);
                    break;
                case "2":
                    Console.WriteLine($"\nSolde actuel: {gestionnaire.CalculerSolde():F2} €");
                    break;
                case "3":
                    gestionnaire.AfficherDepensesParCategorie();
                    break;
                case "4":
                    gestionnaire.AfficherRapportMensuel();
                    break;
                case "5":
                    gestionnaire.AfficherToutesTransactions();
                    break;
                case "0":
                    continuer = false;
                    break;
                default:
                    Console.WriteLine("Option invalide.");
                    break;
            }
        }
    }
}
