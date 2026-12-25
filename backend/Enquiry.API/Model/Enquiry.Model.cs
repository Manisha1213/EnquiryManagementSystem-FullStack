
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.API.Model
{
  [Table("Enquiry")]
  public class EnquiryModel
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("enquiryId")]
    public int enquiryId { get; set; }

    [Column("enquiryTypeId")]
    public int? enquiryTypeId { get; set; }

    [Column("enquiryStatusId")]
    public int? enquiryStatusId { get; set; }

    [Required(ErrorMessage = "Customer name is required")]
    [Column("customerName")]
    public string? customerName { get; set; }

    [Required(ErrorMessage = "Mobile number is required")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit mobile number")]
    [Column("mobileNo")]
    public string? mobileNumber { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter valid email address")]
    [Column("email")]
    public string? email { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [Column("message")]
    public string? message { get; set; }

    [Column("createdDate")]
    public DateTime? createdDate { get; set; } = DateTime.Now;

    [Column("resolution")]
    public string? resolution { get; set; }
  }
}
