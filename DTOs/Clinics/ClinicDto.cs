namespace ClinicManagement.DTOs.Clinics
{
    /// <summary>What the client reads.</summary>
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
