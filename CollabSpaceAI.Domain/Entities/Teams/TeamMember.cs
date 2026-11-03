using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Domain.Entities.Teams
{
    public class TeamMember : BaseEntity
    {
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public Guid TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public bool IsActive { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
