# Phân Tích Chi Tiết: Tích Hợp Zalo SMS API - Design Specification

⚠️ **PHIÊN BẢN v2.0** (Updated per ZALO_SMS_INTEGRATION v2.0.md)
- ✅ Hai MODE: MODE 1 (đơn giản) & MODE 2 (nâng cao)
- ✅ code=0 ≠ thành công: chỉ là request hợp lệ
- ✅ dlvr_status là nguồn sự thật duy nhất
- ✅ Fallback SMS CHỈ kích hoạt cho {0, -100, -124}
- ✅ ReceiveMessageZalo: chỉ poll sau >= 2 giờ

## Mục Lục
1. [Tổng Quan](#tổng-quan)
2. [Nguyên Tắc Thiết Kế](#nguyên-tắc-thiết-kế)
3. [Kiến Trúc Tích Hợp](#kiến-trúc-tích-hợp)
4. [Chi Tiết Zalo SMS API](#chi-tiết-zalo-sms-api)
5. [Thiết Kế Zalo Library](#thiết-kế-zalo-library)
6. [Configuration & Setup](#configuration--setup)
7. [Error Handling & Fallback](#error-handling--fallback)
8. [Testing Strategy](#testing-strategy)
9. [Monitoring & Metrics](#monitoring--metrics)
10. [Rollback Plan](#rollback-plan)
11. [Best Practices](#best-practices)

> **Implementation Details:** See [ZALO_SMS_IMPLEMENTATION.md](ZALO_SMS_IMPLEMENTATION.md) for code changes, configuration examples, database setup, webhook implementation, and unit test project structure.

---

## Tổng Quan

### Mục Tiêu Tích Hợp

Thêm kênh **Zalo SMS Notification** như một lựa chọn bổ sung cạnh SMS Gateway hiện tại:
- ✅ **Không** thay đổi logic SMS hiện tại
- ✅ Tạo **thư viện Zalo** độc lập hoàn toàn
- ✅ Hỗ trợ **hai MODE**: MODE 1 (đơn giản) và MODE 2 (có đối soát)
- ✅ Giữ **backward compatibility** với hệ thống cũ
- ✅ Cho phép **enable/disable** Zalo qua configuration

### Hai MODE Tích Hợp (v2.0)

**MODE 1 – Đơn Giản (Mặc Định)**
- `code = 0` → cập nhật trạng thái **SENT_SUCCESS**
- Không chờ webhook hoặc polling
- Phù hợp khi: không yêu cầu đối soát chi tiết

**MODE 2 – Nâng Cao (Có Đối Soát)**
- `code = 0` → trạng thái **SENT** (chưa có kết quả thực)
- Chờ `dlvr_status` từ **Webhook** hoặc **Polling ReceiveMessageZalo**
- `dlvr_status = 1` → **DELIVERED** (thành công thực)
- Phù hợp khi: cần đối soát chính xác, audit được

### Tại Sao Zalo SMS?

**Zalo SMS API** (via CONEK OneSMS) là dịch vụ gửi tin nhắn thông qua nền tảng Zalo:
- ✅ Delivery rate cao (~95%)
- ✅ Độ trễ thấp (2-3 giây)
- ✅ Tương tác 2 chiều nếu cần
- ✅ Có thể mở rộng support Rich Messages
- ✅ Giá cạnh tranh với SMS thông thường

**Nhưng:**
- ❌ Chỉ gửi được cho Zalo users (~40-50%)
- ❌ Cần template đã duyệt trước
- ❌ API complexity cao hơn SMS

---

## Nguyên Tắc Thiết Kế

### 1. Preserve SMS Logic - Không Thay Đổi

```
✅ Giữ nguyên:
  ├─ SmsSubclinicalResultNotifyThreadSender.Run() logic cũ
  ├─ ApiConsumerStore.SmsConsumer (SMS Gateway hiện tại)
  ├─ PrepareDataProcessor xử lý data
  ├─ UpdateDataProcessor update DB
  └─ Tất cả error handling SMS cũ

❌ Không động chạm:
  ├─ MERCHANT_CODE, SECURITY_CODE cũ
  ├─ Existing SMS templates
  ├─ Database schema SMS hiện tại
  └─ Grouping logic SMS hiện tại
```

### 2. Zalo Là Tùy Chọn Bổ Sung (Optional)

```
Mô hình HYBRID nhưng Zalo là OPTIONAL:
  
  IF ZALO_ENABLE = false
    → Hệ thống chạy như cũ (chỉ SMS)
    → Tất cả requests SMS như bình thường
  
  IF ZALO_ENABLE = true
    → Thử gửi Zalo trước (nếu có phone number)
    → Nếu Zalo success → OK, ghi log phương thức
    → Nếu Zalo fail → Fallback sang SMS tự động
    → SMS vẫn đảm bảo 100% coverage
```

### 3. Thư Viện Zalo Độc Lập (Separated Library)

```
ZaloSmsLibrary (thư viện mới, standalone)
  │
  ├─ ZaloApiConsumer (API caller)
  │   ├─ SendMessage(phone, templateId, templateData)
  │   ├─ CheckStatus(referentId)
  │   └─ GetTemplateList(oaId)
  │
  ├─ ZaloPhoneValidator (phone validation)
  │   ├─ NormalizePhoneNumber(phone)
  │   └─ ValidatePhoneFormat(phone)
  │
  ├─ ZaloResponseHandler (response mapping)
  │   ├─ MapErrorCode(code)
  │   └─ MapDlvrStatus(status)
  │
  └─ ZaloWebhookReceiver (callback handler)
      ├─ ProcessCallback(payload)
      └─ HandleIdempotency(referentId)
```

### 4. Fallback Strategy (v2.0)

```
Fallback SMS (Zalo built-in, resend_sms=1):

Kích hoạt KHI:
  ├─ resend_sms = 1
  └─ dlvr_status ∈ {0, -100, -124}

Không Kích Hoạt KHI:
  ├─ Template error (-109, -131, -146)
  ├─ User rejection (-139)
  ├─ Quota exhausted (-144)
  └─ Other permanent failures

Chú ý: Zalo xử lý fallback SMS tự động
       (Caller KHÔNG cần fallback sang SMS system cũ)
       (Caller CHỈ cần set resend_sms=1 + message_sms)
       (Zalo sẽ tự động gửi SMS nếu dlvr_status retry-able)
```

### 5. Zero Breaking Changes

```
✅ Compatibility Matrix:
  
  Old Code                          | New Code Behavior
  ────────────────────────────────────────────────────
  ZALO_ENABLE config không có      | Default = false → SMS only
  PrepareDataProcessor logic        | 100% giữ nguyên
  UpdateDataProcessor logic         | 100% giữ nguyên
  Run() method hiện tại             | Chỉ thêm 1 if-block cho Zalo
  Error handling SMS                | Giữ nguyên
  Database columns SMS              | 100% giữ nguyên
```

---

## Kiến Trúc Tích Hợp

### Mô Hình Hiện Tại (SMS Only - Không Thay Đổi)
```
SmsSubclinicalResultNotifyThreadSender
    │
    ├─► PrepareDataProcessor (data enrichment)
    │
    └─► SendNotification(data, format, type)
            │
            └─► ApiConsumerStore.SmsConsumer
                    │
                    └─► SMS Gateway (3rd party)
                            │
                            └─► Bệnh nhân (SMS)
```

### Mô Hình Mới (SMS + Zalo Optional)
```
SmsSubclinicalResultNotifyThreadSender (KHÔNG THAY ĐỔI)
    │
    ├─► PrepareDataProcessor (KHÔNG THAY ĐỔI)
    │
    └─► SendNotification(data, format, type)
            │
            ├─ IF ZALO_ENABLE = true
            │   ├─► ZaloSmsLibrary.ZaloApiConsumer
            │   │       │
            │   │       └─► Zalo API (CONEK)
            │   │
            │   └─ IF Zalo fail OR no phone
            │       ├─► (Fallback)
            │
            ├─► ApiConsumerStore.SmsConsumer (SMS LOGIC CŨ)
            │       │
            │       └─► SMS Gateway (3rd party)
            │               │
            │               └─► Bệnh nhân (SMS)
            │
            └─► UpdateDataProcessor.Run(successList)
                    │
                    └─► HIS_SERVICE_REQ.IS_INFORM_RESULT_BY_SMS = 1
```

### Key Differences

| Aspect | Hiện Tại | Mới |
|--------|----------|-----|
| **SMS Logic** | ✅ Giữ nguyên | ✅ 100% không thay đổi |
| **Zalo** | ❌ Không có | ✅ Optional library |
| **Fallback** | ❌ N/A | ✅ Zalo fail → SMS |
| **ZALO_ENABLE** | ❌ N/A | ✅ true/false flag |
| **Breaking Changes** | N/A | ❌ Zero breaking changes |
| **Backward Compatible** | ✅ Yes | ✅ Yes |

---

## Chi Tiết Zalo SMS API (OneSMS v3.0.8)

### 1. API Endpoints Chính

| STT | API | Mục đích | Endpoint |
|-----|-----|---------|----------|
| 1 | **SendSMSZalo** | Gửi tin Zalo/ZNS | POST /SendSMSZalo |
| 2 | **GetOaZalo** | Lấy danh sách OA | POST /GetOaZalo |
| 3 | **GetTemplateZaloByOa** | Lấy template theo OA | POST /GetTemplateZaloByOa |
| 4 | **ReceiveMessageZalo** | Tra cứu trạng thái | POST /ReceiveMessageZalo |
| 5 | **Webhook** | Nhận callback trạng thái | Custom URL |

**Base URL:** `https://zaloapi.conek.vn`

### 2. API Gửi Tin Zalo – SendSMSZalo

#### 2.1 Endpoint
```
POST https://zaloapi.conek.vn/SendSMSZalo
Content-Type: application/json
```

#### 2.2 Request Body (Chi Tiết)

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "username": "your_conek_username",
  "password": "your_conek_password",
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
  "message_sms": "Fallback SMS message",
  "brandname_sms": "ONESMS",
  "unicode": 1
}
```

#### 2.3 Request Parameters

| Tham số | Bắt buộc | Kiểu | Mô tả |
|---------|---------|------|-------|
| id | ❌ (khuyến nghị) | string (UUID) | ID request duy nhất, dùng cho webhook & tra cứu |
| username | ✅ | string | Tài khoản OneSMS |
| password | ✅ | string | Mật khẩu |
| brandname | ✅ | string | Tên OA (Official Account) đã duyệt |
| phone | ✅ | string | Số điện thoại bệnh nhân (0987654321 hoặc 84987654321) |
| template_id | ✅ | string | ID template Zalo đã duyệt |
| template_data | ✅ | object | Dữ liệu khớp template (phải đủ & đúng tên param) |
| type_send | ❌ | int | 1=Follower, 2=ZNS, 3=Kết hợp (mặc định 2) |
| resend_sms | ✅ | int | 0=Không, 1=Có fallback SMS khi Zalo fail |
| message_sms | ❌ | string | Nội dung SMS fallback (bắt buộc nếu resend_sms=1) |
| brandname_sms | ❌ | string | Brandname SMS fallback |
| unicode | ❌ | int | 0=Non-unicode, 1=Unicode (mặc định 1) |

#### 2.4 Response

```json
{
  "phone": "0987654321",
  "code": "0",
  "message": "Success"
}
```

⚠️ **QUAN TRỌNG (v2.0):** `code = "0"` **KHÔNG đồng nghĩa tin nhắn gửi thành công!**
- **Trong MODE 1**: `code = "0"` → cập nhật SENT_SUCCESS (coi là thành công)
- **Trong MODE 2**: `code = "0"` → chỉ nghĩa request hợp lệ → trạng thái SENT (chờ dlvr_status)
- Trạng thái gửi **thực tế** chỉ lấy từ `dlvr_status` (xem Webhook/ReceiveMessageZalo)
- Phải đợi webhook hoặc poll ReceiveMessageZalo để biết kết quả thực

#### 2.5 Response Format (Tất cả trường hợp)

```json
{
  "phone": "84xxxxxxxx",
  "code": "0",
  "message": "Success"
}
```

**Các mã code khác (request error):**
```json
{
  "phone": "0987654321",
  "code": "8",
  "message": "Brandname or template not declared"
}
```

#### 2.6 Mã Lỗi (code)

| Code | Ý nghĩa | Giải pháp |
|------|---------|----------|
| 0 | ✅ Thành công | - |
| 1 | ❌ Lỗi hệ thống | Retry hoặc liên hệ Conek |
| 2 | ❌ Dữ liệu đầu vào không hợp lệ | Kiểm tra format request |
| 3 | ❌ Sai username/password | Xác minh credentials |
| 4 | ❌ Tài khoản chưa kích hoạt | Kiểm tra account status |
| 5 | ❌ SĐT không hợp lệ | Kiểm tra format phone |
| 7 | ❌ Không đủ quota | Nạp tiền hoặc upgrade |
| 8 | ❌ Brandname/template chưa khai báo | Kiểm tra template_id & brandname |
| 9 | ❌ Template_data không khớp template | Validate param theo listParams |
| 14 | ❌ type_send không hợp lệ | Chỉ dùng 1, 2, hoặc 3 |

#### 2.7 Lưu Ý Quan Trọng

- ✅ `id` phải **duy nhất** mỗi request (dùng UUID v4)
- ✅ `template_data` phải **khớp 100%** schema template đã đăng ký
- ✅ `phone` có thể là `0987654321` hoặc `84987654321`
- ✅ Nếu `resend_sms=1`, SMS sẽ bị tính phí riêng khi Zalo fail
- ✅ Webhook sẽ gửi kết quả sau khi Zalo xử lý (không phải ngay lập tức)

### 3. API Lấy Danh Sách Template – GetTemplateZaloByOa

#### 3.1 Endpoint
```
POST https://zaloapi.conek.vn/GetTemplateZaloByOa
Content-Type: application/json
```

#### 3.2 Request Body
```json
{
  "username": "your_conek_username",
  "password": "your_conek_password",
  "oaid": 3981
}
```

#### 3.3 Response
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

#### 3.4 Sử Dụng
- Lấy danh sách template được duyệt
- Dùng `listParams` để **validate dữ liệu** trước gửi
- Confirm tên param phải match chính xác

### 4. API Tra Cứu Trạng Thái – ReceiveMessageZalo

#### 4.1 Endpoint
```
POST https://zaloapi.conek.vn/ReceiveMessageZalo
Content-Type: application/json
```

#### 4.2 Request Body
```json
{
  "username": "your_conek_username",
  "password": "your_conek_password",
  "referentid": "550e8400-e29b-41d4-a716-446655440000"
}
```

#### 4.3 Response
```json
{
  "errcode": "0",
  "message": "Success",
  "referentid": "550e8400-e29b-41d4-a716-446655440000",
  "status": {
    "dlvr_status": "1",
    "receive_result": "Success"
  }
}
```

#### 4.4 Khi Dùng (v2.0 - MODE 2 Polling)

- ⚠️ **Chỉ gọi ReceiveMessageZalo sau >= 2 giờ** kể từ lúc gửi
- Lý do: Zalo cần thời gian để xác định trạng thái gửi
- Dùng `id` từ request gốc làm `referentid`
- Kiểm tra `dlvr_status` theo bảng mã
- Phù hợp cho: Không nhận webhook, đối soát định kỳ

### 5. Webhook – Nhận Callback Trạng Thái

#### 5.1 Endpoint (do đối tác cung cấp)
```
POST https://your-domain/api/webhook/onesms/zalo
Content-Type: application/json
```

#### 5.2 Payload Example
```json
{
  "referentid": "550e8400-e29b-41d4-a716-446655440000",
  "result": {
    "dlvr_status": 1,
    "message": "The message was delivered to the user's phone"
  }
}
```

#### 5.3 Bảng Mã dlvr_status

| dlvr_status | Nhóm | Ý nghĩa | Xử lý | Fallback SMS |
|-------------|------|---------|-------|--------------|
| 1 | ✅ SUCCESS | Gửi thành công xuống máy | DELIVERED | ❌ Không cần |
| 0 | ⏳ RETRY | Zalo chưa gửi được | RETRY_ELIGIBLE | ✅ Có (auto) |
| -100 | ⏳ RETRY | Lỗi không xác định | RETRY_ELIGIBLE | ✅ Có (auto) |
| -124 | ⏳ RETRY | Lỗi gửi tin | RETRY_ELIGIBLE | ✅ Có (auto) |
| -109 | ❌ FAIL | Template không hợp lệ | FAILED | ❌ Không |
| -131 | ❌ FAIL | Template chưa được duyệt | FAILED | ❌ Không |
| -133 | ❌ FAIL | Không được gửi ban đêm | FAILED | ❌ Không |
| -139 | ❌ FAIL | Người dùng từ chối nhận tin | FAILED | ❌ Không |
| -144 | ❌ FAIL | Hết quota | FAILED | ❌ Không |
| -146 | ❌ FAIL | Template bị vô hiệu | FAILED | ❌ Không |

⚠️ **v2.0 - Fallback SMS Rules (CRITICAL)**
- ✅ Fallback SMS **CHỈ** kích hoạt khi: `resend_sms = 1` AND `dlvr_status ∈ {0, -100, -124}`
- ❌ **Không fallback** khi: template error, user rejected, quota exhausted
- ✅ Fallback SMS được Zalo xử lý **tự động** (không phải caller xử lý)

#### 5.4 Lưu Ý
- ✅ Webhook có thể gọi **nhiều lần** → xử lý **idempotent**
- ✅ Luôn trả **HTTP 200 OK** (không throw error)
- ✅ Log raw webhook request để audit
- ✅ Có job đối soát bằng ReceiveMessageZalo nếu cần

### 5.5 State Machine (v2.0 - Bắt Buộc)

```
CREATED (request submitted)
   ↓ (SendSMSZalo call)
   
SENT (code=0 received, chưa biết kết quả thực)
   ↓ (webhook HOẶC polling >= 2h)
   
DELIVERED (dlvr_status=1) ✅
   → Success, không cần xử lý thêm
   
   HOẶC
   
RETRY_ELIGIBLE (dlvr_status ∈ {0,-100,-124})
   → Zalo sẽ tự động gửi SMS fallback (resend_sms=1)
   
   HOẶC
   
FAILED (dlvr_status ∈ {-109,-131,-133,-139,-144,-146,...})
   → Không retry, không fallback SMS
   → Cần xử lý nghiệp vụ (inform user, etc.)
```

**Ý nghĩa nghiệp vụ:**
- ✅ DELIVERED = Thành công 100%
- 🔄 RETRY_ELIGIBLE = Đang retry (Zalo SMS fallback)
- ❌ FAILED = Không thể gửi được

### 6. Authentication

**Loại:** Basic Authentication (Username + Password)

**Phương Thức:**
- Credentials được gửi trực tiếp trong **Request Body** của mỗi API call
- Không cần token endpoint
- Không cần refresh token

**Lấy Credentials:**
```
1. Đăng nhập https://conek.vn
2. Account Settings → API Credentials
3. Lấy Username & Password
4. Lưu trữ an toàn (encrypted) trong Web.config

⚠️ Bảo mật:
   - Không log username/password
   - Sử dụng HTTPS only
   - Có thể tạo API user riêng (nếu Conek hỗ trợ)
```

### 7. Rate Limiting

```
Standard:    10,000 requests/hour (≈2.7 req/sec)
Premium:     100,000 requests/hour (≈27 req/sec)

Conek không yêu cầu header rate limit tracking
```

---

## Thiết Kế MOS.Integration.ZaloSms Library

### Cấu Trúc Thư Viện

```
MOS.Integration.ZaloSms (New NuGet Package / Class Library)
│
├─ Core/
│   ├─ IZaloSmsService.cs (Interface)
│   ├─ ZaloSmsService.cs (Main implementation)
│   └─ ZaloSmsOptions.cs (Configuration options)
│
├─ ApiClient/
│   ├─ IZaloApiClient.cs
│   ├─ ZaloApiClient.cs (HTTP client)
│   └─ ZaloApiSettings.cs
│
├─ Phone/
│   ├─ IPhoneValidator.cs
│   └─ PhoneValidator.cs
│
├─ Models/
│   ├─ Requests/
│   │   ├─ SendMessageRequest.cs
│   │   ├─ CheckStatusRequest.cs
│   │   └─ GetTemplatesRequest.cs
│   │
│   ├─ Responses/
│   │   ├─ SendMessageResponse.cs
│   │   ├─ StatusResponse.cs
│   │   ├─ GetTemplatesResponse.cs
│   │   └─ ZaloTemplate.cs
│   │
│   ├─ Webhooks/
│   │   ├─ ZaloWebhookPayload.cs
│   │   └─ DeliveryResult.cs
│   │
│   └─ Enums/
│       ├─ DeliveryStatus.cs
│       ├─ MessageType.cs
│       └─ ErrorCode.cs
│
├─ Handlers/
│   ├─ IResponseHandler.cs
│   ├─ ResponseHandler.cs (Error & status mapping)
│   ├─ IWebhookHandler.cs
│   └─ WebhookHandler.cs (Webhook processing)
│
├─ Logging/
│   ├─ IZaloLogger.cs
│   └─ ZaloLogger.cs (Adapter cho logging)
│
├─ Exceptions/
│   ├─ ZaloSmsException.cs
│   └─ ZaloConfigException.cs
│
└─ Extensions/
    └─ ServiceCollectionExtensions.cs (DI setup)


MOS.Integration.ZaloSms.Tests (Unit Test Project - xUnit)
│
├─ Unit/
│   ├─ ApiClient/
│   │   ├─ ZaloApiClientTests.cs
│   │   └─ PhoneValidatorTests.cs
│   │
│   ├─ Core/
│   │   └─ ZaloSmsServiceTests.cs
│   │
│   ├─ Handlers/
│   │   ├─ ResponseHandlerTests.cs
│   │   └─ WebhookHandlerTests.cs
│   │
│   └─ Models/
│       └─ PayloadTests.cs
│
├─ Integration/
│   ├─ ZaloApiIntegrationTests.cs (Mock API)
│   └─ WebhookIntegrationTests.cs
│
├─ Fixtures/
│   ├─ ZaloApiClientFixture.cs
│   ├─ MockHttpMessageHandler.cs
│   └─ TestDataBuilder.cs
│
└─ appsettings.json
```

### Architecture - Hoàn Toàn Độc Lập

```
┌─────────────────────────────────────────┐
│   MOS.MANAGER.HisServiceReq (Existing)  │
│   SmsSubclinicalResultNotifyThread      │
│                                         │
│   SendNotification()                    │
│   ├─ Call IZaloSmsService              │ ← Chỉ gọi interface
│   │   └─ if success → Done             │
│   │   └─ if fail → Zalo xử lý fallback │
│   └─ No SMS logic tại đây              │
└─────────────────────────────────────────┘
                   │
                   │ (Dependency Injection)
                   ↓
┌─────────────────────────────────────────────────┐
│   MOS.Integration.ZaloSms (New, Independent)    │
│                                                 │
│   ┌─ IZaloSmsService                           │
│   │  ├─ SendMessage(request) → response        │
│   │  ├─ CheckStatus(referentId) → status       │
│   │  └─ GetTemplates() → list                  │
│   │                                             │
│   ├─ IZaloApiClient                            │
│   │  └─ Call Zalo OneSMS API                   │
│   │                                             │
│   ├─ IPhoneValidator                           │
│   │  └─ Validate & normalize phone             │
│   │                                             │
│   └─ IWebhookHandler                           │
│      └─ Process Zalo webhook callbacks         │
│                                                 │
│   ❌ NO dependency to SMS logic                 │
│   ✅ Built-in fallback (resend_sms=1)          │
│   ✅ Configuration-driven                      │
└─────────────────────────────────────────────────┘
                   │
                   ↓
         CONEK OneSMS API v3.0.8
         (Zalo with SMS fallback)
```

### Library Design Principles

```
1. ✅ COMPLETELY INDEPENDENT
   ├─ Zero dependency to existing SMS logic
   ├─ No reference to SmsSubclinicalResultNotifyThread
   ├─ Pure Zalo SMS implementation
   └─ Can be used in ANY project

2. ✅ SINGLE RESPONSIBILITY
   ├─ Only handles Zalo SMS operations
   ├─ Leverages Zalo's built-in SMS fallback
   ├─ No business logic from HIS
   └─ No database access (caller's responsibility)

3. ✅ DEPENDENCY INJECTION FIRST
   ├─ All services injected via IServiceCollection
   ├─ IZaloSmsService main interface
   ├─ IZaloApiClient for HTTP calls
   ├─ IPhoneValidator for phone processing
   ├─ IWebhookHandler for callbacks
   └─ Easy to mock for testing

4. ✅ EXCEPTION-SAFE & RESILIENT
   ├─ Custom exceptions (ZaloSmsException)
   ├─ No unhandled exceptions
   ├─ Graceful error handling
   ├─ Detailed error information
   └─ Suitable for logging/monitoring

5. ✅ LEVERAGES ZALO BUILT-IN FALLBACK
   ├─ resend_sms=1 (always enabled)
   ├─ message_sms auto-populated
   ├─ Caller provides SMS content
   ├─ Zalo handles fallback automatically
   └─ No need for caller to implement fallback

6. ✅ TESTABLE
   ├─ All dependencies are interfaces
   ├─ Mock-friendly design
   ├─ Comprehensive unit tests
   ├─ xUnit + Moq
   └─ >80% code coverage
```

### Main Interface: IZaloSmsService

```csharp
namespace MOS.Integration.ZaloSms.Core
{
    /// <summary>
    /// Main service for sending Zalo SMS via CONEK OneSMS API
    /// Built-in fallback to SMS when Zalo fails
    /// .NET 4.5+ / C# 5.0+
    /// </summary>
    public interface IZaloSmsService
    {
        /// <summary>
        /// Send Zalo message with optional SMS fallback
        /// .NET 4.5 / C# 5.0 Compatible
        /// </summary>
        Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request);
        
        /// <summary>
        /// Check delivery status of a message
        /// </summary>
        Task<StatusResponse> CheckStatusAsync(string referentId);
        
        /// <summary>
        /// Get list of approved templates
        /// </summary>
        Task<GetTemplatesResponse> GetTemplatesAsync(string oaId);
    }
}
```

### Key Classes

#### 1. SendMessageRequest (Request Model)
```csharp
public class SendMessageRequest
{
    /// <summary>Unique request ID (UUID v4, auto-generated)</summary>
    public string Id { get; set; }
    
    /// <summary>Phone number: 0987654321 or 84987654321</summary>
    public string PhoneNumber { get; set; }
    
    /// <summary>Template ID approved at Conek</summary>
    public string TemplateId { get; set; }
    
    /// <summary>Template parameters {name: value}</summary>
    public Dictionary<string, string> TemplateData { get; set; }
    
    /// <summary>SMS content if Zalo fails (optional)</summary>
    public string FallbackSmsContent { get; set; }
    
    /// <summary>Message type: ZNS (default) or Follower</summary>
    public MessageType MessageType { get; set; } = MessageType.ZNS;
    
    /// <summary>Use Unicode for Vietnamese text (default: true)</summary>
    public bool UseUnicode { get; set; } = true;
    
    /// <summary>Timeout in seconds (default: 30)</summary>
    public int TimeoutSeconds { get; set; } = 30;
}
```

#### 2. SendMessageResponse (Response Model)
```csharp
public class SendMessageResponse
{
    /// <summary>Request ID for tracking</summary>
    public string Id { get; set; }
    
    /// <summary>True if Zalo accepted the message</summary>
    public bool Success { get; set; }
    
    /// <summary>Zalo error code (0 = success)</summary>
    public string ErrorCode { get; set; }
    
    /// <summary>Human-readable error message</summary>
    public string ErrorMessage { get; set; }
    
    /// <summary>Which channel was used: ZALO or ZALO_SMS_FALLBACK</summary>
    public string ChannelUsed { get; set; }
    
    /// <summary>Timestamp of sending</summary>
    public DateTime SentTime { get; set; }
}
```

#### 3. ZaloSmsService (Main Implementation)
```csharp
public class ZaloSmsService : IZaloSmsService
{
    private readonly IZaloApiClient _apiClient;
    private readonly IPhoneValidator _phoneValidator;
    private readonly IResponseHandler _responseHandler;
    private readonly IZaloLogger _logger;
    
    public ZaloSmsService(
        IZaloApiClient apiClient,
        IPhoneValidator phoneValidator,
        IResponseHandler responseHandler,
        IZaloLogger logger)
    {
        _apiClient = apiClient;
        _phoneValidator = phoneValidator;
        _responseHandler = responseHandler;
        _logger = logger;
    }
    
    public async Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request)
    {
        try
        {
            // Validate input
            if (request == null)
                throw new ZaloSmsException("Request cannot be null");
                
            if (!_phoneValidator.ValidateFormat(request.PhoneNumber))
                throw new ZaloSmsException("Invalid phone format");
            
            // Normalize phone
            request.PhoneNumber = _phoneValidator.NormalizePhoneNumber(request.PhoneNumber);
            
            // Generate request ID if not provided
            if (string.IsNullOrEmpty(request.Id))
                request.Id = Guid.NewGuid().ToString();
            
            _logger.LogInfo(string.Format(
                "Sending Zalo message: RequestID={0}, Phone={1}, Template={2}",
                request.Id, request.PhoneNumber, request.TemplateId));
            
            // Call Zalo API
            var apiResponse = await _apiClient.SendMessageAsync(request);
            
            // Map response
            var response = _responseHandler.MapSendResponse(apiResponse);
            response.Id = request.Id;
            response.SentTime = DateTime.Now;
            
            _logger.LogInfo(string.Format(
                "Zalo response: RequestID={0}, Success={1}, ErrorCode={2}",
                request.Id, response.Success, response.ErrorCode));
            
            return response;
        }
        catch (ZaloSmsException ex)
        {
            _logger.LogError(string.Format("ZaloSms error: {0}", ex.Message), ex);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(string.Format("Unexpected error in SendMessageAsync: {0}", ex.Message), ex);
            throw new ZaloSmsException("Failed to send message", ex);
        }
    }
    
    public async Task<StatusResponse> CheckStatusAsync(string referentId)
    {
        // Implementation
    }
    
    public async Task<GetTemplatesResponse> GetTemplatesAsync(string oaId)
    {
        // Implementation
    }
}
```

#### 4. DI Setup Extension
```csharp
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register MOS.Integration.ZaloSms services
    /// Usage: services.AddZaloSmsService(new ZaloSmsOptions { ... });
    /// </summary>
    public static IServiceCollection AddZaloSmsService(
        this IServiceCollection services,
        ZaloSmsOptions options)
    {
        if (options == null)
            throw new ArgumentNullException(nameof(options));
        
        services.AddSingleton(options);
        services.AddSingleton<IPhoneValidator, PhoneValidator>();
        services.AddSingleton<IResponseHandler, ResponseHandler>();
        services.AddSingleton<IZaloLogger, ZaloLogger>();
        services.AddHttpClient<IZaloApiClient, ZaloApiClient>();
        services.AddScoped<IZaloSmsService, ZaloSmsService>();
        services.AddScoped<IWebhookHandler, WebhookHandler>();
        
        return services;
    }
}
```

---

## Configuration & Setup

### Requirements Checklist

```
□ Setup Conek Account
  ├─ Đăng ký tại https://conek.vn
  ├─ Tạo Official Account (Zalo Business)
  ├─ Lấy API credentials (Username/Password)
  └─ Get template ID sau khi duyệt

□ Database Preparation
  ├─ Add columns cho notification tracking (optional)
  ├─ Create webhook log table (optional)
  └─ Create indices

□ Configuration Files
  ├─ Update Web.config với Zalo settings
  ├─ Encrypt credentials
  └─ Set ZALO_ENABLE flag

□ Deployment Preparation
  ├─ Setup webhook URL tại Conek
  ├─ Configure monitoring alerts
  ├─ Prepare rollback script
  └─ Document configuration
```

### Configuration Parameters

See [ZALO_SMS_IMPLEMENTATION.md](ZALO_SMS_IMPLEMENTATION.md#configuration) for code examples and setup instructions.

### 1. Web.config / appsettings.json

```xml
<configuration>
  <appSettings>
    <!-- SMS Gateway (existing) -->
    <add key="MERCHANT_CODE" value="your_merchant_code" />
    <add key="SECURITY_CODE" value="your_security_code" />
    
    <!-- NEW: Zalo API (Conek OneSMS) -->
    <add key="ZALO_API_BASE_URL" value="https://zaloapi.conek.vn" />
    <add key="CONEK_USERNAME" value="your_conek_username" />
    <add key="CONEK_PASSWORD" value="your_conek_password" />
    <add key="ZALO_BRANDNAME" value="ONESMS" /> <!-- Official Account name -->
    <add key="ZALO_TEMPLATE_ID" value="353934" /> <!-- Template ID được duyệt -->
    
    <!-- Zalo settings -->
    <add key="ZALO_ENABLE" value="true" />
    <add key="ZALO_PRIORITY" value="true" /> <!-- true: try Zalo first, false: SMS first -->
  </appSettings>
</configuration>
```

### 2. Database Schema Changes

### ✅ Không Cần Thay Đổi Database

**Sử dụng các trường có sẵn từ HIS_SERVICE_REQ:**

| Trường | Mục đích | Loại |
|--------|----------|------|
| `SERVICE_REQ_CODE` | referentId trong Zalo API | VARCHAR(50) |
| `TDL_PATIENT_PHONE` | Số điện thoại bệnh nhân | VARCHAR(20) |
| `IS_INFORM_RESULT_BY_SMS` | Cập nhật = 1 khi gửi thành công | BIT |

**Lý do:** Thiết kế được tối ưu - reuse existing schema, chỉ thay đổi hành vi gửi (SMS vs Zalo) qua cấu hình.

### 3. Mode Selection - Cấu Hình Duy Nhất

**Chuyển đổi giữa MODE 1 và MODE 2 phụ thuộc vào 1 key cấu hình:**

```xml
<!-- Web.config -->
<appSettings>
  <!-- MODE selection (critical) -->
  <add key="ZALO_MODE" value="1" /> <!-- 1=Simple (default), 2=Advanced (webhook) -->
</appSettings>
```

| Mode | ZALO_MODE | Mô tả | Use Case |
|------|-----------|-------|----------|
| **MODE 1 - Simple** | 1 | Gửi Zalo, code=0 → cập nhật flag, xong | Không cần đối soát chi tiết |
| **MODE 2 - Advanced** | 2 | Gửi Zalo, chờ webhook dlvr_status, cập nhật kết quả | Cần audit/tracking |

### 4. Conek Zalo Account Setup

```
1. Tạo tài khoản tại https://conek.vn
   
2. Đăng ký dịch vụ Zalo SMS
   - Điền thông tin doanh sở
   - Verify số điện thoại/email
   
3. Lấy API Credentials
   - Username: từ Account → API Credentials
   - Password: từ Account → API Credentials
   
4. Lưu vào Web.config (encrypted)
   - CONEK_USERNAME
   - CONEK_PASSWORD
   
5. Setup webhook URL tại Conek (nếu dùng MODE 2)
   - https://your-domain/api/webhook/zalo
```

---

## Error Handling & Fallback (v2.0)

### Chế Độ Hoạt Động

#### MODE 1 – Đơn Giản (Mặc Định) - ZALO_MODE=1

```
Flow:
  1. Lấy data: SERVICE_REQ_CODE, TDL_PATIENT_PHONE (tương tự SMS cũ)
  2. Gửi Zalo: SendSMSZalo(referentId=SERVICE_REQ_CODE, phone=TDL_PATIENT_PHONE)
  3. code=0?
     ├─ YES → UPDATE HIS_SERVICE_REQ SET IS_INFORM_RESULT_BY_SMS = 1
     └─ NO → Log error
  4. DONE (không chờ webhook)

Tính chất:
  ✅ Không chờ webhook
  ✅ Không gọi polling
  ✅ code=0 = thành công
  ✅ Zalo SMS fallback tự động (resend_sms=1)
  
Thích hợp: Không yêu cầu đối soát chi tiết, cost-effective
```

#### MODE 2 – Nâng Cao (Có Đối Soát) - ZALO_MODE=2

```
Flow:
  1. Lấy data: SERVICE_REQ_CODE, TDL_PATIENT_PHONE
  2. Gửi Zalo: SendSMSZalo(referentId=SERVICE_REQ_CODE, phone=TDL_PATIENT_PHONE)
  3. code=0?
     ├─ YES → UPDATE HIS_SERVICE_REQ SET IS_INFORM_RESULT_BY_SMS = SENT (chưa có kết quả)
     │   └─ Chờ webhook HOẶC polling >= 2h
     │       ├─ dlvr_status=1? → UPDATE = DELIVERED ✅
     │       ├─ dlvr_status ∈ {0,-100,-124}? → UPDATE = RETRY_ELIGIBLE 🔄
     │       │   (Zalo SMS fallback kích hoạt tự động)
     │       └─ dlvr_status other? → UPDATE = FAILED ❌
     └─ NO → Log error

Tính chất:
  ✅ Chờ dlvr_status từ webhook hoặc polling
  ✅ dlvr_status là nguồn sự thật duy nhất
  ✅ Fallback SMS do Zalo xử lý (auto)
  ✅ Ghi log tất cả webhook
  
Thích hợp: Cần audit/tracking chi tiết, regulatory requirement
```

### Zalo Fallback SMS Logic (v2.0)

```csharp
// Zalo built-in fallback (resend_sms=1)
// Tự động kích hoạt trong Zalo backend

public class ZaloFallbackRules
{
    // Kích hoạt (Zalo sẽ tự động gửi SMS)
    private static int[] FALLBACK_ELIGIBLE = { 0, -100, -124 };
    
    // Không kích hoạt (Zalo KHÔNG gửi SMS)
    private static int[] NO_FALLBACK = { -109, -131, -133, -139, -144, -146 };
    
    public static bool ShouldFallbackToSms(int dlvrStatus)
    {
        // Zalo xử lý, không cần caller xử lý
        // Caller chỉ cần set resend_sms=1 + message_sms
        return FALLBACK_ELIGIBLE.Contains(dlvrStatus);
    }
}
```

### Webhook Handling – Log Only (Chỉ Ghi Log)

**⚠️ WEBHOOK CHỈ DÙNG KHI ZALO_MODE=2**

**Webhook endpoint từ Zalo sẽ chỉ ghi thông tin vào file log - KHÔNG update database:**

```csharp
// Webhook callback từ Zalo (MODE 2 only)
// Endpoint: https://your-domain/api/webhook/onesms/zalo
// .NET 4.5 / C# 5.0 Compatible

public class ZaloWebhookHandler
{
    public static void ProcessCallback(ZaloWebhookPayload payload)
    {
        // Webhook chỉ được gọi khi ZALO_MODE = 2
        if (SmsCFG.ZALO_MODE != 2)
        {
            LogSystem.Warn("Webhook called but ZALO_MODE != 2, ignoring");
            return;
        }
        
        var referentId = payload.referentid;
        var dlvrStatus = payload.result.dlvr_status;
        
        // Log thông tin nhận được từ Zalo
        var logMessage = string.Format(
            "Zalo Webhook: referentid={0}, dlvr_status={1}, timestamp={2}",
            referentId,
            dlvrStatus,
            DateTime.Now
        );
        
        LogSystem.Info(logMessage);  // Ghi log file (audit trail)
        
        // ✅ Ghi log thôi, không update DB tại webhook
        // Việc update DB sẽ được xử lý bởi polling job (ReceiveMessageZalo)
        
        // Luôn trả HTTP 200 OK
        return new HttpStatusCode(200);
    }
}

// Log location: Logs/Zalo_Webhook_YYYY-MM-DD.log
// Format: timestamp | referentid | dlvr_status | message
```

**Lý do log-only:**
- Webhook là async, không đồng bộ
- Audit trail để tracking, không phải source of truth
- Update DB sẽ được xử lý bởi polling batch job (chạy định kỳ, ví dụ 2h một lần)
- MODE 1: Cập nhật ngay khi code=0
- MODE 2: Cập nhật thành SENT khi code=0, sau đó polling sẽ update kết quả thực

---

## Các Đầu Việc Cần Thực Hiện

### Sprint 1: Foundation & Library (Week 1-2)

#### Checklist v2.0

**MODE 1 – Mặc Định (Bắt Buộc)**
- [ ] SendSMSZalo trả code=0 → cập nhật SENT_SUCCESS
- [ ] Không chờ webhook
- [ ] Không gọi ReceiveMessageZalo
- [ ] Log đủ request/response

**MODE 2 – Nâng Cao (Optional)**
- [ ] SendSMSZalo trả code=0 → cập nhật SENT
- [ ] Xây dựng Webhook callback service
- [ ] Webhook xử lý idempotent
- [ ] Luôn trả HTTP 200
- [ ] ReceiveMessageZalo chỉ gọi sau >= 2h
- [ ] Fallback SMS: resend_sms=1 + kiểm tra dlvr_status

### Sprint 1: Foundation & Library (Week 1-2)

````

#### Phase 1a: Setup & Design Review
- [ ] **T1.1** Tạo MOS.MANAGER.ZaloSmsLibrary project (C# Class Library)
- [ ] **T1.2** Design review & approval cho Zalo library architecture
- [ ] **T1.3** Setup Conek account & get API credentials
- [ ] **T1.4** Document Zalo API spec locally (từ CONEK)
- [ ] **T1.5** Plan database changes (nếu cần tracking)

#### Phase 1b: Implement ZaloSmsLibrary
- [ ] **T1.6** Implement ZaloPhoneValidator class
  - [ ] NormalizePhoneNumber() method
  - [ ] ValidatePhoneFormat() method
  - [ ] Unit tests cho phone validation
- [ ] **T1.7** Implement ZaloResponseHandler class
  - [ ] MapErrorCode() method (14 error codes)
  - [ ] MapDlvrStatus() method (15+ dlvr_status codes)
  - [ ] Unit tests
- [ ] **T1.8** Implement ZaloApiConsumer class
  - [ ] SendMessage() method (core logic)
  - [ ] CheckStatus() method
  - [ ] GetTemplateList() method
  - [ ] HTTP client wrapper
  - [ ] Exception handling (non-breaking)
  - [ ] Request logging & tracing
  - [ ] Unit tests với mock API

#### Phase 1c: Models & Config
- [ ] **T1.9** Create model classes
  - [ ] ZaloSendRequest
  - [ ] ZaloResponse
  - [ ] ZaloWebhookPayload
  - [ ] ZaloDlvrStatus enum
- [ ] **T1.10** Create config helper
  - [ ] ZaloConfig (read from Web.config)
  - [ ] ZALO_ENABLE flag
  - [ ] CONEK_USERNAME, CONEK_PASSWORD (encrypted)
  - [ ] ZALO_TEMPLATE_ID, ZALO_BRANDNAME

### Sprint 2: Integration with Existing System (Week 3)

#### Phase 2a: Update Core Logic (Minimal Changes)
- [ ] **T2.1** Update SmsSubclinicalResultNotifyThreadSender.cs
  - [ ] Add ZaloSmsLibrary reference
  - [ ] Update SendNotification() method (+35 lines Zalo logic)
  - [ ] Add Zalo fallback logic (SMS guaranteed)
  - [ ] Log method (SMS or Zalo)
  - [ ] Unit tests

- [ ] **T2.2** Update configuration
  - [ ] Add ZALO_ENABLE to Web.config
  - [ ] Add CONEK credentials to Web.config
  - [ ] Add ZALO_TEMPLATE_ID to Web.config
  - [ ] Document config setup

- [ ] **T2.3** Optional: Update SubclinicalResultNotifySmsData
  - [ ] Add NotificationMethod field (optional)
  - [ ] For tracking which channel was used

#### Phase 2b: Webhook Receiver (Optional but Recommended)
- [ ] **T2.4** Implement ZaloWebhookReceiver
  - [ ] Create ZaloWebhookController (ASP.NET Web API)
  - [ ] POST endpoint: /api/webhook/onesms/zalo
  - [ ] Parse webhook payload
  - [ ] Handle idempotency (check if already processed)
  - [ ] Update DB with dlvr_status

- [ ] **T2.5** Database changes for webhook
  - [ ] Add HIS_ZALO_WEBHOOK_LOG table (if needed)
  - [ ] Add idempotency check column
  - [ ] Create indices

#### Phase 2c: Testing & QA
- [ ] **T2.6** Integration testing
  - [ ] Test: Zalo enabled, Zalo success → SMS NOT sent
  - [ ] Test: Zalo enabled, Zalo fail → SMS fallback sent
  - [ ] Test: Zalo disabled → SMS only (like old behavior)
  - [ ] Test: Invalid phone → no crash, logged
  - [ ] Test: Invalid credentials → fallback to SMS
  - [ ] Test: Template data mismatch → fallback to SMS

- [ ] **T2.7** Backward compatibility tests
  - [ ] Old SMS logic 100% preserved
  - [ ] No changes to UpdateDataProcessor behavior
  - [ ] No changes to PrepareDataProcessor behavior
  - [ ] IS_INFORM_RESULT_BY_SMS still updated correctly

### Sprint 3: Testing & Deployment (Week 4)

#### Phase 3a: QA & Performance Testing
- [ ] **T3.1** Load testing
  - [ ] Test 1000+ messages with Zalo
  - [ ] Test fallback under Zalo API timeout
  - [ ] Monitor response time (target: <2 sec per message)

- [ ] **T3.2** Error scenario testing
  - [ ] Conek API down → fallback works
  - [ ] Network timeout → fallback works
  - [ ] Invalid template → fallback works
  - [ ] Rate limit hit → retry & fallback

- [ ] **T3.3** Webhook testing
  - [ ] Test webhook delivery
  - [ ] Test idempotency (send same webhook 3x)
  - [ ] Test dlvr_status mapping
  - [ ] Verify DB updates correctly

#### Phase 3b: Documentation & Training
- [ ] **T3.4** Documentation
  - [ ] API documentation for ZaloSmsLibrary
  - [ ] Configuration guide
  - [ ] Troubleshooting guide
  - [ ] Error codes reference

- [ ] **T3.5** Team training
  - [ ] Walkthrough of new library
  - [ ] How to enable/disable Zalo
  - [ ] Monitoring & alerts
  - [ ] Incident response plan

#### Phase 3c: Deployment Preparation
- [ ] **T3.6** Prepare deployment
  - [ ] Database migration script (if needed)
  - [ ] Configuration for production
  - [ ] Encrypt Conek credentials
  - [ ] Setup monitoring & alerting

- [ ] **T3.7** Rollout plan
  - [ ] Phase 1: Dev environment (internal testing)
  - [ ] Phase 2: Staging (with real API, test phone numbers)
  - [ ] Phase 3: Production (ZALO_ENABLE = false initially)
  - [ ] Phase 4: Enable Zalo in production (gradual, 20% → 50% → 100%)

### Sprint 4: Monitoring & Optimization (Week 5+)

#### Phase 4a: Production Monitoring
- [ ] **T4.1** Setup monitoring
  - [ ] Track Zalo success rate
  - [ ] Track fallback rate
  - [ ] Track error codes distribution
  - [ ] Dashboard with metrics

- [ ] **T4.2** Alerting
  - [ ] Alert: Zalo success rate < 90%
  - [ ] Alert: Fallback rate > 20%
  - [ ] Alert: Webhook processing lag > 5 min
  - [ ] Alert: Conek API unreachable

#### Phase 4b: Optimization
- [ ] **T4.3** Performance tuning
  - [ ] Cache template list
  - [ ] Optimize phone validation
  - [ ] Batch webhook processing

- [ ] **T4.4** Gather feedback
  - [ ] Zalo message content feedback
  - [ ] User engagement metrics
  - [ ] Cost analysis (if needed later)

### Summary of Deliverables

```
Deliverables by Sprint:

Sprint 1 (Week 1-2): ZaloSmsLibrary
  ├─ ZaloPhoneValidator (complete)
  ├─ ZaloResponseHandler (complete)
  ├─ ZaloApiConsumer (complete)
  ├─ Models (complete)
  └─ Unit tests (80%+ coverage)

Sprint 2 (Week 3): Integration
  ├─ SmsSubclinicalResultNotifyThreadSender (updated)
  ├─ Configuration (setup)
  ├─ ZaloWebhookReceiver (optional but recommended)
  ├─ Integration tests
  └─ Backward compatibility verified

Sprint 3 (Week 4): QA & Deployment
  ├─ All tests passing
  ├─ Documentation complete
  ├─ Deployment checklist signed off
  └─ Rollout plan ready

Sprint 4 (Week 5+): Production
  ├─ Monitoring dashboard live
  ├─ Alerting active
  ├─ User feedback collected
  └─ Performance optimized
```
---
## Migration Plan

### Phase 1: Preparation 
```
□ Đăng ký Zalo Business Account
□ Tạo Official Account
□ Lấy API credentials
□ Setup test environment
□ Code review & design
```

### Phase 2: Development 
```
□ Implement MOS.Integration.ZaloSms library
□ Implement unit tests (>90% coverage)
□ Update SmsSubclinicalResultNotifyThreadSender.cs
□ Database migration script
□ Integration testing
```

### Phase 3: Testing 
```
□ Sandbox testing với test account
□ Hybrid mode testing (Zalo + SMS)
□ Error handling testing
□ Load testing
□ Rate limiting testing
```

### Phase 4: Deployment 
```
□ Database migration (production)
□ Deploy code
□ Update configuration
□ Monitor closely (first 24-48 hours)
□ Rollback plan ready
```

### Phase 5: Full Launch 
```
□ Gradual rollout (20% → 50% → 100%)
□ Monitor metrics
□ Gather feedback
□ Optimize
```
---

## Monitoring & Metrics

### Metrics Cần Theo Dõi

```
1. Zalo Metrics:
   - Tổng Zalo message sent/day
   - Zalo success rate (%)
   - Zalo API response time (ms)
   - Zalo error codes distribution
   - Zalo user coverage (%)

2. SMS Metrics:
   - Tổng SMS sent/day
   - SMS success rate (%)
   - SMS fallback rate (%) [from Zalo fail]
   - SMS API response time (ms)

3. Combined Metrics:
   - Tổng notification sent/day
   - Overall success rate (%)
   - Average notification time (ms)
   - Database update latency (ms)
   - Error count & types
```

### Alert Rules

```
⚠️ Alert khi:
- Zalo success rate < 95%
- SMS success rate < 90%
- API response time > 5 seconds
- Error rate > 5%
- Database update failure
- Token refresh failure
```

### Dashboard Example

```
┌─────────────────────────────────────────┐
│ SMS Notification Dashboard              │
├─────────────────────────────────────────┤
│ Today:  123 Zalo | 456 SMS | 579 Total │
│ Success: Zalo 98.4% | SMS 96.7% | 97.2%│
│                                         │
│ Last Hour:                              │
│ ├─ Zalo: 12 sent, 11 success, 1 fail   │
│ ├─ SMS:  23 sent, 22 success, 1 fail   │
│ └─ Avg Response: 1.23s                  │
│                                         │
│ Errors (Last 24h):                      │
│ ├─ Zalo user not found: 5               │
│ ├─ SMS gateway timeout: 2               │
│ └─ DB update failed: 1                  │
└─────────────────────────────────────────┘
```

---

## Rollback Plan

### Nếu Zalo Integration Gặp Vấn Đề

**Immediate Actions (< 1 giờ):**
```
1. Disable Zalo API (ZALO_ENABLE = false)
   → Hệ thống fallback sang SMS

2. Kiểm tra logs:
   - Zalo API error?
   - Token issue?
   - Network issue?

3. Rollback code nếu cần
   - git revert commit hash
   - Redeploy previous version
```

**Data Recovery:**
```
1. Những notification nào gửi thất bại?
   - Query IS_INFORM_RESULT_BY_SMS = 0
   - Re-queue để gửi lại

2. Khôi phục từ backup
   - Nếu database bị corrupt
   - Restore from daily backup

3. Manual notification
   - Gửi SMS thủ công cho những case fail
```

---

## Best Practices

### 1. Error Handling
- ✅ Luôn có fallback (Zalo fail → SMS)
- ✅ Log chi tiết mọi lỗi
- ✅ Retry with exponential backoff
- ✅ Không throw exception, return false instead

### 2. Performance
- ✅ Cache Zalo ID để không lookup mỗi lần
- ✅ Batch API calls nếu có thể
- ✅ Async/await cho I/O operations
- ✅ Monitor response time

### 3. Security
- ✅ Lưu token an toàn (encrypted)
- ✅ Không log sensitive data
- ✅ Validate webhook signature
- ✅ Use HTTPS only

### 4. Maintenance
- ✅ Monitor token expiry
- ✅ Keep API client library updated
- ✅ Regular load testing
- ✅ Documentation up-to-date

---

## Kết Luận

**Zalo SMS API Integration** sẽ:
- ✅ Tăng user engagement (2-way communication)
- ✅ Tiết kiệm chi phí (~13%)
- ✅ Cải thiện delivery rate
- ✅ Thêm flexibility với rich messages
---

**Document Version:** 1.0  
**Last Updated:** Jan 20, 2026  
**Status:** Design Specification Complete  
**Implementation Details:** See [ZALO_SMS_IMPLEMENTATION.md](ZALO_SMS_IMPLEMENTATION.md) for implementation guide
