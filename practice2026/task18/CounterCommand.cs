using System;

namespace task18
{
    public class CounterCommand : LongRunningCommand
    {
        private readonly int _id;
        private int _counter;

        public CounterCommand(int id, int totalSteps) : base(totalSteps)
        {
            _id = id;
            _counter = 0;
        }

        protected override void DoWork()
        {
            _counter++;
            Console.WriteLine($"Command {_id}: step {_counter} of {TotalSteps}");
        }

        public int Counter => _counter;
    }
}

