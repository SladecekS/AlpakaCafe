using AlpakaCafe.DAL.Models;

namespace AlpakaCafe.BLL.Interfaces
{
    public interface ITimeSlotService
    {
        Task<IEnumerable<TimeSlot>> GetAllTimeSlotsAsync();

        Task<IEnumerable<TimeSlot>> GetAvailableTimeSlotsAsync();

        Task UpdateTimeSlotAsync(TimeSlot timeSlot);

        Task DeleteTimeSlotAsync(int id);

        Task DeactivateTimeSlotAsync(int id);

        Task<int> GenerateTimeSlotsAsync(DateTime date, TimeSpan startTime, TimeSpan endTime, int durationMinutes, int capacity);
    }
}
