# Booking Service - Ride Booking System

## 1. Giới thiệu

Booking Service là dịch vụ quản lý hoạt động đặt chuyến xe trong hệ thống Ride Booking System.

Đây là thành phần xử lý nghiệp vụ chính liên quan đến quá trình đặt và thực hiện chuyến đi.

## 2. Chức năng chính

- Tiếp nhận yêu cầu đặt chuyến.
- Kiểm tra thông tin khách hàng.
- Kiểm tra khả năng sẵn sàng của tài xế và phương tiện.
- Quản lý thông tin chuyến đi.
- Cập nhật trạng thái đặt chuyến.
- Lưu trữ lịch sử đặt chuyến.

## 3. Các trạng thái chuyến đi

| Trạng thái | Ý nghĩa |
|---|---|
| Pending | Chờ tài xế tiếp nhận |
| Accepted | Tài xế đã nhận chuyến |
| InProgress | Chuyến đi đang thực hiện |
| Completed | Chuyến đi hoàn thành |
| Cancelled | Chuyến đi đã bị hủy |

## 4. Dữ liệu quản lý

Booking Service quản lý bảng Bookings với các thông tin dự kiến:

- BookingId
- CustomerId
- DriverId
- VehicleId
- PickupLocation
- Destination
- BookingTime
- Price
- Status

## 5. Quy trình đặt chuyến

1. Khách hàng gửi yêu cầu đặt chuyến.
2. Booking Service tiếp nhận yêu cầu.
3. Kiểm tra thông tin khách hàng thông qua User Service.
4. Kiểm tra tài xế và phương tiện thông qua Vehicle Service.
5. Lưu thông tin đặt chuyến vào Booking Database.
6. Cập nhật trạng thái chuyến đi trong quá trình thực hiện.

## 6. Công nghệ sử dụng

- C#
- ASP.NET Core
- gRPC
- Entity Framework Core
- SQL Server

## 7. Giao tiếp với dịch vụ khác

- Giao tiếp với User Service để xác thực thông tin khách hàng.
- Giao tiếp với Vehicle Service để kiểm tra tài xế và phương tiện.
- Nhận yêu cầu từ API Gateway.

## 8. Trạng thái

Booking Service đang ở giai đoạn thiết kế nghiệp vụ và chuẩn bị triển khai.