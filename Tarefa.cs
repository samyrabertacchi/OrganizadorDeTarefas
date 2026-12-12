using System;

public abstract class Tarefa
{
    private string descricao;
    private bool concluida;

    public string Descricao
    {
        get { return descricao; }
        protected set { descricao = value; }
    }

    public bool Concluida
    {
        get { return concluida; }
        protected set { concluida = value; }
    }

    public Tarefa(string descricao)
    {
        this.descricao = descricao;
        this.concluida = false;
    }

    public void MarcarComoConcluida()
    {
        concluida = true;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine("Descrição: " + Descricao);
        Console.WriteLine("Status: " +
            (Concluida ? "Concluída" : "Pendente"));
    }
}