namespace DoHospital.Domain.Entities;

public enum AppointmentStatus { Scheduled, Confirmed, Cancelled, Completed, NoShow }

public class Appointment : BaseEntity
{
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; }
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
}

public class MedicalRecord : BaseEntity
{
    public DateTime Date { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
}

public class Admission : BaseEntity
{
    public DateTime AdmissionDate { get; set; }
    public DateTime? DischargeDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
}
