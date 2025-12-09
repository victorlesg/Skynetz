using Skynetz.Models;

namespace Skynetz.Data
{
  //classe static
  public static class Seeder
  {
    public static void Seed(AppDbContext db)
    {
      if (!db.TaxaDeChamadas.Any())
      {
        db.TaxaDeChamadas.AddRange(new[]
        {
          new TaxaDeChamada{Origem = "011", Destino = "016", PrecoPorMinuto = 1.90m},
          new TaxaDeChamada{Origem = "016", Destino = "011", PrecoPorMinuto = 2.90m},
          new TaxaDeChamada{Origem = "011", Destino = "017", PrecoPorMinuto = 1.70m},
          new TaxaDeChamada{Origem = "017", Destino = "011", PrecoPorMinuto = 2.70m},
          new TaxaDeChamada{Origem = "011", Destino = "018", PrecoPorMinuto = 0.90m},
          new TaxaDeChamada{Origem = "018", Destino = "011", PrecoPorMinuto = 1.90m},
        });
      }
      if (!db.Planos.Any())
      {
        db.Planos.AddRange(new[]
        {
          new Plano{Name = "Skynetz 30", MinutosGratis = 30},
          new Plano{Name = "Skynetz 60", MinutosGratis = 60},
          new Plano{Name = "Skynetz 120", MinutosGratis = 120},
        });
      }
    }
  }
}
