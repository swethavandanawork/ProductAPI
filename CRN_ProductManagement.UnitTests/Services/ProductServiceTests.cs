using Application.DTOs;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace CRN_ProductManagement.UnitTests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMapper> _mapperMock;

        public ProductServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_Product_List()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                ProductName = "Laptop"
            }
        };

            var productDtos = new List<ProductDto>
        {
            new ProductDto
            {
                Id = 1,
                ProductName = "Laptop"
            }
        };

            _unitOfWorkMock
                .Setup(x => x.Products.GetAllAsync())
                .ReturnsAsync(products);

            _mapperMock
                .Setup(x => x.Map<List<ProductDto>>(products))
                .Returns(productDtos);

            var service = new ProductService(
                _unitOfWorkMock.Object,
                _mapperMock.Object);

            // Act
            var result = await service.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(1);
            result.Data.First().ProductName.Should().Be("Laptop");
        }
    }
}