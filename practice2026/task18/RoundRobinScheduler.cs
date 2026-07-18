using System.Collections.Generic;

namespace task18
{
    public class RoundRobinScheduler : IScheduler
    {
        private readonly Queue<ICommand> _commands = new Queue<ICommand>();

        public bool HasCommand()
        {
            return _commands.Count > 0;
        }

        public ICommand Select()
        {
            if (_commands.Count == 0)
                return null;

            var command = _commands.Dequeue();
            return command;
        }

        public void Add(ICommand cmd)
        {
            if (cmd != null)
                _commands.Enqueue(cmd);
        }
    }
}
