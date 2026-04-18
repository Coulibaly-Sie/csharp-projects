using System;
using System.Text;

class GenerateurMotDePasse
{
    static readonly string minuscules = "abcdefghijklmnopqrstuvwxyz";
    static readonly string majuscules = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    static readonly string chiffres  = "0123456789";
    static readonly string symboles  = "!@#$%^&*()-_=+[]{}?";

    static Random rng = new Random();

    static string Generer(int longueur, bool avecMajuscules, bool avecChiffres, bool avecSymboles)
    {
        string pool = minuscules;
        if (avecMajuscules) pool += majuscules;
        if (avecChiffres)   pool += chiffres;
        if (avecSymboles)   pool += symboles;

        var sb = new StringBuilder();
        for (int i = 0; i < longueur; i++)
            sb.Append(pool[rng.Next(pool.Length)]);

        return sb.ToString();
    }

    static string ScoreRobustesse(string mdp, bool avecMajuscules, bool avecChiffres, bool avecSymboles)
    {
        int score = 0;
        if (mdp.Length >= 8)  score++;
        if (mdp.Length >= 12) score++;
        if (mdp.Length >= 16) score++;
        if (avecMajuscules)   score++;
        if (avecChiffres)     score++;
        if (avecSymboles)     score++;

        return score switch
        {
            <= 2 => "Faible",
            3    => "Moyen",
            4 or 5 => "Fort",
            _    => "Très fort"
        };
    }

    static void Main(string[] args)
    {
        int longueur       = 12;
        int nombre         = 5;
        bool avecMajuscules = true;
        bool avecChiffres  = true;
        bool avecSymboles  = false;

        // Parsing des arguments en ligne de commande
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--longueur" && i + 1 < args.Length)
                longueur = int.Parse(args[++i]);
            else if (args[i] == "--nombre" && i + 1 < args.Length)
                nombre = int.Parse(args[++i]);
            else if (args[i] == "--no-maj")
                avecMajuscules = false;
            else if (args[i] == "--no-chiffres")
                avecChiffres = false;
            else if (args[i] == "--symboles")
                avecSymboles = true;
        }

        // Mode interactif si pas d'args
        if (args.Length == 0)
        {
            Console.WriteLine("=== Générateur de mots de passe ===");
            Console.Write("Longueur (défaut 12): ");
            string inputL = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputL)) longueur = int.Parse(inputL);

            Console.Write("Nombre à générer (défaut 5): ");
            string inputN = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(inputN)) nombre = int.Parse(inputN);

            Console.Write("Inclure majuscules? (o/n, défaut o): ");
            avecMajuscules = Console.ReadLine()?.Trim().ToLower() != "n";

            Console.Write("Inclure chiffres? (o/n, défaut o): ");
            avecChiffres = Console.ReadLine()?.Trim().ToLower() != "n";

            Console.Write("Inclure symboles? (o/n, défaut n): ");
            avecSymboles = Console.ReadLine()?.Trim().ToLower() == "o";
        }

        Console.WriteLine($"\nGénération de {nombre} mot(s) de passe ({longueur} caractères):\n");

        for (int i = 1; i <= nombre; i++)
        {
            string mdp = Generer(longueur, avecMajuscules, avecChiffres, avecSymboles);
            string score = ScoreRobustesse(mdp, avecMajuscules, avecChiffres, avecSymboles);
            Console.WriteLine($"  {i}. {mdp}   [{score}]");
        }

        Console.WriteLine("\nOptions utilisées:");
        Console.WriteLine($"  Majuscules : {(avecMajuscules ? "oui" : "non")}");
        Console.WriteLine($"  Chiffres   : {(avecChiffres  ? "oui" : "non")}");
        Console.WriteLine($"  Symboles   : {(avecSymboles  ? "oui" : "non")}");
    }
}
