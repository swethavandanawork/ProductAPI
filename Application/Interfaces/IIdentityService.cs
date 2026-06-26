using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IIdentityService
    {
        Task<(bool Success, ApplicationUser? User, IEnumerable<string> Errors)>
            CreateUserAsync(string email, string password, string fullName);

        Task<ApplicationUser?> FindByEmailAsync(string email);

        Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

        Task<IList<string>> GetRolesAsync(ApplicationUser user);

        Task AddToRoleAsync(ApplicationUser user, string role);

        Task<ApplicationUser?> FindByIdAsync(string id);
        Task CreateUserAsync(ApplicationUser user, string password);
    }
}
