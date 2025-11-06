using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using System.Net;

namespace GPB_PKDUYKHANG
{
    static class FTPDownloader
    {

        // Hàm lấy kích thước tệp từ FTP server
        static long GetFileSize(string ftpUrl, string username, string password)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
            request.Method = WebRequestMethods.Ftp.GetFileSize;
            request.Credentials = new NetworkCredential(username, password);
            request.UsePassive = true;
            request.UseBinary = true;
            request.EnableSsl = false;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                return response.ContentLength;
            }
        }

        // Hàm tải tệp từ FTP
        static void DownloadFileFromFTP(string ftpUrl, string username, string password, string destinationPath)
        {
            try
            {
                // Tạo URI FTP
                Uri ftpUri = new Uri(ftpUrl);

                // Mở kết nối FTP
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUri);
                request.Method = WebRequestMethods.Ftp.DownloadFile;

                // Cung cấp thông tin đăng nhập
                request.Credentials = new NetworkCredential(username, password);

                // Tùy chọn: Để FTP sử dụng chế độ passive hoặc active
                request.UsePassive = true;
                request.UseBinary = true;

                // Thiết lập việc mã hóa dữ liệu (Tùy chọn: có thể bật hoặc tắt)
                request.EnableSsl = false;

                // Nhận phản hồi từ server
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();

                // Mở stream để đọc dữ liệu từ FTP server
                using (Stream responseStream = response.GetResponseStream())
                {
                    // Tạo stream để lưu dữ liệu xuống đĩa
                    using (FileStream fs = new FileStream(destinationPath, FileMode.Create))
                    {
                        byte[] buffer = new byte[4096]; // Buffer cho dữ liệu đọc vào
                        int bytesRead;

                        // Đọc và ghi dữ liệu từ responseStream vào fs
                        while ((bytesRead = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fs.Write(buffer, 0, bytesRead);
                        }
                    }
                }

                // Hiển thị thông báo khi tải xong
               
                response.Close();
            }
            catch (Exception ex)
            {
                
            }
        }

        // Hàm tải tệp lên FTP
        static void UploadFileToFTP(string ftpUrl, string username, string password, string filePath)
        {
            try
            {
                // Tạo URI FTP
                Uri ftpUri = new Uri(ftpUrl);

                // Tạo FtpWebRequest
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUri);
                request.Method = WebRequestMethods.Ftp.UploadFile;

                // Cung cấp thông tin đăng nhập
                request.Credentials = new NetworkCredential(username, password);
                request.UsePassive = true;
                request.UseBinary = true;
                request.EnableSsl = false;

                // Đọc tệp từ máy tính
                byte[] fileContents = File.ReadAllBytes(filePath);

                // Đặt kích thước dữ liệu tải lên
                request.ContentLength = fileContents.Length;

                // Lấy stream để ghi dữ liệu lên FTP
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileContents, 0, fileContents.Length);
                }

                // Nhận phản hồi từ server
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                {
                    // Hiển thị trạng thái hoàn thành
                    
                }
            }
            catch (Exception ex)
            {
                
            }
        }

    static void DoRun()
    {
        // Đường dẫn FTP và thông tin server
        string ftpUrl = "ftp://example.com/images/sample.jpg"; // Đường dẫn tệp trên FTP server
        string username = "yourUsername"; // Tên người dùng FTP
        string password = "yourPassword"; // Mật khẩu FTP
        string destinationPath = @"C:\path\to\save\downloaded_image.jpg"; // Đường dẫn nơi tệp sẽ được lưu trên máy tính

        // Gọi hàm download
        DownloadFileFromFTP(ftpUrl, username, password, destinationPath);
    }
    }
}
