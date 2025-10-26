using QLKhachSan.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Configuration; // Cần để đọc cấu hình
using System.IO;


namespace QLKhachSan.BUS
{
    public class EmailService
    {
        private readonly string smtpServer;
        private readonly int smtpPort;
        private readonly string smtpUser;
        private readonly string smtpPass;
        private readonly string fromEmail;
        private readonly string fromName;

        // Constructor để đọc cấu hình email
        public EmailService()
        {
            try
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                  .SetBasePath(Directory.GetCurrentDirectory())
                  .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                  .Build();

                smtpServer = configuration["EmailSettings:SmtpServer"];
                smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"]);
                smtpUser = configuration["EmailSettings:SmtpUser"];
                smtpPass = configuration["EmailSettings:SmtpPass"]; // Cần bảo mật hơn ở dự án thật
                fromEmail = configuration["EmailSettings:FromEmail"];
                fromName = configuration["EmailSettings:FromName"];

                // Kiểm tra cấu hình cơ bản
                if (string.IsNullOrWhiteSpace(smtpServer) || smtpPort == 0 || string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPass) || string.IsNullOrWhiteSpace(fromEmail))
                {
                    throw new Exception("Cấu hình email trong appsettings.json bị thiếu hoặc không hợp lệ.");
                }
            }
            catch (Exception ex)
            {
                // Ghi log hoặc ném lại lỗi để dễ debug
                Console.WriteLine($"Lỗi đọc cấu hình email: {ex.Message}");
                // Gán giá trị mặc định rỗng để tránh lỗi NullReference, nhưng gửi mail sẽ thất bại
                smtpServer = ""; smtpPort = 0; smtpUser = ""; smtpPass = ""; fromEmail = ""; fromName = "Khách sạn";
            }
        }

        // Hàm gửi email chung
        private bool SendEmail(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(smtpServer)) return false; // Không gửi nếu cấu hình lỗi

            try
            {
                using (SmtpClient client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.EnableSsl = true; // Hầu hết SMTP server hiện đại yêu cầu SSL/TLS
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                    MailMessage mailMessage = new MailMessage();
                    mailMessage.From = new MailAddress(fromEmail, fromName);
                    mailMessage.To.Add(toEmail);
                    mailMessage.Subject = subject;
                    mailMessage.Body = body;
                    mailMessage.IsBodyHtml = true; // Cho phép dùng thẻ HTML
                    mailMessage.BodyEncoding = Encoding.UTF8;
                    mailMessage.SubjectEncoding = Encoding.UTF8;


                    client.Send(mailMessage);
                    return true; // Gửi thành công
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi chi tiết ở đây
                Console.WriteLine($"Lỗi gửi email tới {toEmail}: {ex.ToString()}");
                return false; // Gửi thất bại
            }
        }

        // Hàm gửi xác nhận đặt phòng
        public bool SendBookingConfirmation(string toEmail, string customerName, string roomName, DateTime checkIn, int nights)
        {
            string subject = $"Xác nhận đặt phòng tại [Tên Khách Sạn]";
            StringBuilder body = new StringBuilder();

            body.AppendLine($"<p>Kính gửi quý khách {customerName},</p>");
            body.AppendLine($"<p>Cảm ơn quý khách đã đặt phòng tại WIT.</p>");
            body.AppendLine("<p>Thông tin đặt phòng của quý khách:</p>");
            body.AppendLine("<ul>");
            body.AppendLine($"<li>Phòng: {roomName}</li>");
            body.AppendLine($"<li>Ngày nhận phòng: {checkIn:dd/MM/yyyy HH:mm}</li>");
            body.AppendLine($"<li>Số đêm: {nights}</li>");
            // Thêm các thông tin khác nếu cần (giá, loại phòng...)
            body.AppendLine("</ul>");
            body.AppendLine("<p>Chúng tôi rất mong được đón tiếp quý khách!</p>");
            body.AppendLine("<p>Trân trọng,<br/>WIT</p>");

            return SendEmail(toEmail, subject, body.ToString());
        }

        // Hàm gửi email hóa đơn
        public bool SendInvoiceEmail(string toEmail, Hoadon hoaDon, Phieuthue phieuThue, List<SudungDichvu> chiTietDV)
        {
            string subject = $"Hóa đơn thanh toán #{hoaDon.MaHoaDon} tại [Tên Khách Sạn]";
            StringBuilder body = new StringBuilder();

            body.AppendLine($"<p>Kính gửi quý khách {phieuThue.MaKhNavigation.HoTen},</p>");
            body.AppendLine($"<p>Cảm ơn quý khách đã sử dụng dịch vụ tại WIT.</p>");
            body.AppendLine($"<p>Đây là chi tiết hóa đơn #{hoaDon.MaHoaDon} của quý khách:</p>");
            body.AppendLine("<hr/>");
            body.AppendLine($"<p><b>Thông tin chung:</b></p>");
            body.AppendLine($"<ul>");
            body.AppendLine($"<li>Số hóa đơn: {hoaDon.MaHoaDon}</li>");
            body.AppendLine($"<li>Ngày lập: {hoaDon.NgayLapHd:dd/MM/yyyy HH:mm}</li>");
            body.AppendLine($"<li>Phòng: {phieuThue.MaPhong}</li>");
            body.AppendLine($"<li>Check-in: {phieuThue.NgayCheckIn:dd/MM/yyyy HH:mm}</li>");
            body.AppendLine($"<li>Check-out: {phieuThue.NgayCheckOutThucTe:dd/MM/yyyy HH:mm}</li>");
            body.AppendLine($"</ul>");

            body.AppendLine($"<p><b>Chi tiết thanh toán:</b></p>");
            body.AppendLine("<table border='1' cellpadding='5' style='border-collapse:collapse; width:100%;'>");
            body.AppendLine("<tr><th>Nội dung</th><th>Đơn giá</th><th>Số lượng</th><th>Thành tiền</th></tr>");
            // Tiền phòng
            body.AppendLine($"<tr><td>Tiền phòng ({phieuThue.SoNgayThue} đêm)</td><td align='right'>{phieuThue.MaPhongNavigation.MaLoaiPhongNavigation.DonGia:N0}</td><td align='center'>{phieuThue.SoNgayThue}</td><td align='right'>{hoaDon.TongTienPhong:N0}</td></tr>");
            // Dịch vụ
            if (chiTietDV.Any())
            {
                foreach (var dv in chiTietDV)
                {
                    body.AppendLine($"<tr><td>{dv.MaDvNavigation.TenDv}</td><td align='right'>{dv.MaDvNavigation.DonGia:N0}</td><td align='center'>{dv.SoLuong}</td><td align='right'>{dv.ThanhTien:N0}</td></tr>");
                }
            }
            // Tổng cộng
            body.AppendLine($"<tr><td colspan='3' align='right'><b>Tổng tiền dịch vụ:</b></td><td align='right'><b>{hoaDon.TongTienDichVu:N0}</b></td></tr>");
            body.AppendLine($"<tr><td colspan='3' align='right'><b>Giảm giá:</b></td><td align='right'><b>{hoaDon.GiamGia:N0}</b></td></tr>");
            body.AppendLine($"<tr><td colspan='3' align='right'><b>TỔNG THANH TOÁN:</b></td><td align='right'><b>{hoaDon.TongThanhToan:N0} VND</b></td></tr>");
            body.AppendLine("</table>");
            body.AppendLine($"<p>Phương thức thanh toán: {hoaDon.PhuongThucThanhToan}</p>");
            body.AppendLine("<hr/>");
            body.AppendLine("<p>Cảm ơn quý khách và hẹn gặp lại!</p>");
            body.AppendLine("<p>Trân trọng,<br/>WIT</p>");


            return SendEmail(toEmail, subject, body.ToString());
        }
    }
}