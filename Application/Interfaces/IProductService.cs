using Application.Common;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<List<ProductDto>>> GetAllAsync();
        Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
        Task<ApiResponse<int>> CreateAsync(CreateProductDto dto);
        Task<ApiResponse<bool>> UpdateAsync(int id, UpdateProductDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);

    }
}
