using Application.Common;
using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IIdentityService _identityService;
        private readonly IJwtTokenGenerator _jwt;
        private readonly IUnitOfWork _uow;

        public AuthService(
    IIdentityService identityService,
    IJwtTokenGenerator jwt,
    IUnitOfWork uow)
        {
            _identityService = identityService;
            _jwt = jwt;
            _uow = uow;
        }

        public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterDto dto)
        {
            // 1. Create user in DB
            var result = await _identityService.CreateUserAsync(
                dto.Email,
                dto.Password,
                dto.FullName
            );

            if (!result.Success)
                return ApiResponse<AuthResponse>.Fail("User creation failed");

            // 2. GET REAL USER FROM DB (IMPORTANT FIX)
            var user = await _identityService.FindByEmailAsync(dto.Email);

            if (user == null)
                return ApiResponse<AuthResponse>.Fail("User not found after creation");

            // 3. Add role using REAL user
            await _identityService.AddToRoleAsync(user, "User");

            var roles = await _identityService.GetRolesAsync(user);

            // 4. Generate tokens
            var accessToken = _jwt.GenerateAccessToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken("system");

            refreshToken.ApplicationUserId = user.Id; // NOW VALID

            await _uow.RefreshTokens.AddAsync(refreshToken);
            await _uow.SaveChangesAsync();

            return ApiResponse<AuthResponse>.SuccessResponse(new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                Expiration = DateTime.UtcNow.AddMinutes(15)
            });
        }


        public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginDto dto)
        {
            var user = await _identityService.FindByEmailAsync(dto.Email);

            if (user == null)
                return ApiResponse<AuthResponse>.Fail("Invalid credentials");

            var valid = await _identityService.CheckPasswordAsync(user, dto.Password);

            if (!valid)
                return ApiResponse<AuthResponse>.Fail("Invalid credentials");

            var roles = await _identityService.GetRolesAsync(user);

            var accessToken = _jwt.GenerateAccessToken(user, roles);
            var refreshToken = _jwt.GenerateRefreshToken("system");

            refreshToken.ApplicationUserId = user.Id;

            await _uow.RefreshTokens.AddAsync(refreshToken);
            await _uow.SaveChangesAsync();

            return ApiResponse<AuthResponse>.SuccessResponse(new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                Expiration = DateTime.UtcNow.AddMinutes(15)
            });
        }

        public async Task<ApiResponse<AuthResponse>> RefreshTokenAsync(string token)
        {
            var storedToken = await _uow.RefreshTokens.GetByTokenAsync(token);

            if (storedToken == null || !storedToken.IsActive)
                return ApiResponse<AuthResponse>.Fail("Invalid refresh token");

            var user = await _identityService.FindByIdAsync(storedToken.ApplicationUserId);

            if (user == null)
                return ApiResponse<AuthResponse>.Fail("User not found");

            var roles = await _identityService.GetRolesAsync(user);

            var newAccessToken = _jwt.GenerateAccessToken(user, roles);
            var newRefreshToken = _jwt.GenerateRefreshToken("system");

            storedToken.Revoked = DateTime.UtcNow;
            storedToken.ReplacedByToken = newRefreshToken.Token;

            newRefreshToken.ApplicationUserId = user.Id;

             _uow.RefreshTokens.UpdateAsync(storedToken);

            await _uow.RefreshTokens.AddAsync(newRefreshToken);
            await _uow.SaveChangesAsync();

            return ApiResponse<AuthResponse>.SuccessResponse(new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                Expiration = DateTime.UtcNow.AddMinutes(15)
            });
        }
    }
}
