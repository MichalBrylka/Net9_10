namespace Net9_10.Framework.Net09;

internal class InterlockedNews(DemoRunner demo) : Runnable(demo, order: 7, group: "Framework .NET 9", description: "07. Interlocked")
{
    public override void Run()
    {
        DrawLine("Interlocked with structs");

        var disconnected = new Connection(ConnectionState.Disconnected);
        Parallel.Invoke(
            () => disconnected.TryConnect(),
            () => disconnected.TryConnect(),
            () => disconnected.TryDisconnect());
        Console.WriteLine($"Final state: {disconnected.State}");



        var connected = new Connection(ConnectionState.Connected);
        Parallel.Invoke(
            () => connected.TryConnect(),
            () => connected.TryConnect(),
            () => connected.TryDisconnect());
        Console.WriteLine($"Final state: {connected.State}");
    }

    enum ConnectionState : short { Disconnected, Connecting, Connected, Disconnecting }

    class Connection(ConnectionState initalState)
    {
        private ConnectionState _state = initalState;

        public bool TryConnect()
        {
            // Atomically move from Disconnected → Connecting
            var prev = Interlocked.CompareExchange(
                ref _state,
                ConnectionState.Connecting,
                ConnectionState.Disconnected);

            if (prev != ConnectionState.Disconnected)
                return false; // Someone else is already connecting

            Console.WriteLine("Connecting...");
            Task.Delay(500).Wait(); // simulate work

            // Mark as connected
            Interlocked.Exchange(ref _state, ConnectionState.Connected);
            Console.WriteLine("Connected.");
            return true;
        }

        public bool TryDisconnect()
        {
            var prev = Interlocked.CompareExchange(
                ref _state,
                ConnectionState.Disconnecting,
                ConnectionState.Connected);

            if (prev != ConnectionState.Connected)
                return false; // Can't disconnect if not connected

            Console.WriteLine("Disconnecting...");
            Task.Delay(300).Wait();
            Interlocked.Exchange(ref _state, ConnectionState.Disconnected);
            Console.WriteLine("Disconnected.");
            return true;
        }

        public ConnectionState State => _state;
    }
}

