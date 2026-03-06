using System;
using FactoryDocumentos.Interfaces;

namespace FactoryDocumentos.Models
{
    public class Relatorio : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Relatório gerado com sucesso.");
        }
    }
}