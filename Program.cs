using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa1 = new TarefaPessoal(
            "Arrumar o quarto",
            "Casa"
        );

        Tarefa tarefa2 = new TarefaEscolar(
            "Finalizar atividade",
            "Programação",
            new DateTime(2026, 12, 18)
        );

        Console.WriteLine("===== ORGANIZADOR DE TAREFAS =====");

        Console.WriteLine("\n--- TAREFA PESSOAL ---");
        tarefa1.ExibirDados();

        Console.WriteLine("\n--- TAREFA ESCOLAR ---");
        tarefa2.ExibirDados();

        tarefa1.MarcarComoConcluida();

        Console.WriteLine("\n===== DEPOIS DA CONCLUSAO =====");

        Console.WriteLine("\n--- TAREFA PESSOAL ---");
        tarefa1.ExibirDados();

        Console.WriteLine("\n--- TAREFA ESCOLAR ---");
        tarefa2.ExibirDados();

        Console.ReadKey();
    }
}