# Phân tích tích hợp Zalo OneSMS API (v3.0.8)

> Tài liệu này được tổng hợp và chuẩn hoá từ **OneSMS_API_Zalo_v3.0.8_vn** do CONEK Telecom cung cấp, phục vụ cho mục đích **phân tích – thiết kế – triển khai – test tích hợp** trong các hệ thống như HIS, ERP, CRM.

---

## 1. Tổng quan

### 1.1 Mục đích

* Cho phép hệ thống đối tác gửi **tin nhắn Zalo OA / ZNS** thông qua **OneSMS Gateway**
* Hỗ trợ **fallback SMS** khi Zalo gửi thất bại
* Cung cấp **Webhook** và **API tra cứu** để nhận trạng thái thực tế

### 1.2 Kiến trúc tổng thể

```
Hệ thống nội bộ (HIS / ERP)
        |
        | REST API (JSON)
        v
 OneSMS Gateway (CONEK)
        |
        |--> Zalo OA / ZNS
        |--> SMS fallback (tuỳ cấu hình)
        |
        v
   Webhook callback (trạng thái)
```

---

## 2. Thông tin kỹ thuật chung

| Thuộc tính | Giá trị             |
| ---------- | ------------------- |
| Giao thức  | HTTPS               |
| Định dạng  | JSON                |
| Method     | POST                |
| Encoding   | UTF-8               |
| Auth       | username / password |

---

## 3. Danh sách API

| STT | API                 | Mục đích                 |
| --- | ------------------- | ------------------------ |
| 1   | SendSMSZalo         | Gửi tin Zalo             |
| 2   | GetOaZalo           | Lấy danh sách OA         |
| 3   | GetTemplateZaloByOa | Lấy template theo OA     |
| 4   | ReceiveMessageZalo  | Tra cứu trạng thái       |
| 5   | Webhook             | Nhận callback trạng thái |

---

## 4. API Gửi tin Zalo – SendSMSZalo

### 4.1 Endpoint

```
POST https://zaloapi.conek.vn/SendSMSZalo
```

### 4.2 Request Header

```
Content-Type: application/json
```

### 4.3 Request Body

```json
{
  "id": "UUID",
  "username": "string",
  "password": "string",
  "brandname": "ONESMS",
  "phone": "0987654321",
  "template_id": "353934",
  "template_data": {
    "tenkh": "Nguyen Van A",
    "makh": "KH001",
    "diachi": "Ha Noi",
    "sdt": "0987654321",
    "sotien": "500000"
  },
  "type_send": 2,
  "resend_sms": 1,
  "message_sms": "Fallback SMS",
  "brandname_sms": "ONESMS",
  "unicode": 1
}
```

### 4.4 Response Example

```json
{
  "phone": "0987654321",
  "code": "0",
  "message": "Success"
}
```

### 4.5 Mã trả về (code)

| Code | Ý nghĩa                               |
| ---- | ------------------------------------- |
| 0    | Thành công                            |
| 1    | Lỗi hệ thống                          |
| 2    | Dữ liệu đầu vào không hợp lệ          |
| 3    | Sai username/password                 |
| 4    | Tài khoản chưa kích hoạt              |
| 5    | SĐT không hợp lệ                      |
| 7    | Không đủ quota                        |
| 8    | Brandname hoặc template chưa khai báo |
| 9    | Template_data không khớp template     |
| 14   | type_send không hợp lệ                |

### 4.6 Yêu cầu & lưu ý

* `id` phải **duy nhất** cho mỗi request
* `template_data` phải truyền **đủ & đúng tên param**
* Nếu `resend_sms = 1` → SMS sẽ bị tính phí khi Zalo lỗi

### 4.1 Endpoint

```
POST https://zaloapi.conek.vn/SendSMSZalo
```

### 4.2 Request Header

```
Content-Type: application/json
```

### 4.3 Request Body

