using HospitalManagementSystem.DAL.Data;
using HospitalManagementSystem.DAL.Entities;
using HospitalManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagementSystem.DAL.Repositories
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(AppDbContext context) : base(context) { }

        public async Task<Appointment?> GetAppointmentWithDetailsAsync(int appointmentId)
            => await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

        public async Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId)
            => await _dbSet
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId)
            => await _dbSet
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateTime date)
            => await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate.Date == date.Date)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();

        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync()
            => await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate >= DateTime.Today && a.Status != "Cancelled")
                .OrderBy(a => a.AppointmentDate)
                    .ThenBy(a => a.AppointmentTime)
                .ToListAsync();

        public async Task<bool> IsDoctorAvailableAsync(int doctorId, DateTime date, TimeSpan time, int? excludeId = null)
        {
            var query = _dbSet.Where(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDate.Date == date.Date &&
                a.AppointmentTime == time &&
                a.Status != "Cancelled");

            if (excludeId.HasValue)
                query = query.Where(a => a.Id != excludeId.Value);

            return !await query.AnyAsync();
        }
    }
}
