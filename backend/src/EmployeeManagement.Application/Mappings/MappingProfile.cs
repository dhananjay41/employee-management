using AutoMapper;
using EmployeeManagement.Application.DTOs.Department;
using EmployeeManagement.Application.DTOs.Employee;
using EmployeeManagement.Application.DTOs.User;
using EmployeeManagement.Application.DTOs.Role;
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Department Mappings
        CreateMap<Department, DepartmentDto>();
        CreateMap<CreateDepartmentDto, Department>();
        CreateMap<UpdateDepartmentDto, Department>();

        // Employee Mappings
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? src.Manager.FullName : null));
        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<UpdateEmployeeDto, Employee>();

        // User Mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Name));
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // Role Mappings
        CreateMap<Permission, PermissionDto>();
        CreateMap<Role, EmployeeManagement.Application.DTOs.Role.RoleDto>()
            .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src => src.RolePermissions.Select(rp => rp.Permission)));

        // Setting Mapping
        CreateMap<Setting, EmployeeManagement.Application.DTOs.Setting.SettingDto>();

        // AuditLog Mapping
        CreateMap<AuditLog, EmployeeManagement.Application.DTOs.AuditLog.AuditLogDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "System"));
    }
}
