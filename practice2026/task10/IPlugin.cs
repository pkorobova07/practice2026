namespace task10
{
    public interface IPlugin
    {
        void Execute();
        string Name { get; }
    }
}

