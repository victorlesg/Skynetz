namespace Skynetz.Models
{
  public class TaxaDeChamada
  {
    public int Id { get; set; }
    public string Origem { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public decimal PrecoPorMinuto { get; set; }
  }
}
