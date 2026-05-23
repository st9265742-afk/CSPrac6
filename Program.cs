using System.Threading;

class Program
{
    static int counter = 0;

    static bool isRunning = true;
    static bool isPaused = false;

    static readonly object locker = new object();

    static ConsoleColor[] colors =
    {
        ConsoleColor.White,
        ConsoleColor.Green,
        ConsoleColor.Yellow,
        ConsoleColor.Cyan,
        ConsoleColor.Magenta,
        ConsoleColor.Red
    };

    static int currentColorIndex = 0;

    static void Main()
    {
        Console.WriteLine("=== Counter App ===");
        Console.WriteLine("P - Pause");
        Console.WriteLine("R - Reset");
        Console.WriteLine("C - Change color");
        Console.WriteLine("Q - Quit");
        Console.WriteLine();

        Thread inputThread = new Thread(HandleInput);

        inputThread.IsBackground = true;

        inputThread.Start();

        while (isRunning)
        {
            lock (locker)
            {
                if (!isPaused)
                {
                    counter++;

                    Console.ForegroundColor = colors[currentColorIndex];

                    Console.WriteLine($"Counter: {counter}");
                }
            }

            Thread.Sleep(1000);
        }

        Console.ResetColor();

        Console.WriteLine("Program finished.");
    }

    static void HandleInput()
    {
        while (isRunning)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            lock (locker)
            {
                switch (key)
                {
                    case ConsoleKey.P:

                        isPaused = !isPaused;

                        Console.WriteLine(
                            isPaused
                            ? "Paused"
                            : "Resumed");

                        break;

                    case ConsoleKey.R:

                        counter = 0;

                        Console.WriteLine("Counter reset.");

                        break;

                    case ConsoleKey.C:

                        currentColorIndex++;

                        if (currentColorIndex >= colors.Length)
                            currentColorIndex = 0;

                        Console.WriteLine(
                            $"Color changed to {colors[currentColorIndex]}");

                        break;

                    case ConsoleKey.Q:

                        isRunning = false;

                        Console.WriteLine("Stopping program...");

                        break;
                }
            }
        }
    }
}