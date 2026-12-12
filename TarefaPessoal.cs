using System;

public class TarefaPessoal : Tarefa
{
    public string Categoria { get; set; }

    public TarefaPessoal(string descricao, string categoria)
        : base(descricao)
    {
        Categoria = categoria;
    }

    public override void ExibirDados()
    {
        base.ExibirDados();

        Console.WriteLine("Categoria: " + Categoria);
    }
}