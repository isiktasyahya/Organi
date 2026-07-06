using Ogranic.Context;
using Ogranic.DataAccess.ObserverDessignPattern;
using System.Net;
using System.Net.Mail;

namespace Ogranic.ObserverPattern
{
    public class CreateWelcomeMessage : IObserver
    {
        OgranicContext context = new OgranicContext();

        public void CreateNewUser(AppUser appUser)
        {
            string adSoyad = appUser.Name + " " + appUser.Surname;

            // 1) Veritabanına kaydet
            context.WelcomeMessages.Add(new WelcomeMessage
            {
                NameSurname = adSoyad,
                Content = "Organi ailesine hoş geldiniz! Taze ve organik lezzetler sizi bekliyor."
            });
            context.SaveChanges();

            // 2) Kullanıcıya şık HTML mail gönder
            string htmlBody = $@"
<!DOCTYPE html>
<html lang='tr'>
<head><meta charset='UTF-8'></head>
<body style='margin:0;padding:0;background-color:#f4f7f2;font-family:Arial,Helvetica,sans-serif;'>
    <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f7f2;padding:40px 0;'>
        <tr>
            <td align='center'>
                <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 8px 24px rgba(0,0,0,0.08);'>
                    <!-- Üst yeşil bant -->
                    <tr>
                        <td style='background:linear-gradient(135deg,#6f9c34,#4a7c2a);padding:40px 30px;text-align:center;'>
                            <h1 style='color:#ffffff;margin:0;font-size:28px;letter-spacing:1px;'>🌿 Organi</h1>
                            <p style='color:#e8f3d8;margin:8px 0 0;font-size:14px;'>Fresh &amp; Organic Products</p>
                        </td>
                    </tr>
                    <!-- İçerik -->
                    <tr>
                        <td style='padding:40px 40px 20px;'>
                            <h2 style='color:#2d3e1f;margin:0 0 16px;font-size:22px;'>Hoş geldiniz, {adSoyad}! 🎉</h2>
                            <p style='color:#555555;font-size:16px;line-height:1.7;margin:0 0 20px;'>
                                Organi ailesine katıldığınız için çok mutluyuz. Artık en taze, doğal ve
                                organik ürünlere tek tıkla ulaşabilirsiniz. Toprağın bereketini kapınıza kadar getiriyoruz.
                            </p>
                            <div style='background-color:#f4f7f2;border-left:4px solid #6f9c34;padding:16px 20px;border-radius:8px;margin:24px 0;'>
                                <p style='color:#4a7c2a;font-size:15px;margin:0;font-weight:bold;'>
                                    🥬 İlk siparişinize özel taze fırsatlar sizi bekliyor!
                                </p>
                            </div>
                            <div style='text-align:center;margin:32px 0;'>
                                <a href='#' style='background:linear-gradient(135deg,#6f9c34,#4a7c2a);color:#ffffff;text-decoration:none;padding:14px 40px;border-radius:50px;font-size:16px;font-weight:bold;display:inline-block;'>
                                    Alışverişe Başla →
                                </a>
                            </div>
                        </td>
                    </tr>
                    <!-- Alt bilgi -->
                    <tr>
                        <td style='background-color:#2d3e1f;padding:24px 30px;text-align:center;'>
                            <p style='color:#a8c47f;font-size:13px;margin:0 0 8px;'>Sağlıklı günler dileriz 🌱</p>
                            <p style='color:#7a8f5c;font-size:12px;margin:0;'>© 2026 Organi. Tüm hakları saklıdır.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("isiktasyahya7@gmail.com", "Organi");
            mail.To.Add(appUser.Email);
            mail.Subject = "Organi Ailesine Hoş Geldiniz! 🌿";
            mail.Body = htmlBody;
            mail.IsBodyHtml = true;   // ← HTML render edilsin diye ŞART

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential("isiktasyahya7@gmail.com", "qpnj fplb ougi nbdg");
            smtp.Send(mail);
        }
    }
}