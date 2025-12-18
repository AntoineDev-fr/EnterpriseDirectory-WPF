using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Alimea.Models;
using Microsoft.Data.Sqlite;

namespace Alimea.Services
{
    public class RandomUserService
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly int[] siteIds = { 1, 2, 3, 4, 5 };
        private static readonly int[] serviceIds = { 1, 2, 3, 4, 5 };

        public async Task<List<Salarie>> GetRandomSalariesAsync(int count = 10)
        {
            var response = await client.GetStringAsync($"https://randomuser.me/api/?results={count}&nat=fr");
            var data = JObject.Parse(response)["results"];
            var salaries = new List<Salarie>();
            var rand = new Random();

            foreach (var item in data)
            {
                var salarie = new Salarie
                {
                    Prenom = item["name"]["first"].ToString(),
                    Nom = item["name"]["last"].ToString(),
                    Email = item["email"].ToString(),
                    TelFixe = item["phone"].ToString(),
                    TelPortable = item["cell"].ToString(),
                    IdSite = siteIds[rand.Next(siteIds.Length)],
                    IdService = serviceIds[rand.Next(serviceIds.Length)]
                };

                salaries.Add(salarie);
            }

            return salaries;
        }

        public void InsererSalariesEnBase(List<Salarie> salaries)
        {
            using (var conn = new SqliteConnection("Data Source=./Data/alimea.db"))
            {
                conn.Open();

                foreach (var s in salaries)
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandText = @"INSERT INTO salaries 
                        (nom, prenom, email, tel_fixe, tel_portable, id_service, id_site)
                        VALUES (@nom, @prenom, @email, @fixe, @portable, @id_service, @id_site)";

                    cmd.Parameters.AddWithValue("@nom", s.Nom);
                    cmd.Parameters.AddWithValue("@prenom", s.Prenom);
                    cmd.Parameters.AddWithValue("@email", s.Email);
                    cmd.Parameters.AddWithValue("@fixe", s.TelFixe);
                    cmd.Parameters.AddWithValue("@portable", s.TelPortable);
                    cmd.Parameters.AddWithValue("@id_service", s.IdService);
                    cmd.Parameters.AddWithValue("@id_site", s.IdSite);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
