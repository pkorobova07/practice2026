using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task17
{
    public class ServerThread
    {
        private readonly BlockingCollection<ICommand> _commandQueue;
        private readonly Thread _thread;
        private bool _isRunning;
        private bool _softStopRequested;

        public ServerThread()
        {
            _commandQueue = new BlockingCollection<ICommand>();
            _thread = new Thread(Run);
            _isRunning = true;
            _softStopRequested = false;
        }

        public void Start()
        {
            _thread.Start();
        }

        public void AddCommand(ICommand command)
        {
            if (!_isRunning)
                throw new InvalidOperationException("ServerThread is stopped.");

            _commandQueue.Add(command);
        }

        public void Stop(bool immediate = true)
        {
            if (!_isRunning)
                return;

            if (immediate)
            {
                _commandQueue.Add(new HardStopCommand(this));
            }
            else
            {
                _commandQueue.Add(new SoftStopCommand(this));
            }
        }

        private void Run()
        {
            while (_isRunning)
            {
                try
                {
                    if (_commandQueue.TryTake(out ICommand command, Timeout.Infinite))
                    {
                        try
                        {
                            command.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка выполнения команды: {ex.Message}");
                        }
                    }
                }
                catch (ThreadAbortException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка потока: {ex.Message}");
                }
            }
        }

        public void HardStop()
        {
            _isRunning = false;
            _thread.Join(100);
        }

        public void SoftStop()
        {
            _softStopRequested = true;
            while (_commandQueue.Count > 0)
            {
                Thread.Sleep(10);
            }
            _isRunning = false;
            _thread.Join(100);
        }

        public bool IsRunning => _isRunning;
        public bool IsSoftStopRequested => _softStopRequested;
    }
}

