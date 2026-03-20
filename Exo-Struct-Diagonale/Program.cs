namespace Exo_Struct_Diagonale
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int SIZE = 5;

            Point?[,] tableau = new Point?[SIZE,SIZE];

            for (int i = 0; i < SIZE; i++)
            {
                tableau[i, i] = new Point()
                {
                    X = i+1,
                    Y = i+1
                };
            }

            for (int row = 0; row < SIZE; row++)
            {
                for (int col = 0; col < SIZE; col++)
                {
                    if (tableau[row,col] == null)
                    {
                        Console.Write("\t");
                    }
                    else
                    {
                        Point p = (Point)tableau[row, col]!;
                        Console.Write($"X:{p.X} - Y:{p.Y}");

                        /*Console.Write($"X:{tableau[row, col]?.X} - Y:{tableau[row, col]?.Y}");*/
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
