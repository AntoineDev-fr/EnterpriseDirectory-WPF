using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Annuaire.Services;
using Microsoft.EntityFrameworkCore;

namespace Annuaire.Views
{
    public partial class Annuaire : Window
    {
        private readonly AnnuaireContext _context;

        public Annuaire()
        {
            InitializeComponent();
            _context = new AnnuaireContext();

            var salaries = _context.Salaries
                .Include(s => s.Service)
                .Include(s => s.Site)
                .Select(s => new SalarieDetailViewModel
                {
                    Nom = s.Nom,
                    Prenom = s.Prenom,
                    TelephoneFixe = s.TelephoneFixe,
                    TelephonePortable = s.TelephonePortable,
                    Email = s.Email,
                    ServiceNom = s.Service.Nom,
                    SiteVille = s.Site.Ville
                })
                .ToList();

            var sites = _context.Sites.ToList();
            var services = _context.Services.ToList();

            DataContext = new
            {
                SalarieDetail = salaries,
                Sites = sites,
                Services = services
            };
        }

        




    }
}
