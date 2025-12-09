using Microsoft.EntityFrameworkCore;
using Skynetz.Data;
using Skynetz.Models;

namespace Skynetz.Services
{
  public class CalculadoraDeChamada
  {
    private readonly AppDbContext _db;
    private const decimal MultiplicadorDeExecendente = 1.10m;

    public CalculadoraDeChamada(AppDbContext db) { _db = db; }

    public async Task<ResultadoDoCalculo> CalculoAsync(ResultadoDoCalculo req)
    {
      var res = new ResultadoDoCalculo
      {
        Origem = req.Origem,
        Destino = req.Destino,
        Minutos = req.Minutos
      };

      var rate = await _db.TaxaDeChamadas.FirstOrDefaultAsync(
        r => r.Origem == req.Origem && r.Destino == req.Destino
      );

      if (rate == null)
      {
        res.ComPlano = null;
        res.SemPlano = null;
        return res;
      }

      res.SemPlano = Math.Round(req.Minutos * rate.PrecoPorMinuto, 2);

      if (!req.PlanoId.HasValue)
      {
        res.ComPlano = null;
        return res;
      }

      var Plano = await _db.Planos.FindAsync(req.PlanoId.Value);

      res.NomeDoPlano = Plano?.Name ?? string.Empty;

      if (Plano == null)
      {
        res.ComPlano = null;
        return res;
      }

      var Multiplicador = Math.Max(0, req.Minutos - Plano.MinutosGratis);

      if (Multiplicador == 0)
        res.ComPlano = 0m;
      else
        res.ComPlano = Math.Round(Multiplicador * (rate.PrecoPorMinuto * MultiplicadorDeExecendente), 2);

      return res;
    }
    public async Task<List<Plano>> GetPlanosAsync() => await _db.Planos.OrderBy(p => p.MinutosGratis).ToListAsync();

  }
}
