using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return clinic is null ? null : _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(dto);

            // new clinics start active
            clinic.IsActive = true;

            await _clinicRepository.AddAsync(clinic, ct);

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            _mapper.Map(dto, clinic);

            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }

        public async Task<bool> SetStatusAsync(int id, bool isActive, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            clinic.IsActive = isActive;

            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            await _clinicRepository.DeleteAsync(clinic, ct);
            return true;
        }
    }
}
