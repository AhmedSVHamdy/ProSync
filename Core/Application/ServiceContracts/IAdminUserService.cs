using Core.Application.DTO.Authentication;
using Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface IAdminUserService
    {
        Task<List<UserProfileResponseDto>> GetAllUsersInTenantAsync(Guid adminUserId);
        Task DeactivateUserAsync(Guid adminUserId, Guid targetUserId);
        Task ActivateUserAsync(Guid adminUserId, Guid targetUserId);
        Task ChangeUserRoleAsync(Guid adminUserId, Guid targetUserId, UserRole newRole);
    }
}
