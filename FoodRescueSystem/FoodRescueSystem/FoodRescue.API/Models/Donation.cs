using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Donation")]
public partial class Donation
{
    [Key]
    [Column("donationID")]
    public int DonationId { get; set; }

    [Column("foodType")]
    [StringLength(100)]
    public string? FoodType { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("expiryDate")]
    public DateOnly? ExpiryDate { get; set; }

    [Column("donationStatus")]
    [StringLength(20)]
    public string? DonationStatus { get; set; }

    [Column("createdAt", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("userID")]
    public int? UserId { get; set; }

    [Column("pickupAddress")]
    [StringLength(200)]
    public string? PickupAddress { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("unit")]
    [StringLength(30)]
    public string? Unit { get; set; }

    [InverseProperty("Donation")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    [InverseProperty("Donation")]
    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    [InverseProperty("Donation")]
    public virtual ICollection<RequestDonation> RequestDonations { get; set; } = new List<RequestDonation>();

    [ForeignKey("UserId")]
    [InverseProperty("Donations")]
    public virtual User? User { get; set; }

    [ForeignKey("DonationId")]
    [InverseProperty("Donations")]
    public virtual ICollection<Sponsor> Sponsors { get; set; } = new List<Sponsor>();
}
