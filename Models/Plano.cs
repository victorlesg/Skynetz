//tabela do plano

namespace Skynetz.Models
{
  public class Plano
  {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MinutosGratis { get; set; }
  }
}
