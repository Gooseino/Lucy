using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IRepository<Reservation> _reservations;
        private readonly IRepository<Product> _products;
        private readonly IRepository<User> _users;
        private readonly IMapper _mapper;

        public ReservationService(
            IRepository<Reservation> reservations,
            IRepository<Product> products,
            IRepository<User> users,
            IMapper mapper)
        {
            _reservations = reservations;
            _products = products;
            _users = users;
            _mapper = mapper;
        }

        public async Task<PagedResult<ReservationDTO>> GetPageAsync(int page, int pageSize)
        {
            var (items, totalCount) = await _reservations.GetPageAsync(page, pageSize);
            return new PagedResult<ReservationDTO> { Items = _mapper.Map<List<ReservationDTO>>(items), TotalCount = totalCount };
        }

        public async Task<PagedResult<ReservationDTO>> GetPageByUserAsync(int userId, int page, int pageSize)
        {
            var (items, totalCount) = await _reservations.GetPageAsync(page, pageSize, r => r.UserId == userId);
            return new PagedResult<ReservationDTO> { Items = _mapper.Map<List<ReservationDTO>>(items), TotalCount = totalCount };
        }

        public async Task<ReservationDTO?> GetByIdAsync(int id)
        {
            var reservation = await _reservations.GetByIdAsync(id);
            return reservation is null ? null : _mapper.Map<ReservationDTO>(reservation);
        }

        public async Task<ServiceResult<ReservationDTO>> ReserveAsync(CreateReservationDTO dto)
        {
            var product = await _products.GetByIdAsync(dto.ProductId);
            if (product is null)
                return ServiceResult<ReservationDTO>.From(ServiceResult.NotFound($"Товар с id {dto.ProductId} не найден"));
            if (!await _users.ExistsAsync(u => u.IdUser == dto.UserId))
                return ServiceResult<ReservationDTO>.From(ServiceResult.NotFound($"Пользователь с id {dto.UserId} не найден"));
            if (product.StockQuantity < dto.Quantity)
                return ServiceResult<ReservationDTO>.From(ServiceResult.Conflict(
                    $"Недостаточно товара «{product.ProductName}» на складе: доступно {product.StockQuantity}, запрошено {dto.Quantity}"));

            var reservation = _mapper.Map<Reservation>(dto);
            product.StockQuantity -= dto.Quantity;
            _reservations.Add(reservation);

            await _reservations.SaveChangesAsync();

            var created = await _reservations.GetByIdAsync(reservation.IdReservation);
            return ServiceResult<ReservationDTO>.Success(_mapper.Map<ReservationDTO>(created));
        }

        public async Task<ServiceResult<ReservationDTO>> CancelAsync(int id)
        {
            var reservation = await _reservations.FirstOrDefaultAsync(r => r.IdReservation == id && r.CancelledAt == null);
            if (reservation is null)
                return ServiceResult<ReservationDTO>.From(ServiceResult.NotFound($"Активное резервирование с id {id} не найдено"));

            reservation.Product.StockQuantity += reservation.Quantity;
            reservation.CancelledAt = DateTime.UtcNow;

            await _reservations.SaveChangesAsync();

            return ServiceResult<ReservationDTO>.Success(_mapper.Map<ReservationDTO>(reservation));
        }
    }
}
