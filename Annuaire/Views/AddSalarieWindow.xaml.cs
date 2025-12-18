using System.Collections.Generic;
using System.Windows;

namespace Annuaire.Views
{
    public partial class AddSalarieWindow : Window
    {
        public string Nom { get; private set; }
        public string Prenom { get; private set; }
        public string TelephoneFixe { get; private set; }
        public string TelephonePortable { get; private set; }
        public string Email { get; private set; }
        public int ServiceId { get; private set; }
        public int SiteId { get; private set; }

        public AddSalarieWindow(List<Service> services, List<Site> sites)
        {
            InitializeComponent();

            ServiceComboBox.ItemsSource = services;
            SiteComboBox.ItemsSource = sites;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) ||
                string.IsNullOrWhiteSpace(PrenomTextBox.Text) ||
                string.IsNullOrWhiteSpace(FixeTextBox.Text) ||
                string.IsNullOrWhiteSpace(PortableTextBox.Text) ||
                string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
                ServiceComboBox.SelectedValue == null ||
                SiteComboBox.SelectedValue == null)
            {
                MessageBox.Show("Tous les champs doivent être remplis.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!EmailTextBox.Text.Contains("@"))
            {
                MessageBox.Show("L'adresse email doit contenir un '@'.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Nom = NomTextBox.Text.Trim();
            Prenom = PrenomTextBox.Text.Trim();
            TelephoneFixe = FixeTextBox.Text.Trim();
            TelephonePortable = PortableTextBox.Text.Trim();
            Email = EmailTextBox.Text.Trim();
            ServiceId = (int)ServiceComboBox.SelectedValue;
            SiteId = (int)SiteComboBox.SelectedValue;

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