| Tham số       | Bắt buộc        | Mô tả                           |
| ------------- | --------------- | ------------------------------- |
| id            | ❌ (khuyến nghị) | ID request duy nhất (UUID)      |
| username      | ✅               | Tài khoản OneSMS                |
| password      | ✅               | Mật khẩu                        |
| brandname     | ✅               | Tên OA                          |
| phone         | ✅               | Số điện thoại                   |
| template_id   | ✅               | ID template Zalo                |
| template_data | ✅               | Dữ liệu map template            |
| type_send     | ❌               | 1: Follower, 2: ZNS, 3: Kết hợp |
| resend_sms    | ✅               | 0: Không, 1: Có                 |
| message_sms   | ❌               | Nội dung SMS fallback           |
| brandname_sms | ❌               | Brand SMS                       |
| unicode       | ❌               | SMS unicode                     |

### 4.4 Lưu ý quan trọng

* `template_data` **phải khớp 100%** template đã đăng ký
* `id` dùng để:

  * Nhận webhook
  * Tra cứu trạng thái
* Mỗi request **id phải duy nhất**

---

## 5. API Lấy danh sách OA – GetOaZalo

### 5.1 Endpoint

```
POST https://zaloapi.conek.vn/GetOaZalo
```

### 5.2 Request Header

```
Content-Type: application/json
```

### 5.3 Request Body

```json
{
  "username": "string",
  "password": "string"
}
```

### 5.4 Response Example

```json
{
  "code": "0",
  "message": "Success",
  "data": [
    { "id": 3981, "name": "OA Name" }
  ]
}
```

### 5.5 Lưu ý

* Danh sách OA phụ thuộc phân quyền tài khoản

### 5.1 Endpoint

```
POST https://zaloapi.conek.vn/GetOaZalo
```

### 5.2 Request Body

```json
{
  "username": "...",
  "password": "..."
}
```

### 5.3 Response

```json
{
  "code": "0",
  "message": "Success",
  "data": [
    { "id": 3981, "name": "OA Name" }
  ]
}
```

---

## 6. API Lấy template – GetTemplateZaloByOa

### 6.1 Endpoint

```
POST https://zaloapi.conek.vn/GetTemplateZaloByOa
```

### 6.2 Request Header

```
Content-Type: application/json
```

### 6.3 Request Body

```json
{
  "username": "string",
  "password": "string",
  "oaid": 3981
}
```

### 6.4 Response Example

```json
{
  "code": "0",
  "message": "Success",
  "data": [
    {
      "template_id": 353934,
      "content": "XÁC NHẬN ĐƠN HÀNG [tenkh]",
      "param": "[tenkh],[makh]",
      "listParams": [
        { "name": "tenkh", "require": true },
        { "name": "makh", "require": true }
      ]
    }
  ]
}
```

### 6.5 Lưu ý

* Dùng `listParams` để validate dữ liệu trước khi gửi

### 6.1 Endpoint

```
POST https://zaloapi.conek.vn/GetTemplateZaloByOa
```

### 6.2 Ý nghĩa

* Lấy danh sách template được duyệt
* Trả về **schema param** để validate dữ liệu

### 6.3 Ứng dụng thực tế

* Sinh form động UI
* Validate dữ liệu trước khi gửi

---

## 7. API Tra cứu trạng thái – ReceiveMessageZalo

### 7.1 Endpoint

```
POST https://zaloapi.conek.vn/ReceiveMessageZalo
```

### 7.2 Request Header

```
Content-Type: application/json
```

### 7.3 Request Body

```json
{
  "username": "string",
  "password": "string",
  "referentid": "UUID"
}
```

### 7.4 Response Example

```json
{
  "errcode": "0",
  "message": "Success",
  "referentid": "UUID",
  "status": {
    "dlvr_status": "1",
    "receive_result": "Success"
  }
}
```

### 7.5 Ghi chú

* Trường `dlvr_status` dùng chung bảng mã tại **Mục 9 – Bảng mã dlvr_status tổng hợp**

### 7.1 Endpoint

```
POST https://zaloapi.conek.vn/ReceiveMessageZalo
```

### 7.2 Điều kiện

* Bắt buộc truyền `id` khi gửi tin
* Dùng khi **không nhận được webhook sau ≥ 2 giờ**

---

## 8. Webhook trạng thái

### 8.1 Endpoint (do đối tác cung cấp)

```
POST https://your-domain/api/webhook/onesms/zalo
```

### 8.2 Request Header

