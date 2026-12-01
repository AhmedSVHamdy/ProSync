using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Dtos
{
    public class DeleteAccountRequestDto
    {
        public string Password { get; set; } = string.Empty;   // تأكيد إضافي قبل الحذف النهائي
    }
}
