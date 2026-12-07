using API1.DTOs;

namespace API1.Services
{
    public interface IReservationService
    {
        Task<PagedResult<ReservationDTO>> GetPageAsync(int page, int pageSize);

        Task<PagedResult<ReservationDTO>> GetPageByUserAsync(int userId, int page, int pageSize);

        Task<ReservationDTO?> GetByIdAsync(int id);

        Task<ServiceResult<ReservationDTO>> ReserveAsync(CreateReservationDTO dto);

        Task<ServiceResult<ReservationDTO>> CancelAsync(int id);
    }
}
