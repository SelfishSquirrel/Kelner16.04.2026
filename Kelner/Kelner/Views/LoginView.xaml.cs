using System.Windows;
using Kelner.ViewModels;
using Kelner.Services;

namespace Kelner.Views
{
    public partial class LoginView : Window
    {
        public LoginView(LoginViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
