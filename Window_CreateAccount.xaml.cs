using Konscious.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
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
    public partial class Window_CreateAccount : Window
    {
        public Window_CreateAccount()
        {
            InitializeComponent();
        }

        private void BTN_CreateAccount(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TB_SurnameCreate.Text) ||
                string.IsNullOrEmpty(TB_NameCreate.Text) ||
                string.IsNullOrEmpty(TB_EmailCreate.Text) ||
                string.IsNullOrEmpty(TB_PasswordCreate.Text) ||
                string.IsNullOrEmpty(TB_DateFirstExhibitionCreate.Text) ||
                string.IsNullOrEmpty(TB_ArtDirectionCreate.Text) ||
                string.IsNullOrEmpty(TB_DateOfBirthCreate.Text) ||
                string.IsNullOrEmpty(TB_PhoneCreate.Text))
            {
                MessageBox.Show("Все поля обязательны для заполнения!");
                return;
            }

            string birthdayString = TB_DateOfBirthCreate.Text;
            string dateFirstExhibitionString = TB_DateFirstExhibitionCreate.Text;

            DateTime birthday;
            DateTime dateFirstExhibition;

            bool isValidbirthday = DateTime.TryParse(birthdayString, out birthday);
            bool isValidFirstDate = DateTime.TryParse(dateFirstExhibitionString, out dateFirstExhibition);

            if (!isValidbirthday || !isValidFirstDate)
            {
                MessageBox.Show("Некорректный формат даты!");
                return;
            }
            else if (TB_PasswordCreate.Text.Length < 8)
            {
                MessageBox.Show("Пароль должен быть не менее 8 символов!");
                return;
            }
            else if (TB_NameCreate.Text.All(char.IsDigit))
            {
                MessageBox.Show("Некорректный формат имени!");
                return;
            }
            else if (TB_SurnameCreate.Text.All(char.IsDigit))
            {
                MessageBox.Show("Некорректный формат фамилии!");
                return;
            }
            else if (!TB_PhoneCreate.Text.All(char.IsDigit) || TB_PhoneCreate.Text.Length != 10)
            {
                MessageBox.Show("Некорректный формат телефона!");
                return;
            }
            else if (TB_ArtDirectionCreate.Text.All(char.IsDigit))
            {
                MessageBox.Show("Некорректный формат направления искусства!");
                return;
            }
            else if (!PasswordHelper.IsValidEmail(TB_EmailCreate.Text))
            {
                MessageBox.Show("Некорректный формат email!");
                return;
            }
            else if(birthday >= dateFirstExhibition)
            {
                MessageBox.Show("Дата рождения не может быть позже или совпадать с датой первой выставки!");
                return;
            }

            var existingArtist = ArtistContext.GetContext().Artists
                .FirstOrDefault(a => a.Email == TB_EmailCreate.Text);
            if (existingArtist != null)
            {
                MessageBox.Show("Пользователь с таким email уже существует!");
                return;
            }

            var Artist = new Artist()
            {
                Surname = TB_SurnameCreate.Text,
                Name = TB_NameCreate.Text,
                Email = TB_EmailCreate.Text,
                Password = PasswordHelper.HashingPassword(TB_PasswordCreate.Text),
                Birthday = birthday,
                Phone = TB_PhoneCreate.Text,
                ArtDirection = TB_ArtDirectionCreate.Text,
                DateFirstExhibition = dateFirstExhibition,
                Role = CB_AdminCreate.IsChecked == true ? "Admin" : "User"
            };

            try
            {
                ArtistContext.GetContext().Artists.Add(Artist);
                ArtistContext.GetContext().SaveChanges();
                MessageBox.Show("Пользователь зарегистрирован!");

                var existingWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

                if (existingWindow != null)
                {
                    existingWindow.Activate();
                }
                else
                {
                    existingWindow = new MainWindow();
                    existingWindow.Show();
                }

                this.Close();
                e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении пользователя: " + ex.Message);
                return;
            }
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            var existingWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            if (existingWindow != null)
            {
                existingWindow.Activate(); 
            }
            else
            {
                existingWindow = new MainWindow();
                existingWindow.Show();
            }

            this.Close(); 
            e.Handled = true;
        }
    }
}
