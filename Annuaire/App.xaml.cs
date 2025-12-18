using System.Windows;
using System.Windows.Input;

namespace Annuaire
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            OpenAnnuaire();
        }

        public void OpenAnnuaire()
        {
            var annuaire = new Views.Annuaire();
            annuaire.PreviewKeyDown += HandleShortcuts;
            annuaire.Show();
        }

        public void OpenAdmin()
        {
            var login = new Views.AdminLogin();
            if (login.ShowDialog() == true) 
            {
                var admin = new Views.AdminDashboard();
                admin.PreviewKeyDown += HandleShortcuts;
                admin.Show();
            }
        }

        private void HandleShortcuts(object sender, KeyEventArgs e)
        {
            // Ctrl+Maj+A = basculer vers admin
            if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.A)
            {
                if (sender is Window w)
                {
                    OpenAdmin();
                }
            }

            // Ctrl+Maj+Z = retour vers Annuaire
            if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.Z)
            {
                if (sender is Window w)
                {
                    OpenAnnuaire();
                }
            }
        }

    }
}
