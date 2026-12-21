# Hướng dẫn cài đặt Ride Booking System

## 1. Giới thiệu

Tài liệu này hướng dẫn chuẩn bị môi trường và các bước khởi tạo dự án Ride Booking System trên Windows.

## 2. Yêu cầu hệ thống

Cần chuẩn bị các công cụ sau:

| Công cụ | Mục đích |
|---|---|
| Windows 10/11 | Hệ điều hành |
| .NET 10 SDK | Phát triển ứng dụng C# |
| SQL Server | Quản lý cơ sở dữ liệu |
| Visual Studio Code | Viết và chỉnh sửa mã nguồn |
| Git | Quản lý phiên bản |
| Postman | Kiểm tra API |

## 3. Kiểm tra môi trường

Mở PowerShell hoặc Terminal trong VS Code và chạy các lệnh:

### Kiểm tra .NET SDK

```powershell
dotnet --version
```

### Kiểm tra Git

```powershell
git --version
```

Nếu các lệnh trả về phiên bản tương ứng, công cụ đã được cài đặt và có thể sử dụng từ Terminal.

## 4. Tải mã nguồn dự án

Clone repository từ GitHub:

```powershell
git clone https://github.com/KienNguyen-BO6/RideBookingSystem.git
```

Di chuyển vào thư mục dự án:

```powershell
cd RideBookingSystem
```

Mở dự án bằng Visual Studio Code:

```powershell
code .
```

## 5. Khôi phục thư viện

Chạy lệnh sau tại thư mục gốc của dự án:

```powershell
dotnet restore
```

Lệnh này giúp khôi phục các package được khai báo trong các project .NET.

## 6. Biên dịch dự án

Sử dụng lệnh:

```powershell
dotnet build
```

Lệnh này kiểm tra và biên dịch các project trong solution.

## 7. Kiểm tra dự án

Có thể sử dụng lệnh sau để chạy các bài kiểm thử:

```powershell
dotnet test
```

## 8. Kiểm tra Git

Kiểm tra trạng thái thay đổi:

```powershell
git status
```

Lấy cập nhật mới nhất từ repository:

```powershell
git pull
```

## 9. Lưu ý

- Cần cài đặt .NET SDK tương thích với Target Framework của solution.
- Cần cấu hình SQL Server trước khi chạy các chức năng sử dụng cơ sở dữ liệu.
- Các dịch vụ có thể được khởi chạy độc lập trong quá trình phát triển.
- Cấu hình cổng và chuỗi kết nối sẽ được bổ sung khi triển khai các Service.
- Không đưa mật khẩu hoặc thông tin kết nối nhạy cảm lên GitHub.

## 10. Trạng thái

Tài liệu hướng dẫn dành cho giai đoạn chuẩn bị môi trường và khởi tạo dự án. Các bước chạy chi tiết sẽ được cập nhật khi hệ thống hoàn thiện.