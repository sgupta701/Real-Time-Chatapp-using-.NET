// ChatGUIClient/LoginWindow.xaml.cs

using System;
using System.Net.Sockets;
using System.Text;
using System.Windows;

namespace ChatGUIClient
{
    public partial class LoginWindow : Window
    {
        public string LoggedInUser { get; private set; } = "";
        public string ServerHost { get; private set; } = "127.0.0.1";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string server = string.IsNullOrWhiteSpace(ServerBox.Text) ? "127.0.0.1" : ServerBox.Text.Trim();
            ServerHost = server;

            string user = UsernameBox.Text.Trim();
            string pass = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Enter username and password.", "Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(server, 5000);

                var stream = client.GetStream();
                string loginCmd = $"LOGIN|{user}|{pass}";
                byte[] payload = Encoding.UTF8.GetBytes(loginCmd);
                await stream.WriteAsync(payload, 0, payload.Length);

                // wait for response
                var buffer = new byte[256];
                int read = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (read == 0) throw new Exception("No response.");

                string resp = Encoding.UTF8.GetString(buffer, 0, read);
                if (resp.StartsWith("LOGIN_OK"))
                {
                    LoggedInUser = user;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Login failed. Check credentials.", "Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                try { client.Close(); } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to server: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
