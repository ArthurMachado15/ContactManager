using ContactManager.Domain.Enums;
using ContactManager.Domain.Exceptions;

namespace ContactManager.Domain.Entities;

public class Contact : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public SexoEnum Sexo { get; set; }
    public bool Ativo { get; set; } = true;
    public int Idade => ObterIdade();

    public void Validate()
    {
        ValidarDataNascimento();
        ValidarMaioridade();
    }

    private void ValidarDataNascimento()
    {
        if (DataNascimento.Date > DateTime.Today)
            throw new ValidationException("A data de nascimento não pode ser maior que a data de hoje.");
    }

    private void ValidarMaioridade()
    {
        var idade = Idade;

        if (idade <= 0)
            throw new ValidationException("A idade deve ser maior que 0.");

        if (idade < 18)
            throw new ValidationException("O contato deve ser maior de idade (18 anos ou mais).");
    }

    private int ObterIdade()
    {
        var hoje = DateTime.Today;
        var idade = hoje.Year - DataNascimento.Year;

        if (DataNascimento.Date > hoje.AddYears(-idade))
            idade--;

        return idade;
    }
}
