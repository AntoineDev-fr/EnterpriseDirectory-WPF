using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

public class AnnuaireContext : DbContext
{
    public DbSet<Salarie> Salaries { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Site> Sites { get; set; }

    private static readonly string DbPath =
        Path.Combine(AppContext.BaseDirectory, "annuaire.db");

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    public AnnuaireContext()
    {
        
        Database.EnsureCreated();
    }
}
