using System;
using FactoryDocumentos.Interfaces;

namespace FactoryDocumentos.Models
{
    public class Contrato : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Contrato criado.");
        }
    }
}