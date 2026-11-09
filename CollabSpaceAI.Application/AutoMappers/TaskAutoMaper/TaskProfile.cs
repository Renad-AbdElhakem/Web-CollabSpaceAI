using AutoMapper;
using CollabSpaceAI.Application.DTOs.TaskDtos;
using CollabSpaceAI.Domain.Entities.Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.AutoMappers.TaskAutoMaper
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<CreateTaskItemDto, TaskItem>();
            CreateMap<TaskItem, TaskItemDto>();
        }
    }
}
