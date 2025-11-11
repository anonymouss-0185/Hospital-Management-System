using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models;

public class Doctor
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
    [StringLength(100)]
    public string Specialization { get; set; }

    [Required]
    [StringLength(50)]
    public string Gender { get; set; }

    [Phone]
    public string Phone { get; set; }

    [Required]
    [StringLength(10)]
    public string PhoneExtension { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    public string Address { get; set; }

    [Display(Name = "Joining Date")]
    public DateTime JoiningDate { get; set; } = DateTime.Now;

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
