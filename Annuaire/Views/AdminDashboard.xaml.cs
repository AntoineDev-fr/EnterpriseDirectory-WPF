using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.IO; 
using Annuaire.Services;


namespace Annuaire.Views
{
    public partial class AdminDashboard : Window
    {
        private readonly AnnuaireContext _context;

        public AdminDashboard()
        {
            InitializeComponent();
            _context = new AnnuaireContext();
            InitData();
            ApplyFilters();
        }

        private void InitData()
        {
            // Charger grilles
            SitesGrid.ItemsSource = _context.Sites.ToList();
            ServicesGrid.ItemsSource = _context.Services.ToList();

            // Charger filtres avec "Tous"
            var sites = _context.Sites.ToList();
            sites.Insert(0, new Site { Id = 0, Ville = "Tous" });
            SiteFilter.ItemsSource = sites;
            SiteFilter.SelectedIndex = 0;

            var services = _context.Services.ToList();
            services.Insert(0, new Service { Id = 0, Nom = "Tous" });
            ServiceFilter.ItemsSource = services;
            ServiceFilter.SelectedIndex = 0;
        }
        private void FilterChanged(object sender, EventArgs e) => ApplyFilters();

        private void ApplyFilters()
        {
            var query = _context.Salaries
                .Include(s => s.Service)
                .Include(s => s.Site)
                .AsQueryable();

            if (SiteFilter.SelectedValue is int siteId && siteId != 0)
                query = query.Where(s => s.SiteId == siteId);

            if (ServiceFilter.SelectedValue is int serviceId && serviceId != 0)
                query = query.Where(s => s.ServiceId == serviceId);

            if (!string.IsNullOrWhiteSpace(NameFilter.Text))
            {
                string filter = NameFilter.Text.ToLower();
                query = query.Where(s =>
                    s.Nom.ToLower().StartsWith(filter) ||
                    s.Prenom.ToLower().StartsWith(filter));
            }

            SalariesGrid.ItemsSource = query.ToList();
        }

        private void AjouterSalarie_Click(object sender, RoutedEventArgs e)
        {
            var services = _context.Services.ToList();
            var sites = _context.Sites.ToList();

            var addWindow = new AddSalarieWindow(services, sites);
            if (addWindow.ShowDialog() == true)
            {
                var newSalarie = new Salarie
                {
                    Nom = addWindow.Nom,
                    Prenom = addWindow.Prenom,
                    TelephoneFixe = addWindow.TelephoneFixe,
                    TelephonePortable = addWindow.TelephonePortable,
                    Email = addWindow.Email,
                    ServiceId = addWindow.ServiceId,
                    SiteId = addWindow.SiteId
                };

                _context.Salaries.Add(newSalarie);
                _context.SaveChanges();

                ApplyFilters();
                MessageBox.Show("Salarié ajouté avec succès !");
            }
        }

        private void ModifierSalarie_Click(object sender, RoutedEventArgs e)
        {
            var selected = SalariesGrid.SelectedItem as Salarie;
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un salarié à modifier.");
                return;
            }

            var services = _context.Services.ToList();
            var sites = _context.Sites.ToList();

            var editWindow = new EditSalarieWindow(selected, services, sites);
            if (editWindow.ShowDialog() == true)
            {
                selected.Nom = editWindow.Nom;
                selected.Prenom = editWindow.Prenom;
                selected.TelephoneFixe = editWindow.TelephoneFixe;
                selected.TelephonePortable = editWindow.TelephonePortable;
                selected.Email = editWindow.Email;
                selected.ServiceId = editWindow.ServiceId;
                selected.SiteId = editWindow.SiteId;

                _context.Salaries.Update(selected);
                _context.SaveChanges();

                SalariesGrid.Items.Refresh();
                MessageBox.Show("Salarié modifié avec succès !");
            }
        }

        private void SupprimerSalarie_Click(object sender, RoutedEventArgs e)
        {
            var selected = SalariesGrid.SelectedItem as Salarie;
            if (selected != null)
            {
                if (MessageBox.Show("Confirmer la suppression ?", "Supprimer",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _context.Salaries.Remove(selected);
                    _context.SaveChanges();

                    var list = SalariesGrid.ItemsSource.Cast<Salarie>().ToList();
                    list.Remove(selected);
                    SalariesGrid.ItemsSource = null;
                    SalariesGrid.ItemsSource = list;

                    MessageBox.Show("Salarié supprimé avec succès !");
                }
            }
        }

        private async void GenererSalaries_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Combien de salariés voulez-vous générer ?",
                    "Génération de salariés",
                    "5");

                if (!int.TryParse(input, out int count) || count <= 0)
                {
                    MessageBox.Show("Veuillez entrer un nombre valide !");
                    return;
                }

                using var client = new HttpClient();
                string json = await client.GetStringAsync($"https://randomuser.me/api/?results={count}&nat=fr");

                using var doc = JsonDocument.Parse(json);
                var results = doc.RootElement.GetProperty("results").EnumerateArray();

                var services = _context.Services.ToList();
                var sites = _context.Sites.ToList();
                var rnd = new Random();

                foreach (var r in results)
                {
                    string nom = r.GetProperty("name").GetProperty("last").GetString();
                    string prenom = r.GetProperty("name").GetProperty("first").GetString();
                    string email = r.GetProperty("email").GetString();

                    email = $"{email.Split('@')[0]}_{Guid.NewGuid().ToString().Substring(0, 6)}@{email.Split('@')[1]}";

                    string fixe = r.GetProperty("phone").GetString();
                    string portable = r.GetProperty("cell").GetString();

                    var service = services[rnd.Next(services.Count)];
                    var site = sites[rnd.Next(sites.Count)];

                    var salarie = new Salarie
                    {
                        Nom = nom,
                        Prenom = prenom,
                        Email = email,
                        TelephoneFixe = fixe,
                        TelephonePortable = portable,
                        ServiceId = service.Id,
                        SiteId = site.Id
                    };

                    _context.Salaries.Add(salarie);
                }

