
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CollabSpaceAI.Application.DTOs.Meetings;
using CollabSpaceAI.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CollabSpaceAI.Infrastructure.Services
{
    public class OpenAIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenAIService(HttpClient httpClient,IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }



        public async Task<MeetingSummaryResponseDto> GenerateMeetingSummaryAsync(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
            {
                throw new ArgumentException("Meeting notes are required.");
            }

            var apiKey = _configuration["OpenAI:ApiKey"];
            var model = _configuration["OpenAI:Model"];

            if (string.IsNullOrWhiteSpace(apiKey) ||
                string.IsNullOrWhiteSpace(model))
            {
                throw new InvalidOperationException("OpenAI configuration is missing.");
            }

            var requestBody = new
            {
                model,
                response_format = new
                {
                    type = "json_object"
                },
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = """
                            You summarize project meetings.

                            Return ONLY a valid JSON object with:
                            Summary, Decisions, NextSteps,
                            Risks, ActionItems.

                            All values must be strings or null.
                            Summary must be a non-empty string.

                            Use only information in the notes.
                            Do not invent decisions, assignments,
                            deadlines, or risks.

                            Use null for information not mentioned.
                            """
                    },
                    new
                    {
                        role = "user",
                        content = notes
                    }
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post,"https://api.openai.com/v1/chat/completions");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            request.Content = JsonContent.Create(requestBody);

            //using var response = await _httpClient.SendAsync(request);

            //if (!response.IsSuccessStatusCode)
            //{
            //    throw new HttpRequestException(
            //        "AI service request failed.",
            //        null,
            //        response.StatusCode);
            //}


            using var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine(
                    $"OpenAI Status Code: {(int)response.StatusCode}");

                System.Diagnostics.Debug.WriteLine(
                    $"OpenAI Error: {errorDetails}");

                throw new HttpRequestException(
                    "AI service request failed.",
                    null,
                    response.StatusCode);
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException("AI returned an empty response.");
            }

            var result =
                JsonSerializer.Deserialize<MeetingSummaryResponseDto>(content,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (result == null || string.IsNullOrWhiteSpace(result.Summary))
            {
                throw new InvalidOperationException("AI returned an invalid summary.");
            }

            return result;
        }
    }
}
