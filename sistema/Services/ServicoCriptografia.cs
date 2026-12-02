using System.Security.Cryptography;
using System.Text;

namespace ClinicaVeterinaria.Services;

// Criptografia (SHA-256) de senhas e CPFs, compatível com SHA2('...', 256) do MySQL
// usado no script saep_db.sql (LGPD).
public class ServicoCriptografia
{
    public string Criptografar(string texto)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    // Mantém só os dígitos do CPF (remove pontos e traço) antes de criptografar.
    public string SomenteDigitos(string texto)
    {
        return new string(texto.Where(char.IsDigit).ToArray());
    }

    public string CriptografarCpf(string cpf)
    {
        return Criptografar(SomenteDigitos(cpf));
    }
}
