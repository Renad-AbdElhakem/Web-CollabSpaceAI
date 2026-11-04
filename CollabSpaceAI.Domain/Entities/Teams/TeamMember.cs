using CollabSpaceAI.Domain.Entities.App;
using CollabSpaceAI.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollabSpaceAI.Domain.Entities.Teams
{
    public class TeamMember 
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public DateTime JoinedAt { get; set; }
    }
}
