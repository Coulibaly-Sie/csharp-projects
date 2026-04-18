using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

class Question
{
    public string Enonce { get; set; }
    public string[] Options { get; set; }
    public char BonneReponse { get; set; }

    public Question(string enonce, string a, string b, string c, string d, char reponse)
    {
        Enonce = enonce;
        Options = new[] { a, b, c, d };
        BonneReponse = char.ToUpper(reponse);
    }
}

class Program
{
    static readonly string fichierRecord = "record.txt";

    static List<Question> ChargerQuestions()
    {
        return new List<Question>
        {
            new Question("Qui a inventé le World Wide Web ?",
                "A. Bill Gates", "B. Tim Berners-Lee", "C. Linus Torvalds", "D. Steve Jobs", 'B'),
            new Question("Quelle est la complexité temporelle d'un tri rapide (cas moyen) ?",
                "A. O(n²)", "B. O(n)", "C. O(n log n)", "D. O(log n)", 'C'),
            new Question("En quelle année le premier iPhone a-t-il été lancé ?",
                "A. 2005", "B. 2006", "C. 2007", "D. 2008", 'C'),
            new Question("Quel langage est utilisé pour styler les pages web ?",
                "A. HTML", "B. JavaScript", "C. Python", "D. CSS", 'D'),
            new Question("Combien de bits contient un octet ?",
                "A. 4", "B. 8", "C. 16", "D. 32", 'B'),
            new Question("Quel est le résultat de 2^10 ?",
                "A. 512", "B. 1000", "C. 1024", "D. 2048", 'C'),
            new Question("Git a été créé par :",
                "A. Mark Zuckerberg", "B. Guido van Rossum", "C. Linus Torvalds", "D. Dennis Ritchie", 'C'),
            new Question("Quel protocole est utilisé pour sécuriser les sites web (HTTPS) ?",
                "A. FTP", "B. SSH", "C. TLS/SSL", "D. SMTP", 'C'),
            new Question("Quelle structure de données fonctionne en LIFO ?",
                "A. File (Queue)", "B. Liste", "C. Arbre", "D. Pile (Stack)", 'D'),
            new Question("Quel langage a été utilisé pour créer le noyau Linux ?",
                "A. C++", "B. Java", "C. C", "D. Assembly", 'C'),
        };
    }

    static int LireRecord()
    {
        if (File.Exists(fichierRecord))
        {
            string contenu = File.ReadAllText(fichierRecord).Trim();
            if (int.TryParse(contenu, out int record)) return record;
        }
        return 0;
    }

    static void SauvegarderRecord(int score)
    {
        File.WriteAllText(fichierRecord, score.ToString());
    }

    static void Main(string[] args)
    {
        var questions = ChargerQuestions();
        int recordActuel = LireRecord();

        Console.WriteLine("╔══════════════════════════════╗");
        Console.WriteLine("║     QUIZ CULTURE TECH/GEN     ║");
        Console.WriteLine("╚══════════════════════════════╝");
        Console.WriteLine($"  Record actuel : {recordActuel}/{questions.Count}");
        Console.WriteLine("\nAppuyez sur ENTRÉE pour commencer...");
        Console.ReadLine();

        var chrono = new Stopwatch();
        chrono.Start();

        int score = 0;

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            Console.WriteLine($"\nQuestion {i + 1}/{questions.Count}");
            Console.WriteLine($"  {q.Enonce}");
            for (int j = 0; j < 4; j++)
                Console.WriteLine($"    {q.Options[j]}");

            Console.Write("Votre réponse (A/B/C/D): ");
            string saisie = Console.ReadLine()?.Trim().ToUpper() ?? "";

            if (saisie.Length > 0 && saisie[0] == q.BonneReponse)
            {
                Console.WriteLine("  Correct !");
                score++;
            }
            else
            {
                Console.WriteLine($"  Incorrect. Réponse : {q.BonneReponse}");
            }
        }

        chrono.Stop();
        double secondes = chrono.Elapsed.TotalSeconds;

        Console.WriteLine("\n══════════════════════════════");
        Console.WriteLine($"  Score final : {score}/{questions.Count}");
        Console.WriteLine($"  Temps total : {secondes:F1} secondes");

        double pourcentage = (double)score / questions.Count * 100;
        string mention = pourcentage switch
        {
            >= 90 => "Excellent !",
            >= 70 => "Bien joué !",
            >= 50 => "Passable.",
            _     => "À retravailler..."
        };
        Console.WriteLine($"  Mention     : {mention}");

        if (score > recordActuel)
        {
            Console.WriteLine($"  Nouveau record ! ({score}/{questions.Count})");
            SauvegarderRecord(score);
        }
        else
        {
            Console.WriteLine($"  Record non battu (record: {recordActuel}/{questions.Count})");
        }

        Console.WriteLine("══════════════════════════════");
    }
}
