using AutoMapper;
using ContactManager.Application.DTOs;
using ContactManager.Application.Interfaces;
using ContactManager.Domain.Entities;
using ContactManager.Domain.Exceptions;
using ContactManager.Domain.Interfaces;

namespace ContactManager.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _repository;
    private readonly IMapper _mapper;

    public ContactService(IContactRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ContactDto> CreateAsync(CreateContactDto dto)
    {
        var contact = new Contact
        {
            Nome = dto.Nome,
            DataNascimento = dto.DataNascimento,
            Sexo = dto.Sexo,
            Ativo = true
        };

        contact.Validate();

        var created = await _repository.AddAsync(contact);
        return _mapper.Map<ContactDto>(created);
    }

    public async Task<ContactDto> GetByIdAsync(int id)
    {
        var contact = await _repository.GetByIdAsync(id);
        
        if (contact == default || !contact.Ativo)
            throw new NotFoundException($"Contato com ID {id} não encontrado.");

        return _mapper.Map<ContactDto>(contact);
    }

    public async Task<IEnumerable<ContactDto>> GetAllActiveAsync()
    {
        var contacts = await _repository.GetAllActiveAsync();
        return _mapper.Map<IEnumerable<ContactDto>>(contacts);
    }

    public async Task<ContactDto> UpdateAsync(int id, UpdateContactDto dto)
    {
        var contact = await _repository.GetByIdAsync(id);
        
        if (contact == default || !contact.Ativo)
            throw new NotFoundException($"Contato com ID {id} não encontrado.");

        contact.Nome = dto.Nome;
        contact.DataNascimento = dto.DataNascimento;
        contact.Sexo = dto.Sexo;

        contact.Validate();

        await _repository.UpdateAsync(contact);
        return _mapper.Map<ContactDto>(contact);
    }

    public async Task DeactivateAsync(int id)
    {
        var contact = await _repository.GetByIdAsync(id);
        
        if (contact == default)
            throw new NotFoundException($"Contato com Id {id} não encontrado.");

        contact.Ativo = false;
        await _repository.UpdateAsync(contact);
    }

    public async Task ActivateAsync(int id)
    {
        var contact = await _repository.GetByIdAsync(id);
        
        if (contact == default)
            throw new NotFoundException($"Contato com Id {id} não encontrado.");

        contact.Ativo = true;
        await _repository.UpdateAsync(contact);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
