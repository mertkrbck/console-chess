namespace Chess
{
    public class Board
    {
        Tile[,] tiles = new Tile[8, 8];
        int enPassantRow = -1;
        int enPassantCol = -1;

        public void MakeTiles()
        {
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    tiles[i, j] = new Tile { IsEmpty = true };
        }

        public void SetPieces()
        {
            char[] backRank = { 'R', 'N', 'B', 'Q', 'K', 'B', 'N', 'R' };

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (i == 1 || i == 6)
                    {
                        tiles[i, j].IsEmpty = false;
                        tiles[i, j].Type = 'P';
                        tiles[i, j].IsWhite = (i == 6);
                    }
                    else if (i == 0 || i == 7)
                    {
                        tiles[i, j].IsEmpty = false;
                        tiles[i, j].Type = backRank[j];
                        tiles[i, j].IsWhite = (i == 7);
                    }
                }
            }
        }

        private bool CanReach(int x, int y, int k, int l)
        {
            if (tiles[x, y].IsEmpty)
                return false;

            if (!tiles[k, l].IsEmpty && tiles[x, y].IsWhite == tiles[k, l].IsWhite)
                return false;

            switch (tiles[x, y].Type)
            {
                case 'P': return Moves.Pawn(tiles, x, y, k, l);
                case 'N': return Moves.Knight(tiles, x, y, k, l);
                case 'B': return Moves.Bishop(tiles, x, y, k, l);
                case 'R': return Moves.Rook(tiles, x, y, k, l);
                case 'Q': return Moves.Queen(tiles, x, y, k, l);
                case 'K': return Moves.King(tiles, x, y, k, l);
                default: return false;
            }
        }

        public bool IsInCheck(bool white)
        {
            int kingRow = -1, kingCol = -1;

            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    if (!tiles[i, j].IsEmpty && tiles[i, j].Type == 'K' && tiles[i, j].IsWhite == white)
                    {
                        kingRow = i;
                        kingCol = j;
                    }

            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    if (!tiles[i, j].IsEmpty && tiles[i, j].IsWhite != white
                        && CanReach(i, j, kingRow, kingCol))
                        return true;

            return false;
        }

        private bool IsEnPassant(int x, int y, int k, int l)
        {
            if (tiles[x, y].IsEmpty || tiles[x, y].Type != 'P')
                return false;

            if (k != enPassantRow || l != enPassantCol)
                return false;

            int direction = tiles[x, y].IsWhite ? -1 : 1;

            return k == x + direction && (l == y + 1 || l == y - 1);
        }

        private bool IsCastling(int x, int y, int k, int l)
        {
            Tile king = tiles[x, y];

            if (king.IsEmpty || king.Type != 'K' || king.IsPlayed)
                return false;

            if (x != k || (l != y + 2 && l != y - 2))
                return false;

            int rookCol = l > y ? 7 : 0;
            int step = l > y ? 1 : -1;
            Tile rook = tiles[x, rookCol];

            if (rook.IsEmpty || rook.Type != 'R' || rook.IsWhite != king.IsWhite || rook.IsPlayed)
                return false;

            for (int col = y + step; col != rookCol; col += step)
                if (!tiles[x, col].IsEmpty)
                    return false;

            if (IsInCheck(king.IsWhite))
                return false;

            return IsSafe(x, y, x, y + step) && IsSafe(x, y, x, l);
        }

        private bool IsSafe(int x, int y, int k, int l)
        {
            int capturedRow = IsEnPassant(x, y, k, l) ? x : k;

            Tile moving = tiles[x, y];
            Tile captured = tiles[capturedRow, l];

            tiles[capturedRow, l] = new Tile { IsEmpty = true };
            tiles[x, y] = new Tile { IsEmpty = true };
            tiles[k, l] = moving;

            bool safe = !IsInCheck(moving.IsWhite);

            tiles[k, l] = new Tile { IsEmpty = true };
            tiles[capturedRow, l] = captured;
            tiles[x, y] = moving;

            return safe;
        }

        private bool IsLegal(int x, int y, int k, int l)
        {
            if (IsCastling(x, y, k, l))
                return true;

            if (!CanReach(x, y, k, l) && !IsEnPassant(x, y, k, l))
                return false;

            return IsSafe(x, y, k, l);
        }

        public bool HasAnyMove(bool white)
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                {
                    if (tiles[x, y].IsEmpty || tiles[x, y].IsWhite != white)
                        continue;

                    for (int k = 0; k < 8; k++)
                        for (int l = 0; l < 8; l++)
                            if (IsLegal(x, y, k, l))
                                return true;
                }

            return false;
        }

        public bool Action(int x, int y, int k, int l, bool whitesTurn)
        {
            if (tiles[x, y].IsEmpty || tiles[x, y].IsWhite != whitesTurn)
                return false;

            if (!IsLegal(x, y, k, l))
                return false;

            bool castling = IsCastling(x, y, k, l);
            bool enPassant = IsEnPassant(x, y, k, l);
            bool doubleStep = tiles[x, y].Type == 'P' && (k == x + 2 || k == x - 2);

            MovePiece(x, y, k, l);

            if (enPassant)
                tiles[x, l] = new Tile { IsEmpty = true };

            if (castling)
            {
                if (l > y)
                    MovePiece(x, 7, x, l - 1);
                else
                    MovePiece(x, 0, x, l + 1);
            }

            enPassantRow = doubleStep ? (x + k) / 2 : -1;
            enPassantCol = doubleStep ? y : -1;

            return true;
        }

        public bool NeedsPromotion(int row, int col)
        {
            return !tiles[row, col].IsEmpty && tiles[row, col].Type == 'P' && (row == 0 || row == 7);
        }

        public void Promote(int row, int col, char type)
        {
            tiles[row, col].Type = type;
        }

        private void MovePiece(int x, int y, int k, int l)
        {
            tiles[k, l] = tiles[x, y];
            tiles[x, y] = new Tile { IsEmpty = true };
            tiles[k, l].IsPlayed = true;
        }

        public void Show()
        {
            Render.Draw(tiles);
        }
    }
}