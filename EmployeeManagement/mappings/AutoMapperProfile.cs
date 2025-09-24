using AutoMapper;
using EmployeeManagement.models;
using EmployeeManagement.Models;

namespace EmployeeManagement.mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            
            CreateMap<EmployeeRequestDto, Employee>();

            
            CreateMap<Employee, EmployeeResponseDto>()
                .ForMember(dest => dest.DepartmentName,
                           opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.ManagerName,
                           opt => opt.MapFrom(src => src.Manager.name));
        }
    }
}
