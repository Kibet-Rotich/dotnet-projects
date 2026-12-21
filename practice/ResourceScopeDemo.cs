public class ManagedConnection : IDisposable
{
    public string Name { get; }
     public bool IsOpen { get; private set; }

     public ManagedConnection(string name)
    {
        Name = name;
        IsOpen = true;

        Console.WriteLine($"Opened {name}");
    }

    public void Execute(string command)
    {
        if (!IsOpen)
        {
            throw new ObjectDisposedException(nameof(ManagedConnection));
        }

        Console.WriteLine($"Executing '{command}' on {Name}");
    }

    public void Dispose()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Console.WriteLine($"Disposed {Name}");
        }
    }
}