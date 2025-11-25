// ChatServer/Program.cs
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Data.Sqlite;

class Program
{

    static readonly Dictionary<TcpClient, string> clients = new();
    static readonly object clientsLock = new();

    static string DbFile = "users.db";

    static async Task Main()
    {
        EnsureDatabase();

        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Server started on port 5000...");

        while (true)
        {
            var tcp = await server.AcceptTcpClientAsync();
            Console.WriteLine("A client connected!");
            _ = HandleClient(tcp);
        }
    }

    static void EnsureDatabase()
    {
        if (!File.Exists(DbFile))
        {
            Console.WriteLine("Database not found. Creating and seeding demo users...");
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE users (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    username TEXT NOT NULL UNIQUE,
                    password TEXT NOT NULL
                );
            ";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "INSERT INTO users (username, password) VALUES ('saumya','1234'), ('ritika','abcd');";
            cmd.ExecuteNonQuery();

            conn.Close();
            Console.WriteLine("Database created with demo users: saumya/1234, ritika/abcd");
        }
        else
        {
            Console.WriteLine("Using existing database: " + DbFile);
        }
    }

    static async Task HandleClient(TcpClient tcp)
    {
        var stream = tcp.GetStream();
        var buffer = new byte[4096];
        string? authenticatedUser = null;

        try
        {
            var bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytes == 0) return;

            var first = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();
            if (first.StartsWith("LOGIN|"))
            {
                var parts = first.Split('|', 3);
                if (parts.Length == 3)
                {
                    var uname = parts[1].Trim();
                    var pwd = parts[2].Trim();

                    if (ValidateCredentials(uname, pwd))
                    {
                        var ok = Encoding.UTF8.GetBytes("LOGIN_OK");
                        await stream.WriteAsync(ok, 0, ok.Length);

                        authenticatedUser = uname;
                        lock (clientsLock) clients[tcp] = authenticatedUser;
                        Console.WriteLine($"User '{authenticatedUser}' logged in.");

                        BroadcastSystemMessage($"{authenticatedUser} joined the chat.", tcp);
                    }
                    else
                    {
                        var fail = Encoding.UTF8.GetBytes("LOGIN_FAIL");
                        await stream.WriteAsync(fail, 0, fail.Length);
                        Console.WriteLine($"Failed login for '{uname}'. Closing connection.");
                        tcp.Close();
                        return;
                    }
                }
                else
                {
                    var fail = Encoding.UTF8.GetBytes("LOGIN_FAIL");
                    await stream.WriteAsync(fail, 0, fail.Length);
                    tcp.Close();
                    return;
                }
            }
            else
            {
                var fail = Encoding.UTF8.GetBytes("LOGIN_FAIL");
                await stream.WriteAsync(fail, 0, fail.Length);
                tcp.Close();
                return;
            }

            while (true)
            {
                int count = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (count == 0) break;

                var message = Encoding.UTF8.GetString(buffer, 0, count);
                Console.WriteLine($"Received from {authenticatedUser}: {message}");

                byte[] data = Encoding.UTF8.GetBytes(message);
                KeyValuePair<TcpClient, string>[] snapshot;
                lock (clientsLock) snapshot = clients.ToArray();

                foreach (var kv in snapshot)
                {
                    var client = kv.Key;
                    if (client == tcp) continue;

                    try
                    {
                        await client.GetStream().WriteAsync(data, 0, data.Length);
                    }
                    catch
                    {
                        lock (clientsLock) clients.Remove(client);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Client error: " + ex.Message);
        }
        finally
        {
            if (authenticatedUser != null)
            {
                Console.WriteLine($"{authenticatedUser} disconnected.");
                BroadcastSystemMessage($"{authenticatedUser} left the chat.", tcp);
            }

            lock (clientsLock) clients.Remove(tcp);
            try { tcp.Close(); } catch { }
        }
    }

    static void BroadcastSystemMessage(string text, TcpClient except = null)
    {
        var sys = Encoding.UTF8.GetBytes($"System: {text}");
        KeyValuePair<TcpClient, string>[] snapshot;
        lock (clientsLock) snapshot = clients.ToArray();

        foreach (var kv in snapshot)
        {
            var client = kv.Key;
            if (except != null && client == except) continue;
            try
            {
                client.GetStream().Write(sys, 0, sys.Length);
            }
            catch
            {
                lock (clientsLock) clients.Remove(client);
            }
        }
    }

    static bool ValidateCredentials(string username, string password)
    {
        try
        {
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(1) FROM users WHERE username = $u AND password = $p";
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$p", password);

            var res = cmd.ExecuteScalar();
            conn.Close();

            if (res is long l && l > 0) return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("DB error: " + ex.Message);
        }

        return false;
    }
}
