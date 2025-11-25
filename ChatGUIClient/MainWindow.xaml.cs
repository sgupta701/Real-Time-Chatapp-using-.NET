// ChatGUIClient/MainWindow.xaml.cs

using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;

namespace ChatGUIClient
{
    public partial class MainWindow : Window
    {
        TcpClient client = new TcpClient();
        NetworkStream? stream;

        string userName = "";
        string otherUser = "Friend";

        public MainWindow()
        {
            InitializeComponent();

            // First: perform server-based login
            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                userName = login.LoggedInUser;
            }
            else
            {
                Close();
                return;
            }

            // Next: ask for other person's display name (as before)
            NameWindow nameWin = new NameWindow();
            if (nameWin.ShowDialog() == true)
            {
                otherUser = nameWin.OtherName;
            }
            else
            {
                Close();
                return;
            }

            // Set window title to "yourname chat"
            this.Title = $"{userName} chat";

            ChatHeader.Text = otherUser;

            ConnectToServer();
        }



        private async void ConnectToServer()
        {
            await client.ConnectAsync("127.0.0.1", 5000);
            stream = client.GetStream();

            // Listen ONLY for incoming messages
            _ = Task.Run(async () =>
            {
                byte[] buffer = new byte[4096];

                while (true)
                {
                    int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytes == 0) break;

                    string full = Encoding.UTF8.GetString(buffer, 0, bytes);

                    int idx = full.IndexOf(':');
                    if (idx <= 0) continue;

                    string sender = full[..idx].Trim();
                    string text = full[(idx + 1)..].Trim();

                    // ❗ Skip your own echoed messages (fixes duplicates)
                    if (sender == userName)
                        continue;

                    Dispatcher.Invoke(() =>
                    {
                        AddMessageBubble($"{sender}: {text}", isOutgoing: false);
                    });
                }
            });
        }

        private void AddMessageBubble(string text, bool isOutgoing)
        {
            var bubble = new Border
            {
                Background = isOutgoing
                    ? new SolidColorBrush(Color.FromRgb(220, 248, 198)) // outgoing green
                    : Brushes.White,                                   // incoming white
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10),
                Margin = isOutgoing
                    ? new Thickness(80, 6, 0, 6)   // right side
                    : new Thickness(0, 6, 80, 6),  // left side
                HorizontalAlignment = isOutgoing
                    ? HorizontalAlignment.Right
                    : HorizontalAlignment.Left,
                MaxWidth = 260,
                Child = new TextBlock
                {
                    Text = text,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 14
                }
            };

            MessagesPanel.Children.Add(bubble);

            ChatScrollViewer.Dispatcher.InvokeAsync(() =>
                ChatScrollViewer.ScrollToEnd());
        }

        // Send button handler from XAML
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        // ENTER key sends message
        private void MessageBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
                e.Handled = true;
            }
        }

        private async void SendMessage()
        {
            if (stream == null) return;
            if (string.IsNullOrWhiteSpace(MessageBox.Text)) return;

            string text = MessageBox.Text.Trim();

            // Show instantly on YOUR screen
            AddMessageBubble($"You: {text}", isOutgoing: true);

            // Send to server
            string framed = $"{userName}: {text}";
            byte[] data = Encoding.UTF8.GetBytes(framed);
            await stream.WriteAsync(data, 0, data.Length);

            MessageBox.Text = "";
        }
    }
}