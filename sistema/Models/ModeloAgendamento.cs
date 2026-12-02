namespace ClinicaVeterinaria.Models;

// Agendamento. Na atualização, apenas a Data é utilizada.
public class ModeloAgendamento
{
    public int Id { get; set; }
    public int IdPet { get; set; }
    public DateOnly Data { get; set; }
    public TimeOnly Hora { get; set; }
    public string Motivo { get; set; } = "";
}
