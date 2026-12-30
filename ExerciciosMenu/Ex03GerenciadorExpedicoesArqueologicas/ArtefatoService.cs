using System;
using System.Collections.Generic;

namespace Ex03GerenciadorExpedicoesArqueologicas;

public class ArtefatoService : IArtefatoService
{
    private readonly List<ArtefatoModel> artefatosList = new List<ArtefatoModel>();

    public void RegistrarArtefato()
    {
        // criando um novo artefato
        ArtefatoModel artefato = new ArtefatoModel();

        Console.Write("Código: ");
        artefato.Codigo = int.Parse(Console.ReadLine() ?? "");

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
        int codigo = int.Parse(Console.ReadLine() ?? "");
        foreach (var artefato in artefatosList)
        {
            if (artefato.Codigo == codigo)
            {
                artefato.Info();
            }
        }
    }

    public void PesquisarPorCategoria()
    {
        string categoria = Console.ReadLine() ?? "";
        foreach (var artefato in artefatosList)
        {
            if (artefato.Categoria.Equals(categoria, StringComparison.CurrentCultureIgnoreCase))
            {
                artefato.Info();
            }
        }
    }

    public void ExibirArtefatosMaisAntigos()
    {
        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }
        // obtendo o primeiro elemento da lista
        int menorAno = artefatosList[0].Ano;

        for (int i = 0; i < artefatosList.Count; i++)
        {
            if (artefatosList[i].Ano < menorAno)
            {
                menorAno = artefatosList[i].Ano;
            }
        }

        foreach (var artefato in artefatosList)
        {
            if (artefato.Ano == menorAno)
            {
                artefato.Info();
            }
        }
    }

    public void ExibirArtefatosDeUmLocal()
    {

        if (artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALERTA! A lista está vazia");
            return;
        }

        Console.WriteLine("Digite o local dos artefatos: ");
        string local = Console.ReadLine().Trim().ToLower();

        bool encontrado = false;
        foreach (var artefato in artefatosList)
        {
            if (artefato.Local.ToLower() != null && artefato.Local.Contains(local, StringComparison.OrdinalIgnoreCase))
            {
                artefato.Info();
                encontrado = true;
            }
        }
        if (!encontrado)
        {
            Utils.MensagemErro("ERRO! Não existe um artefato encontrado neste local na lista");
        }
    }

    public void OrdenarPorImportanciaHistorica()
    {
        if(artefatosList.Count == 0)
        {
            Utils.MensagemAlerta("ALETA! A lista está vazia");
        }
        int maiorValorIH = artefatosList[0].NivelImportanciaHistorica;
        for(int i = 0; i < artefatosList.Count; i++)
        {
            if(artefatosList[i].NivelImportanciaHistorica > maiorValorIH)
            {
                maiorValorIH = artefatosList[i].NivelImportanciaHistorica;
            }

            foreach (var artefato in artefatosList)
            {
                if(artefato.NivelImportanciaHistorica == maiorValorIH)
                {
                    artefato.Info();
                }
            }
        }
    }
}
