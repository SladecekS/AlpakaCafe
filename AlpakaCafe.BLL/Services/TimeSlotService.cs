using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.DAL;
using AlpakaCafe.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace AlpakaCafe.BLL.Services
{
    public class TimeSlotService : ITimeSlotService
    {
        private readonly AlpakaCafeDbContext _context;

        public TimeSlotService(AlpakaCafeDbContext context)
        {
            _context = context;
        }

        // 1. Automatsko kreiranje termina
        public async Task<int> GenerateTimeSlotsAsync(
            DateTime date,
            TimeSpan startTime,
            TimeSpan endTime,
            int durationMinutes,
            int capacity)
        {
            if (durationMinutes <= 0)
                throw new Exception("Trajanje termina mora biti veće od nule.");

            if (capacity <= 0)
                throw new Exception("Kapacitet mora biti veći od nule.");

            DateTime startDate = date.Date.Add(startTime);
            DateTime endDate = date.Date.Add(endTime);

            if (endDate <= startDate)
                throw new Exception("Kraj radnog vremena mora biti posle početka.");

            if (startDate <= DateTime.Now)
                throw new Exception("Početak radnog vremena mora biti u budućnosti.");

            // Provera da li već postoje termini u izabranom periodu
            bool hasExistingSlots = await _context.TimeSlots
                .AnyAsync(t =>
                    t.StartDate < endDate &&
                    t.EndDate > startDate);

            if (hasExistingSlots)
                throw new Exception(
                    "Za izabrani period već postoje kreirani termini.");

            var timeSlots = new List<TimeSlot>();

            DateTime currentStart = startDate;

            while (currentStart.AddMinutes(durationMinutes) <= endDate)
            {
                DateTime currentEnd = currentStart.AddMinutes(durationMinutes);

                var timeSlot = new TimeSlot
                {
                    StartDate = currentStart,
                    EndDate = currentEnd,
                    Capacity = capacity,
                    IsActive = true
                };

                timeSlots.Add(timeSlot);

                currentStart = currentEnd;
            }

            if (!timeSlots.Any())
                throw new Exception(
                    "Nema dovoljno vremena za kreiranje termina.");

            await _context.TimeSlots.AddRangeAsync(timeSlots);

            await _context.SaveChangesAsync();

            return timeSlots.Count;
        }

        // 2. Vraćanje svih termina
        public async Task<IEnumerable<TimeSlot>> GetAllTimeSlotsAsync()
        {
            return await _context.TimeSlots
                .Include(t => t.Reservations)
                .ToListAsync();
        }

        // 3. Vraćanje slobodnih termina
        public async Task<IEnumerable<TimeSlot>> GetAvailableTimeSlotsAsync()
        {
            var currentDate = DateTime.Now;

            var timeSlots = await _context.TimeSlots
                .Include(t => t.Reservations)
                .Where(t =>
                    t.IsActive &&
                    t.StartDate > currentDate)
                .ToListAsync();

            return timeSlots
                .Where(t =>
                {
                    int reservedPlaces = t.Reservations
                        .Where(r => r.Status == "Confirmed")
                        .Sum(r => r.NumberOfPeople);

                    int availablePlaces = t.Capacity - reservedPlaces;

                    return availablePlaces > 0;
                })
                .ToList();
        }

        // 4. Izmena postojećeg termina
        public async Task UpdateTimeSlotAsync(TimeSlot timeSlot)
        {
            var existingTimeSlot = await _context.TimeSlots
                .FindAsync(timeSlot.TimeSlotId);

            if (existingTimeSlot == null)
                throw new Exception("Termin ne postoji.");

            existingTimeSlot.StartDate = timeSlot.StartDate;
            existingTimeSlot.EndDate = timeSlot.EndDate;
            existingTimeSlot.Capacity = timeSlot.Capacity;
            existingTimeSlot.IsActive = timeSlot.IsActive;

            await _context.SaveChangesAsync();
        }

        // 5. Brisanje termina
        public async Task DeleteTimeSlotAsync(int id)
        {
            var timeSlot = await _context.TimeSlots
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.TimeSlotId == id);

            if (timeSlot == null)
                throw new Exception("Termin ne postoji.");

            if (timeSlot.Reservations.Any())
                throw new Exception("Termin ima rezervacije i ne može biti obrisan.");

            _context.TimeSlots.Remove(timeSlot);
            await _context.SaveChangesAsync();
        }

        // 6. Deaktivacija termina
        public async Task DeactivateTimeSlotAsync(int id)
        {
            var timeSlot = await _context.TimeSlots
                .FindAsync(id);

            if (timeSlot == null)
                throw new Exception("Termin ne postoji.");

            timeSlot.IsActive = false;

            await _context.SaveChangesAsync();
        }

        

    }
}
