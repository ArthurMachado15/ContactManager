using ContactManager.Domain.Enums;

namespace ContactManager.Application.DTOs;

public class UpdateContactDto
{
    public string Nome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public SexoEnum Sexo { get; set; }
}
