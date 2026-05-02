using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace WebMVC.Infrastructure.models;

public partial class applicationdbcontext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public applicationdbcontext(DbContextOptions<applicationdbcontext> options) : base(options)
    {
    }

    public virtual DbSet<Administrator> Administrators { get; set; } = null!;
    public virtual DbSet<Appointment> Appointments { get; set; } = null!;
    public virtual DbSet<Doctor> Doctors { get; set; } = null!;
    public virtual DbSet<Invoice> Invoices { get; set; } = null!;
    public virtual DbSet<Medication> Medications { get; set; } = null!;
    public virtual DbSet<Patient> Patients { get; set; } = null!;
    public virtual DbSet<Payment> Payments { get; set; } = null!;
    public virtual DbSet<Prescription> Prescriptions { get; set; } = null!;
    public virtual DbSet<Specialization> Specializations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Administrator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Administrators_pkey");
            entity.ToTable("Administrators");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("Id");
            entity.Property(e => e.Department).HasMaxLength(255).HasColumnName("Department");
            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Administrator)
                .HasForeignKey<Administrator>(d => d.Id).HasConstraintName("Administrators_Id_fkey");
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Appointments_pkey");
            entity.ToTable("Appointments");
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Datetime).HasColumnType("timestamp without time zone").HasColumnName("DateTime");
            entity.Property(e => e.Doctorid).HasColumnName("DoctorId");
            entity.Property(e => e.Durationminutes).HasColumnName("DurationMinutes");
            entity.Property(e => e.Patientid).HasColumnName("PatientId");
            entity.Property(e => e.Status).HasMaxLength(50).HasColumnName("Status");
            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.Doctorid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Appointments_DoctorId_fkey");
            entity.HasOne(d => d.Patient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.Patientid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Appointments_PatientId_fkey");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Doctors_pkey");
            entity.ToTable("Doctors");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("Id");
            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(d => d.Id).HasConstraintName("Doctors_Id_fkey");

            entity.HasMany(d => d.Specializations).WithMany(p => p.Doctors)
                .UsingEntity<Dictionary<string, object>>("DoctorSpecialization",
                r => r.HasOne<Specialization>().WithMany().HasForeignKey("SpecializationId").HasConstraintName("DoctorSpecializations_SpecializationId_fkey"),
                l => l.HasOne<Doctor>().WithMany().HasForeignKey("DoctorId").HasConstraintName("DoctorSpecializations_DoctorId_fkey"),
                j => { j.HasKey("DoctorId", "SpecializationId").HasName("DoctorSpecializations_pkey"); j.ToTable("DoctorSpecializations"); });
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Invoices_pkey");
            entity.ToTable("Invoices");
            entity.HasIndex(e => e.Appointmentid, "Invoices_AppointmentId_key").IsUnique();
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Amount).HasPrecision(10, 2).HasColumnName("Amount");
            entity.Property(e => e.Appointmentid).HasColumnName("AppointmentId");
            entity.Property(e => e.Paymentstatus).HasMaxLength(50).HasColumnName("PaymentStatus");
            entity.HasOne(d => d.Appointment).WithOne(p => p.Invoice)
                .HasForeignKey<Invoice>(d => d.Appointmentid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Invoices_AppointmentId_fkey");
        });

        modelBuilder.Entity<Medication>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Medications_pkey");
            entity.ToTable("Medications");
            entity.HasIndex(e => e.Name, "Medications_Name_key").IsUnique();
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("Name");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Patients_pkey");
            entity.ToTable("Patients");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("Id");
            entity.Property(e => e.Address).HasColumnName("Address");
            entity.Property(e => e.Balance).HasPrecision(10, 2).HasDefaultValueSql("0.00").HasColumnName("Balance");
            entity.Property(e => e.Dateofbirth).HasColumnName("DateOfBirth");
            entity.Property(e => e.Gender).HasMaxLength(20).HasColumnName("Gender");
            entity.Property(e => e.MedicalHistory).HasDefaultValueSql("''::text").HasColumnName("MedicalHistory");
            entity.Property(e => e.Phone).HasMaxLength(50).HasColumnName("Phone");
            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Patient)
                .HasForeignKey<Patient>(d => d.Id).HasConstraintName("Patients_Id_fkey");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Payments_pkey");
            entity.ToTable("Payments");
            entity.HasIndex(e => e.Invoiceid, "Payments_InvoiceId_key").IsUnique();
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Amount).HasPrecision(10, 2).HasColumnName("Amount");
            entity.Property(e => e.Invoiceid).HasColumnName("InvoiceId");
            entity.Property(e => e.Paymentdate).HasColumnType("timestamp without time zone").HasColumnName("PaymentDate");
            entity.Property(e => e.Status).HasMaxLength(50).HasColumnName("Status");
            entity.HasOne(d => d.Invoice).WithOne(p => p.Payment)
                .HasForeignKey<Payment>(d => d.Invoiceid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Payments_InvoiceId_fkey");
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Prescriptions_pkey");
            entity.ToTable("Prescriptions");
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Appointmentid).HasColumnName("AppointmentId");
            entity.Property(e => e.Dosage).HasMaxLength(255).HasColumnName("Dosage");
            entity.Property(e => e.Medicationid).HasColumnName("MedicationId");
            entity.HasOne(d => d.Appointment).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.Appointmentid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Prescriptions_AppointmentId_fkey");
            entity.HasOne(d => d.Medication).WithMany(p => p.Prescriptions)
                .HasForeignKey(d => d.Medicationid).OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("Prescriptions_MedicationId_fkey");
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Specializations_pkey");
            entity.ToTable("Specializations");
            entity.HasIndex(e => e.Name, "Specializations_Name_key").IsUnique();
            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("Name");
        });
    }
}