namespace CalculoRisco.Models
{
  public class Trade
  {
    public DateTime DataReferencia { get; set; }
    public List<Operacao> Operacoes { get; set; } = new List<Operacao>();
  }
}
