using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.Projects;
using CollabSpaceAI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Application.DTOs.TaskDtos
{
    public class FilterTaskItemDto
    {
        public string? Status { get; set; }
        public int? ProjectId { get; set; }
        public string? AssignedToId { get; set; }
        public int? TeamId { get; set; }
    }
}