```
Content-Type: application/json
```

### 8.3 Request Body Example

```json
{
  "referentid": "UUID",
  "result": {
    "dlvr_status": 1,
    "message": "The message was delivered to the user's phone"
  }
}
```

### 8.4 Ghi chú

* Trường `dlvr_status` dùng chung bảng mã tại **Mục 9 – Bảng mã dlvr_status tổng hợp**
* Webhook có thể gọi **nhiều lần** → xử lý idempotent
* Không trả lỗi HTTP (luôn 200 OK)

### 8.1 Mô tả

* OneSMS chủ động gọi về URL đối tác
* Trả kết quả gửi thực tế

### 8.2 Payload

```json
{
  "referentid": "UUID",
  "result": {
    "dlvr_status": 1,
    "message": "Delivered"
  }
}
```

### 8.3 Mapping trạng thái

| dlvr_status | Ý nghĩa    | Gợi ý trạng thái |
| ----------- | ---------- | ---------------- |
| 1           | Thành công | DELIVERED        |
| 0           | Chưa gửi   | PENDING          |
| <0          | Lỗi        | FAILED           |

---

## 9. Bảng mã dlvr_status tổng hợp

> Áp dụng chung cho **Webhook** và **API ReceiveMessageZalo**

| dlvr_status | Nhóm    | Ý nghĩa                              | Gợi ý xử lý      |
| ----------- | ------- | ------------------------------------ | ---------------- |
| 1           | SUCCESS | Gửi thành công xuống máy người dùng  | DELIVERED        |
| 0           | PENDING | Zalo chưa gửi được                   | Theo dõi / retry |
| 2           | ERROR   | Không tìm thấy referentid            | FAILED           |
| 3           | ERROR   | Gửi lặp                              | IGNORE           |
| -100        | ERROR   | Lỗi không xác định                   | FAILED           |
| -101        | ERROR   | Ứng dụng ZNS không hợp lệ            | FAILED           |
| -102        | ERROR   | Ứng dụng ZNS không tồn tại           | FAILED           |
| -108        | ERROR   | Số điện thoại không hợp lệ           | FAILED           |
| -109        | ERROR   | Template không hợp lệ                | FAILED           |
| -110        | ERROR   | Phiên bản Zalo không hỗ trợ          | FAILED           |
| -111        | ERROR   | Lỗi template                         | FAILED           |
| -112        | ERROR   | Thiếu dữ liệu template               | FAILED           |
| -114        | ERROR   | Người dùng không hoạt động / từ chối | FAILED           |
| -120        | ERROR   | OA không có quyền gửi tin            | FAILED           |
| -124        | ERROR   | Lỗi gửi tin                          | FAILED           |
| -131        | ERROR   | Template chưa được duyệt             | FAILED           |
| -133        | ERROR   | Không được gửi ban đêm               | FAILED           |
| -139        | ERROR   | Người dùng từ chối nhận tin          | FAILED           |
| -144        | ERROR   | Hết hạn mức ngày                     | FAILED           |
| -146        | ERROR   | Template bị vô hiệu                  | FAILED           |
| -147        | ERROR   | Template hết hạn mức ngày            | FAILED           |

---

## 10. Thiết kế lưu trữ khuyến nghị

```sql
SMS_LOG
--------
ID (UUID)
PHONE
TEMPLATE_ID
STATUS
ERROR_CODE
ERROR_MESSAGE
SEND_TIME
CALLBACK_TIME
```

---

## 10. Best Practices

* Luôn dùng UUID cho `id`
* Xử lý webhook **idempotent**
* Không throw exception khi nhận webhook
* Log raw request để audit
* Có job đối soát bằng ReceiveMessageZalo

---

## 11. Kết luận

Zalo OneSMS API phù hợp cho:

* Thông báo CSKH
* OTP, nhắc lịch
* Tích hợp hệ thống quy mô lớn (HIS, ERP)

Tuy nhiên cần:

* Validate chặt template
* Quản lý trạng thái async
* Thiết kế retry & reconciliation

---

**Tài liệu phục vụ phân tích & thiết kế kỹ thuật – không dùng thay thế tài liệu chính thức của CONEK**
