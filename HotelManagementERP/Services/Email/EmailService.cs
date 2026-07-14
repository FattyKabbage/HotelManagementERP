using HotelManagementERP.Data;
using HotelManagementERP.Models.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;

namespace HotelManagementERP.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            ApplicationDbContext context,
            IOptions<EmailSettings> settings,
            ILogger<EmailService> logger)
        {
            _context = context;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendReservationConfirmation(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .FirstOrDefaultAsync(x => x.Id == reservationId);

            if (reservation == null)
            {
                _logger.LogWarning("Reservation confirmation email skipped. Reservation {ReservationId} was not found.", reservationId);
                return;
            }

            if (reservation.Guest == null || string.IsNullOrWhiteSpace(reservation.Guest.Email))
            {
                _logger.LogWarning("Reservation confirmation email skipped. Guest email is missing for reservation {ReservationId}.", reservationId);
                return;
            }

            if (string.IsNullOrWhiteSpace(_settings.SenderEmail))
                throw new InvalidOperationException("Email sender address is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.AppPassword))
                throw new InvalidOperationException("Email app password is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.SmtpServer))
                throw new InvalidOperationException("SMTP server is not configured.");

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                string.IsNullOrWhiteSpace(_settings.SenderName) ? "Sojourn Hotel" : _settings.SenderName,
                _settings.SenderEmail));

            email.To.Add(new MailboxAddress(
                $"{reservation.Guest.FirstName} {reservation.Guest.LastName}",
                reservation.Guest.Email));

            email.Subject = $"Reservation Confirmed - Sojourn Hotel | {reservation.ReservationNumber}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                <div style=""font-family: Arial, Helvetica, sans-serif; background-color: #f7f3ed; padding: 24px; color: #2f2f2f;"">
                    <div style=""max-width: 640px; margin: 0 auto; background-color: #ffffff; border-radius: 14px; overflow: hidden; border: 1px solid #e8dfd3;"">

                        <div style=""background-color: #4E4038; padding: 24px; text-align: center;"">
                            <h1 style=""margin: 0; color: #ffffff; font-size: 24px; letter-spacing: 0.5px;"">
                                Sojourn Hotel
                            </h1>

                            <p style=""margin: 8px 0 0; color: #e8d7bd; font-size: 14px;"">
                                Reservation Confirmation
                            </p>
                        </div>

                        <div style=""padding: 28px;"">
                            <p style=""margin-top: 0; font-size: 15px;"">
                                Dear <strong>{reservation.Guest.FirstName} {reservation.Guest.LastName}</strong>,
                            </p>

                            <p style=""font-size: 15px; line-height: 1.7;"">
                                Thank you for choosing <strong>Sojourn Hotel</strong>. We are pleased to inform you that your reservation has been successfully confirmed after receiving your required down payment.
                            </p>

                            <div style=""background-color: #f8f6f3; border: 1px solid #eae3db; border-radius: 12px; padding: 18px; margin: 24px 0;"">
                                <h2 style=""margin: 0 0 14px; font-size: 18px; color: #4E4038;"">
                                    Reservation Details
                                </h2>

                                <table style=""width: 100%; border-collapse: collapse; font-size: 14px;"">
                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Reservation Number</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold;"">{reservation.ReservationNumber}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Room Type</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold;"">{reservation.Room?.RoomType?.Name ?? "Room"}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Check-In Date</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold;"">{reservation.CheckInDate:MMMM dd, yyyy}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Check-Out Date</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold;"">{reservation.CheckOutDate:MMMM dd, yyyy}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Down Payment Paid</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold; color: #6F8F72;"">PHP {reservation.DownPayment:N2}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Payment Status</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold; color: #6F8F72;"">{reservation.PaymentStatus}</td>
                                    </tr>

                                    <tr>
                                        <td style=""padding: 8px 0; color: #888888;"">Reservation Status</td>
                                        <td style=""padding: 8px 0; text-align: right; font-weight: bold; color: #6F8F72;"">{reservation.Status}</td>
                                    </tr>
                                </table>
                            </div>

                            <p style=""font-size: 15px; line-height: 1.7;"">
                                Please present your reservation number upon arrival. Our team will be ready to assist you during your check-in.
                            </p>

                            <p style=""font-size: 15px; line-height: 1.7;"">
                                We look forward to welcoming you and providing you with a comfortable stay.
                            </p>

                            <p style=""margin-bottom: 0; font-size: 15px;"">
                                Warm regards,<br />
                                <strong>Sojourn Hotel</strong>
                            </p>
                        </div>

                        <div style=""background-color: #f8f6f3; padding: 16px 24px; text-align: center; border-top: 1px solid #eae3db;"">
                            <p style=""margin: 0; color: #888888; font-size: 12px;"">
                                This is an automated reservation confirmation email. Please keep this message for your records.
                            </p>
                        </div>
                    </div>
                </div>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            try
            {
                using var smtp = new SmtpClient();

                await smtp.ConnectAsync(
                    _settings.SmtpServer,
                    _settings.Port,
                    SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(
                    _settings.SenderEmail,
                    _settings.AppPassword);

                await smtp.SendAsync(email);

                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Reservation confirmation email sent for reservation {ReservationId}.", reservation.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send reservation confirmation email for reservation {ReservationId}.", reservation.Id);
                throw;
            }


        }
        public async Task SendAccountActivation(string userId, string activationLink)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
            {
                _logger.LogWarning("Account activation email skipped. User {UserId} was not found.", userId);
                return;
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                _logger.LogWarning("Account activation email skipped. Email is missing for user {UserId}.", userId);
                return;
            }

            if (string.IsNullOrWhiteSpace(_settings.SenderEmail))
                throw new InvalidOperationException("Email sender address is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.AppPassword))
                throw new InvalidOperationException("Email app password is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.SmtpServer))
                throw new InvalidOperationException("SMTP server is not configured.");

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                string.IsNullOrWhiteSpace(_settings.SenderName) ? "Sojourn Hotel" : _settings.SenderName,
                _settings.SenderEmail));

            email.To.Add(new MailboxAddress(
                $"{user.FirstName} {user.LastName}",
                user.Email));

            email.Subject = "Activate Your SOJOURN ERP Account";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
        <div style=""font-family: Arial, Helvetica, sans-serif; background-color: #f7f3ed; padding: 24px; color: #2f2f2f;"">
            <div style=""max-width: 640px; margin: 0 auto; background-color: #ffffff; border-radius: 14px; overflow: hidden; border: 1px solid #e8dfd3;"">
                <div style=""background-color: #4E4038; padding: 24px; text-align: center;"">
                    <h1 style=""margin: 0; color: #ffffff; font-size: 24px;"">SOJOURN ERP</h1>
                    <p style=""margin: 8px 0 0; color: #e8d7bd; font-size: 14px;"">Staff Account Activation</p>
                </div>

                <div style=""padding: 28px;"">
                    <p style=""font-size: 15px;"">
                        Hello <strong>{user.FirstName} {user.LastName}</strong>,
                    </p>

                    <p style=""font-size: 15px; line-height: 1.7;"">
                        A SOJOURN ERP staff account has been created for you. Please activate your account and create your own password before signing in.
                    </p>

                    <div style=""text-align: center; margin: 28px 0;"">
                        <a href=""{activationLink}""
                           style=""display: inline-block; background-color: #C9A56B; color: #ffffff; padding: 14px 24px; border-radius: 12px; text-decoration: none; font-weight: bold;"">
                            Activate Account
                        </a>
                    </div>

                    <p style=""font-size: 13px; color: #888888; line-height: 1.7;"">
                        If the button does not work, copy and paste this link into your browser:<br />
                        <span style=""word-break: break-all;"">{activationLink}</span>
                    </p>

                    <p style=""font-size: 13px; color: #888888;"">
                        If you did not expect this account, please ignore this email.
                    </p>
                </div>

                <div style=""background-color: #f8f6f3; padding: 16px 24px; text-align: center; border-top: 1px solid #eae3db;"">
                    <p style=""margin: 0; color: #888888; font-size: 12px;"">
                        This is an automated account activation email from SOJOURN ERP.
                    </p>
                </div>
            </div>
        </div>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _settings.SmtpServer,
                _settings.Port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _settings.SenderEmail,
                _settings.AppPassword);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Account activation email sent for user {UserId}.", user.Id);
        }

        public async Task SendPasswordReset(string userId, string resetLink)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user == null)
            {
                _logger.LogWarning("Password reset email skipped. User {UserId} was not found.", userId);
                return;
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                _logger.LogWarning("Password reset email skipped. Email is missing for user {UserId}.", userId);
                return;
            }

            if (string.IsNullOrWhiteSpace(_settings.SenderEmail))
                throw new InvalidOperationException("Email sender address is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.AppPassword))
                throw new InvalidOperationException("Email app password is not configured.");

            if (string.IsNullOrWhiteSpace(_settings.SmtpServer))
                throw new InvalidOperationException("SMTP server is not configured.");

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                string.IsNullOrWhiteSpace(_settings.SenderName) ? "Sojourn Hotel" : _settings.SenderName,
                _settings.SenderEmail));

            email.To.Add(new MailboxAddress(
                $"{user.FirstName} {user.LastName}",
                user.Email));

            email.Subject = "Reset Your SOJOURN ERP Password";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
        <div style=""font-family: Arial, Helvetica, sans-serif; background-color: #f7f3ed; padding: 24px; color: #2f2f2f;"">
            <div style=""max-width: 640px; margin: 0 auto; background-color: #ffffff; border-radius: 14px; overflow: hidden; border: 1px solid #e8dfd3;"">
                <div style=""background-color: #4E4038; padding: 24px; text-align: center;"">
                    <h1 style=""margin: 0; color: #ffffff; font-size: 24px;"">SOJOURN ERP</h1>
                    <p style=""margin: 8px 0 0; color: #e8d7bd; font-size: 14px;"">Password Reset Request</p>
                </div>

                <div style=""padding: 28px;"">
                    <p style=""font-size: 15px;"">
                        Hello <strong>{user.FirstName} {user.LastName}</strong>,
                    </p>

                    <p style=""font-size: 15px; line-height: 1.7;"">
                        We received a request to reset your SOJOURN ERP password. Click the button below to create a new password.
                    </p>

                    <div style=""text-align: center; margin: 28px 0;"">
                        <a href=""{resetLink}""
                           style=""display: inline-block; background-color: #C9A56B; color: #ffffff; padding: 14px 24px; border-radius: 12px; text-decoration: none; font-weight: bold;"">
                            Reset Password
                        </a>
                    </div>

                    <p style=""font-size: 13px; color: #888888; line-height: 1.7;"">
                        If the button does not work, copy and paste this link into your browser:<br />
                        <span style=""word-break: break-all;"">{resetLink}</span>
                    </p>

                    <p style=""font-size: 13px; color: #888888;"">
                        If you did not request this password reset, you can safely ignore this email.
                    </p>
                </div>

                <div style=""background-color: #f8f6f3; padding: 16px 24px; text-align: center; border-top: 1px solid #eae3db;"">
                    <p style=""margin: 0; color: #888888; font-size: 12px;"">
                        This is an automated password reset email from SOJOURN ERP.
                    </p>
                </div>
            </div>
        </div>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _settings.SmtpServer,
                _settings.Port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _settings.SenderEmail,
                _settings.AppPassword);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Password reset email sent for user {UserId}.", user.Id);
        }
    }
}