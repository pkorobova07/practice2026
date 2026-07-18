using System;
using System.Threading;

namespace task18
{
    public abstract class LongRunningCommand : ICommand
    {
        protected int Progress { get; private set; }
        protected int TotalSteps { get; set; }
        public bool IsComplete => Progress >= TotalSteps;

        protected LongRunningCommand(int totalSteps)
        {
            TotalSteps = totalSteps;
            Progress = 0;
        }

        public void Execute()
        {
            if (IsComplete)
                return;

            DoWork();
            Progress++;
        }

        protected abstract void DoWork();
    }
} 

