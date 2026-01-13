using ContactManager.Domain.Enums;

namespace ContactManager.Application.DTOs;

public class ContactDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public SexoEnum Sexo { get; set; }
    public int Idade { get; set; }
}
