
using System;

class Program
{
    static void Main(string[] args)
    {
        Random rand = new Random();

        string[] questions =
        {
            "Azerbaycanin paytaxti haradir?",
            "C# hansi platformada isleyir?",
            "Bir hefte nece gunden ibaretdir?",
            "Gun sisteminde nece planet var?",
            "2 + 5 * 2 emeliyyatinin neticesi nedir?",
            "C#-da string hansi tipdir?",
            "int tipi nece baytdir?",
            "Random sinfi ne ucun istifade olunur?",
            "Array elementlerine hansi indeksden baslayaraq muraciet olunur?",
            "Console.WriteLine() ne edir?"
        };

        string[,] answers =
        {
            { "Baki", "Gence", "Naxcivan" },
            { "Java", "C#", "Python" },
            { "5", "7", "6" },
            { "8", "9", "10" },
            { "12", "14", "10" },
            { "Value Type", "Reference Type", "Enum" },
            { "2 bayt", "4 bayt", "8 bayt" },
            { "Random deyer yaratmaq", "Fayl silmek", "Class yaratmaq" },
            { "1", "0", "-1" },
            { "Ekrana yazir ve yeni setire kecir", "Input alir", "Deyisen yaradir" }
        };

        string[] correctAnswers =
        {
            "Baki",
            "C#",
            "7",
            "8",
            "12",
            "Reference Type",
            "4 bayt",
            "Random deyer yaratmaq",
            "0",
            "Ekrana yazir ve yeni setire kecir"
        };

        int score = 0;

        Console.WriteLine("========== IMTAHAN ==========");
        Console.WriteLine("Cavab vermek ucun A, B ve ya C secin.");
        Console.WriteLine("Her duzgun cavab +10, sehv cavab -10 xal.");
        Console.WriteLine("=============================");

        for (int i = 0; i < questions.Length; i++)
        {
            // Cavablari qarishdiririq
            for (int j = 0; j < 3; j++)
            {
                int randomIndex = rand.Next(j, 3);

                string temp = answers[i, j];
                answers[i, j] = answers[i, randomIndex];
                answers[i, randomIndex] = temp;
            }

            Console.WriteLine();
            Console.WriteLine($"Sual {i + 1}: {questions[i]}");

            for (int j = 0; j < 3; j++)
            {
                Console.WriteLine($"{(char)('A' + j)}) {answers[i, j]}");
            }

            Console.Write("Cavabiniz: ");

            char choice;

            while (true)
            {
                choice = char.ToUpper(Console.ReadKey().KeyChar);

                if (choice == 'A' || choice == 'B' || choice == 'C')
                {
                    break;
                }

                Console.Write("\nYalniz A, B ve ya C secin: ");
            }

            Console.WriteLine();

            int answerIndex = choice - 'A';

            if (answers[i, answerIndex] == correctAnswers[i])
            {
                score += 10;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Duzgun cavab! +10 xal");
            }
            else
            {
                score -= 10;

                if (score < 0)
                {
                    score = 0;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Sehv cavab! -10 xal");
            }

            Console.ResetColor();

            Console.WriteLine($"Cari xal: {score}");
        }

        Console.WriteLine();
        Console.WriteLine("=============================");
        Console.WriteLine("Imtahan bitmisdir!");
        Console.WriteLine($"Topladiginiz xal: {score}");
        Console.WriteLine("=============================");
    }
}
