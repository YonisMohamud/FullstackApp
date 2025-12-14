using Api.DTOs;
using AutoMapper;
using Core.Entities;
using System.Linq;

namespace Api.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Project, ProjectDto>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.Name : null))
                .ForMember(d => d.Tags, o => o.MapFrom(s => s.ProjectTags.Select(pt => pt.Tag.Name)));

            CreateMap<CreateProjectDto, Project>();
            CreateMap<UpdateProjectDto, Project>();
        }
    }
}
