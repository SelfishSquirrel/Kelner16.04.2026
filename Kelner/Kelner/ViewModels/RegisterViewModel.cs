using Kelner.Models;
using Kelner.Services;
using System.Windows.Input;

namespace Kelner.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly AuthenticationService _authService;
        private string _firstName;
        private string _lastName;
        private string _login;
        private string _password;
        private string _confirmPassword;
        private UserRole _selectedRole = UserRole.Waiter;
        private string _errorMessage;
        private string _successMessage;
        private bool _isLoading;

        public event Action RegistrationSuccess;
        public event Action NavigateToLogin;

        public string FirstName
        {
            get => _firstName;
            set => SetProperty(ref _firstName, value);
        }

        public string LastName
        {
            get => _lastName;
            set => SetProperty(ref _lastName, value);
        }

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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public UserRole SelectedRole
        {
            get => _selectedRole;
            set => SetProperty(ref _selectedRole, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public string SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackCommand { get; }

        public RegisterViewModel(AuthenticationService authService)
        {
            _authService = authService;
            RegisterCommand = new RelayCommand(_ => ExecuteRegister(), _ => CanRegister());
            BackCommand = new RelayCommand(_ => NavigateToLogin?.Invoke());
        }

        private bool CanRegister()
        {
            return !IsLoading &&
                   !string.IsNullOrEmpty(FirstName) &&
                   !string.IsNullOrEmpty(LastName) &&
                   !string.IsNullOrEmpty(Login) &&
                   !string.IsNullOrEmpty(Password) &&
                   Password == ConfirmPassword;
        }

        private void ExecuteRegister()
        {
            IsLoading = true;
            ErrorMessage = "";
            SuccessMessage = "";

            try
            {
                if (Password != ConfirmPassword)
                {
                    ErrorMessage = "Has³a nie s¹ identyczne.";
                    return;
                }

                if (_authService.Register(FirstName, LastName, Login, Password, SelectedRole))
                {
                    SuccessMessage = "Rejestracja pomyœlna! Mo¿esz siê zalogowaæ.";
                    ClearFields();
                    System.Threading.Thread.Sleep(1500);
                    NavigateToLogin?.Invoke();
                }
                else
                {
                    ErrorMessage = "Login ju¿ istnieje.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"B³¹d rejestracji: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ClearFields()
        {
            FirstName = "";
            LastName = "";
            Login = "";
            Password = "";
            ConfirmPassword = "";
        }
    }
}
