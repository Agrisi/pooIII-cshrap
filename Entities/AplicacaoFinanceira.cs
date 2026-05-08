using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1financas.Entities
{
    internal class AplicacaoFinanceira
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public double? Valor { get; set; }
        public bool IsFinalizado { get; set; }



        public AplicacaoFinanceira()
        {
            Nome = "";
            Valor = 0;
            IsFinalizado = true;
         }

        public AplicacaoFinanceira(string? nome, double? valor, bool isFinalizado)
        {
            Nome = nome;
            Valor = valor;
            IsFinalizado = isFinalizado;
        }



    }
}
