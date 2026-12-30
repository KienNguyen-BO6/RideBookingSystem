# Ride Booking System
# Nguyễn Trung Kiên - DTC245340003

## 1. Giới thiệu

Ride Booking System là hệ thống đặt chuyến xe trực tuyến, được xây dựng phục vụ môn học **Lập trình ứng dụng phân tán**.

Hệ thống cho phép khách hàng đặt chuyến xe, tài xế tiếp nhận và thực hiện chuyến, quản trị viên quản lý phương tiện, tài xế và hoạt động đặt xe.

## 2. Công nghệ sử dụng

- C#
- ASP.NET Core
- .NET 10
- Microservices Architecture
- REST API
- gRPC
- SQL Server
- Entity Framework Core
- HTML, CSS, JavaScript
- Bootstrap
- Git và GitHub

## 3. Kiến trúc hệ thống

Hệ thống được tổ chức theo kiến trúc Microservices, gồm các thành phần:

- **API Gateway:** Tiếp nhận và định tuyến yêu cầu từ Frontend.
- **User Service:** Quản lý tài khoản và thông tin người dùng.
- **Vehicle Service:** Quản lý phương tiện và thông tin tài xế.
- **Booking Service:** Quản lý yêu cầu đặt xe và trạng thái chuyến đi.
- **Frontend:** Giao diện dành cho khách hàng, tài xế và quản trị viên.

Các dịch vụ nghiệp vụ được triển khai độc lập và giao tiếp với nhau thông qua gRPC.

Frontend giao tiếp với API Gateway bằng REST API.

## 4. Cấu trúc dự án

```text
RideBookingSystem/
├── src/
│   ├── API-Gateway/
│   ├── Services/
│   │   ├── UserService/
│   │   ├── VehicleService/
│   │   └── BookingService/
│   └── Frontend/
├── docs/
├── tests/
├── .github/
├── .gitignore
├── .editorconfig
└── README.md
```

## 5. Yêu cầu môi trường

- Windows 10/11
- .NET 10 SDK
- SQL Server
- Visual Studio Code
- Git
- Postman

## 6. Cài đặt dự án

### Clone repository

```bash
git clone https://github.com/KienNguyen-BO6/RideBookingSystem.git
```

### Di chuyển vào thư mục dự án

```bash
cd RideBookingSystem
```

### Khôi phục thư viện

```bash
dotnet restore
```

### Biên dịch dự án

```bash
dotnet build
```

## 7. Thành viên

- Thành viên 1: [Tên thành viên]
- Thành viên 2: [Tên thành viên]

## 8. Môn học

Lập trình ứng dụng phân tán

## 9. Trạng thái dự án

Giai đoạn khởi tạo cấu trúc dự án và chuẩn bị môi trường phát triển.