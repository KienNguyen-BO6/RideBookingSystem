# Kiến trúc hệ thống Ride Booking System

## 1. Tổng quan

Ride Booking System được thiết kế theo kiến trúc Microservices. Hệ thống chia thành các dịch vụ độc lập, mỗi dịch vụ đảm nhiệm một nhóm chức năng nghiệp vụ riêng.

Frontend giao tiếp với API Gateway thông qua REST API. API Gateway và các dịch vụ nghiệp vụ giao tiếp nội bộ thông qua gRPC.

## 2. Sơ đồ kiến trúc

```mermaid
flowchart TB
    Client["Frontend<br/>HTML, CSS, JavaScript, Bootstrap"]
    Gateway["API Gateway<br/>ASP.NET Core Web API"]

    User["User Service<br/>Quản lý người dùng"]
    Vehicle["Vehicle Service<br/>Quản lý phương tiện và tài xế"]
    Booking["Booking Service<br/>Quản lý đặt chuyến"]

    DB1[("User Database<br/>SQL Server")]
    DB2[("Vehicle Database<br/>SQL Server")]
    DB3[("Booking Database<br/>SQL Server")]

    Client -->|"REST API"| Gateway

    Gateway -->|"gRPC"| User
    Gateway -->|"gRPC"| Vehicle
    Gateway -->|"gRPC"| Booking

    User --> DB1
    Vehicle --> DB2
    Booking --> DB3
```

## 3. Mô tả các thành phần

| Thành phần | Chức năng |
|---|---|
| Frontend | Cung cấp giao diện cho khách hàng, tài xế và quản trị viên. |
| API Gateway | Tiếp nhận yêu cầu từ Frontend và chuyển tiếp đến dịch vụ phù hợp. |
| User Service | Quản lý tài khoản và thông tin người dùng. |
| Vehicle Service | Quản lý phương tiện và thông tin tài xế. |
| Booking Service | Xử lý yêu cầu đặt xe và trạng thái chuyến đi. |
| Databases | Lưu trữ dữ liệu riêng của từng dịch vụ. |

## 4. Cơ chế giao tiếp

- **REST API:** Được sử dụng để giao tiếp giữa Frontend và API Gateway.
- **gRPC:** Được sử dụng cho giao tiếp nội bộ giữa API Gateway và các dịch vụ nghiệp vụ.
- **SQL Server:** Được sử dụng để lưu trữ dữ liệu.
- **Entity Framework Core:** Hỗ trợ thao tác với cơ sở dữ liệu trong các dịch vụ.

## 5. Nguyên tắc thiết kế

1. Mỗi dịch vụ chịu trách nhiệm cho một nhóm chức năng nghiệp vụ riêng.
2. Mỗi dịch vụ quản lý cơ sở dữ liệu riêng.
3. Các dịch vụ không truy cập trực tiếp cơ sở dữ liệu của nhau.
4. Giao tiếp giữa các dịch vụ được thực hiện thông qua API hoặc gRPC theo thiết kế.
5. Có thể phát triển, kiểm thử và triển khai từng dịch vụ độc lập.

## 6. Trạng thái

Đây là sơ đồ kiến trúc dự kiến của dự án trong giai đoạn khởi tạo. Các thành phần sẽ được triển khai và hoàn thiện trong quá trình phát triển.