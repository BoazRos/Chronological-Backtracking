using System.Diagnostics;
using System.Runtime.InteropServices.Marshalling;
using System.Security.AccessControl;
using Chronological_Backtracking;

public static class Program 
{    
    public static void Main()
    {        
        RunProgram();
    }

    public static void Test()
    {
        string sudokuString =
            "0 2 0 8 1 0 7 4 0 7 0 0 0 0 3 1 0 0 0 9 0 0 0 2 8 0 5 0 0 9 0 4 0 0 8 7 4 0 0 2 0 8 0 0 3 1 6 0 0 3 0 2 0 0 3 0 2 7 0 0 0 6 0 0 0 5 6 0 0 0 0 8 0 7 6 0 5 1 0 9 0";

        SudokuBuilder builder = new();
        Sudoku sudoku = builder.BuildSudokuFromText(sudokuString);
         sudoku.Print();
        SudokuAlgorithm algorithm = new ForwardCheckingMostConstrained();
        (Sudoku result, int iterations) = algorithm.Apply(sudoku);
        Console.WriteLine("Result");
        if(result != null) result.Print();
        else Console.WriteLine("No solution found");
    }

    public static void RunProgram()
    {
        //Example sudoku string
        // string sudokuString =
        //     "0 0 3 0 2 0 6 0 0 " +
        //     "9 0 0 3 0 5 0 0 1 " +
        //     "0 0 1 8 0 6 4 0 0 " +
        //     "0 0 8 1 0 2 9 0 0 " +
        //     "7 0 0 0 0 0 0 0 8 " +
        //     "0 0 6 7 0 8 2 0 0 " +
        //     "0 0 2 6 0 9 5 0 0 " +
        //     "8 0 0 2 0 3 0 0 9 " +
        //     "0 0 5 0 1 0 3 0 0";

        bool running = true;
        bool paused = false;

        while (running)
        {
            Console.Clear();

            //consoleAverage() for the average amount of iteration of 50 runs
            //consoleProgram() for the amount of iterations of a single run with more details
            consoleQuestions();   // Your main program logic here

            while (Console.KeyAvailable) // clear leftover keys
                Console.ReadKey(true);

            // Console.WriteLine();
            paused = true;
            Console.WriteLine("Press ENTER to solve a new Sudoku, or ESC/Q to exit...");
            while (paused)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Escape || key == ConsoleKey.Q)
                {
                    paused = false;
                    running = false;
                }
                else if (key == ConsoleKey.Enter)
                {
                    paused = false;
                }
            }
        }

        Console.WriteLine("Sudoku Solver exited. Goodbye!");
    }
    
    public static void consoleQuestions()
    {
        SudokuBuilder builder = new();

        string sudokuString = "";
        while (sudokuString.Length == 0)
        {
            Console.Clear();
            Console.WriteLine("Give a Sudoku: ");
            sudokuString = Console.ReadLine().Trim();
        }

        Sudoku sudoku;
        try
        {
           sudoku = builder.BuildSudokuFromText(sudokuString);
        }
        catch
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine("Something went wrong");
            Console.ResetColor();
            return;
        }

        SudokuAlgorithm algorithm = ChooseAlgorithm();
        
        Mode modus = chooseMode(algorithm, sudoku);
        
        modus.run();
    }
    
    public static SudokuAlgorithm ChooseAlgorithm()
    {
        bool validInput = false;
        string choice = "";
        SudokuAlgorithm algorithm =  new IteratedLocalSearch();
        
        while (!validInput)
        {
            Console.Clear();
            Console.WriteLine("Choose algorithm: ");
            Console.Write("(I)terative, (B)acktracking, (F)orward Checking or (M)ost Constrained: ");
            choice = Console.ReadLine().Trim().ToLower();

            switch ( choice)
            {
                case "i" :
                    algorithm = new IteratedLocalSearch();
                    validInput = true;
                    break;
                case "b":
                    algorithm = new ChronologicBacktracking();
                    validInput = true;
                    break;
                case "f":
                    algorithm = new ForwardChecking();
                    validInput = true;
                    break;
                case "m":
                    algorithm = new ForwardCheckingMostConstrained();
                    validInput = true;
                    break;
                default:
                    break;
            }
        }
        
        return algorithm;
    }

    public static Mode chooseMode(SudokuAlgorithm algorithm, Sudoku  sudoku)
    {
        bool validInput = false;
        string choice = "";
        Mode modus =  new SingleMode(algorithm, sudoku);
        
        while (!validInput)
        {
            Console.Clear();
            Console.WriteLine("Choose run mode: ");
            Console.Write("(S)ingle Run or (A)verage run: ");
            choice = Console.ReadLine().Trim().ToLower();

            switch (choice)
            {
                case "s" :
                    modus = new SingleMode(algorithm, sudoku);
                    validInput = true;
                    break;
                case "a":
                    modus = new AvarageMode(algorithm, sudoku);
                    validInput = true;
                    break;
                default:
                    break;
            }
        }
        
        return modus;
    }
    
   
}

