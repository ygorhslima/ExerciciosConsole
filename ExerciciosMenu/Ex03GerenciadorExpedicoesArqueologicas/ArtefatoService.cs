using System;
using System.Collections.Generic;
using System.Linq;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public class ArtefatoService : IArtefatoService
{
    private readonly List<ArtefatoModel> artefatosList = [];

    public void RegistrarArtefato()
    {
        // verificar se o código está sendo duplicado
        int codigo;
        while (true)
        {
            Console.Write("Código: ");
            if (!int.TryParse(Console.ReadLine(), out codigo))
            {
                Utils.MensagemErro("Código inválido. Digite um número inteiro");
                continue;
            }
            bool codigoExiste = artefatosList.Exists(a => a.Codigo == codigo);
            if (codigoExiste)
            {
                Utils.MensagemErro($"já existe um artefato cadastrado com o código {codigo}. Digite outro");
                continue;
            }
            break;
        }

        // criando um novo artefato
        ArtefatoModel artefato = new ArtefatoModel
        {
            Codigo = codigo
        };

        Console.Write("Nome: ");
        artefato.Nome = Console.ReadLine() ?? "";

        Console.Write("local: ");
        artefato.Local = Console.ReadLine() ?? "";

        Console.Write("Ano: ");
        artefato.Ano = int.Parse(Console.ReadLine() ?? "");

        Console.Write("Categoria: ");
        artefato.Categoria = Console.ReadLine() ?? "";

        Console.Write("Nivel de Importância (1 a 5): ");
        artefato.NivelImportanciaHistorica = int.Parse(Console.ReadLine() ?? "");

        artefatosList.Add(artefato);
        Utils.MensagemSucesso("Artefato adicionado com sucesso na lista.");
    }

    public void ListarArtefatos()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("Alerta! A lista de Artefatos está vazia. Não é possível listar artefatos");
            return;
        }
        foreach (var artefato in artefatosList)
        {
            artefato.Info();
        }
    }

    public void PesquisarPorCodigo()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }
        Console.Write("Código: ");
        if (!int.TryParse(Console.ReadLine(), out int codigo))
        {
            Utils.MensagemErro("Código inválido");
            return;
        }
        var artefato = artefatosList.FirstOrDefault(a => a.Codigo == codigo);
        if (artefato is null)
        {
            Utils.MensagemErro("Artefato não encontrado");
        }
        artefato.Info();
    }

    public void PesquisarPorCategoria()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }
        Console.Write("Categoria: ");
        string categoria = (Console.ReadLine() ?? "").Trim();
        var resultado = artefatosList
            .Where(a => a.Categoria.Equals(categoria))
            .ToList();

        if (resultado.Count == 0)
        {
            Utils.MensagemErro("Nenhum artefato encontrado para essa categoria");
            return;
        }
        resultado.ForEach(a => a.Info());
    }

    public void ExibirArtefatosMaisAntigos()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }
        int menorAno = artefatosList.Min(a => a.Ano);
        foreach (var artefato in artefatosList.Where(a => a.Ano == menorAno))
            artefato.Info();
    }

    public void ExibirArtefatosDeUmLocal()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }

        Console.Write("Digite o local dos artefatos: ");
        string local = (Console.ReadLine() ?? "").Trim();

        var resultados = artefatosList.Where(a =>
            !string.IsNullOrWhiteSpace(a.Local)
            && a.Local.Contains(local)
        ).ToList();

        if (resultados.Count == 0)
        {
            Utils.MensagemErro("ERRO! Não existe um artefato encontrado neste local na lista");
            return;
        }

        resultados.ForEach(a => a.Info());
    }

    public void OrdenarPorImportanciaHistorica()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALETA! A lista está vazia");
            return;
        }
        var ordenados = artefatosList
        .OrderByDescending(a => a.NivelImportanciaHistorica)
        .ThenBy(a => a.Codigo);

        foreach (var artefato in artefatosList)
            artefato.Info();
    }
}
