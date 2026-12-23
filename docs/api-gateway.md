# API Gateway - Ride Booking System

## 1. Giới thiệu

API Gateway là thành phần trung gian tiếp nhận các yêu cầu từ Frontend và chuyển tiếp đến các Microservices phù hợp.

API Gateway được xây dựng bằng ASP.NET Core Web API.

## 2. Chức năng chính

- Tiếp nhận HTTP requests từ Frontend.
- Định tuyến yêu cầu đến các dịch vụ nghiệp vụ.
- Giao tiếp với các Microservices thông qua gRPC.
- Tổng hợp và trả kết quả về Frontend.
- Xử lý các lỗi phát sinh trong quá trình giao tiếp.

## 3. Cơ chế hoạt động

1. Khách hàng gửi yêu cầu từ giao diện Frontend.
2. API Gateway tiếp nhận yêu cầu thông qua REST API.
3. Gateway xác định dịch vụ cần xử lý.
4. Gateway gửi yêu cầu đến dịch vụ tương ứng thông qua gRPC.
5. Dịch vụ xử lý và trả kết quả.
6. API Gateway trả phản hồi HTTP về Frontend.

## 4. Công nghệ sử dụng

- C#
- ASP.NET Core Web API
- REST API
- gRPC Client
- JWT Authentication (dự kiến)

## 5. Nguyên tắc thiết kế

- Frontend không giao tiếp trực tiếp với các Microservices.
- Gateway không truy cập trực tiếp database của các dịch vụ.
- Các yêu cầu được chuyển đến đúng dịch vụ phụ trách.
- Có xử lý lỗi khi dịch vụ không phản hồi.

## 6. Trạng thái

API Gateway đang ở giai đoạn thiết kế và chuẩn bị triển khai.