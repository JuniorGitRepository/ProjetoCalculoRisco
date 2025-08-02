// See https://aka.ms/new-console-template for more information
using System.Globalization;
using CalculoRisco.Models;
using CalculoRisco.Models.Enums;
using CalculoRisco.Business;
using CalculoRisco.Business.Interfaces;
class Program
{
  static void Main(string[] args)
  {
    Console.WriteLine("===Projeto Cálculo Risco===");
    CalculaRisco();
  }
  static void CalculaRisco()
  {
    try
    {
      Trade trade = new();
      bool dataValida = false;

      while (!dataValida)
      {
        Console.WriteLine("Por favor informe a data de refência no formato (MM/dd/yyyy).");
        string? dataInformada = Console.ReadLine();
        if (ValidaData(dataInformada, out DateTime data))
        {
          trade.DataReferencia = data;
          string? numeroInformado;
          int quantidadeOperacoes = 0;
          while (quantidadeOperacoes <= 0)
          {
            Console.WriteLine("Por favor a quantidade de operações (numerico).");
            numeroInformado = Console.ReadLine();
            string? operacaoInformada;

            if (int.TryParse(numeroInformado, out quantidadeOperacoes))
            {
              if (quantidadeOperacoes > 0)
              {
                while (trade.Operacoes.Count < quantidadeOperacoes)
                {
                  Console.WriteLine("Informe a Operação {0}, valores separados por espaço (Valor Negociado | Setor do Cliente | Data do Próximo Pagamento). ", (trade.Operacoes.Count + 1).ToString());
                  operacaoInformada = Console.ReadLine();
                  if (ValidaOperacao(operacaoInformada, out string[]? valores))
                  {
                    if (valores != null)
                    {
                      Console.WriteLine("Operação {0} inserida com sucesso.", (trade.Operacoes.Count + 1).ToString());
                      Operacao operacao = new()
                      {
                        Valor = double.TryParse(valores[0], out var resultado) ? resultado : 0.0,
                        Setor = Enum.Parse<EnumSetor>(valores[1], ignoreCase: true),
                        DataPagamentoEstipulada = DateTime.Parse(valores[2])
                      };
                      trade.Operacoes.Add(operacao);
                    }

                  }
                }

                ICalculoRisco calculoRisco = new CalculoRisco.Business.CalculoRisco();
                calculoRisco.CalculaRisco(trade);

                Console.WriteLine("=Resultado=");
                foreach (var operacao in trade.Operacoes)
                {
                  Console.WriteLine(operacao.Categoria.ToString());
                }

              }
            }
          }
          Console.WriteLine("Muito Obrigado");
          dataValida = true;

        }
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Erro inesperado: {ex.Message}");      
    }    
  }

  static bool ValidaOperacao(string? operacao, out string[]? valores)
  {
  
    valores = null;
    if (!string.IsNullOrEmpty(operacao))
    {
      valores = operacao.Split(" ");
      if (!double.TryParse(valores[0], out var resultado)) 
      {
        Console.WriteLine("{0} não é um valor válido.",valores[0]);
        return false;
      }
      else
      {
        if(resultado<=(double)(int)EnumValorBaseCalculoRisco.ValorBaseCalculo)
        {
          Console.WriteLine("O valor informado {0} deve ser maior do que {1}.", valores[0], (int)EnumValorBaseCalculoRisco.ValorBaseCalculo);
          return false;
        }
      }

      if(!Enum.TryParse<EnumSetor>(valores[1],ignoreCase:false, out EnumSetor setor))
      {
        string mensagem = "Os setores possíveis para serem informados deve ser um dos seguintes: ";
        foreach (EnumSetor enumSetor in Enum.GetValues(typeof(EnumSetor)))
        {
          mensagem += enumSetor.ToString() + "|";
        }

        mensagem = mensagem.Remove(mensagem.LastIndexOf("|")) + ".";
        Console.WriteLine(mensagem);
        return false;
      }

      if (!ValidaData(valores[2], out DateTime data))
      {
        Console.WriteLine("Inoforme uma data válida no padrão: MM/dd/yyyy.");
        return false;
      }

      return true;
    }

    
    return false;
  }
  static bool ValidaData(string? dataInformada, out DateTime data)
  {
    bool dataValida = DateTime.TryParseExact(dataInformada??"", "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out data);
    return dataValida;
  }
}