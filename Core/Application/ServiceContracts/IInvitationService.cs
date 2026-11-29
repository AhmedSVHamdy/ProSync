using Core.Application.DTO;
using Core.Application.DTO.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.ServiceContracts
{
    public interface IInvitationService
    {
        Task InviteUserAsync(Guid invitedByUserId, InviteUserRequestDto dto);
        Task<AuthResponseDto> AcceptInvitationAsync(AcceptInvitationRequestDto dto);
    }
}
