namespace ClinicaVeterinaria.Models;

// Pet. NomeTutor é preenchido apenas na listagem (JOIN com a tabela de tutores).
public class ModeloPet
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Especie { get; set; } = "";
    public string Raca { get; set; } = "";
    public DateOnly DataNascimento { get; set; }
    public int IdTutor { get; set; }
    public string NomeTutor { get; set; } = "";
}
