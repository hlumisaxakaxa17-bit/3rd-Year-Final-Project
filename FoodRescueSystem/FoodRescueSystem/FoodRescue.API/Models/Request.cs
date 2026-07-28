using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("Request")]
public partial class Request
{
    [Key]
    [Column("requestID")]
    public int RequestId { get; set; }

    [Column("beneficiaryID")]
    public int? BeneficiaryId { get; set; }

    [Column("requestDate", TypeName = "datetime")]
    public DateTime? RequestDate { get; set; }

    [Column("requestStatus")]
    [StringLength(20)]
    public string? RequestStatus { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [ForeignKey("BeneficiaryId")]
    [InverseProperty("Requests")]
    public virtual Beneficiary? Beneficiary { get; set; }

    [InverseProperty("Request")]
    public virtual ICollection<RequestDonation> RequestDonations { get; set; } = new List<RequestDonation>();
}
