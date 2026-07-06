using Ogranic.Context;
using Ogranic.DataAccess.ObserverDessignPattern;
using System.Net;
using System.Net.Mail;

namespace Ogranic.ObserverPattern
{
    public class CreateMagazineAnnouncement : IObserver
    {
        OgranicContext context = new OgranicContext();

        public void CreateNewUser(AppUser appUser)
        {
            string adSoyad = appUser.Name + " " + appUser.Surname;

            // 1) Veritabanına kaydet
            context.UserProcesses.Add(new UserProcess
            {
                NameSurname = adSoyad,
                Magazine = "Bu Ayın Taze Ürünleri",
                Content = "Bu ay tezgahımızda: Kışın enerjisi lahana, pancar ve turunçgiller! Mevsiminde, dalından taze."
            });
            context.SaveChanges();

            // 2) Şık HTML mail gönder
            string htmlBody = $@"
<!DOCTYPE html>
<html lang='tr'>
<head><meta charset='UTF-8'></head>
<body style='margin:0;padding:0;background-color:#f0f7f0;font-family:Arial,Helvetica,sans-serif;'>
    <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f0f7f0;padding:40px 0;'>
        <tr>
            <td align='center'>
                <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:16px;overflow:hidden;box-shadow:0 8px 24px rgba(0,0,0,0.08);'>
                    <tr>
                        <td style='background:linear-gradient(135deg,#16a34a,#15803d);padding:40px 30px;text-align:center;'>
                            <h1 style='color:#ffffff;margin:0;font-size:26px;'>🧺 Bu Ayın Taze Ürünleri</h1>
                            <p style='color:#dcfce7;margin:8px 0 0;font-size:14px;'>Mevsiminde, Toprağından</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding:40px 40px 20px;'>
                            <h2 style='color:#14532d;margin:0 0 16px;font-size:22px;'>Merhaba {adSoyad}! 🌱</h2>
                            <p style='color:#555555;font-size:16px;line-height:1.7;margin:0 0 20px;'>
                                Mevsimin en taze ve besleyici organik ürünlerini sizin için seçtik.
                                Doğanın bu ay sunduğu lezzetleri kaçırmayın!
                            </p>
                            <div style='background-color:#f0f7f0;border-left:4px solid #16a34a;padding:20px;border-radius:8px;margin:24px 0;'>
                                <p style='color:#15803d;font-size:16px;margin:0 0 12px;font-weight:bold;'>
                                    🥬 Bu Ay Tezgahımızda:
                                </p>
                                <p style='color:#4d7c4d;font-size:15px;margin:0;line-height:1.8;'>
                                    🥬 Taze Lahana &nbsp;•&nbsp; 🫐 Pancar &nbsp;•&nbsp; 🍊 Turunçgiller<br>
                                    🥕 Kök Sebzeler &nbsp;•&nbsp; 🌿 Mevsim Yeşillikleri
                                </p>
                            </div>
                            <div style='text-align:center;margin:32px 0;'>
                                <a href='#' style='background:linear-gradient(135deg,#16a34a,#15803d);color:#ffffff;text-decoration:none;padding:14px 40px;border-radius:50px;font-size:16px;font-weight:bold;display:inline-block;'>
                                    Taze Ürünleri Keşfet →
                                </a>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style='background-color:#14532d;padding:24px 30px;text-align:center;'>
                            <p style='color:#86efac;font-size:13px;margin:0 0 8px;'>Mevsiminde tüketin, sağlıklı kalın 🌿</p>
                            <p style='color:#4d7c4d;font-size:12px;margin:0;'>© 2026 Organi. Tüm hakları saklıdır.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

            SendMail(appUser.Email, "Bu Ayın Taze Ürünleri Sizi Bekliyor! 🧺", htmlBody);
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