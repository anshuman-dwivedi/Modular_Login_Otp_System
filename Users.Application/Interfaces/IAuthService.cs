using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users.Application.Interfaces;

public interface IAuthService
{
    Task SendOtpAsync(string phoneNumber);
    Task<string> VerifyOtpAsync(string phoneNumber, string otp);
}

