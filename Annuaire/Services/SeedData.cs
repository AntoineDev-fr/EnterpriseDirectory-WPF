using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

public class RandomUserSeeder
{
    private readonly AnnuaireContext _context;

    public RandomUserSeeder(AnnuaireContext context)
    {
        _context = context;
    }

    public async Task SeedSalariesAsync(int count = 20)
    {
        using var client = new HttpClient();
        var response = await client.GetStringAsync($"https://randomuser.me/api/?results={count}&nat=fr");

        using var doc = JsonDocument.Parse(response);
        var results = doc.RootElement.GetProperty("results").EnumerateArray();

        var services = _context.Services.ToList();
        var sites = _context.Sites.ToList();

        var rnd = new Random();

        foreach (var r in results)
        {
            var nom = r.GetProperty("name").GetProperty("last").GetString();
            var prenom = r.GetProperty("name").GetProperty("first").GetString();
            var email = r.GetProperty("email").GetString();
            var fixe = r.GetProperty("phone").GetString();
            var portable = r.GetProperty("cell").GetString();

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

        _context.SaveChanges();
    }
}
