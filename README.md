
# Ride Booking System

## 1. Giới thiệu

Ride Booking System là hệ thống đặt chuyến xe trực tuyến,
được xây dựng phục vụ môn học Lập trình ứng dụng phân tán.

Hệ thống cho phép khách hàng đặt chuyến xe, tài xế tiếp nhận
và thực hiện chuyến, quản trị viên quản lý phương tiện,
tài xế và hoạt động đặt xe.

## 2. Công nghệ sử dụng

- C#
- ASP.NET Core
- .NET 10 LTS
- Microservices Architecture
- REST API
- gRPC
- SQL Server
- Entity Framework Core
- HTML, CSS, JavaScript
- Bootstrap
- Git và GitHub

## 3. Kiến trúc hệ thống

Hệ thống gồm:

- API Gateway
- User Service
- Vehicle Service
- Booking Service
- Frontend

Các dịch vụ nghiệp vụ được triển khai độc lập
và giao tiếp thông qua gRPC.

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

Clone repository:

```bash
git clone <REPOSITORY_URL>
```

Di chuyển vào thư mục:

```bash
cd RideBookingSystem
```

Khôi phục thư viện:

```bash
dotnet restore
```

Biên dịch:

```bash
dotnet build
```

## 7. Thành viên

- Thành viên 1: [Tên thành viên]
- Thành viên 2: [Tên thành viên]

## 8. Môn học

Lập trình ứng dụng phân tán

## 9. Trạng thái dự án

Giai đoạn khởi tạo cấu trúc dự án.
