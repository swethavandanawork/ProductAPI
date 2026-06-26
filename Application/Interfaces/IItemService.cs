using Application.Common;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<ApiResponse<List<ItemDto>>> GetByProductIdAsync(int productId);
        Task<ApiResponse<int>> CreateAsync(CreateItemDto dto);
    }
}
