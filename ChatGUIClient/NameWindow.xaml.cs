// ChatGUIClient/NameWindow.xaml.cs

using System.Windows;

namespace ChatGUIClient
{
    public partial class NameWindow : Window
    {
        public string UserName { get; private set; } = "";
        public string OtherName { get; private set; } = "";

        public NameWindow()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameBox.Text) && !string.IsNullOrWhiteSpace(OtherBox.Text))
            {
                UserName = NameBox.Text.Trim();
                OtherName = OtherBox.Text.Trim();
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Please enter both names.", "Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
