namespace Projet_Puissance_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            NewGame(gameTab);
        }
        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                DisplaySeparator(tab.GetLength(1));
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write("| " + PlayerToChar(tab[i, j]) + " ");
                }
                Console.WriteLine("|");
            }
            DisplaySeparator(tab.GetLength(1));
            for (int j = 0; j < tab.GetLength(1); j++)
            {
                Console.Write("| " + (j + 1) + " ");
            }
            Console.WriteLine("|");
        }
        static void DisplaySeparator(int columnCount)
        {
            for (int j = 0; j < columnCount; j++)
            {
                Console.Write("+---");
            }
            Console.WriteLine("+");
        }
        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }

            int player = 1;
            DisplayGame(tab);

            while (true)
            {
                Console.WriteLine("Le joueur " + PlayerToChar(player) + " joue.");
                Console.Write("Choisissez une colonne (1-" + tab.GetLength(1) + ") : ");
                string? saisie = Console.ReadLine();

                if (!int.TryParse(saisie, out int column) || column < 1 || column > tab.GetLength(1))
                {
                    Console.WriteLine("Colonne invalide. Saisissez un nombre entre 1 et " + tab.GetLength(1) + ".");
                    continue;
                }

                column--;
                if (IsColumnFull(tab, column))
                {
                    Console.WriteLine("Cette colonne est pleine. Choisissez une autre colonne.");
                    continue;
                }

                int row = playcolumn(tab, column, player);
                DisplayGame(tab);

                bool aGagne = VerticalAlign(tab, column, player)
                    || HorizontalAlign(tab, row, player)
                    || DiagonaleDroiteAlign(tab, player)
                    || DiagonaleGaucheAlign(tab, player);

                if (aGagne)
                {
                    Console.WriteLine("Le joueur " + PlayerToChar(player) + " a gagné !");
                    break;
                }

                if (IsBoardFull(tab))
                {
                    Console.WriteLine("Match nul ! La grille est pleine.");
                    break;
                }

                player = NextPlayer(player);
            }
        }
        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }
        static bool IsColumnFull(int[,] tab, int column)
        {
            return tab[0, column] != 0;
        }
        static int playcolumn(int[,] tab, int column, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, column] == 0)
                {
                    tab[i, column] = player;
                    return i;
                }
            }
            return -1;
        }
        static bool VerticalAlign(int[,] tab, int column, int player)
        {
            for (int i = 0; i < tab.GetLength(0) - 3; i++)
            {
                if (tab[i, column] == player && tab[i + 1, column] == player && tab[i + 2, column] == player && tab[i + 3, column] == player)
                {
                    return true;
                }
            }
            return false;
        }
        static bool HorizontalAlign(int[,] tab, int row, int player)
        {
            for (int j = 0; j < tab.GetLength(1) - 3; j++)
            {
                if (tab[row, j] == player && tab[row, j + 1] == player && tab[row, j + 2] == player && tab[row, j + 3] == player)
                {
                    return true;
                }
            }
            return false;
        }
        static bool DiagonaleDroiteAlign(int[,] tab, int player)
        {
            for (int i = 0; i < tab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < tab.GetLength(1) - 3; j++)
                {
                    if (tab[i, j] == player && tab[i + 1, j + 1] == player && tab[i + 2, j + 2] == player && tab[i + 3, j + 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        static bool DiagonaleGaucheAlign(int[,] tab, int player)
        {
            for (int i = 0; i < tab.GetLength(0) - 3; i++)
            {
                for (int j = 3; j < tab.GetLength(1); j++)
                {
                    if (tab[i, j] == player && tab[i + 1, j - 1] == player && tab[i + 2, j - 2] == player && tab[i + 3, j - 3] == player)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool IsBoardFull(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    if (tab[i, j] == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}