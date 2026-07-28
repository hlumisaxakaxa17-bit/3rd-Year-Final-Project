using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Sponsor")]
public partial class Sponsor
{
    [Key]
    [Column("sponsorID")]
    public int SponsorId { get; set; }

    [Column("organizationName")]
    [StringLength(100)]
    public string? OrganizationName { get; set; }

    [Column("contactPerson")]
    [StringLength(100)]
    public string? ContactPerson { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Column("contributionType")]
    [StringLength(50)]
    public string? ContributionType { get; set; }

    [Column("createdAt", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("contributionAmount", TypeName = "decimal(12, 2)")]
    public decimal? ContributionAmount { get; set; }

    [ForeignKey("SponsorId")]
    [InverseProperty("Sponsors")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
