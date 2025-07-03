using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.Services.SingInService
{
    public class EmailSender : IEmailSender
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailSender(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;

            // Vérification si l'email de l'expéditeur est configuré
            if (string.IsNullOrEmpty(_smtpSettings.SenderEmail))
            {
                throw new ArgumentException("Sender email is missing.");
            }
        }

        public async Task SendEmail(Message message)
        {
            // Vérification que l'adresse email du destinataire est valide et non vide
            if (message.To == null || message.To.Count == 0)
            {
                throw new ArgumentException("Recipient email is missing.");
            }

            foreach (var recipient in message.To)
            {
                if (string.IsNullOrEmpty(recipient) || !IsValidEmail(recipient))
                {
                    throw new ArgumentException($"Invalid email address: {recipient}");
                }
            }

            // Configuration du client SMTP
            using var client = new SmtpClient(_smtpSettings.SmtpServer, _smtpSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(_smtpSettings.SenderEmail, _smtpSettings.SenderPassword),
                EnableSsl = _smtpSettings.EnableSsl
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.SenderEmail),
                Subject = message.Subject,
                Body = message.Content,
                IsBodyHtml = true
            };

            // Ajout des destinataires
            foreach (var recipient in message.To)
            {
                mailMessage.To.Add(recipient);
            }

            try
            {
                // Envoi de l'email
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // Gestion des erreurs d'envoi d'email
                throw new InvalidOperationException("Failed to send email.", ex);
            }
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var mailAddress = new MailAddress(email);
                return mailAddress.Address == email;
            }
            catch
            {
                return false;
            }
        }

        //pr pdca
        public async Task SendRemindPdca(RemindPdcaMessage reminder)
        {
            if (reminder.To == null || reminder.To.Count == 0)
            {
                throw new ArgumentException("Recipient email is missing.");
            }

            foreach (var recipient in reminder.To)
            {
                if (string.IsNullOrEmpty(recipient) || !IsValidEmail(recipient))
                {
                    throw new ArgumentException($"Invalid email address: {recipient}");
                }
            }

            using var client = new SmtpClient(_smtpSettings.SmtpServer, _smtpSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(_smtpSettings.SenderEmail, _smtpSettings.SenderPassword),
                EnableSsl = _smtpSettings.EnableSsl
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpSettings.SenderEmail),
                Subject = $"🔔 Rappel : Problème PDCA en retard - Prototype {reminder.RefProduit}",
                Body = $@"
            <p>Bonjour {reminder.NomResponsable},</p>
            <p>Le problème suivant est toujours ouvert :</p>
            <ul>
                <li><b>Prototype :</b> {reminder.RefProduit}</li>
                <li><b>Problème :</b> {reminder.Probleme}</li>
                <li><b>Date limite :</b> {reminder.Delais:yyyy-MM-dd}</li>
            </ul>
            <p>Merci d'agir rapidement pour résoudre ce problème.</p>
            <br/>
            <p>Equipe AsteelFlash</p>
        ",
                IsBodyHtml = true
            };

            foreach (var recipient in reminder.To)
            {
                mailMessage.To.Add(recipient);
            }

            try
            {
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to send PDCA reminder email.", ex);
            }
        }

    }
}