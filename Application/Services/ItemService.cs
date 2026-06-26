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
    public class ItemService:IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<ItemDto>>> GetByProductIdAsync(int productId)
        {
            var items = await _unitOfWork.Items.FindAsync(x => x.ProductId == productId);

            return ApiResponse<List<ItemDto>>.SuccessResponse(
                _mapper.Map<List<ItemDto>>(items));
        }

        public async Task<ApiResponse<int>> CreateAsync(CreateItemDto dto)
        {
            var item = _mapper.Map<Item>(dto);

            await _unitOfWork.Items.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<int>.SuccessResponse(item.Id, "Item created");
        }
    }
}
