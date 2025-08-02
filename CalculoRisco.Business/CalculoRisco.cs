using CalculoRisco.Business.Interfaces;
using CalculoRisco.Models;
using CalculoRisco.Models.Enums;

namespace CalculoRisco.Business
{
  public class CalculoRisco : ICalculoRisco
  {
    public void CalculaRisco(Trade trade)
    {
      if (trade != null) 
      {
        if (trade.Operacoes.Count > 0) 
        {
          foreach (var operacao in trade.Operacoes) 
          {
            int totalDias = (trade.DataReferencia - operacao.DataPagamentoEstipulada).Days;
            if (totalDias > 30)
            {
              operacao.Categoria = Models.Enums.EnumCategoria.EXPIRED;
            }
            else 
            {
              if (operacao.Valor > (double)(int)EnumValorBaseCalculoRisco.ValorBaseCalculo)
              {
                if (operacao.Setor == Models.Enums.EnumSetor.Publico)
                {
                  operacao.Categoria = Models.Enums.EnumCategoria.MEDIUMRISK;
                }
                else
                {
                  operacao.Categoria = Models.Enums.EnumCategoria.HIGHRISK;
                }
              }
             
            }
          }
        }
      }
    }
  }
}
