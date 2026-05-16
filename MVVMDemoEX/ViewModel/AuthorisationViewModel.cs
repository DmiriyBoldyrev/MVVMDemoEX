using MVVMDemoEX.Model;
using MVVMDemoEX.Other;
using MVVMDemoEX.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MVVMDemoEX.ViewModel
{
    class AuthorisationViewModel : OnPropertyChanged
    {
        #region Капча
        private object _capchaImageLeftTop = "\\Images\\back_gr3.png";
        private object _capchaImageLeft = "\\Images\\backfi.png";
        private object _capchaImageRightTop = "\\Images\\grad_back.png";
        private object _capchaImageRight = "\\Images\\grad_back1.png";
        private bool capchaFlag = false;


        public object CapchaImageLeftTop {
            get => _capchaImageLeftTop;
            set { if (value != _capchaImageLeftTop)
                { _capchaImageLeftTop = value; onPropertyChanged(); }

            }
        }

        public object CapchaImageLeft
        {
            get => _capchaImageLeft;
            set
            {
                if (value != _capchaImageLeft)
                { _capchaImageLeft = value; onPropertyChanged(); }
            }
        }

        public object CapchaImageRightTop
        {
            get => _capchaImageRightTop;
            set
            {
                if (value != _capchaImageRightTop)
                { _capchaImageRightTop = value ; onPropertyChanged(); }
            }
        }

        public object CapchaImageRight
        {
            get => _capchaImageRight; 
            set
            {
                if (value != _capchaImageRight)
                { _capchaImageRight = value; onPropertyChanged(); }

            }
        }
        #endregion

        #region Вход
        private string _loginTextBox;
        private string _passwordTextBox;
        private string login;
        private int valueError = 0;

        public string LoginTextBox
        {
            get => _loginTextBox;
            set
            {
                if (_loginTextBox != value)
                { _loginTextBox = value; onPropertyChanged(); }

            }
        }
        public string PasswordTextBox
        {
            get => _passwordTextBox;
            set
            {
                if (_passwordTextBox != value)
                { _passwordTextBox = value; onPropertyChanged(); }

            }
        }


        #endregion

        #region Команды
        public RelayCommand MixCapchaImagesCommand { get; set; }
        public RelayCommand LoginButtonCommand { get; set; }

        public void executeLoginButton(object p)
        {
            var user = TestDBEntities.GetContext().Users.FirstOrDefault(us => us.Login == LoginTextBox);

            if (user == null)
            {
                MessageBox.Show("Такого пользователя не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (user.Login == LoginTextBox && user.IsBlocked == true)
            {
                MessageBox.Show("Ваша учетная запись заблокирована", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (user.Login == LoginTextBox && valueError >= 3)
            {
                user.IsBlocked = true;
                TestDBEntities.GetContext().SaveChanges();
                MessageBox.Show("Ваша учетная запись заблокирована", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (capchaFlag == false) {

                MessageBox.Show("Капча не пройдена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (user.Login == LoginTextBox && user.Password != PasswordTextBox)
            {
                valueError++;
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (user.Role_Id == 1 && user.IsBlocked == false)
            {
                AdminWindow adminWindow = new AdminWindow();
                adminWindow.ShowDialog();
                return;
            }
            if (user.Role_Id == 2 && user.IsBlocked == false) {

                MessageBox.Show(user.Login + " Добро пожаловать", "Вход выполнен", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


        }
        public bool canExecuteLoginButton(object p)
        {
            return true;
        }
        public void mixCapchaImagesCommandExecute(object p)
        {
            capchaFlag = !capchaFlag;
            var image = CapchaImageLeftTop;
            CapchaImageLeftTop = CapchaImageRightTop;
            CapchaImageRightTop = image;

            image = CapchaImageLeft;
            CapchaImageLeft = CapchaImageRight;
            CapchaImageRight = image;
        }
        public bool mixCapchaImagesCommandCanExecute(object p)
        {
            return true; 
        }

        public AuthorisationViewModel()
        {
            LoginButtonCommand = new RelayCommand(executeLoginButton,canExecuteLoginButton);
            MixCapchaImagesCommand = new RelayCommand(mixCapchaImagesCommandExecute,mixCapchaImagesCommandCanExecute);
        }
        #endregion

    }
}
