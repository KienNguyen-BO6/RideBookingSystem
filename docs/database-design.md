# Thiết kế cơ sở dữ liệu Ride Booking System

## 1. Tổng quan

Ride Booking System sử dụng SQL Server để lưu trữ dữ liệu.

Theo kiến trúc Microservices, hệ thống chia cơ sở dữ liệu thành 3 phần độc lập:

- User Database: Quản lý tài khoản và thông tin người dùng.
- Vehicle Database: Quản lý tài xế và phương tiện.
- Booking Database: Quản lý thông tin đặt chuyến và lịch sử chuyến đi.

Mỗi Service chịu trách nhiệm quản lý dữ liệu của riêng mình. Các Service không truy cập trực tiếp cơ sở dữ liệu của nhau.

## 2. User Database

Cơ sở dữ liệu này phục vụ User Service.

### Bảng Users

| Trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| UserId | int | Khóa chính |
| FullName | nvarchar(100) | Họ và tên |
| Email | nvarchar(150) | Email đăng nhập |
| PasswordHash | nvarchar(255) | Mật khẩu đã mã hóa |
| Phone | nvarchar(20) | Số điện thoại |
| Role | nvarchar(20) | Vai trò: Customer, Driver, Admin |
| CreatedAt | datetime2 | Ngày tạo tài khoản |

**Khóa và ràng buộc:**
- UserId là khóa chính.
- Email là duy nhất.

## 3. Vehicle Database

Cơ sở dữ liệu này phục vụ Vehicle Service.

### Bảng Drivers

| Trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| DriverId | int | Khóa chính |
| UserId | int | ID người dùng từ User Service |
| LicenseNumber | nvarchar(50) | Số giấy phép lái xe |
| IsAvailable | bit | Trạng thái sẵn sàng nhận chuyến |

### Bảng Vehicles

| Trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| VehicleId | int | Khóa chính |
| DriverId | int | Tài xế sở hữu hoặc sử dụng xe |
| LicensePlate | nvarchar(20) | Biển số xe |
| VehicleType | nvarchar(50) | Loại phương tiện |
| Model | nvarchar(100) | Tên hoặc mẫu xe |
| Status | nvarchar(20) | Trạng thái phương tiện |

**Khóa và ràng buộc:**
- DriverId là khóa chính của bảng Drivers.
- VehicleId là khóa chính của bảng Vehicles.
- Vehicles.DriverId là khóa ngoại tham chiếu Drivers.DriverId.
- UserId là ID tham chiếu đến User Service, không tạo khóa ngoại liên cơ sở dữ liệu.

## 4. Booking Database

Cơ sở dữ liệu này phục vụ Booking Service.

### Bảng Bookings

| Trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| BookingId | int | Khóa chính |
| CustomerId | int | ID khách hàng từ User Service |
| DriverId | int, nullable | ID tài xế từ Vehicle Service |
| VehicleId | int, nullable | ID phương tiện từ Vehicle Service |
| PickupLocation | nvarchar(255) | Địa điểm đón |
| Destination | nvarchar(255) | Địa điểm đến |
| BookingTime | datetime2 | Thời gian đặt chuyến |
| Price | decimal(18,2) | Giá chuyến đi |
| Status | nvarchar(30) | Trạng thái chuyến đi |

**Các trạng thái dự kiến:**
- Pending: Chờ tiếp nhận.
- Accepted: Đã được tài xế nhận.
- InProgress: Đang thực hiện.
- Completed: Đã hoàn thành.
- Cancelled: Đã hủy.

**Khóa và ràng buộc:**
- BookingId là khóa chính.
- CustomerId tham chiếu đến User Service.
- DriverId và VehicleId tham chiếu đến Vehicle Service.
- Các ID tham chiếu dịch vụ khác không tạo khóa ngoại trực tiếp.

## 5. Quan hệ giữa các bảng

### Trong User Database

- Một người dùng có một UserId duy nhất.
- Email không được trùng lặp.

### Trong Vehicle Database

- Một tài xế có thể quản lý một hoặc nhiều phương tiện theo thiết kế.
- Mỗi phương tiện thuộc về một tài xế.

### Trong Booking Database

- Một khách hàng có thể tạo nhiều lượt đặt chuyến.
- Một tài xế có thể thực hiện nhiều chuyến theo thời gian.
- Một phương tiện có thể được sử dụng cho nhiều chuyến khác nhau theo thời gian.

## 6. Nguyên tắc thiết kế dữ liệu

1. Mỗi Microservice quản lý cơ sở dữ liệu riêng.
2. Sử dụng khóa chính để xác định duy nhất từng bản ghi.
3. Sử dụng khóa ngoại đối với các quan hệ nằm trong cùng cơ sở dữ liệu.
4. Không tạo khóa ngoại trực tiếp giữa các cơ sở dữ liệu của các Service.
5. Các ID tham chiếu giữa Service được kiểm tra thông qua giao tiếp gRPC.
6. Email người dùng và biển số xe cần được kiểm tra tính duy nhất.
7. Các trường thời gian sử dụng kiểu datetime2; giá tiền sử dụng decimal(18,2).

## 7. Trạng thái thiết kế

Tài liệu này mô tả thiết kế cơ sở dữ liệu dự kiến cho giai đoạn khởi tạo dự án. Cấu trúc bảng và các trường dữ liệu có thể được điều chỉnh trong quá trình triển khai thực tế.