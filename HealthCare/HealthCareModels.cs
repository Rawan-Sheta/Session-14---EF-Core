namespace NavigationPropertyDemo.HealthCare;

// ============================================================================
//  PROJECT 3 : HEALTH CARE SYSTEM  -  ENTITIES
//  Only ONE relationship here: Patient <-> Doctor (Many-to-Many through Appointment)
// ============================================================================

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    // Many-to-Many with Doctor THROUGH Appointment
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); // join rows
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();                // skip navigation
}

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    // Many-to-Many with Patient THROUGH Appointment
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
}

// JOIN entity: one row = one appointment between one patient and one doctor
public class Appointment
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }

    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
}
