using System;
using FactoryDocumentos.Interfaces;
using FactoryDocumentos.Factory;

namespace FactoryDocumentos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Sistema de Geração de Documentos =====");

            Console.WriteLine("1 - Relatório");
            Console.WriteLine("2 - Nota Fiscal");
            Console.WriteLine("3 - Contrato");

            Console.Write("Escolha: ");
            string opcao = Console.ReadLine();

            string tipo = "";

            switch (opcao)
            {
                case "1":
                    tipo = "relatorio";
                    break;

                case "2":
                    tipo = "nota";
                    break;

                case "3":
                    tipo = "contrato";
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }

            try
            {
                IDocumento documento = DocumentoFactory.CriarDocumento(tipo);
                documento.Gerar();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}