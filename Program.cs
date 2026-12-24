namespace Chess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool game = true;
            bool whitesTurn = true;
            string turn;
            string message = "";

            Board board = new Board();

            board.MakeTiles();
            board.SetPieces();

            while (game)
            {
                if (whitesTurn)
                    turn = "White's";
                else
                    turn = "Black's";

                board.Show();

                if (message != "")
                {
                    Console.Write($"\n\n {message}");
                    message = "";
                }

                Console.Write($"\n\n It's {turn} turn");
                Console.Write("\n\n Make your move (like e2 e4): ");
                string? choice = Console.ReadLine();

                if (choice == null)
                {
                    game = false;
                    continue;
                }

                try
                {
                    ParseMove(choice, out int fromRow, out int fromCol, out int toRow, out int toCol);

                    if (board.Action(fromRow, fromCol, toRow, toCol, whitesTurn))
                    {
                        if (board.NeedsPromotion(toRow, toCol))
                        {
                            board.Show();
                            board.Promote(toRow, toCol, AskPromotion());
                        }

                        whitesTurn = !whitesTurn;

                        bool check = board.IsInCheck(whitesTurn);

                        if (!board.HasAnyMove(whitesTurn))
                        {
                            game = false;
                            board.Show();
                            if (check)
                                Console.Write($"\n\n Checkmate! {(whitesTurn ? "Black" : "White")} wins.");
                            else
                                Console.Write("\n\n Stalemate! It's a draw.");

                            Console.ReadKey();
                        }
                        else if (check)
                            message = "Check!";
                    }
                    else
                        message = "Illegal move, try again.";
                }
                catch (FormatException ex)
                {
                    message = ex.Message;
                }
            }
        }

        static char AskPromotion()
        {
            while (true)
            {
                Console.Write("\n\n Promote to (Q, R, B, N): ");
                string? input = Console.ReadLine();

                if (input == null)
                    return 'Q';

                switch (input.Trim().ToUpperInvariant())
                {
                    case "Q": return 'Q';
                    case "R": return 'R';
                    case "B": return 'B';
                    case "N": return 'N';
                }

                Console.Write("\n Please enter Q, R, B or N.");
            }
        }

        static void ParseMove(string input, out int fromRow, out int fromCol, out int toRow, out int toCol)
        {
            string[] parts = input.Trim().ToLowerInvariant()
                                  .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                throw new FormatException("Enter two squares, like: e2 e4");

            ParseSquare(parts[0], out fromRow, out fromCol);
            ParseSquare(parts[1], out toRow, out toCol);
        }

        static void ParseSquare(string square, out int row, out int col)
        {
            if (square.Length != 2 ||
                square[0] < 'a' || square[0] > 'h' ||
                square[1] < '1' || square[1] > '8')
                throw new FormatException($"'{square}' is not a valid square (a1 - h8).");

            col = square[0] - 'a';
            row = 8 - (square[1] - '0');
        }
    }
}