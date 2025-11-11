using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a patient.")]
    [Display(Name = "Patient ID")]
    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required(ErrorMessage = "Please select a doctor.")]
    [Display(Name = "Doctor ID")]
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Required]
    [Display(Name = "Appointment Date")]
    public DateTime? AppointmentDate { get; set; }

    [StringLength(500)]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    [Required]
    [Display(Name = "Status")]
    public string? Status { get; set; }

    [Display(Name = "Is Completed")]
    public bool IsCompleted { get; set; } = false;
}
