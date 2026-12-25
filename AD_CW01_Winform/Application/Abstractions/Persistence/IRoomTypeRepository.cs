using System;
using System.Collections.Generic;
using System.Text;

namespace AD_CW01_Winform.Application.Abstractions.Persistence
{
    internal interface IRoomTypeRepository
    {
        Task<List<RoomType>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<RoomType?> GetByIdAsync(int roomTypeId,CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAsync(string roomTypeName,int? excludeRoomTypeId = null,CancellationToken cancellationToken = default);

        Task<int> AddAsync(RoomType roomType,CancellationToken cancellationToken = default);

        Task UpdateAsync(RoomType roomType,CancellationToken cancellationToken = default);

        Task DeleteAsync(RoomType roomType,CancellationToken cancellationToken = default);
    }
}
