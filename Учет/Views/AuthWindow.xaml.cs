using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Учет.ViewModels;

namespace Учет.Views
{
    public partial class AuthWindow : Window
    {
        private AuthViewModel _viewModel;

        public AuthWindow()
        {
            InitializeComponent();
            _viewModel = App.ServiceProvider.GetRequiredService<AuthViewModel>();
            DataContext = _viewModel;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Login = LoginBox.Text;
            _viewModel.Password = PasswordBox.Password;

            var success = await _viewModel.LoginAsync();

            if (success)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                ErrorText.Text = _viewModel.ErrorMessage;
                ErrorText.Visibility = Visibility.Visible;
            }
        }
    }
}