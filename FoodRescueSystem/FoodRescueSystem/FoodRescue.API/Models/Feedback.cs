using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Feedback")]
public partial class Feedback
{
    [Key]
    [Column("feedbackID")]
    public int FeedbackId { get; set; }

    [Column("userID")]
    public int? UserId { get; set; }

    [Column("donationID")]
    public int? DonationId { get; set; }

    [Column("rating")]
    public int? Rating { get; set; }

    [Column("comment")]
    public string? Comment { get; set; }

    [Column("feedbackDate", TypeName = "datetime")]
    public DateTime? FeedbackDate { get; set; }

    [ForeignKey("DonationId")]
    [InverseProperty("Feedbacks")]
    public virtual Donation? Donation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Feedbacks")]
    public virtual User? User { get; set; }
}
