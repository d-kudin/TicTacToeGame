using System.Net.Sockets;
using System.Text;

class Client
{
    static char[,] board = new char[3, 3];
    static TcpClient client;
    static NetworkStream stream;

    static void Main()
    {
        client = new TcpClient();
        Console.WriteLine("Connecting to Player 1 (X)...");
        client.Connect("127.0.0.1", 12345);
        Console.WriteLine("Connected to Player 1 (X)!");
        stream = client.GetStream();

        do
        {
            InitializeBoard();

            while (true)
            {
                Console.WriteLine("Waiting for Player 1 (X) move...");
                ReceiveMove('X');
                if (CheckWin('X') || CheckDraw()) break;

                DisplayBoard();
                MakeMove('O');
                SendMove();
                DisplayBoard();
                if (CheckWin('O') || CheckDraw()) break;
            }

            Console.Write("Do you want to play again? (yes/no): ");
            string response = Console.ReadLine().Trim().ToLower();

            if (response != "yes")
                break;

        } while (true);

        stream.Close();
        client.Close();
    }

    static void InitializeBoard()
    {
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
                board[row, col] = ' ';
    }

    static void DisplayBoard()
    {
        Console.Clear();
        Console.WriteLine("\n\t   0   1   2");
        for (int row = 0; row < 3; row++)
        {
            Console.Write($"\t{row}  ");
            for (int col = 0; col < 3; col++)
            {
                Console.Write($" {board[row, col]} ");
                if (col < 2) Console.Write("|");
            }
            Console.WriteLine();
            if (row < 2)
                Console.WriteLine("\t  ----+---+----");
        }
        Console.WriteLine("\n");
    }

    static void MakeMove(char symbol)
    {
        int row, col;
        while (true)
        {
            Console.Write($"Player 2 ({symbol}), enter row and column (e.g., 1 2): ");
            string[] coordinates = Console.ReadLine().Split();
            if (coordinates.Length == 2 && int.TryParse(coordinates[0], out row) && int.TryParse(coordinates[1], out col))
            {
                if (row >= 0 && row < 3 && col >= 0 && col < 3 && board[row, col] == ' ')
                {
                    board[row, col] = symbol;
                    break;
                }
            }
            Console.WriteLine("Invalid move, try again.");
        }
    }

    static void SendMove()
    {
        StringBuilder sb = new StringBuilder();
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
                sb.Append(board[row, col]);
        byte[] data = Encoding.UTF8.GetBytes(sb.ToString());
        stream.Write(data, 0, data.Length);
    }

    static void ReceiveMove(char symbol)
    {
        byte[] buffer = new byte[9];
        stream.Read(buffer, 0, buffer.Length);
        string boardState = Encoding.UTF8.GetString(buffer);

        for (int i = 0; i < 9; i++)
            board[i / 3, i % 3] = boardState[i];

        DisplayBoard();
    }

    static bool CheckWin(char symbol)
    {
        for (int i = 0; i < 3; i++)
        {
            if ((board[i, 0] == symbol && board[i, 1] == symbol && board[i, 2] == symbol) ||
                (board[0, i] == symbol && board[1, i] == symbol && board[2, i] == symbol))
            {
                Console.WriteLine($"Player 2 ({symbol}) wins!");
                return true;
            }
        }

        if ((board[0, 0] == symbol && board[1, 1] == symbol && board[2, 2] == symbol) ||
            (board[0, 2] == symbol && board[1, 1] == symbol && board[2, 0] == symbol))
        {
            Console.WriteLine($"Player 2 ({symbol}) wins!");
            return true;
        }

        return false;
    }

    static bool CheckDraw()
    {
        foreach (char field in board)
        {
            if (field == ' ') return false;
        }
        Console.WriteLine("It's a draw!");
        return true;
    }
}

