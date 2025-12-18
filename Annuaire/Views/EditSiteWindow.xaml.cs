using System.Windows;

namespace Annuaire.Views
{
    public partial class EditSiteWindow : Window
    {
        public string Ville { get; private set; }

        public EditSiteWindow(string currentVille)
        {
            InitializeComponent();
            VilleTextBox.Text = currentVille; 
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(VilleTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer un nom de ville.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Ville = VilleTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
