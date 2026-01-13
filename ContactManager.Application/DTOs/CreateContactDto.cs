using ContactManager.Domain.Enums;

namespace ContactManager.Application.DTOs;

public class CreateContactDto
{
    public string Nome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public SexoEnum Sexo { get; set; }
}
