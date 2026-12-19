using ClinicManagement.DTOs.Clinics;

namespace ClinicManagement.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);

        /// <summary>Returns null when the clinic doesn't exist.</summary>
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default);

        /// <summary>Returns false when the clinic doesn't exist.</summary>
        Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default);

        /// <summary>Returns false when the clinic doesn't exist.</summary>
        Task<bool> SetStatusAsync(int id, bool isActive, CancellationToken ct = default);

        /// <summary>Returns false when the clinic doesn't exist.</summary>
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
