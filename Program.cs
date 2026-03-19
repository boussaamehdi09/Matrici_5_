namespace Matrici_5
{
    internal class Program
    {
        static int[,] somma(int[,] matrice1, int[,] matrice2)
        {
            for (int i = 0; i < matrice2.GetLength(0); i++)
            {
                for (int j = 0; j < matrice2.GetLength(1); j++)
                {
                    for (int k = 0; k < matrice1.GetLength(0); k++)
                    {
                        for (int l = 0; l < matrice1.GetLength(1); l++)
                        {
                            if (k != i && l != j)
                            {
                                matrice2[i, j] = matrice2[i, j] + matrice1[k, l];
                            }
                        }
                    }
                }
            }
            return matrice2;
        }
        static void stampa(int[,] matrice1)
        {
            for (int i = 0; i < matrice1.GetLength(0); i++)
            {
                for (int j = 0; j < matrice1.GetLength(1); j++)
                {
                    Console.Write($"[{matrice1[i, j]}]");
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            int[,] matrice1 = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 }, { 13, 14, 15, 16 } };
            int[,] matrice2 = new int[4,4];
            stampa(somma(matrice1,matrice2));   
        }
    }
}    
