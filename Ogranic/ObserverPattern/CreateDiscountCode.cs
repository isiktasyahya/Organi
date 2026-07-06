using Ogranic.Context;
using Ogranic.DataAccess.ObserverDessignPattern;
using System.Net;
using System.Net.Mail;

namespace Ogranic.ObserverPattern
{
    public class CreateDiscountCode : IObserver
    {
        OgranicContext context = new OgranicContext();

        public void CreateNewUser(AppUser appUser)
        {
            string adSoyad = appUser.Name + " " + appUser.Surname;
            string discountCode = "DERGIMART";
            int discountAmount = 35;

            // 1) Veritabanına kaydet
            context.Discounts.Add(new Discount
            {
                DiscountCode = discountCode,
                DiscountAmount = discountAmount,
                DiscountCodeStatus = true
            });
            context.SaveChanges();

            // 2) Şık HTML mail gönder
            string htmlBody = $@"
<!DOCTYPE html>
<html lang='tr'>
<head><meta charset='UTF-8'></head>
<body style='margin:0;padding:0;background-color:#fff7ed;font-family:Arial,Helvetica,sans-serif;'>
    <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#fff7ed;padding:40px 0;'>
        <tr>
            <td align='center'>
                <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 8px 24px rgba(0,0,0,0.08);'>
                    <tr>
                        <td style='background:linear-gradient(135deg,#ea580c,#dc2626);padding:40px 30px;text-align:center;'>
                            <h1 style='color:#ffffff;margin:0;font-size:28px;'>🎁 Size Özel İndirim!</h1>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding:40px 40px 20px;text-align:center;'>
                            <h2 style='color:#1e293b;margin:0 0 16px;font-size:22px;'>Merhaba {adSoyad}!</h2>
                            <p style='color:#555555;font-size:16px;line-height:1.7;margin:0 0 24px;'>
                                Aramıza katıldığınız için size özel bir hediyemiz var.
                                Aşağıdaki kodu kullanarak <strong>%{discountAmount} indirim</strong> kazanın!
                            </p>
                            <div style='background:linear-gradient(135deg,#fff7ed,#ffedd5);border:2px dashed #ea580c;border-radius:12px;padding:24px;margin:0 auto 24px;max-width:320px;'>
                                <p style='color:#9a3412;font-size:13px;margin:0 0 8px;text-transform:uppercase;letter-spacing:1px;'>İndirim Kodunuz</p>
                                <p style='color:#dc2626;font-size:32px;font-weight:bold;margin:0;letter-spacing:3px;'>{discountCode}</p>
                            </div>
                            <div style='margin:8px 0 24px;'>
                                <a href='#' style='background:linear-gradient(135deg,#ea580c,#dc2626);color:#ffffff;text-decoration:none;padding:14px 40px;border-radius:50px;font-size:16px;font-weight:bold;display:inline-block;'>
                                    Hemen Kullan →
                                </a>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style='background-color:#1e293b;padding:24px 30px;text-align:center;'>
                            <p style='color:#94a3b8;font-size:12px;margin:0;'>© 2026 Organi. Tüm hakları saklıdır.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

            SendMail(appUser.Email, $"Size Özel %{discountAmount} İndirim Kodu! 🎁", htmlBody);
        }

        private void SendMail(string to, string subject, string body)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("isiktasyahya7@gmail.com", "Organi");
            mail.To.Add(to);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential("isiktasyahya7@gmail.com", "qpnj fplb ougi nbdg");
            smtp.Send(mail);
        }
    }
}