//ChatClient/Program.cs

using System.Net.Sockets;
using System.Text;

class Program
{
    static async Task Main()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine()!;

        TcpClient client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", 5000);
        Console.WriteLine("Connected to server!");

        NetworkStream stream = client.GetStream();

        // listen for incoming messages
        _ = Task.Run(async () =>
        {
            byte[] buffer = new byte[1024];
            while (true)
            {
                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                Console.WriteLine("\n" + msg);
            }
        });

        // send messages
        while (true)
        {
            string? message = Console.ReadLine();
            string fullMsg = $"{name}: {message}";
            byte[] data = Encoding.UTF8.GetBytes(fullMsg);
            await stream.WriteAsync(data, 0, data.Length);
        }
    }
}

