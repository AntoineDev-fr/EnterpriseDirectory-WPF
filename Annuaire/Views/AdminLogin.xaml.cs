using System.Windows;
using System.Windows.Controls;

namespace Annuaire.Views
{
    public partial class AdminLogin : Window
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
           
            if (PasswordBox.Password == "azerty")
            {
                var admin = new AdminDashboard();
                Close();
                admin.Show();
            }
            else
            {
                MessageBox.Show("Mot de passe incorrect.");
            }
        }
    }
}
