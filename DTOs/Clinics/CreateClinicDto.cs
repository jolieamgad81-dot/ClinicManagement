using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs.Clinics
{
    /// <summary>POST body: no Id, no CreatedAt.</summary>
    public class CreateClinicDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = default!;

        [Required, StringLength(100)]
        public string Specialty { get; set; } = default!;

        [Required, StringLength(200)]
        public string Location { get; set; } = default!;

        [Required, StringLength(20)]
        public string Phone { get; set; } = default!;
    }
}
