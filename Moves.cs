using System;
using System.Collections.Generic;
using System.Text;

namespace Chess
{
    internal static class Moves
    {
        public static bool Pawn(Tile[,] tiles, int x, int y, int k, int l)
        {
            if (tiles[x, y].IsWhite)
            {
                if (y == l && tiles[k, l].IsEmpty)
                {
                    if (x == k + 1)
                    {
                        return true;
                    }

                    else if (!tiles[x, y].IsPlayed && x == k + 2 && tiles[x - 1, y].IsEmpty)
                    {
                        return true;
                    }

                    else
                        return false;
                }

                else if (x == k + 1 && (y == l + 1 || y == l - 1) && !tiles[k, l].IsEmpty)
                {
                    return true;
                }

                else
                    return false;
            }
            else
            {
                if (y == l && tiles[k, l].IsEmpty)
                {
                    if (x == k - 1)
                    {
                        return true;
                    }

                    else if (!tiles[x, y].IsPlayed && x == k - 2 && tiles[x + 1, y].IsEmpty)
                    {
                        return true;
                    }

                    else
                        return false;
                }

                else if (x == k - 1 && (y == l - 1 || y == l + 1) && !tiles[k, l].IsEmpty)
                {
                    return true;
                }

                else
                    return false;
            }
        }

        public static bool Knight(Tile[,] tiles, int x, int y, int k, int l)
        {
            if ((x == k + 2 || x == k - 2) && (y == l + 1 || y == l - 1))
                return true;

            else if ((x == k + 1 || x == k - 1) && (y == l + 2 || y == l - 2))
                return true;

            else
                return false;
        }

        public static bool Bishop(Tile[,] tiles, int x, int y, int k, int l)
        {
            if ((x - k) * (x - k) != (y - l) * (y - l))
                return false;

            else if (x < k)
            {
                if (y < l)
                {
                    for (int i = 1; i < k - x; i++)
                    {
                        if (!tiles[x + i, y + i].IsEmpty)
                            return false;
                    }
                    return true;
                }
                else if (y > l)
                {
                    for (int i = 1; i < k - x; i++)
                    {
                        if (!tiles[x + i, y - i].IsEmpty)
                            return false;
                    }
                    return true;
                }
            }
            else if (x > k)
            {
                if (y < l)
                {
                    for (int i = 1; i < x - k; i++)
                    {
                        if (!tiles[x - i, y + i].IsEmpty)
                            return false;
                    }
                    return true;
                }
                else if (y > l)
                {
                    for (int i = 1; i < x - k; i++)
                    {
                        if (!tiles[x - i, y - i].IsEmpty)
                            return false;
                    }
                    return true;
                }
            }
            return false;
        }

        public static bool King(Tile[,] tiles, int x, int y, int k, int l)
        {
            if ((x == k || x == k + 1 || x == k - 1) && (y == l || y == l + 1 || y == l - 1))
                return true;
            else
                return false;
        }

        public static bool Rook(Tile[,] tiles, int x, int y, int k, int l)
        {
            if (x == k && y != l)
            {
                if (y > l)
                {
                    for (int i = y - 1; i >= l + 1; i--)
                    {
                        if (!tiles[x, i].IsEmpty)
                            return false;
                    }
                    return true;
                }

                else if (y < l)
                {
                    for (int i = y + 1; i <= l - 1; i++)
                    {
                        if (!tiles[x, i].IsEmpty)
                            return false;
                    }
                    return true;
                }
            }

            else if (y == l && x != k)
            {
                if (x > k)
                {
                    for (int i = x - 1; i >= k + 1; i--)
                    {
                        if (!tiles[i, y].IsEmpty)
                            return false;
                    }
                    return true;
                }

                else if (x < k)
                {
                    for (int i = x + 1; i <= k - 1; i++)
                    {
                        if (!tiles[i, y].IsEmpty)
                            return false;
                    }
                    return true;
                }
            }
            return false;
        }
        
        public static bool Queen(Tile[,] tiles, int x, int y, int k, int l)
        {
            return Rook(tiles, x, y, k, l) || Bishop(tiles, x, y, k, l);
        }
        
    }
}
