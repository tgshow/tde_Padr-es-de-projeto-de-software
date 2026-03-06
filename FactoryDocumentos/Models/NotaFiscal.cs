using System;
using FactoryDocumentos.Interfaces;

namespace FactoryDocumentos.Models
{
    public class NotaFiscal : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Nota fiscal emitida.");
        }
    }
}