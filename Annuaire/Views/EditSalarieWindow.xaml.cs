using System.Collections.Generic;
using System.Windows;

namespace Annuaire.Views
{
    public partial class EditSalarieWindow : Window
    {
        public string Nom { get; private set; }
        public string Prenom { get; private set; }
        public string TelephoneFixe { get; private set; }
        public string TelephonePortable { get; private set; }
        public string Email { get; private set; }
        public int ServiceId { get; private set; }
        public int SiteId { get; private set; }

        public EditSalarieWindow(Salarie salarie, List<Service> services, List<Site> sites)
        {
            InitializeComponent();

            NomTextBox.Text = salarie.Nom;
            PrenomTextBox.Text = salarie.Prenom;
            FixeTextBox.Text = salarie.TelephoneFixe;
            PortableTextBox.Text = salarie.TelephonePortable;
            EmailTextBox.Text = salarie.Email;

            ServiceComboBox.ItemsSource = services;
            SiteComboBox.ItemsSource = sites;

            ServiceComboBox.SelectedValue = salarie.ServiceId;
            SiteComboBox.SelectedValue = salarie.SiteId;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) || string.IsNullOrWhiteSpace(PrenomTextBox.Text))
            {
                MessageBox.Show("Veuillez entrer au minimum un nom et un prénom.");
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
