using AD_CW01_Winform.Domain.Entities;

namespace AD_CW01_Winform.Application.Abstractions.Persistence;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Room?> GetByIdAsync(int roomId, CancellationToken cancellationToken = default);

    Task<bool> ExistsByRoomNoAsync(
        string roomNo,
        int? excludeRoomId = null,
        CancellationToken cancellationToken = default);

    Task<int> AddAsync(Room room, CancellationToken cancellationToken = default);

    Task UpdateAsync(Room room, CancellationToken cancellationToken = default);
}