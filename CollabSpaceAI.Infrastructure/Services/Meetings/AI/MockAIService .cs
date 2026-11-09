
using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces.Meetings.AI;

namespace CollabSpaceAI.Infrastructure.Services.Meetings.AI
{
    public class MockAIService : IAIService
    {

        public Task<MeetingSummaryResponseDto> GenerateMeetingSummaryAsync(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
            {
                throw new ArgumentException("Meeting notes are required.");
            }

            var result = new MeetingSummaryResponseDto
            {
                Summary = "The team discussed project progress and development delays.",

                Decisions = "Project delivery was postponed by one week.",

                NextSteps = "Complete authentication and continue API testing.",

                Risks = "Frontend integration may be delayed.",

                ActionItems = "Sara will test the Meetings API by Friday."
            };

            return Task.FromResult(result);
        }


        public Task<string> AskProjectQuestionAsync(string question,string projectContext)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                throw new ArgumentException("Question is required.");
            }

            if (string.IsNullOrWhiteSpace(projectContext))
            {
                throw new ArgumentException("Project context is required.");
            }

            string answer =
                "Mock response: Project information was received. " +
                "This is a test response, not a real AI-generated answer.";

            return Task.FromResult(answer);
        }
    }
}
