using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Patient
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date Of Birth")]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [StringLength(10)]
    public string Gender { get; set; }

    public string Address { get; set; }

    [Phone]
    public string Phone { get; set; }

    [Required]
    [StringLength(10)]
    public string PhoneExtension { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Admission Date")]
    public DateTime AdmissionDate { get; set; } = DateTime.Now;

    [StringLength(500)]
    public string Diagnosis { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
