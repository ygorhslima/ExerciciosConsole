using System;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public class Program
{
    public static void Main(string[] args)
    {
        int opcao = 0;
        var artefatoService = new ArtefatoService();

        do
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("======= Gerenciador Arqueológico =======");
            Console.ResetColor();

            Console.WriteLine("""
            [1] Registrar Artefato
            [2] Listar Artefatos
            [3] Pesquisar Artefato por codigo
            [4] Pesquisar Artefato por categoria
            [5] Exibir Artefatos mais antigos
            [6] Ordenar por Importância História
            [7] Exibir Artefatos de um local
            [8] Sair
            """);
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Utils.MensagemErro("Opção inválida! Digite um número de 1 a 8.");
                Pausar();
                continue;
            }

            switch (opcao)
            {
                case 1:
                    artefatoService.RegistrarArtefato();
                    Pausar();
                    break;
                case 2:
                    artefatoService.ListarArtefatos();
                    Pausar();
                    break;
                case 3:
                    artefatoService.PesquisarPorCodigo();
                    Pausar();
                    break;
                case 4:
                    artefatoService.PesquisarPorCategoria();
                    Pausar();
                    break;
                case 5:
                    artefatoService.ExibirArtefatosMaisAntigos();
                    Pausar();
                    break;
                case 6:
                    artefatoService.OrdenarPorImportanciaHistorica();
                    Pausar();
                    break;
                case 7:
                    artefatoService.ExibirArtefatosDeUmLocal();
                    Pausar();
                    break;
                case 8:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Saindo do programa...");
                    Console.ResetColor();
                    break;
                default:
                    Utils.MensagemAlerta("Opção inválida! Escolha entre 1 e 8.");
                    Pausar();
                    break;
            }
        } while (opcao != 8);
    }

    private static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }
}