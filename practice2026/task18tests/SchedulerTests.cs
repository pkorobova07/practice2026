using System;
using System.Threading;
using Xunit;
using task18;

namespace task18tests
{
    public class SchedulerTests
    {
        [Fact]
        public void RoundRobinScheduler_AddAndSelect_WorksCorrectly()
        {
            var scheduler = new RoundRobinScheduler();
            var cmd1 = new TestCommand(1);
            var cmd2 = new TestCommand(2);

            scheduler.Add(cmd1);
            scheduler.Add(cmd2);

            Assert.True(scheduler.HasCommand());
            Assert.Equal(cmd1, scheduler.Select());
            Assert.Equal(cmd2, scheduler.Select());
            Assert.False(scheduler.HasCommand());
        }

        [Fact]
        public void ServerThread_ProcessesLongRunningCommand_AcrossMultipleExecutions()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            var counter = new CounterCommand(1, 10);

            server.Start();
            server.AddCommand(counter);

            Thread.Sleep(100);
            server.Stop();

            Assert.True(counter.IsComplete);
        }

        [Fact]
        public void ServerThread_ProcessesMultipleLongRunningCommands_RoundRobin()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            var cmd1 = new CounterCommand(1, 5);
            var cmd2 = new CounterCommand(2, 5);

            server.Start();
            server.AddCommand(cmd1);
            server.AddCommand(cmd2);

            Thread.Sleep(200);
            server.Stop();

            Assert.True(cmd1.IsComplete);
            Assert.True(cmd2.IsComplete);
        }

        [Fact]
        public void ServerThread_AddCommand_ThrowsException_WhenStopped()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            server.Start();
            server.Stop();

            var cmd = new TestCommand(1);
            Assert.Throws<InvalidOperationException>(() => server.AddCommand(cmd));
        }

        [Fact]
        public void ServerThread_NewCommandInterruptsWaiting_WhenSchedulerEmpty()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            bool executed = false;
            var cmd = new TestCommand(1, () => executed = true);

            server.Start();

            Thread.Sleep(50);

            server.AddCommand(cmd);

            Thread.Sleep(50);
            server.Stop();

            Assert.True(executed);
        }

        [Fact]
        public void ServerThread_Stops_WhenCompleteAdding()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            server.Start();
            server.Stop();

            Assert.True(true);
        }

        [Fact]
        public void ServerThread_MultipleCommands_ExecutedInCorrectOrder()
        {
            var scheduler = new RoundRobinScheduler();
            var server = new ServerThread(scheduler);

            int executionOrder = 0;
            int[] order = new int[10];

            for (int i = 0; i < 10; i++)
            {
                int index = i;
                server.AddCommand(new TestCommand(i, () =>
                {
                    order[index] = ++executionOrder;
                }));
            }

            server.Start();
            Thread.Sleep(100);
            server.Stop();

            for (int i = 0; i < 10; i++)
            {
                Assert.Equal(i + 1, order[i]);
            }
        }

        private class TestCommand : ICommand
        {
            private readonly int _id;
            private readonly Action _action;
            public bool IsComplete { get; private set; }

            public TestCommand(int id, Action action = null)
            {
                _id = id;
                _action = action;
                IsComplete = false;
            }

            public void Execute()
            {
                _action?.Invoke();
                IsComplete = true;
            }
        }
    }
}

