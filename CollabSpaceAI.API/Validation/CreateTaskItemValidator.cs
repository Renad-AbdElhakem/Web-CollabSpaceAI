using CollabSpaceAI.Application.DTOs.TaskDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CollabSpaceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollabSpaceAI.Application.Validation
{
    public class CreateTaskItemValidator : AbstractValidator<CreateTaskItemDto>
    {
        private readonly CollabSpaceAIDbContext _dbContext;

        public CreateTaskItemValidator(CollabSpaceAIDbContext dbContext)
        {
            _dbContext = dbContext;

            RuleFor(t => t.StartDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Start date cannot be in the past.");

            RuleFor(e => e.EndDate)
                .GreaterThanOrEqualTo(s => s.StartDate)
                   .WithMessage("End date must be greater than or equal to start date.");

            RuleFor(t => t.TeamId)
                .MustAsync(IsTeamExitsAsync)
                .WithMessage("The specified team does not exist.");
        }

        private async Task<bool> IsTeamExitsAsync(int teamId, CancellationToken token)
        {
            return await _dbContext.Teams.AnyAsync(t => t.Id == teamId);
        }
    }
}
