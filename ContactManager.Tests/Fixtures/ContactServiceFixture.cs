using AutoMapper;
using Bogus;
using ContactManager.Application.DTOs;
using ContactManager.Application.Services;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Domain.Interfaces;
using Moq;

namespace ContactManager.Tests.Fixtures;

public class ContactServiceFixture
{
    public Mock<IContactRepository> MockRepository { get; }
    public Mock<IMapper> MockMapper { get; }
    public ContactService Service { get; }
    public Faker<Contact> ContactFaker { get; }
    public Faker<CreateContactDto> CreateContactDtoFaker { get; }
    public Faker<UpdateContactDto> UpdateContactDtoFaker { get; }

    public ContactServiceFixture()
    {
        MockRepository = new Mock<IContactRepository>();
        MockMapper = new Mock<IMapper>();

        ConfigureMapper();

        Service = new ContactService(MockRepository.Object, MockMapper.Object);

        ContactFaker = new Faker<Contact>("pt_BR")
            .RuleFor(c => c.Id, f => f.Random.Int(1, 1000))
            .RuleFor(c => c.Nome, f => f.Name.FullName())
            .RuleFor(c => c.DataNascimento, f => f.Date.Past(50, DateTime.Today.AddYears(-18)))
            .RuleFor(c => c.Sexo, f => f.PickRandom<SexoEnum>())
            .RuleFor(c => c.Ativo, true);

        CreateContactDtoFaker = new Faker<CreateContactDto>("pt_BR")
            .RuleFor(c => c.Nome, f => f.Name.FullName())
            .RuleFor(c => c.DataNascimento, f => f.Date.Past(50, DateTime.Today.AddYears(-18)))
            .RuleFor(c => c.Sexo, f => f.PickRandom<SexoEnum>());

        UpdateContactDtoFaker = new Faker<UpdateContactDto>("pt_BR")
            .RuleFor(c => c.Nome, f => f.Name.FullName())
            .RuleFor(c => c.DataNascimento, f => f.Date.Past(50, DateTime.Today.AddYears(-18)))
            .RuleFor(c => c.Sexo, f => f.PickRandom<SexoEnum>());
    }

    private void ConfigureMapper()
    {
        MockMapper.Setup(m => m.Map<ContactDto>(It.IsAny<Contact>()))
            .Returns((Contact c) => new ContactDto
            {
                Id = c.Id,
                Nome = c.Nome,
                DataNascimento = c.DataNascimento,
                Sexo = c.Sexo,
                Idade = c.Idade
            });

        MockMapper.Setup(m => m.Map<IEnumerable<ContactDto>>(It.IsAny<IEnumerable<Contact>>()))
            .Returns((IEnumerable<Contact> contacts) => contacts.Select(c => new ContactDto
            {
                Id = c.Id,
                Nome = c.Nome,
                DataNascimento = c.DataNascimento,
                Sexo = c.Sexo,
                Idade = c.Idade
            }));
    }

    public void ResetMocks()
    {
        MockRepository.Reset();
        ConfigureMapper();
    }
}
