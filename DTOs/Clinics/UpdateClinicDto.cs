using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs.Clinics
{
    /// <summary>PUT body: the Id comes from the route.</summary>
    public class UpdateClinicDto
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
