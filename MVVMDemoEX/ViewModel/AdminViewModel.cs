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
    class AdminViewModel : OnPropertyChanged
    {
        public RelayCommand OpenNewUserWindowCommand {  get; set; }
        public RelayCommand DeleteUserCommand { get; set; }
        public RelayCommand StatusIsBlockedCommand { get; set; }
        public RelayCommand OpenEditWindowCommand { get; set; }
        public RelayCommand CanselCommand { get; set; }

        #region Открыть окно создания нового пользователя
        public void OpenNewUserWindowCommandExecute(object parameter) {
        
            NewUserWindow newUserWindow = new NewUserWindow();
            newUserWindow.ShowDialog();
        }
        public bool OpenNewUserWindowCommandCanExecute(object parameter)
        {
            return true;
        }
        #endregion

        #region Удаление выбранного пользователя
        public void DeleteUserCommandExecute(object p)
        {

        }
        public bool DeleteUserCommandCanExecute(object p)
        {
            return true;
        }
        #endregion

        #region Изменение состояния блокировки
        public void StatusIsBlockedExecute(object p)
        {

        }
        public bool StatusIsBlockedCanExecute(object p)
        {
            return true;
        }
        #endregion

        #region Открытие окна с изменение данных пользователя
        public void OpenEditWindowCommandExecute(object p)
        {

        }
        public bool OpenEditWindowCanExecute(object p)
        {
            return true;
        }
        #endregion

        #region Закрытие окна админа 
        public void CanselCommandExecute(object p)
        {
            Application.Current.Shutdown();
        }
        public bool CanselCommandCanExecute(object p)
        {
            return true;
        }
        #endregion 
        public AdminViewModel() {

            OpenNewUserWindowCommand = new RelayCommand(OpenNewUserWindowCommandExecute,OpenNewUserWindowCommandCanExecute);
            DeleteUserCommand = new RelayCommand(DeleteUserCommandExecute,DeleteUserCommandCanExecute);
            StatusIsBlockedCommand = new RelayCommand(StatusIsBlockedExecute,StatusIsBlockedCanExecute);
            OpenEditWindowCommand = new RelayCommand(OpenEditWindowCommandExecute, OpenEditWindowCanExecute);
            CanselCommand = new RelayCommand(CanselCommandExecute, CanselCommandCanExecute);
        }
    }
}
