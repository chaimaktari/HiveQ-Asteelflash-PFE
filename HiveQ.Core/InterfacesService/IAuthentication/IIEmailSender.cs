using HiveQ.Core.Record.AuthentificationRecord;
using HiveQ.Core.Record.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveQ.Core.Interfaces.IAuthentication
{
    public interface IEmailSender
    {
        Task SendEmail(Message message);
        Task SendRemindPdca(RemindPdcaMessage reminder);
    }

}
