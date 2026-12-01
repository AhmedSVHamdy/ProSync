using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Authentication.Dtos
{
    public class GoogleLoginRequestDto
    {
        public string IdToken { get; set; } = string.Empty;   
    }
}
