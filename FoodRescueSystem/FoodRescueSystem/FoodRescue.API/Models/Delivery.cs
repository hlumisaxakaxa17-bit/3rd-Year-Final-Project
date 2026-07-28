using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Delivery")]
public partial class Delivery
{
    [Key]
    [Column("deliveryID")]
    public int DeliveryId { get; set; }

    [Column("donationID")]
    public int? DonationId { get; set; }

    [Column("userID")]
    public int? UserId { get; set; }

    [Column("pickupTime", TypeName = "datetime")]
    public DateTime? PickupTime { get; set; }

    [Column("deliveryTime", TypeName = "datetime")]
    public DateTime? DeliveryTime { get; set; }

    [Column("deliveryStatus")]
    [StringLength(20)]
    public string? DeliveryStatus { get; set; }

    [Column("driverID")]
    public int? DriverId { get; set; }

    [ForeignKey("DonationId")]
    [InverseProperty("Deliveries")]
    public virtual Donation? Donation { get; set; }

    [ForeignKey("DriverId")]
    [InverseProperty("Deliveries")]
    public virtual Driver? Driver { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Deliveries")]
    public virtual User? User { get; set; }
}
