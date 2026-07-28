using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

[Table("User")]
[Index("Email", Name = "UQ__User__AB6E6164D59A1CD7", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("userID")]
    public int UserId { get; set; }

    [Column("firstName")]
    [StringLength(50)]
    public string? FirstName { get; set; }

    [Column("lastName")]
    [StringLength(50)]
    public string? LastName { get; set; }

    [Column("email")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Column("passwordHash")]
    [StringLength(255)]
    public string? PasswordHash { get; set; }

    [Column("role")]
    [StringLength(20)]
    public string? Role { get; set; }

    [Column("phone")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Column("isActive")]
    public bool IsActive { get; set; }

    [Column("dateCreated", TypeName = "datetime")]
    public DateTime DateCreated { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();

    [InverseProperty("User")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    [InverseProperty("User")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [InverseProperty("User")]
    public virtual ICollection<Driver> Drivers { get; set; } = new List<Driver>();

    [InverseProperty("User")]
    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
