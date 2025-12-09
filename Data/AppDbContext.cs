using Microsoft.EntityFrameworkCore;
using Skynetz.Models;

namespace Skynetz.Data
{
  //Conexão + tabela
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaxaDeChamada> TaxaDeChamadas => Set<TaxaDeChamada>();
    public DbSet<Plano> Planos { get; set; }
  }
}
