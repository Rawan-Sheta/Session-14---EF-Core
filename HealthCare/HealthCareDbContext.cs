using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.HealthCare;

public class HealthCareDbContext : DbContext
{
    // Change this if you don't use LocalDB (see ECommerceDbContext for examples)
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=HealthCareDb;Trusted_Connection=True;TrustServerCertificate=True";

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Column rules -------------------------------------------------
        modelBuilder.Entity<Patient>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.DateOfBirth).HasColumnType("date");
        });

        modelBuilder.Entity<Doctor>(e =>
        {
            e.Property(d => d.Name).IsRequired().HasMaxLength(100);
            e.Property(d => d.Specialization).IsRequired().HasMaxLength(100);
        });

        // ---- Many-to-Many: Patient <-> Doctor through Appointment ---------
        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Doctors)
            .WithMany(d => d.Patients)
            .UsingEntity<Appointment>(
                // relationship toward Doctor
                right => right
                    .HasOne(a => a.Doctor)
                    .WithMany(d => d.Appointments)
                    .HasForeignKey(a => a.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict),
                // relationship toward Patient
                left => left
                    .HasOne(a => a.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(a => a.PatientId)
                    .OnDelete(DeleteBehavior.Restrict),
                join =>
                {
                    join.ToTable("Appointments");
                    // AppointmentDate is part of the key so a patient can visit the same doctor
                    // more than once (follow-up visits).
                    join.HasKey(a => new { a.PatientId, a.DoctorId, a.AppointmentDate });
                });
    }
}
