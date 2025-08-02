using CalculoRisco.Models.Enums;

namespace CalculoRisco.Models
{
  public class Operacao
  {
    public double Valor {  get; set; }    
    public DateTime DataPagamentoEstipulada { get; set; }
    public EnumSetor Setor { get; set; }
    public EnumCategoria Categoria { get; set; }

   
  }
}
