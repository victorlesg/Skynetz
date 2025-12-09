//Tabela do calculo
namespace Skynetz.Models
{
  public class SolicitacaoDeCalculo
  {
    public string Origem { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public int Minutos { get; set; }
    public int? PlanoId { get; set; }

  }
}
