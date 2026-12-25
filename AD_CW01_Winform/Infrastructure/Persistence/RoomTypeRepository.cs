using AD_CW01_Winform.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Infrastructure.Persistence
{
    internal class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly HotelDbContext _context;

        public RoomTypeRepository(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomType>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.RoomTypes.AsNoTracking().OrderBy(x => x.RoomTypeName).ToListAsync(cancellationToken);
        }

        public async Task<RoomType?> GetByIdAsync(int roomTypeId, CancellationToken cancellationToken = default)
        {
            return await _context.RoomTypes.FirstOrDefaultAsync(x => x.RoomTypeId == roomTypeId, cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string roomTypeName, int? excludeRoomTypeId = null, CancellationToken cancellationToken = default)
        {
            return await _context.RoomTypes.AnyAsync(x => x.RoomTypeName == roomTypeName && (!excludeRoomTypeId.HasValue ||
                      x.RoomTypeId != excludeRoomTypeId.Value), cancellationToken);
        }

        public async Task<int> AddAsync(RoomType roomType, CancellationToken cancellationToken = default)
        {
            _context.RoomTypes.Add(roomType);

            await _context.SaveChangesAsync(cancellationToken);

            return roomType.RoomTypeId;
        }

        public async Task UpdateAsync(RoomType roomType, CancellationToken cancellationToken = default)
        {
            _context.RoomTypes.Update(roomType);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(RoomType roomType, CancellationToken cancellationToken = default)
        {
            _context.RoomTypes.Remove(roomType);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
