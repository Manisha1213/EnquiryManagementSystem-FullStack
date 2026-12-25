

using Enquiry.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enquiry.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class EnquiryClassificationController : ControllerBase
  {
    private readonly EnquiryClassificationService _service;

    public EnquiryClassificationController(
        EnquiryClassificationService service)
    {
      _service = service;
    }

    public class AIRequest
    {
      public string Message { get; set; } = string.Empty;
    }

    // 1. Enquiry Classification
    [HttpPost("Classify")]
    public async Task<IActionResult> Classify(
        [FromBody] AIRequest request)
    {
      if (request == null ||
          string.IsNullOrWhiteSpace(request.Message))
      {
        return BadRequest("Message is required.");
      }

      try
      {
        var category = await _service.ClassifyEnquiryAsync(
            request.Message);

        return Ok(new { category });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { error = ex.Message });
      }
    }

    // 2. Automatic Message Summary
    [HttpPost("Summary")]
    public async Task<IActionResult> Summary(
        [FromBody] AIRequest request)
    {
      if (request == null ||
          string.IsNullOrWhiteSpace(request.Message))
      {
        return BadRequest("Message is required.");
      }

      try
      {
        var summary = await _service.GenerateSummaryAsync(
            request.Message);

        return Ok(new { summary });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { error = ex.Message });
      }
    }

    // 3. Suggested Customer Reply
    [HttpPost("SuggestedReply")]
    public async Task<IActionResult> SuggestedReply(
        [FromBody] AIRequest request)
    {
      if (request == null ||
          string.IsNullOrWhiteSpace(request.Message))
      {
        return BadRequest("Message is required.");
      }

      try
      {
        var reply = await _service.GenerateSuggestedReplyAsync(
            request.Message);

        return Ok(new { reply });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { error = ex.Message });
      }
    }
  }
}
