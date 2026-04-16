using Kelner.Models;

namespace Kelner.Services
{
    public class AuthenticationService
    {
        private readonly DataService _dataService;
        public User CurrentUser { get; private set; }

        public AuthenticationService(DataService dataService)
        {
            _dataService = dataService;
        }

        public bool Register(string firstName, string lastName, string login, string password, UserRole role)
        {
            if (_dataService.GetUserByLogin(login) != null)
            {
                return false;
            }

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Login = login,
                PasswordHash = PasswordService.HashPassword(password),
                Role = role
            };

            _dataService.SaveUser(user);
            return true;
        }

        public bool Login(string login, string password)
        {
            var user = _dataService.GetUserByLogin(login);
            if (user == null)
            {
                return false;
            }

            if (!PasswordService.VerifyPassword(password, user.PasswordHash))
            {
                return false;
            }

            CurrentUser = user;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAuthenticated => CurrentUser != null;
    }
}