                try
                {
                    _context.SaveChanges();
                    ApplyFilters();
                    MessageBox.Show($"{count} salariés générés avec succès !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'enregistrement : {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération : {ex.Message}");
            }
        }


        private void AjouterSite_Click(object sender, RoutedEventArgs e)
        {
            var addSiteWindow = new AddSiteWindow();
            if (addSiteWindow.ShowDialog() == true)
            {
                var newSite = new Site { Ville = addSiteWindow.Ville };
                _context.Sites.Add(newSite);
                _context.SaveChanges();

                var sites = SitesGrid.ItemsSource.Cast<Site>().ToList();
                sites.Add(newSite);
                SitesGrid.ItemsSource = null;
                SitesGrid.ItemsSource = sites;

                var siteFilterList = SiteFilter.ItemsSource.Cast<Site>().ToList();
                siteFilterList.Add(newSite);
                SiteFilter.ItemsSource = null;
                SiteFilter.ItemsSource = siteFilterList;

                MessageBox.Show("Site ajouté avec succès !");
            }
        }

        private void ModifierSite_Click(object sender, RoutedEventArgs e)
        {
            var selected = SitesGrid.SelectedItem as Site;
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un site à modifier.");
                return;
            }

            var editWindow = new EditSiteWindow(selected.Ville);
            if (editWindow.ShowDialog() == true)
            {
                selected.Ville = editWindow.Ville;
                _context.Sites.Update(selected);
                _context.SaveChanges();

                SitesGrid.Items.Refresh();
                SiteFilter.Items.Refresh();

                MessageBox.Show("Site modifié avec succès !");
            }
        }

        private void SupprimerSite_Click(object sender, RoutedEventArgs e)
        {
            var selected = SitesGrid.SelectedItem as Site;
            if (selected != null)
            {
                if (MessageBox.Show("Confirmer la suppression ?", "Supprimer",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _context.Sites.Remove(selected);
                    _context.SaveChanges();

                    var sites = SitesGrid.ItemsSource.Cast<Site>().ToList();
                    sites.Remove(selected);
                    SitesGrid.ItemsSource = null;
                    SitesGrid.ItemsSource = sites;

                    var siteFilterList = SiteFilter.ItemsSource.Cast<Site>().ToList();
                    siteFilterList.RemoveAll(s => s.Id == selected.Id);
                    SiteFilter.ItemsSource = null;
                    SiteFilter.ItemsSource = siteFilterList;

                    MessageBox.Show("Site supprimé avec succès !");
                }
            }
        }

        private void AjouterService_Click(object sender, RoutedEventArgs e)
        {
            var addServiceWindow = new AddServiceWindow();
            if (addServiceWindow.ShowDialog() == true)
            {
                var newService = new Service { Nom = addServiceWindow.NomService };
                _context.Services.Add(newService);
                _context.SaveChanges();

                var services = ServicesGrid.ItemsSource.Cast<Service>().ToList();
                services.Add(newService);
                ServicesGrid.ItemsSource = null;
                ServicesGrid.ItemsSource = services;

                var serviceFilterList = ServiceFilter.ItemsSource.Cast<Service>().ToList();
                serviceFilterList.Add(newService);
                ServiceFilter.ItemsSource = null;
                ServiceFilter.ItemsSource = serviceFilterList;

                MessageBox.Show("Service ajouté avec succès !");
            }
        }

        private void ModifierService_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServicesGrid.SelectedItem as Service;
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un service à modifier.");
                return;
            }

            var editWindow = new EditServiceWindow(selected.Nom);
            if (editWindow.ShowDialog() == true)
            {
                selected.Nom = editWindow.NomService;
                _context.Services.Update(selected);
                _context.SaveChanges();

                ServicesGrid.Items.Refresh();
                ServiceFilter.Items.Refresh();

                MessageBox.Show("Service modifié avec succès !");
            }
        }

        private void SupprimerService_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServicesGrid.SelectedItem as Service;
            if (selected != null)
            {
                if (MessageBox.Show("Confirmer la suppression ?", "Supprimer",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _context.Services.Remove(selected);
                    _context.SaveChanges();

                    var services = ServicesGrid.ItemsSource.Cast<Service>().ToList();
                    services.Remove(selected);
                    ServicesGrid.ItemsSource = null;
                    ServicesGrid.ItemsSource = services;

                    var serviceFilterList = ServiceFilter.ItemsSource.Cast<Service>().ToList();
                    serviceFilterList.RemoveAll(s => s.Id == selected.Id);
                    ServiceFilter.ItemsSource = null;
                    ServiceFilter.ItemsSource = serviceFilterList;

                    MessageBox.Show("Service supprimé avec succès !");
                }
            }
        }
        private void ExporterPdf_Click(object sender, RoutedEventArgs e)
        {
            if (SalariesGrid.SelectedItem is Salarie salarie)
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"{salarie.Nom}_{salarie.Prenom}.pdf",
                    DefaultExt = ".pdf",
                    Filter = "Fichiers PDF (*.pdf)|*.pdf"
                };

                if (dialog.ShowDialog() == true)
                {
                    var folder = System.IO.Path.GetDirectoryName(dialog.FileName);
                    var path = PdfService.Generate(salarie, folder);

                    MessageBox.Show($"✅ PDF généré : {path}", "Succès",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("⚠️ Veuillez sélectionner un salarié !");
            }
        }




    }
}
