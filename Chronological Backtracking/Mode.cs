using System.Diagnostics;

namespace Chronological_Backtracking
{
    public class Mode
    {
        protected SudokuAlgorithm _algorithm;
        protected Sudoku _sudoku;
        protected TimeSpan _timeTaken;

        public Mode(SudokuAlgorithm algorithm, Sudoku sudoku)
        {
            _algorithm = algorithm;
            _sudoku = sudoku;
        }

        public virtual void printInput()
        {
            Console.WriteLine(new string('_', Console.WindowWidth));
            Console.WriteLine("Input:");
            _sudoku.Print();
        }

        public virtual void printOutput(Sudoku solved)
        {
            Console.WriteLine("\nSolved Output:");
            solved.Print();
            Console.WriteLine($"Solved in: {_timeTaken.ToString(@"mm\:ss\:fff")} min:sec:ms");
            Console.WriteLine(new string('_', Console.WindowWidth));
        }

        public virtual void run()
        {
        }
    }

    public class SingleMode : Mode
    {
        public SingleMode(SudokuAlgorithm algorithm, Sudoku sudoku) : base(algorithm, sudoku)
        {
        }

        public override void run()
        {
            Console.Clear();
            this.printInput();

            Stopwatch timer = new Stopwatch();
            timer.Start();
            (Sudoku solved, _) = _algorithm.Apply(_sudoku);
            timer.Stop();

            _timeTaken = timer.Elapsed;
            this.printOutput(solved);
        }
    }

    public class AvarageMode : Mode
    {
        private int MAX_RUNS = 50;
        private double _avarageSolveTime;

        public AvarageMode(SudokuAlgorithm algorithm, Sudoku sudoku) : base(algorithm, sudoku)
        {
        }

        public override void run()
        {
            Console.Clear();
            this.printInput();

            Stopwatch timer = new Stopwatch();
            timer.Start();

            List<int> times = new List<int>();
            Sudoku solved = _sudoku;

            for (int i = 0; i < MAX_RUNS; i++)
            {
                Stopwatch turnTimer = new Stopwatch();
                turnTimer.Start();

                (solved, _) = _algorithm.Apply(_sudoku);

                turnTimer.Stop();

                times.Add(turnTimer.Elapsed.Milliseconds);
                if (i % 10 == 0)
                {
                    Console.WriteLine($"Amount solved: {i}");
                }
            }

            timer.Stop();

            _avarageSolveTime = times.Average();
            _timeTaken = timer.Elapsed;
            ;

            this.printOutput(solved);
        }

        public void printOutput(Sudoku solved)
        {
            // Console.WriteLine(new string('_', Console.WindowWidth));
            Console.WriteLine("\nSolved Output:");
            solved.Print();

            Console.WriteLine($"Average solve time: {_avarageSolveTime} ms");
            Console.WriteLine($"With a total time of: {_timeTaken.ToString(@"mm\:ss\:fff")} min:sec:ms");
            Console.WriteLine(new string('_', Console.WindowWidth));
        }
    }
}