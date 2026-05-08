using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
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
    public partial class Window_RecoverPassword : Window
    {

        private string _verificationCode = null!;
        private string _targetEmail = null!;

        public Window_RecoverPassword()
        {
            InitializeComponent();
        }

        private void BTN_SendCode(object sender, RoutedEventArgs e)
        {
            string email = TB_EmailRecover.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Пожалуйста, введите email", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else if (!PasswordHelper.IsValidEmail(email))
            {
                MessageBox.Show("Некорректный формат email");
                return;
            }

            var context = ArtistContext.GetContext();
            var artist = context.Artists.FirstOrDefault(a => a.Email == email);

            if (artist == null)
            {
                MessageBox.Show("Пользователь с таким email не найден", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                _targetEmail = email;

                _verificationCode = SendPasswordResetCode(email);

                MessageBox.Show($"Код подтверждения отправлен на {email}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка при смене пароля. Попробуйте позже.");
            }
        }

        public static string SendPasswordResetCode(string toEmail)
        {
            var random = new Random();
            string code = random.Next(100000, 999999).ToString();

            using (var client = new SmtpClient("smtp.mail.ru", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential("tugulevap@mail.ru",
                    "IXWyDUzhmtJUN0PAU2A1"); 

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("tugulevap@mail.ru", "Защита Л/Р"),
                    Subject = "Код подтверждения для смены пароля",
                    Body = $"<h1>Код верификации: {code}</h1><p>Этот код действителен в течение 10 минут.</p>",
                    IsBodyHtml = true,
                    BodyEncoding = Encoding.UTF8
                };

                mailMessage.To.Add(toEmail);
                client.Send(mailMessage);
            }

            return code;
        }

        private void BTN_ProcessCode(object sender, RoutedEventArgs e)
        {
            string enteredCode = TB_GetCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(enteredCode))
            {
                MessageBox.Show("Пожалуйста, введите код подтверждения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_verificationCode == enteredCode)
            {
                MessageBox.Show("Код подтверждён. Теперь установите новый пароль.", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                TB_CreateNewPassword.IsEnabled = true;
            }
            else
            {
                MessageBox.Show("Неверный код подтверждения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BTN_CreateNewPAsswordCode(object sender, RoutedEventArgs e)
        {
            string newPassword = TB_CreateNewPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Пожалуйста, введите новый пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = ArtistContext.GetContext();
                var artist = context.Artists.FirstOrDefault(a => a.Email == _targetEmail);

                if (artist != null)
                {
                    artist.Password = PasswordHelper.HashingPassword(newPassword);
                    context.SaveChanges();

                    MessageBox.Show("Пароль успешно изменён. Войдите с новым паролем.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка: пользователь не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка смены пароля: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            MainWindow mainwindow = new MainWindow();

            mainwindow.Show();

            this.Close();

            e.Handled = true;
        }
    }
}
