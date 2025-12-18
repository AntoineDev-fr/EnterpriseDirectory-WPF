public class Site
{
    public int Id { get; set; }
    public string Ville { get; set; }

    public ICollection<Salarie> Salaries { get; set; }
}
