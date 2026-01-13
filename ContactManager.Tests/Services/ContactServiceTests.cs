using ContactManager.Application.DTOs;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Enums;
using ContactManager.Tests.Fixtures;
using Moq;
using Xunit;
using DomainValidationException = ContactManager.Domain.Exceptions.ValidationException;
using DomainNotFoundException = ContactManager.Domain.Exceptions.NotFoundException;

namespace ContactManager.Tests.Services;

public class ContactServiceTests : IClassFixture<ContactServiceFixture>
{
    private readonly ContactServiceFixture _fixture;

    public ContactServiceTests(ContactServiceFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetMocks();
    }

    // ==================== CREATE TESTS ====================

    [Fact]
    public async Task CreateAsync_ContatoMenorDeIdade_DeveLancarValidationException()
    {
        // Arrange
        var dto = new CreateContactDto
        {
            Nome = "João Silva",
            DataNascimento = DateTime.Today.AddYears(-17), // 17 anos
            Sexo = SexoEnum.Masculino
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => 
            _fixture.Service.CreateAsync(dto));

        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_DataNascimentoFutura_DeveLancarValidationException()
    {
        // Arrange
        var dto = new CreateContactDto
        {
            Nome = "Maria Santos",
            DataNascimento = DateTime.Today.AddDays(1), // Data futura
            Sexo = SexoEnum.Feminino
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => 
            _fixture.Service.CreateAsync(dto));

        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_IdadeIgualZero_DeveLancarValidationException()
    {
        // Arrange
        var dto = new CreateContactDto
        {
            Nome = "Pedro Costa",
            DataNascimento = DateTime.Today, // Nasceu hoje = 0 anos
            Sexo = SexoEnum.Masculino
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => 
            _fixture.Service.CreateAsync(dto));
        
        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ContatoValido_DeveCalcularIdadeCorretamente()
    {
        // Arrange
        var dto = _fixture.CreateContactDtoFaker.Generate();
        var contactCriado = _fixture.ContactFaker.Generate();
        contactCriado.Nome = dto.Nome;
        contactCriado.DataNascimento = dto.DataNascimento;
        contactCriado.Sexo = dto.Sexo;

        _fixture.MockRepository
            .Setup(r => r.AddAsync(It.IsAny<Contact>()))
            .ReturnsAsync(contactCriado);

        // Act
        var result = await _fixture.Service.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Nome, result.Nome);
        Assert.True(result.Idade >= 18);
        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ContatoValidoComIdadeExata18Anos_DeveCriarComSucesso()
    {
        // Arrange
        var dto = _fixture.CreateContactDtoFaker.Generate();
        dto.DataNascimento = DateTime.Today.AddYears(-18);

        var contactCriado = _fixture.ContactFaker.Generate();
        contactCriado.DataNascimento = dto.DataNascimento;

        _fixture.MockRepository
            .Setup(r => r.AddAsync(It.IsAny<Contact>()))
            .ReturnsAsync(contactCriado);

        // Act
        var result = await _fixture.Service.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(18, result.Idade);
        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ContatoCom18AnosE1Dia_DeveCriarComSucesso()
    {
        // Arrange
        var dto = _fixture.CreateContactDtoFaker.Generate();
        dto.DataNascimento = DateTime.Today.AddYears(-18).AddDays(-1);

        var contactCriado = _fixture.ContactFaker.Generate();
        contactCriado.DataNascimento = dto.DataNascimento;

        _fixture.MockRepository
            .Setup(r => r.AddAsync(It.IsAny<Contact>()))
            .ReturnsAsync(contactCriado);

        // Act
        var result = await _fixture.Service.CreateAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Idade >= 18);
        _fixture.MockRepository.Verify(r => r.AddAsync(It.IsAny<Contact>()), Times.Once);
    }

    // ==================== GET TESTS ====================

    [Fact]
    public async Task GetAllActiveAsync_NaoDeveRetornarContatosInativos()
    {
        // Arrange
        var contatosAtivos = _fixture.ContactFaker.Generate(3);

        _fixture.MockRepository
            .Setup(r => r.GetAllActiveAsync())
            .ReturnsAsync(contatosAtivos);

        // Act
        var result = await _fixture.Service.GetAllActiveAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count());
        Assert.All(result, c => Assert.True(c.Id > 0));
        _fixture.MockRepository.Verify(r => r.GetAllActiveAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ContatoAtivo_DeveRetornarContato()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        contact.Ativo = true;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        // Act
        var result = await _fixture.Service.GetByIdAsync(contact.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(contact.Id, result.Id);
        Assert.Equal(contact.Nome, result.Nome);
        _fixture.MockRepository.Verify(r => r.GetByIdAsync(contact.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ContatoInativo_DeveLancarNotFoundException()
    {
        // Arrange
        var contatoInativo = _fixture.ContactFaker.Generate();
        contatoInativo.Ativo = false;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contatoInativo.Id))
            .ReturnsAsync(contatoInativo);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainNotFoundException>(() => 
            _fixture.Service.GetByIdAsync(contatoInativo.Id));
    }

    [Fact]
    public async Task GetByIdAsync_IdInexistente_DeveLancarNotFoundException()
    {
        // Arrange
        var idInexistente = 999;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(idInexistente))
            .ReturnsAsync((Contact)null!);

        // Act & Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() => 
            _fixture.Service.GetByIdAsync(idInexistente));
    }

    // ==================== UPDATE TESTS ====================

    [Fact]
    public async Task UpdateAsync_ContatoValido_DeveAtualizarComSucesso()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        var updateDto = _fixture.UpdateContactDtoFaker.Generate();

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _fixture.MockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Contact>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _fixture.Service.UpdateAsync(contact.Id, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Nome, result.Nome);
        _fixture.MockRepository.Verify(r => r.GetByIdAsync(contact.Id), Times.Once);
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ContatoInativo_DeveLancarNotFoundException()
    {
        // Arrange
        var contatoInativo = _fixture.ContactFaker.Generate();
        contatoInativo.Ativo = false;
        var updateDto = _fixture.UpdateContactDtoFaker.Generate();

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contatoInativo.Id))
            .ReturnsAsync(contatoInativo);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<DomainNotFoundException>(() => 
            _fixture.Service.UpdateAsync(contatoInativo.Id, updateDto));

        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.IsAny<Contact>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_AlterarParaMenorDeIdade_DeveLancarValidationException()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        var updateDto = new UpdateContactDto
        {
            Nome = "Teste",
            DataNascimento = DateTime.Today.AddYears(-17),
            Sexo = SexoEnum.Masculino
        };

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        // Act & Assert
        await Assert.ThrowsAsync<DomainValidationException>(() => 
            _fixture.Service.UpdateAsync(contact.Id, updateDto));
        
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.IsAny<Contact>()), Times.Never);
    }

    // ==================== DEACTIVATE TESTS ====================

    [Fact]
    public async Task DeactivateAsync_DeveDesativarContatoComSucesso()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _fixture.MockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Contact>()))
            .Returns(Task.CompletedTask);

        // Act
        await _fixture.Service.DeactivateAsync(contact.Id);

        // Assert
        Assert.False(contact.Ativo);
        _fixture.MockRepository.Verify(r => r.GetByIdAsync(contact.Id), Times.Once);
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.Is<Contact>(c => c.Ativo == false)), Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ContatoJaInativo_DeveFuncionarSemErro()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        contact.Ativo = false;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _fixture.MockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Contact>()))
            .Returns(Task.CompletedTask);

        // Act
        await _fixture.Service.DeactivateAsync(contact.Id);

        // Assert
        Assert.False(contact.Ativo);
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.IsAny<Contact>()), Times.Once);
    }

    // ==================== ACTIVATE TESTS ====================

    [Fact]
    public async Task ActivateAsync_DeveAtivarContatoComSucesso()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        contact.Ativo = false;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _fixture.MockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Contact>()))
            .Returns(Task.CompletedTask);

        // Act
        await _fixture.Service.ActivateAsync(contact.Id);

        // Assert
        Assert.True(contact.Ativo);
        _fixture.MockRepository.Verify(r => r.GetByIdAsync(contact.Id), Times.Once);
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.Is<Contact>(c => c.Ativo == true)), Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ContatoJaAtivo_DeveFuncionarSemErro()
    {
        // Arrange
        var contact = _fixture.ContactFaker.Generate();
        contact.Ativo = true;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(contact.Id))
            .ReturnsAsync(contact);

        _fixture.MockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Contact>()))
            .Returns(Task.CompletedTask);

        // Act
        await _fixture.Service.ActivateAsync(contact.Id);

        // Assert
        Assert.True(contact.Ativo);
        _fixture.MockRepository.Verify(r => r.UpdateAsync(It.IsAny<Contact>()), Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ContatoInexistente_DeveLancarNotFoundException()
    {
        // Arrange
        var idInexistente = 999;

        _fixture.MockRepository
            .Setup(r => r.GetByIdAsync(idInexistente))
            .ReturnsAsync((Contact)null!);

        // Act & Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() => 
            _fixture.Service.ActivateAsync(idInexistente));
    }
}
