using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Interfaces.IAuthentication
{
    public interface IEmailService

    {
        Task<IActionResult> ForgetPassword(ForgetPasswordDto forgetPassword);
        Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto);
    }


}
