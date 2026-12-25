

using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Enquiry.API.Services
{
  public class EnquiryClassificationService
  {
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public EnquiryClassificationService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
      _httpClientFactory = httpClientFactory;
      _configuration = configuration;
    }

    private async Task<string> GenerateGeminiResponseAsync(
        string prompt)
    {
      string? apiKey = _configuration["Gemini:ApiKey"];

      if (string.IsNullOrWhiteSpace(apiKey))
      {
        throw new Exception("Gemini API key is missing.");
      }

      var client = _httpClientFactory.CreateClient();

      var url =
          "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent";

      var requestBody = new
      {
        contents = new[]
          {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
      };

      string jsonBody = JsonSerializer.Serialize(requestBody);

      using var request = new HttpRequestMessage(
          HttpMethod.Post, url);

      request.Headers.Add("x-goog-api-key", apiKey);

      request.Content = new StringContent(
          jsonBody,
          Encoding.UTF8,
          "application/json");

      using var response = await client.SendAsync(request);

      string responseText =
          await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
      {
        throw new Exception(
            "Gemini API error: " + responseText);
      }

      using var document = JsonDocument.Parse(responseText);

      return document.RootElement
          .GetProperty("candidates")[0]
          .GetProperty("content")
          .GetProperty("parts")[0]
          .GetProperty("text")
          .GetString()?.Trim() ?? "Response not available.";
    }

    // 1. Enquiry Classification
    public async Task<string> ClassifyEnquiryAsync(string message)
    {
      if (string.IsNullOrWhiteSpace(message))
        throw new ArgumentException("Message is required.");

      string prompt = $"""
                Classify this customer enquiry into exactly one category:
                General, Technical, or Billing.

                Return only the category name.

                Customer message: {message}
                """;

      return await GenerateGeminiResponseAsync(prompt);
    }

    // 2. Automatic Message Summary
    public async Task<string> GenerateSummaryAsync(string message)
    {
      if (string.IsNullOrWhiteSpace(message))
        throw new ArgumentException("Message is required.");

      string prompt = $"""
                Summarize this customer enquiry in one short,
                clear sentence.

                Do not add information that is not present.
                Return only the summary.

                Customer message: {message}
                """;

      return await GenerateGeminiResponseAsync(prompt);
    }

    // 3. Suggested Customer Reply
    public async Task<string> GenerateSuggestedReplyAsync(string message)
    {
      if (string.IsNullOrWhiteSpace(message))
        throw new ArgumentException("Message is required.");

      string prompt = $"""
                Write a short, polite and professional customer
                support reply to this enquiry.

                Do not claim that the issue has been fixed.
                Return only the suggested reply.

                Customer enquiry: {message}
                """;

      return await GenerateGeminiResponseAsync(prompt);
    }
  }
}

