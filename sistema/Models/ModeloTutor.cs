namespace ClinicaVeterinaria.Models;

// Tutor (dono do pet).
// Na listagem, Cpf traz o valor criptografado gravado no banco.
// Na edição, Cpf traz o CPF em texto (opcional) que será criptografado antes de salvar.
public class ModeloTutor
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string Email { get; set; } = "";
}
