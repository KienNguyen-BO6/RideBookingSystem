# Vehicle Service - Ride Booking System

## 1. Giới thiệu

Vehicle Service chịu trách nhiệm quản lý thông tin tài xế và phương tiện trong hệ thống Ride Booking System.

Dịch vụ hoạt động độc lập và sử dụng cơ sở dữ liệu riêng.

## 2. Chức năng chính

- Quản lý thông tin tài xế.
- Quản lý thông tin phương tiện.
- Quản lý loại phương tiện.
- Cập nhật trạng thái hoạt động của tài xế.
- Kiểm tra khả năng sẵn sàng của phương tiện.
- Cung cấp thông tin phương tiện cho Booking Service.

## 3. Dữ liệu quản lý

### Bảng Drivers

- DriverId
- UserId
- LicenseNumber
- IsAvailable

### Bảng Vehicles

- VehicleId
- DriverId
- LicensePlate
- VehicleType
- Model
- Status

## 4. Công nghệ sử dụng

- C#
- ASP.NET Core
- gRPC
- Entity Framework Core
- SQL Server

## 5. Giao tiếp với dịch vụ khác

Vehicle Service cung cấp thông tin tài xế và phương tiện thông qua gRPC.

Booking Service có thể gửi yêu cầu kiểm tra trạng thái phương tiện và khả năng nhận chuyến.

## 6. Nguyên tắc thiết kế

- Quản lý dữ liệu phương tiện tập trung tại Vehicle Service.
- Không cho phép dịch vụ khác truy cập trực tiếp Vehicle Database.
- Kiểm tra trạng thái phương tiện trước khi phân công chuyến.
- Đảm bảo trạng thái sẵn sàng của tài xế được cập nhật phù hợp.

## 7. Trạng thái

