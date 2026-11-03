using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Domain.Entities.File
{
    public class ProjectFile : FileBase
    {
        public Guid UploadedById { get; set; }
        public ApplicationUser UploadedBy { get; set; } = null!;

        public Guid ProjectId { get; set; }
        public Project Project { get; set; } = null!;
    }
}
