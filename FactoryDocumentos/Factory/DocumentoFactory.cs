using System;
using FactoryDocumentos.Interfaces;
using FactoryDocumentos.Models;

namespace FactoryDocumentos.Factory
{
    public class DocumentoFactory
    {
        public static IDocumento CriarDocumento(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "relatorio":
                    return new Relatorio();

                case "nota":
                    return new NotaFiscal();

                case "contrato":
                    return new Contrato();

                default:
                    throw new ArgumentException("Tipo de documento inválido.");
            }
        }
    }
}