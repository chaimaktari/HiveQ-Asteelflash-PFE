using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Record.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Interfaces.IAuthentication
{
    public interface IEmailSender
    {
        Task SendEmail(Message message);
        Task SendRemindPdca(RemindPdcaMessage reminder);
    }

}
