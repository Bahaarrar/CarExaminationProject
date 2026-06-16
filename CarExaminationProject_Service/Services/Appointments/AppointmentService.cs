using CarExaminationProject_Domain.Entities;
using CarExaminationProject_Repositories.Repositories.Appointments;
using CarExaminationProject_Repositories.Repositories.Cars;
using CarExaminationProject_Repositories.Repositories.Schedules;
using CarExaminationProject_Service.DTOs.Appointments;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExaminationProject_Service.Services.Appointments
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IScheduleRepository _scheduleRepository;
        private readonly ICarRepository _carRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository, IScheduleRepository scheduleRepository,
            ICarRepository carRepository)
        {
            _appointmentRepository = appointmentRepository;
            _scheduleRepository = scheduleRepository;
            _carRepository = carRepository;
        }

        public async Task<int> CreateAsync(CreateAppointmentDto dto, int userId)
        {
            try
            {
                var car = await _carRepository.GetByIdAsync(dto.CarId);

                if (car == null || car.UserId != userId)
                {

                    throw new Exception("invalid Car ");
                }

                var schedule = await _scheduleRepository.GetByIdAsync(dto.ScheduleId);

                if (schedule == null || !schedule.IsActive)
                {
                    throw new Exception("invalid Reservation Schedule ");

                }

                if (schedule.BookedCount >= schedule.Capacity)
                {
                    throw new Exception("Fully booked");
                }

                var count = await _appointmentRepository
                    .GetAllQueryable(a => a.CarId == dto.CarId && a.ScheduleId == dto.ScheduleId)
                    .CountAsync();

                if (count!= 0)
                {
                    throw new Exception("Duplicate Reservation");

                }

                var appointment = new Appointment
                {
                    CarId = dto.CarId,
                    ScheduleId = dto.ScheduleId,
                    CreatedAt = DateTime.UtcNow
                };

                await _appointmentRepository.AddAsync(appointment);

                schedule.BookedCount++; 

                await _appointmentRepository.SaveChangesAsync();

                return appointment.Id; //?
            }
            catch (Exception ex)
            {
                //logger

                throw new Exception($"Error while creating appointment: {ex.Message}");//trace az beyn mire?
            }
        }

        public async Task<List<AppointmentDto>> GetUserAppointments(int userId)
        {
            var appointments = await _appointmentRepository
                .GetAllQueryable(a => a.Car.UserId == userId)
                .Include(a => a.Car)
                .Include(a => a.Schedule)
                .ThenInclude(s => s.InspectionCenter)
                .ToListAsync();

            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                CarPlate = a.Car.PlateNumber,
                InspectionCenterName = a.Schedule.InspectionCenter.Name,
                Date = a.Schedule.Date
            }).ToList();
        }
    }
}
