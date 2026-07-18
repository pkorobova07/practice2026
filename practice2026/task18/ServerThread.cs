using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task18
{
    public class ServerThread
    {
        private readonly IScheduler _scheduler;
        private readonly BlockingCollection<ICommand> _newCommandQueue;
        private readonly Thread _thread;
        private bool _isRunning;
        private readonly ManualResetEventSlim _workAvailable;

        public ServerThread(IScheduler scheduler)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _newCommandQueue = new BlockingCollection<ICommand>();
            _thread = new Thread(Run);
            _isRunning = true;
            _workAvailable = new ManualResetEventSlim(false);
        }

        public void Start()
        {
            _thread.Start();
        }

        public void AddCommand(ICommand command)
        {
            if (!_isRunning)
                throw new InvalidOperationException("ServerThread is stopped.");

            _newCommandQueue.Add(command);
            _workAvailable.Set();
        }

        public void Stop()
        {
            _isRunning = false;
            _newCommandQueue.CompleteAdding();
            _workAvailable.Set();
            _thread.Join(100);
        }

        private void Run()
        {
            while (_isRunning)
            {
                ICommand command = null;

               
                if (_scheduler.HasCommand())
                {
                    command = _scheduler.Select();
                }
                else
                {
                   
                    if (!_newCommandQueue.IsAddingCompleted)
                    {
                        if (_newCommandQueue.TryTake(out ICommand newCmd, Timeout.Infinite))
                        {
                            command = newCmd;
                        }
                    }
                    else
                    {
                        break;
                    }
                }

                if (command != null)
                {
                    try
                    {
                        command.Execute();

                       
                        if (!command.IsComplete)
                        {
                            _scheduler.Add(command);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка выполнения команды: {ex.Message}");
                    }

                    
                    if (_newCommandQueue.Count == 0 && !_scheduler.HasCommand())
                    {
                        _workAvailable.Reset();
                    }
                }
            }
        }
    }
}