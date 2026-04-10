
using System;
using System.Collections.Generic;
using System.Linq;

class Estudante
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public List<Disciplina> Disciplinas { get; set; } = new List<Disciplina>();

    public double CalcularMediaGeral()
    {
        var medias = Disciplinas
            .Where(d => d.Notas.Count > 0)
            .Select(d => d.CalcularMedia());

        return medias.Any() ? medias.Average() : 0;
    }
}

class Disciplina
{
    public string Nome { get; set; }
    public List<double> Notas { get; set; } = new List<double>();

    public double CalcularMedia()
    {
        return Notas.Count > 0 ? Notas.Average() : 0;
    }
}

class Program
{
    static List<Estudante> estudantes = new List<Estudante>();

    static void Main()
    {
        Menu();
    }

    static void Menu()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n==== SISTEMA DE ESTUDANTES ====");
            Console.WriteLine("1 - Cadastrar estudante");
            Console.WriteLine("2 - Adicionar disciplina");
            Console.WriteLine("3 - Inserir nota");
            Console.WriteLine("4 - Ver boletim");
            Console.WriteLine("5 - Listar estudantes");
            Console.WriteLine("6 - Ranking (Top alunos)");
            Console.WriteLine("0 - Sair");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: CadastrarEstudante(); break;
                case 2: AdicionarDisciplina(); break;
                case 3: InserirNota(); break;
                case 4: MostrarBoletim(); break;
                case 5: ListarEstudantes(); break;
                case 6: MostrarRanking(); break;
            }

        } while (opcao != 0);
    }

    static void CadastrarEstudante()
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        estudantes.Add(new Estudante
        {
            Id = estudantes.Count + 1,
            Nome = nome
        });

        Console.WriteLine("✅ Estudante cadastrado!");
    }

    static Estudante BuscarEstudante()
    {
        Console.Write("ID do estudante: ");
        int id;

        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("❌ ID inválido!");
            return null;
        }

        var estudante = estudantes.FirstOrDefault(e => e.Id == id);

        if (estudante == null)
            Console.WriteLine("❌ Estudante não encontrado!");

        return estudante;
    }

    static void AdicionarDisciplina()
    {
        var e = BuscarEstudante();
        if (e == null) return;

        Console.Write("Nome da disciplina: ");
        string nome = Console.ReadLine();

        e.Disciplinas.Add(new Disciplina { Nome = nome });

        Console.WriteLine("✅ Disciplina adicionada!");
    }

    static void InserirNota()
    {
        var e = BuscarEstudante();
        if (e == null) return;

        Console.Write("Nome da disciplina: ");
        string nome = Console.ReadLine();

        var d = e.Disciplinas.FirstOrDefault(x => x.Nome == nome);

        if (d == null)
        {
            Console.WriteLine("❌ Disciplina não encontrada!");
            return;
        }

        Console.Write("Nota: ");
        double nota;

        if (double.TryParse(Console.ReadLine(), out nota))
        {
            d.Notas.Add(nota);
            Console.WriteLine("✅ Nota adicionada!");
        }
        else
        {
            Console.WriteLine("❌ Nota inválida!");
        }
    }

    static void MostrarBoletim()
    {
        var e = BuscarEstudante();
        if (e == null) return;

        Console.WriteLine($"\n📄 Boletim de {e.Nome}");

        foreach (var d in e.Disciplinas)
        {
            Console.WriteLine($"\n📚 {d.Nome}");

            if (d.Notas.Count == 0)
            {
                Console.WriteLine("Sem notas");
                continue;
            }

            Console.WriteLine("Notas: " + string.Join(", ", d.Notas));
            Console.WriteLine("Média: " + d.CalcularMedia());
        }

        Console.WriteLine($"\n🎯 Média Geral: {e.CalcularMediaGeral()}");
    }

    static void ListarEstudantes()
    {
        Console.WriteLine("\n📋 Lista de estudantes:");

        foreach (var e in estudantes)
        {
            Console.WriteLine($"{e.Id} - {e.Nome}");
        }
    }

    static void MostrarRanking()
    {
        var ranking = estudantes
            .OrderByDescending(e => e.CalcularMediaGeral())
            .ToList();

        Console.WriteLine("\n🏆 Ranking:");

        for (int i = 0; i < ranking.Count; i++)
        {
            Console.WriteLine($"{i + 1}º - {ranking[i].Nome} | Média: {ranking[i].CalcularMediaGeral()}");
        }
    }
}