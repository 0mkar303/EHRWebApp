using EHRWebApp.Data;
using EHRWebApp.DTOs;
using EHRWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EHRWebApp.Pages
{
    public class DoctorAvailabilityModel : PageModel
    {
        private readonly EHRDbContext _context;

        public DoctorAvailabilityModel(EHRDbContext context)
        {
            _context = context;
        }

        public List<AppointmentConflictDTO> Conflicts { get; set; }

        public async Task OnGetAsync()
        {
            // Double Booking Conflict - Same doctor, same time slot
            var conflicts = await (from a in _context.Appointments
                                   join da in _context.DoctorAvailabilities on a.DoctorID equals da.DoctorID
                                   join d in _context.Doctors on a.DoctorID equals d.DoctorID
                                   where a.AppointmentDate.Date == da.AvailableDate  // Compare only the date part
                                         && a.AppointmentDate.TimeOfDay >= da.StartTime
                                         && a.AppointmentDate.TimeOfDay < da.EndTime
                                         && da.AvailabilityStatus == "Unavailable"  // Unavailable time slots
                                   select new AppointmentConflictDTO
                                   {
                                       DoctorName = d.FirstName,
                                       AppointmentDate = a.AppointmentDate,
                                       AppointmentTime = a.AppointmentDate.TimeOfDay, // Use TimeOfDay
                                       AvailabilityStatus = "Conflict - Double Booking"
                                   }).ToListAsync();

            // Outside Availability Conflict - Appointment time is outside the available time window
            var outsideAvailabilityConflicts = await (from a in _context.Appointments
                                                      join da in _context.DoctorAvailabilities on a.DoctorID equals da.DoctorID
                                                      join d in _context.Doctors on a.DoctorID equals d.DoctorID
                                                      where a.AppointmentDate.Date == da.AvailableDate
                                                            && (a.AppointmentDate.TimeOfDay < da.StartTime || a.AppointmentDate.TimeOfDay >= da.EndTime)
                                                            && da.AvailabilityStatus == "Unavailable"
                                                      select new AppointmentConflictDTO
                                                      {
                                                          DoctorName = d.FirstName,
                                                          AppointmentDate = a.AppointmentDate,
                                                          AppointmentTime = a.AppointmentDate.TimeOfDay, // Use TimeOfDay
                                                          AvailabilityStatus = "Conflict - Outside Availability"
                                                      }).ToListAsync();

            // Combine both conflict results and remove duplicates based on DoctorName, AppointmentDate, and AppointmentTime
            Conflicts = conflicts.Concat(outsideAvailabilityConflicts)
                                  .GroupBy(c => new { c.DoctorName, c.AppointmentDate, c.AppointmentTime })
                                  .Select(g => g.First())  // Ensure no duplicates
                                  .ToList();
        }





    }
}
