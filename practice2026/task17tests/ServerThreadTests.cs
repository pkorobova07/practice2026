using System;
using System.Threading;
using Xunit;
using task17;

namespace task17tests
{
    public class ServerThreadTests
    {
        [Fact]
        public void ServerThread_AddCommand_ExecutesCommand()
        {
            bool executed = false;
            var command = new TestCommand(() => executed = true);
            var server = new ServerThread();

            server.Start();
            server.AddCommand(command);

            Thread.Sleep(100);

            Assert.True(executed);
        }

        [Fact]
        public void ServerThread_HardStop_StopsImmediately()
        {
            bool commandExecuted = false;
            var server = new ServerThread();

            server.Start();

            for (int i = 0; i < 100; i++)
            {
                server.AddCommand(new TestCommand(() =>
                {
                    Thread.Sleep(10);
                    commandExecuted = true;
                }));
            }

            server.AddCommand(new HardStopCommand(server));

            Thread.Sleep(50);
            server.HardStop();

            Assert.True(server.IsRunning == false);
        }

        [Fact]
        public void ServerThread_SoftStop_StopsAfterQueueEmpty()
        {
            int executedCount = 0;
            var server = new ServerThread();

            server.Start();

            for (int i = 0; i < 10; i++)
            {
                server.AddCommand(new TestCommand(() =>
                {
                    Interlocked.Increment(ref executedCount);
                    Thread.Sleep(50);
                }));
            }

            server.AddCommand(new SoftStopCommand(server));

            Thread.Sleep(200);
            server.SoftStop();

            Assert.Equal(10, executedCount);
            Assert.False(server.IsRunning);
        }

        [Fact]
        public void ServerThread_AddCommand_ThrowsException_WhenStopped()
        {
            var server = new ServerThread();
            server.Start();
            server.HardStop();

            Assert.Throws<InvalidOperationException>(() =>
            {
                server.AddCommand(new TestCommand(() => { }));
            });
        }

        [Fact]
        public void ServerThread_MultipleCommands_ExecuteInOrder()
        {
            int counter = 0;
            int[] order = new int[5];
            var server = new ServerThread();

            server.Start();

            for (int i = 0; i < 5; i++)
            {
                int index = i;
                server.AddCommand(new TestCommand(() =>
                {
                    order[index] = ++counter;
                }));
            }

            server.AddCommand(new SoftStopCommand(server));

            Thread.Sleep(200);
            server.SoftStop();

            Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, order);
        }

        [Fact]
        public void ServerThread_CommandException_DoesNotCrashServer()
        {
            var server = new ServerThread();
            bool exceptionHandled = false;

            server.Start();

            server.AddCommand(new TestCommand(() =>
            {
                throw new InvalidOperationException("Test exception");
            }));

            server.AddCommand(new TestCommand(() =>
            {
                exceptionHandled = true;
            }));

            server.AddCommand(new SoftStopCommand(server));

            Thread.Sleep(200);
            server.SoftStop();

            Assert.True(exceptionHandled);
        }
    }
}
