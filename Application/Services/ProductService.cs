using Application.Common;
using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ApiResponse<List<ProductDto>>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            var result = _mapper.Map<List<ProductDto>>(products);

            return ApiResponse<List<ProductDto>>.SuccessResponse(result);
        }

        public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return ApiResponse<ProductDto>.Fail("Product not found");

            return ApiResponse<ProductDto>.SuccessResponse(_mapper.Map<ProductDto>(product));
        }

        public async Task<ApiResponse<int>> CreateAsync(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<int>.SuccessResponse(product.Id, "Product created");
        }

        public async Task<ApiResponse<bool>> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return ApiResponse<bool>.Fail("Product not found");

            _mapper.Map(dto, product);

            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Updated successfully");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return ApiResponse<bool>.Fail("Product not found");

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Deleted successfully");
        }
    }
}
