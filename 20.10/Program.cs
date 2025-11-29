using System.IO;

namespace _20._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile = Console.ReadLine();
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("File not found");
                    inputFile = "";
                }
            }
            var file = new StreamReader(inputFile);
            
            string[] righe = File.ReadAllLines(inputFile);

            int[,] matrixNumeri = new int[inputFile.Length,3];
            
            for (int i = 0; i < righe.Length; i++)
            {
                string[] parti = righe[i].Split(',');

                if (parti.Length != 3)
                {
                    Console.WriteLine($"Errore nella riga {i + 1}: devono esserci 3 numeri separati da ';'");
                    return;
                }

                for (int colonna = 0; colonna < 3; colonna++)
                {
                    if (!int.TryParse(parti[colonna], out matrixNumeri[i, colonna]))
                    {
                        Console.WriteLine($"Valore non valido alla riga {i + 1}: {parti[colonna]}");
                        return;
                    }
                }
            }

            Console.WriteLine("\n=== MATRICE LETTA ===");
            for (int riga = 0; riga < matrixNumeri.GetLength(1); riga++)
            {
                for (int colonna = 0; colonna < 3; colonna++)
                {
                    Console.Write(matrixNumeri[riga, colonna] + "\t");
                }
                Console.WriteLine();
            }
            file.Close();
        }
    }
}
