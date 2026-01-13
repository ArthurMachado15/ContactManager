using ContactManager.Application.DTOs;

namespace ContactManager.Application.Interfaces;

public interface IContactService
{
    Task<ContactDto> CreateAsync(CreateContactDto dto);
    Task<ContactDto> GetByIdAsync(int id);
    Task<IEnumerable<ContactDto>> GetAllActiveAsync();
    Task<ContactDto> UpdateAsync(int id, UpdateContactDto dto);
    Task DeactivateAsync(int id);
    Task ActivateAsync(int id);
    Task DeleteAsync(int id);
}
