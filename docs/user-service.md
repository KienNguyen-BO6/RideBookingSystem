# User Service - Ride Booking System

## 1. Giới thiệu

User Service là dịch vụ quản lý tài khoản và thông tin người dùng trong hệ thống Ride Booking System.

Dịch vụ được xây dựng theo kiến trúc Microservices và có cơ sở dữ liệu riêng.

## 2. Chức năng chính

- Đăng ký tài khoản khách hàng.
- Quản lý thông tin cá nhân.
- Xác thực tài khoản người dùng.
- Quản lý vai trò người dùng.
- Cung cấp thông tin người dùng cho các dịch vụ khác.

## 3. Các vai trò người dùng

| Vai trò | Mô tả |
|---|---|
| Customer | Người đặt chuyến xe |
| Driver | Người thực hiện chuyến xe |
| Admin | Người quản trị hệ thống |

## 4. Dữ liệu quản lý

User Service quản lý bảng Users với các thông tin dự kiến:

- UserId
- FullName
- Email
- PasswordHash
- Phone
- Role
- CreatedAt

## 5. Công nghệ sử dụng

- C#
- ASP.NET Core
- gRPC
- Entity Framework Core
- SQL Server

## 6. Giao tiếp với dịch vụ khác

User Service cung cấp thông tin người dùng cho các dịch vụ khác thông qua gRPC.

Các dịch vụ khác không được truy cập trực tiếp vào User Database.

## 7. Trạng thái

User Service đang ở giai đoạn thiết kế chức năng và chuẩn bị triển khai.