using HospitalManagementSystem.BLL.DTOs;
using HospitalManagementSystem.BLL.Exceptions;
using HospitalManagementSystem.BLL.Mappers;
using HospitalManagementSystem.BLL.Services.Interfaces;
using HospitalManagementSystem.BLL.Validators;
using HospitalManagementSystem.DAL.Repositories.Interfaces;

namespace HospitalManagementSystem.BLL.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly IDoctorRepository _doctorRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetUpcomingAppointmentsAsync();
            return AppointmentMapper.ToDtoList(appointments);
        }

        public async Task<AppointmentDto> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(id)
                ?? throw new NotFoundException("Appointment", id);
            return AppointmentMapper.ToDto(appointment);
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            var errors = AppointmentValidator.Validate(dto);
            if (errors.Count > 0)
                throw new ValidationException(errors);

            if (!await _patientRepository.ExistsAsync(dto.PatientId))
                throw new NotFoundException("Patient", dto.PatientId);

            if (!await _doctorRepository.ExistsAsync(dto.DoctorId))
                throw new NotFoundException("Doctor", dto.DoctorId);

            var isAvailable = await _appointmentRepository.IsDoctorAvailableAsync(
                dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime);
            if (!isAvailable)
                throw new ConflictException("The doctor is not available at the selected date and time.");

            var appointment = AppointmentMapper.ToEntity(dto);
            await _appointmentRepository.AddAsync(appointment);

            var created = await _appointmentRepository.GetAppointmentWithDetailsAsync(appointment.Id);
            return AppointmentMapper.ToDto(created!);
        }

        public async Task<AppointmentDto> UpdateAppointmentAsync(UpdateAppointmentDto dto)
        {
            var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(dto.Id)
                ?? throw new NotFoundException("Appointment", dto.Id);

            if (appointment.Status == "Cancelled")
                throw new BusinessRuleException("Cannot update a cancelled appointment.");

            var isAvailable = await _appointmentRepository.IsDoctorAvailableAsync(
                appointment.DoctorId, dto.AppointmentDate, dto.AppointmentTime, dto.Id);
            if (!isAvailable)
                throw new ConflictException("The doctor is not available at the selected date and time.");

            appointment.AppointmentDate = dto.AppointmentDate;
            appointment.AppointmentTime = dto.AppointmentTime;
            appointment.Status = dto.Status;
            appointment.Reason = dto.Reason;
            appointment.Notes = dto.Notes;

            await _appointmentRepository.UpdateAsync(appointment);
            var updated = await _appointmentRepository.GetAppointmentWithDetailsAsync(appointment.Id);
            return AppointmentMapper.ToDto(updated!);
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            if (!await _appointmentRepository.ExistsAsync(id))
                throw new NotFoundException("Appointment", id);
            await _appointmentRepository.DeleteAsync(id);
        }

        public async Task<AppointmentDto> CancelAppointmentAsync(int id)
            => await ChangeStatusAsync(id, "Cancelled");

        public async Task<AppointmentDto> ConfirmAppointmentAsync(int id)
            => await ChangeStatusAsync(id, "Confirmed");

        public async Task<AppointmentDto> CompleteAppointmentAsync(int id)
            => await ChangeStatusAsync(id, "Completed");

        private async Task<AppointmentDto> ChangeStatusAsync(int id, string newStatus)
        {
            var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(id)
                ?? throw new NotFoundException("Appointment", id);

            if (appointment.Status == "Cancelled")
                throw new BusinessRuleException("Cannot change status of a cancelled appointment.");

            appointment.Status = newStatus;
            await _appointmentRepository.UpdateAsync(appointment);

            var updated = await _appointmentRepository.GetAppointmentWithDetailsAsync(id);
            return AppointmentMapper.ToDto(updated!);
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientAsync(int patientId)
        {
            var appointments = await _appointmentRepository.GetAppointmentsByPatientAsync(patientId);
            return AppointmentMapper.ToDtoList(appointments);
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(int doctorId)
        {
            var appointments = await _appointmentRepository.GetAppointmentsByDoctorAsync(doctorId);
            return AppointmentMapper.ToDtoList(appointments);
        }

        public async Task<IEnumerable<AppointmentDto>> GetUpcomingAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetUpcomingAppointmentsAsync();
            return AppointmentMapper.ToDtoList(appointments);
        }
    }
}
