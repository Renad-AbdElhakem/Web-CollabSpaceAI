using CollabSpaceAI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
namespace CollabSpaceAI.Application.DTOs.TaskDtos
{
    public class CreateTaskItemDto
    {
        public int TeamId { get; set; }
        public string AssignedToId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public ProjectPriority Priority { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<IFormFile> TaskFiles { get; set; } = new();
    }
}
