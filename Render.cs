using System;
using System.Collections.Generic;
using System.Text;

namespace Chess
{
    public static class Render
    {
        public static void Draw(Tile[,] tiles)
        {
            Console.Clear();

            Console.WriteLine("     a   b   c   d   e   f   g   h  ");
            Console.WriteLine("   +---+---+---+---+---+---+---+---+");

            for (int i = 0; i < 8; i++)
            {

                for (int j = 0; j < 8; j++)
                {

                    if (j == 0)
                    {
                        if (tiles[i, j].IsEmpty)
                        {
                            Console.Write($" {8 - i} |   |");
                        }
                        else
                        {
                            Console.ResetColor();
                            Console.Write($" {8 - i} |");

                            if (!tiles[i, j].IsWhite)
                                Console.ForegroundColor = ConsoleColor.Red;
                            else
                                Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write($" {tiles[i, j].Type}");

                            Console.ResetColor();
                            Console.Write(" |");
                        }
                    }

                    else
                    {
                        if (tiles[i, j].IsEmpty)
                        {
                            Console.Write($"   |");
                        }
                        else
                        {
                            if (!tiles[i, j].IsWhite)
                                Console.ForegroundColor = ConsoleColor.Red;
                            else
                                Console.ForegroundColor = ConsoleColor.Blue;

                            Console.Write($" {tiles[i, j].Type}");
                            Console.ResetColor();
                            Console.Write(" |");
                        }
                    }
                }
                Console.WriteLine("\n   +---+---+---+---+---+---+---+---+");
            }
        }
    }
}