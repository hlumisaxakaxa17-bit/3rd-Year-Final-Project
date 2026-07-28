using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Driver")]
public partial class Driver
{
    [Key]
    [Column("driverID")]
    public int DriverId { get; set; }

    [Column("userID")]
    public int UserId { get; set; }

    [Column("vehicleType")]
    [StringLength(100)]
    public string? VehicleType { get; set; }

    [Column("licenceNumber")]
    [StringLength(50)]
    public string? LicenceNumber { get; set; }

    [Column("availability")]
    [StringLength(30)]
    public string? Availability { get; set; }

    [InverseProperty("Driver")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    [ForeignKey("UserId")]
    [InverseProperty("Drivers")]
    public virtual User User { get; set; } = null!;
}
