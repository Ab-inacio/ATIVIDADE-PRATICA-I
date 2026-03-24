using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> nomes = new List<string>();
        List<string> gruposMusculares = new List<string>();
        List<double> cargas = new List<double>();
        List<int> repeticoes = new List<int>();

        int opcao;

        do
        {
            ExibirMenu();
            opcao = LerOpcaoMenu();

            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    AdicionarExercicio(nomes, gruposMusculares, cargas, repeticoes);
                    break;

                case 2:
                    ListarExercicios(nomes, gruposMusculares, cargas, repeticoes);
                    break;

                case 3:
                    BuscarExercicioPorNome(nomes, gruposMusculares, cargas, repeticoes);
                    break;

                case 4:
                    FiltrarPorGrupoMuscular(nomes, gruposMusculares);
                    break;

                case 5:
                    CalcularCargaTotal(cargas);
                    break;

                case 6:
                    ExibirExercicioMaisPesado(nomes, cargas);
                    break;

                case 7:
                    RemoverExercicio(nomes, gruposMusculares, cargas, repeticoes);
                    break;

                case 0:
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

            Console.WriteLine();
        }
        while (opcao != 0);
    }

    static void ExibirMenu()
    {
        Console.WriteLine("SISTEMA DE TREINO DE ACADEMIA");
        Console.WriteLine("1 - Adicionar exercício");
        Console.WriteLine("2 - Listar exercícios");
        Console.WriteLine("3 - Buscar exercício por nome");
        Console.WriteLine("4 - Filtrar por grupo muscular");
        Console.WriteLine("5 - Calcular carga total do treino");
        Console.WriteLine("6 - Exibir exercício mais pesado");
        Console.WriteLine("7 - Remover exercício");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");
    }

    static int LerOpcaoMenu()
    {
        int opcao;
        while (!int.TryParse(Console.ReadLine(), out opcao))
        {
            Console.Write("Entrada inválida. Digite um número do menu: ");
        }
        return opcao;
    }

    static void AdicionarExercicio(
        List<string> nomes,
        List<string> gruposMusculares,
        List<double> cargas,
        List<int> repeticoes)
    {
        string nome;
        do
        {
            Console.Write("Digite o nome do exercício: ");
            nome = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("O nome não pode ser vazio.");
            }

        } while (string.IsNullOrWhiteSpace(nome));

        string grupo;
        do
        {
            Console.Write("Digite o grupo muscular: ");
            grupo = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(grupo))
            {
                Console.WriteLine("O grupo muscular não pode ser vazio.");
            }

        } while (string.IsNullOrWhiteSpace(grupo));

        double carga;
        while (true)
        {
            Console.Write("Digite a carga (kg): ");
            string entradaCarga = Console.ReadLine();

            if (double.TryParse(entradaCarga, out carga) && carga >= 0)
            {
                break;
            }

            Console.WriteLine("Carga inválida. Digite um número maior ou igual a 0.");
        }

        int repeticao;
        while (true)
        {
            Console.Write("Digite a quantidade de repetições: ");
            string entradaRepeticao = Console.ReadLine();

            if (int.TryParse(entradaRepeticao, out repeticao) && repeticao >= 1)
            {
                break;
            }

            Console.WriteLine("Repetições inválidas. Digite um número inteiro maior ou igual a 1.");
        }

        nomes.Add(nome);
        gruposMusculares.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(repeticao);

        Console.WriteLine("Exercício adicionado com sucesso.");
    }

    static void ListarExercicios(
        List<string> nomes,
        List<string> gruposMusculares,
        List<double> cargas,
        List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.WriteLine("===== LISTA DE EXERCÍCIOS =====");
        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {gruposMusculares[i]} - {cargas[i]} kg - {repeticoes[i]} repetições");
        }
    }

    static void BuscarExercicioPorNome(
        List<string> nomes,
        List<string> gruposMusculares,
        List<double> cargas,
        List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.Write("Digite o nome do exercício para buscar: ");
        string nomeBusca = Console.ReadLine()?.Trim() ?? "";

        int indice = nomes.FindIndex(n => n.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase));

        if (indice == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        Console.WriteLine("Exercício encontrado:");
        Console.WriteLine($"{nomes[indice]} - {gruposMusculares[indice]} - {cargas[indice]} kg - {repeticoes[indice]} repetições");
    }

    static void FiltrarPorGrupoMuscular(
        List<string> nomes,
        List<string> gruposMusculares)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.Write("Digite o grupo muscular para filtrar: ");
        string grupoBusca = Console.ReadLine()?.Trim() ?? "";

        var exerciciosFiltrados = nomes
            .Select((nome, indice) => new { Nome = nome, Grupo = gruposMusculares[indice] })
            .Where(x => x.Grupo.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (exerciciosFiltrados.Count == 0)
        {
            Console.WriteLine("Nenhum exercício encontrado para esse grupo muscular.");
            return;
        }

        Console.WriteLine($"Exercícios do grupo muscular '{grupoBusca}':");
        foreach (var exercicio in exerciciosFiltrados)
        {
            Console.WriteLine(exercicio.Nome);
        }
    }

    static void CalcularCargaTotal(List<double> cargas)
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double total = cargas.Sum();
        Console.WriteLine($"Carga total do treino: {total} kg");
    }

    static void ExibirExercicioMaisPesado(List<string> nomes, List<double> cargas)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double maiorCarga = cargas.Max();
        int indiceMaior = cargas.IndexOf(maiorCarga);

        Console.WriteLine($"Exercício mais pesado: {nomes[indiceMaior]} - {cargas[indiceMaior]} kg");
    }

    static void RemoverExercicio(
        List<string> nomes,
        List<string> gruposMusculares,
        List<double> cargas,
        List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.Write("Digite o nome do exercício que deseja remover: ");
        string nomeRemover = Console.ReadLine()?.Trim() ?? "";

        int indice = nomes.FindIndex(n => n.Equals(nomeRemover, StringComparison.OrdinalIgnoreCase));

        if (indice == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        nomes.RemoveAt(indice);
        gruposMusculares.RemoveAt(indice);
        cargas.RemoveAt(indice);
        repeticoes.RemoveAt(indice);

        Console.WriteLine("Exercício removido com sucesso.");
    }
}