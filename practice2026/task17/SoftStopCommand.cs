using System;

namespace task17
{
    public class SoftStopCommand : ICommand
    {
        private readonly ServerThread _serverThread;

        public SoftStopCommand(ServerThread serverThread)
        {
            _serverThread = serverThread ?? throw new ArgumentNullException(nameof(serverThread));
        }

        public void Execute()
        {
            
            if (Thread.CurrentThread != _serverThread.GetType().GetField("_thread",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_serverThread) as Thread)
            {
                throw new InvalidOperationException("SoftStop command must be executed in the target thread.");
            }

            _serverThread.SoftStop();
        }
    }
}
