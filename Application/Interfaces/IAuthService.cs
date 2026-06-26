using Application.Common;
using Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterDto dto);

        Task<ApiResponse<AuthResponse>> LoginAsync(LoginDto dto);

        Task<ApiResponse<AuthResponse>> RefreshTokenAsync(string token);
    }
}
