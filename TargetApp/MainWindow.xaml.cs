using System.Windows;

namespace TargetApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Нажата кнопка 1! Время: " + System.DateTime.Now.ToString("HH:mm:ss");
            MessageBox.Show("Вы нажали кнопку 1!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Нажата кнопка 2! Время: " + System.DateTime.Now.ToString("HH:mm:ss");
            MessageBox.Show("Вы нажали кнопку 2!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Нажата кнопка 3! Время: " + System.DateTime.Now.ToString("HH:mm:ss");
            MessageBox.Show("Вы нажали кнопку 3!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}