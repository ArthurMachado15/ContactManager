using AutoMapper;
using ContactManager.Application.DTOs;
using ContactManager.Domain.Entities;

namespace ContactManager.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Contact, ContactDto>();
        CreateMap<CreateContactDto, Contact>();
        CreateMap<UpdateContactDto, Contact>();
    }
}
