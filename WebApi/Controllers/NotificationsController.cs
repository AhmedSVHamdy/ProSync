using Application.Common.Model;
using Application.Features.Notifications.Dto;
using AutoMapper;
using Core.ServiceContracts;
using Domain.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    [Authorize]
    public class NotificationsController : BaseApiController
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;
        public NotificationsController(INotificationRepository notificationRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }
        /// <summary>
        /// Get unread notifications for the current user.
        /// </summary>
        /// <returns></returns>
        [HttpGet("unread")]
        public async Task<IActionResult> GetUnread(
    [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (items, total) = await _notificationRepository.GetUnreadByUserIdAsync(
                GetCurrentUserId(), page, pageSize, ct);

            return Ok(new PaginatedList<NotificationResponseDto>
            {
                Items = _mapper.Map<List<NotificationResponseDto>>(items),
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = total
            });
        }
        /// <summary>
        /// Mark a notification as read for the current user.
        /// </summary>
        /// <param name="id"></param>
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            await _notificationRepository.MarkAsReadAsync(id, GetCurrentUserId());
            return Ok(new { message = "تم تحديد الإشعار كمقروء." });
        }


    }
}
