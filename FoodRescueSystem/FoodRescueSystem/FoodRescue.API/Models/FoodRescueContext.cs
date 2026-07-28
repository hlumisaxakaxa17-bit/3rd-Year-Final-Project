using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Models;

public partial class FoodRescueContext : DbContext
{
    public FoodRescueContext()
    {
    }

    public FoodRescueContext(DbContextOptions<FoodRescueContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Beneficiary> Beneficiaries { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Donation> Donations { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<RequestDonation> RequestDonations { get; set; }

    public virtual DbSet<Sponsor> Sponsors { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=SOIT-SQL.MANDELA.AC.ZA;Database=GRP-03-19;User ID=GRP-03-19;Password=grp-03-19-2026#;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Beneficiary>(entity =>
        {
            entity.HasKey(e => e.BeneficiaryId).HasName("PK__Benefici__A46629196B833E80");

            entity.HasOne(d => d.User).WithMany(p => p.Beneficiaries).HasConstraintName("FK_Beneficiary_User");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.DeliveryId).HasName("PK__Delivery__CDC3A0D2ABE23B24");

            entity.HasOne(d => d.Donation).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_Donation");

            entity.HasOne(d => d.Driver).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_Driver");

            entity.HasOne(d => d.User).WithMany(p => p.Deliveries).HasConstraintName("FK__Delivery__userID__48CFD27E");
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__F7F4F4333D95173C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User).WithMany(p => p.Donations).HasConstraintName("FK_Donation_User");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.DriverId).HasName("PK__Driver__F1532C121FA04682");

            entity.HasOne(d => d.User).WithMany(p => p.Drivers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Driver_User");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__Feedback__2613FDC42C018B26");

            entity.Property(e => e.FeedbackDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Donation).WithMany(p => p.Feedbacks).HasConstraintName("FK__Feedback__donati__4CA06362");

            entity.HasOne(d => d.User).WithMany(p => p.Feedbacks).HasConstraintName("FK__Feedback__userID__4BAC3F29");
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Request__E3C5DE5112B1657F");

            entity.HasOne(d => d.Beneficiary).WithMany(p => p.Requests).HasConstraintName("FK_Request_Beneficiary");
        });

        modelBuilder.Entity<RequestDonation>(entity =>
        {
            entity.HasKey(e => new { e.RequestId, e.DonationId }).HasName("PK__Request___CCBA9112B261287C");

            entity.HasOne(d => d.Donation).WithMany(p => p.RequestDonations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Request_D__donat__44FF419A");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestDonations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Request_D__reque__440B1D61");
        });

        modelBuilder.Entity<Sponsor>(entity =>
        {
            entity.HasKey(e => e.SponsorId).HasName("PK__Sponsor__11C87CABF27F74BA");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasMany(d => d.Donations).WithMany(p => p.Sponsors)
                .UsingEntity<Dictionary<string, object>>(
                    "Sponsorship",
                    r => r.HasOne<Donation>().WithMany()
                        .HasForeignKey("DonationId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sponsorsh__donat__534D60F1"),
                    l => l.HasOne<Sponsor>().WithMany()
                        .HasForeignKey("SponsorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Sponsorsh__spons__52593CB8"),
                    j =>
                    {
                        j.HasKey("SponsorId", "DonationId").HasName("PK__Sponsors__3EB733E8787CBE30");
                        j.ToTable("Sponsorship");
                        j.IndexerProperty<int>("SponsorId").HasColumnName("sponsorID");
                        j.IndexerProperty<int>("DonationId").HasColumnName("donationID");
                    });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__CB9A1CDFC994BC52");

            entity.Property(e => e.DateCreated).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
