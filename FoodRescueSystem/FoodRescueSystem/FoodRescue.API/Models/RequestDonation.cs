using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[PrimaryKey("RequestId", "DonationId")]
[Table("Request_Donation")]
public partial class RequestDonation
{
    [Key]
    [Column("requestID")]
    public int RequestId { get; set; }

    [Key]
    [Column("donationID")]
    public int DonationId { get; set; }

    [Column("quantityAllocated")]
    public int? QuantityAllocated { get; set; }

    [ForeignKey("DonationId")]
    [InverseProperty("RequestDonations")]
    public virtual Donation Donation { get; set; } = null!;

    [ForeignKey("RequestId")]
    [InverseProperty("RequestDonations")]
    public virtual Request Request { get; set; } = null!;
}
