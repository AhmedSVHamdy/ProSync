using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.DTO.Authentication
{
    public class GoogleLoginRequestDto
    {
        public string IdToken { get; set; } = string.Empty;   
    }
}
