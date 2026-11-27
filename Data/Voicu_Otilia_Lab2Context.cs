using Microsoft.EntityFrameworkCore;
using Voicu_Otilia_Lab2.Models;

public class Voicu_Otilia_Lab2Context(DbContextOptions<Voicu_Otilia_Lab2Context> options) : DbContext(options)
{
    public DbSet<Voicu_Otilia_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Voicu_Otilia_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Voicu_Otilia_Lab2.Models.Authors> Authors { get; set; } = default!;
    public DbSet<Category> Category { get; set; }
    public DbSet<BookCategory> BookCategory { get; set; }

}
