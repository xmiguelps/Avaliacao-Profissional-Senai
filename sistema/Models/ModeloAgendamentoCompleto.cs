namespace ClinicaVeterinaria.Models;

// Transporta juntos os dados de Agendamento + Pet + Tutor na listagem de agendamentos.
public class ModeloAgendamentoCompleto
{
    // Agendamento
    public int IdAgendamento { get; set; }
    public DateOnly Data { get; set; }
    public TimeOnly Hora { get; set; }
    public string Motivo { get; set; } = "";

    // Pet
    public int IdPet { get; set; }
    public string NomePet { get; set; } = "";
    public string Especie { get; set; } = "";
    public string Raca { get; set; } = "";
    public DateOnly DataNascimentoPet { get; set; }

    // Tutor
    public int IdTutor { get; set; }
    public string NomeTutor { get; set; } = "";
    public string CpfTutor { get; set; } = "";
    public string TelefoneTutor { get; set; } = "";
    public string EmailTutor { get; set; } = "";
}
