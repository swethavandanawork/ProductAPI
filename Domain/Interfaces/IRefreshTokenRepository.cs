using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        void UpdateAsync(RefreshToken token);
        Task<RefreshToken?> GetByTokenAsync(string token);
    }
}
