namespace PresencaJiuJitsu.Modelos;

public class Turma
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}

public class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;
}

public class Chamada
{
    public int Id { get; set; }
    public int TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;
    public DateOnly Data { get; set; }
    public List<Presenca> Presencas { get; set; } = [];
}

public class Presenca
{
    public int ChamadaId { get; set; }
    public Chamada Chamada { get; set; } = null!;
    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;
    public bool Presente { get; set; }
}
