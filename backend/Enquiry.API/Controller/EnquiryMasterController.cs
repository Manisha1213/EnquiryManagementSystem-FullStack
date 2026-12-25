
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Enquiry.API.Model;

namespace Enquiry.API.Controller
{
  [Route("api/[controller]")]
  [ApiController]
  public class EnquiryMasterController : ControllerBase
  {
    private readonly EnquiryDbContext _context;

    public EnquiryMasterController(EnquiryDbContext context)
    {
      _context = context;
    }

    // 1. GET - Get All Enquiries with Search and Status Filtering
    [HttpGet("GetAllEnquiry")]
    public IActionResult GetAllEnquiry(string? search, int? statusId)
    {
      try
      {
        var query = _context.EnquiryModels.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
          query = query.Where(x =>
              x.customerName != null &&
              x.customerName.Contains(search));
        }

        if (statusId.HasValue)
        {
          query = query.Where(x =>
              x.enquiryStatusId == statusId.Value);
        }

        var list = query.ToList();

        return Ok(list);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new
        {
          message = "Database Error",
          error = ex.InnerException?.Message ?? ex.Message
        });
      }
    }

    // 2. POST - Create New Enquiry with Validation
    [HttpPost("CreateNewEnquiry")]
    public IActionResult AddNewEnquiry([FromBody] EnquiryModel obj)
    {
      if (obj == null)
      {
        return BadRequest("Data is null");
      }

      if (!ModelState.IsValid)
      {
        return BadRequest(new
        {
          message = "Validation Failed",
          errors = ModelState
                .Where(x => x.Value != null &&
                            x.Value.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage)
                )
        });
      }

      try
      {
        if (obj.enquiryTypeId == null ||
            obj.enquiryTypeId == 0)
        {
          obj.enquiryTypeId = 1;
        }

        if (obj.enquiryStatusId == null ||
            obj.enquiryStatusId == 0)
        {
          obj.enquiryStatusId = 1;
        }

        if (obj.createdDate == null)
        {
          obj.createdDate = DateTime.Now;
        }

        _context.EnquiryModels.Add(obj);
        _context.SaveChanges();

        return Ok(new
        {
          message = "Enquiry Submitted Successfully!",
          data = obj
        });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new
        {
          message = "DB Insert Failed",
          error = ex.InnerException?.Message ?? ex.Message
        });
      }
    }

    // 3. POST - Update Existing Enquiry
    [HttpPost("UpdateEnquiry")]
    public IActionResult UpdateEnquiry([FromBody] EnquiryModel obj)
    {
      if (obj == null)
      {
        return BadRequest("Data is null");
      }

      if (!ModelState.IsValid)
      {
        return BadRequest(new
        {
          message = "Validation Failed",
          errors = ModelState
                .Where(x => x.Value != null &&
                            x.Value.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage)
                )
        });
      }

      try
      {
        var record = _context.EnquiryModels
            .SingleOrDefault(x =>
                x.enquiryId == obj.enquiryId);

        if (record == null)
        {
          return NotFound("Record not found");
        }

        record.enquiryTypeId = obj.enquiryTypeId;
        record.enquiryStatusId = obj.enquiryStatusId;
        record.customerName = obj.customerName;
        record.mobileNumber = obj.mobileNumber;
        record.email = obj.email;
        record.message = obj.message;
        record.resolution = obj.resolution;

        _context.SaveChanges();

        return Ok(new
        {
          message = "Enquiry Updated Successfully!",
          data = record
        });
      }
      catch (Exception ex)
      {
        return StatusCode(500, new
        {
          message = "Update Failed",
          error = ex.InnerException?.Message ?? ex.Message
        });
      }
    }

    // 4. DELETE - Delete Existing Enquiry
    [HttpDelete("DeleteEnquiry/{id}")]
    public IActionResult DeleteEnquiry(int id)
    {
      try
      {
        var record = _context.EnquiryModels
            .SingleOrDefault(x => x.enquiryId == id);

        if (record == null)
        {
          return NotFound("Enquiry not found");
        }

        _context.EnquiryModels.Remove(record);
        _context.SaveChanges();

        return Ok("Enquiry deleted successfully");
      }
      catch (Exception ex)
      {
        return StatusCode(500, new
        {
          message = "Delete Failed",
          error = ex.InnerException?.Message ?? ex.Message
        });
      }
    }
  }
}

