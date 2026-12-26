using AD_CW01_Winform.Application.Abstractions.Persistence;
using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AD_CW01_Winform.Infrastructure.Persistence;

public class RoomRepository : IRoomRepository
{
    private readonly HotelDbContext _context;

    public RoomRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<List<Room>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .OrderBy(r => r.RoomNo)
            .ToListAsync(cancellationToken);
    }

    public async Task<Room?> GetByIdAsync(
        int roomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Rooms
            .FirstOrDefaultAsync(
                r => r.RoomId == roomId,
                cancellationToken);
    }

    public async Task<bool> ExistsByRoomNoAsync(
        string roomNo,
        int? excludeRoomId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.Rooms.AnyAsync(
            r => r.RoomNo == roomNo &&
                 (!excludeRoomId.HasValue ||
                  r.RoomId != excludeRoomId.Value),
            cancellationToken);
    }

    public async Task<int> AddAsync(
        Room room,
        CancellationToken cancellationToken = default)
    {
        _context.Rooms.Add(room);

        await _context.SaveChangesAsync(cancellationToken);

        return room.RoomId;
    }

    public async Task UpdateAsync(
        Room room,
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}