using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OAIP_Labaratory_10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BTN_LogInAccount(object sender, RoutedEventArgs e)
        {
            string email = TB_Email.Text.Trim();
            string password = TB_Password.Text; 

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = ArtistContext.GetContext();
                var artist = context.Artists.FirstOrDefault(a => a.Email == email);

                if (artist == null)
                {
                    MessageBox.Show("Пользователь с таким email не найден", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else if (!PasswordHelper.IsValidEmail(email))
                {
                    MessageBox.Show("Некорректный формат email");
                    return;
                }

                if (PasswordHelper.VerifyPassword(password, artist.Password))
                {
                    MessageBox.Show($"Добро пожаловать, {artist.Name} {artist.Surname}!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Неверный пароль", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Hyperlink clickedLink = (Hyperlink)sender;

            if (clickedLink.Name == "HL_RP")
            {
                Window_RecoverPassword forgotPasswordWindow = new Window_RecoverPassword();
                forgotPasswordWindow.Show();
                this.Close();
            }
            else if (clickedLink.Name == "HL_CA")
            {
                Window_CreateAccount registerWindow = new Window_CreateAccount();
                registerWindow.Show();
                this.Close();
            }

            e.Handled = true;
        }
    }
}