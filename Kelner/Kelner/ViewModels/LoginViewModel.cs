using Kelner.Services;
using System.Windows.Input;

namespace Kelner.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthenticationService _authService;
        private string _login;
        private string _password;
        private string _errorMessage;
        private bool _isLoading;

        public event Action LoginSuccess;
        public event Action NavigateToRegister;

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel(AuthenticationService authService)
        {
            _authService = authService;
            LoginCommand = new RelayCommand(_ => ExecuteLogin(), _ => !IsLoading && !string.IsNullOrEmpty(Login) && !string.IsNullOrEmpty(Password));
            RegisterCommand = new RelayCommand(_ => NavigateToRegister?.Invoke());
        }

        private void ExecuteLogin()
        {
            IsLoading = true;
            ErrorMessage = "";

            try
            {
                if (_authService.Login(Login, Password))
                {
                    LoginSuccess?.Invoke();
                }
                else
                {
                    ErrorMessage = "Niepoprawny login lub has³o.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"B³¹d logowania: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
