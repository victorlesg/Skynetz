//Tabela do resultado
namespace Skynetz.Models
{
  public class ResultadoDoCalculo
  {
    public string Origem { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public int Minutos { get; set; }
    public int? PlanoId { get; set; }
    public string NomeDoPlano { get; set; } = string.Empty;
    public decimal? ComPlano { get; set; }
    public decimal? SemPlano { get; set; }
  }
}
