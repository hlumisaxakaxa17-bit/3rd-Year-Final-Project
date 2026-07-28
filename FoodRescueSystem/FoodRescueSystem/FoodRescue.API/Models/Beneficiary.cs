using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Beneficiary")]
public partial class Beneficiary
{
    [Key]
    [Column("beneficiaryID")]
    public int BeneficiaryId { get; set; }

    [Column("userID")]
    public int? UserId { get; set; }

    [Column("incomeLevel")]
    [StringLength(50)]
    public string? IncomeLevel { get; set; }

    [Column("location")]
    [StringLength(100)]
    public string? Location { get; set; }

    [Column("verificationStatus")]
    [StringLength(20)]
    public string? VerificationStatus { get; set; }

    [InverseProperty("Beneficiary")]
    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    [ForeignKey("UserId")]
    [InverseProperty("Beneficiaries")]
    public virtual User? User { get; set; }
}
