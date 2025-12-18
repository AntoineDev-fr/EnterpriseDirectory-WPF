using System.Windows;

namespace Annuaire.Views
{
    public partial class EditServiceWindow : Window
    {
        public string NomService { get; private set; }

        public EditServiceWindow(string currentNom)
        {
            InitializeComponent();
            NomTextBox.Text = currentNom; 
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer un nom de service.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NomService = NomTextBox.Text.Trim();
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
