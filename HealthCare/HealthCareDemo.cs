using Microsoft.EntityFrameworkCore;

namespace NavigationPropertyDemo.HealthCare;

public static class HealthCareDemo
{
    public static void Run()
    {
        Console.WriteLine("=== PROJECT 3: HEALTH CARE SYSTEM ===");

        using var db = new HealthCareDbContext();
        db.Database.EnsureDeleted();   // clean start on every run
        db.Database.EnsureCreated();

        // ---------------- 1) SEED DATA ----------------
        var rawan = new Patient { Name = "Rawan", DateOfBirth = new DateTime(1999, 3, 10) };
        var omar = new Patient { Name = "Omar", DateOfBirth = new DateTime(1985, 7, 22) };

        var cardio = new Doctor { Name = "Dr. Hassan", Specialization = "Cardiology" };
        var derma = new Doctor { Name = "Dr. Laila", Specialization = "Dermatology" };

        var appointments = new[]
        {
            new Appointment { Patient = rawan, Doctor = cardio, AppointmentDate = new DateTime(2026, 10, 25, 10, 0, 0) },
            new Appointment { Patient = rawan, Doctor = derma,  AppointmentDate = new DateTime(2026, 10, 27, 12, 30, 0) },
            new Appointment { Patient = omar,  Doctor = cardio, AppointmentDate = new DateTime(2026, 10, 26, 9, 0, 0) },
            // same patient + same doctor again later = a follow-up visit
            new Appointment { Patient = rawan, Doctor = cardio, AppointmentDate = new DateTime(2026, 11, 8, 10, 0, 0) }
        };

        db.Appointments.AddRange(appointments);
        db.SaveChanges();

        // ---------------- 2) QUERIES ----------------
        Console.WriteLine("\n-- Appointments per patient (through the join entity) --");
        var patients = db.Patients
            .Include(p => p.Appointments)
                .ThenInclude(a => a.Doctor)
            .OrderBy(p => p.Name);

        foreach (var patient in patients)
        {
            Console.WriteLine(patient.Name);
            foreach (var a in patient.Appointments.OrderBy(a => a.AppointmentDate))
            {
                Console.WriteLine($"     {a.AppointmentDate:yyyy-MM-dd HH:mm} with {a.Doctor.Name} ({a.Doctor.Specialization})");
            }
        }

        // Skip navigation: Doctor.Patients jumps straight to the patients
        Console.WriteLine("\n-- Patients of each doctor (skip navigation) --");
        foreach (var doctor in db.Doctors.Include(d => d.Patients).OrderBy(d => d.Name))
        {
            Console.WriteLine($"{doctor.Name}: {string.Join(", ", doctor.Patients.Select(p => p.Name).Distinct())}");
        }

        // Filtering across a navigation property -> SQL JOIN + WHERE
        Console.WriteLine("\n-- Who has a Cardiology appointment? --");
        var cardiologyPatients = db.Appointments
            .Where(a => a.Doctor.Specialization == "Cardiology")
            .Select(a => a.Patient.Name)
            .Distinct();

        foreach (var name in cardiologyPatients)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine();
    }
}
