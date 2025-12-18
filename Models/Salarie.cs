namespace Alimea.Models
{
    public class Salarie
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string TelFixe { get; set; }
        public string TelPortable { get; set; }
        public int IdSite { get; set; }
        public int IdService { get; set; }
    }
}
