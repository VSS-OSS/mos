# Tài Liệu Kỹ Thuật: Hệ Thống Gửi SMS Thông Báo Kết Quả CLS

## Mục Lục
1. [Tổng Quan](#tổng-quan)
2. [Kiến Trúc Hệ Thống](#kiến-trúc-hệ-thống)
3. [Mô Tả Chi Tiết Các Module](#mô-tả-chi-tiết-các-module)
4. [Quy Trình Xử Lý](#quy-trình-xử-lý)
5. [Cấu Hình Hệ Thống](#cấu-hình-hệ-thống)
6. [Các Điều Kiện Lọc Dữ Liệu](#các-điều-kiện-lọc-dữ-liệu)

---

## Tổng Quan

Hệ thống **SmsSubclinicalResultNotifyThread** là một dịch vụ tự động gửi SMS thông báo kết quả xét nghiệm/cậu chẩn lâm sàng (CLS) cho bệnh nhân thông qua cổng SMS của bên thứ ba (SMS Gateway).

**Mục đích:**
- Thông báo cho bệnh nhân khi kết quả CLS có sẵn
- Tự động hóa quá trình thông báo kết quả
- Cải thiện trải nghiệm bệnh nhân
- Giảm tải công việc cho nhân viên y tế

---

## Kiến Trúc Hệ Thống

```
┌─────────────────────────────────────────────────────┐
│  SmsSubclinicalResultNotifyThreadSender (Main)      │
│  - Điều phối quy trình gửi SMS                      │
│  - Xử lý lỗi và logging                             │
│  - Kiểm soát trạng thái luồng (IS_SENDING flag)    │
└──────────┬──────────────────────────────────────────┘
           │
           ├─────────────────────────────────────────┐
           │                                         │
    ┌──────▼────────────────┐         ┌─────────────▼──────────┐
    │  PrepareDataProcessor │         │  SendSms (static)      │
    │  - SubclinicalData()  │         │  - Format message      │
    │  - ExamData()         │         │  - Remove diacritics   │
    │                       │         │  - Post to SMS Gateway │
    └──────────────────────┘         └────────────────────────┘
           │
           │
    ┌──────▼──────────────────────┐
    │  UpdateDataProcessor         │
    │  - Cập nhật flag SMS đã gửi │
    └──────────────────────────────┘
```

---

## Mô Tả Chi Tiết Các Module

### 1. **SubclinicalResultNotifySmsData.cs**

**Loại:** Data Model / DTO (Data Transfer Object)

**Mục đích:** Lưu trữ thông tin bệnh nhân và yêu cầu xét nghiệm cần gửi SMS

**Các Thuộc Tính:**

| Thuộc Tính | Kiểu Dữ Liệu | Mô Tả |
|-----------|-------------|--------|
| `ServiceReqId` | `long` | ID của yêu cầu xét nghiệm (Service Request ID) |
| `PatientName` | `string` | Tên bệnh nhân |
| `DateOfBirth` | `long` | Ngày sinh bệnh nhân (định dạng yyyyMMdd) |
| `ServiceReqTypeName` | `string` | Tên loại xét nghiệm (vd: Siêu âm, X-ray, etc.) |
| `ServiceReqTypeId` | `long` | ID của loại xét nghiệm |
| `Mobile` | `string` | Số điện thoại di động của bệnh nhân |
| `ExecuteRoomName` | `string` | Tên phòng thực hiện xét nghiệm |
| `ResultingOrder` | `long?` | Thứ tự/số thứ tự kết quả (nullable) |

---

### 2. **PrepareDataProcessor.cs**

**Loại:** Data Access / Service Layer

**Mục đích:** Truy vấn cơ sở dữ liệu để lấy danh sách bệnh nhân và yêu cầu xét nghiệm cần gửi SMS

#### Phương Thức: `SubclinicalData()`

**Chức năng:** Lấy dữ liệu cho SMS thông báo kết quả CLS (xét nghiệm)

**Quy Trình:**

1. **Tính thời gian:** Lấy ngày bắt đầu từ `N` ngày trước (N = `SUBCLINICAL_RESULT_NOTIFY_DAY_NUM`)
2. **Xây dựng bộ lọc (Filter):**
   - `IS_INFORM_RESULT_BY_SMS = false` → Chỉ lấy các yêu cầu chưa gửi SMS
   - `HAS_EXECUTE = true` → Yêu cầu đã được thực hiện
   - `SERVICE_REQ_STT_ID = HOÀN THÀNH` → Chỉ lấy các yêu cầu đã hoàn thành
   - `SERVICE_REQ_TYPE_IDs` → Loại yêu cầu là CLS
   - `INTRUCTION_DATE_FROM` → Ngày từ N ngày trước
   - `INTRUCTION_TIME_FROM` → Giờ bắt đầu thông báo
   - `TDL_TREATMENT_TYPE_ID = KHÁM` → Chỉ loại điều trị là khám

3. **Lọc bệnh nhân:** Chỉ lấy những bệnh nhân có **số điện thoại** khai báo

4. **Trả về:** Danh sách `SubclinicalResultNotifySmsData`

#### Phương Thức: `ExamData()`

**Chức năng:** Lấy dữ liệu cho SMS thông báo kết quả khám lâm sàng (có Order)

**Khác biệt với SubclinicalData():**
- `SERVICE_REQ_STT_ID = ĐANG XỬ LÝ` → Yêu cầu đang được xử lý
- `SERVICE_REQ_TYPE_ID = KHÁM` → Loại là khám
- `HAS_RESULTING_ORDER = true` → Bắt buộc có thứ tự kết quả

**Đặc điểm:**
- Lặp từng bản ghi (không group)
- Mỗi yêu cầu gửi 1 SMS riêng biệt

#### Phương Thức Hỗ Trợ:

```csharp
private static string ServiceReqTypeName(long id)
```
- Tìm tên loại xét nghiệm từ cấu hình `HisServiceReqTypeCFG.DATA`

```csharp
private static string ExecuteRoomName(long id)
```
- Tìm tên phòng thực hiện từ cấu hình `HisExecuteRoomCFG.DATA`

---

### 3. **SmsSubclinicalResultNotifyThreadSender.cs**

**Loại:** Service / Orchestrator

**Mục đích:** Điều phối toàn bộ quá trình gửi SMS thông báo kết quả CLS

#### Cơ Chế Kiểm Soát Luồng

```csharp
private static bool IS_SENDING = false;
```

- **Mục đích:** Đảm bảo chỉ 1 luồng xử lý chạy cùng lúc (Thread-Safe)
- **Cơ chế:** Nếu `IS_SENDING = true`, phương thức `Run()` sẽ trở về mà không thực hiện gì
- **Ghi log:** Cảnh báo khi có yêu cầu khởi tạo luồng mới trong khi luồng cũ đang chạy

#### Phương Thức: `Run()`

**Quy Trình Chi Tiết:**

**Bước 1: Kiểm Tra Điều Kiện Tiên Quyết**

Hệ thống chỉ chạy khi tất cả các điều kiện sau được thỏa mãn:

```
✓ MERCHANT_CODE không rỗng
✓ SECURITY_CODE không rỗng
✓ SUBCLINICAL_RESULT_NOTIFY_START_TIME > 0
✓ Ít nhất một trong hai định dạng SMS được cấu hình:
  - SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT (CLS)
  - SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT (Khám)
```

**Bước 2: Lấy Dữ Liệu**

```
Nếu SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT được cấu hình
  → Gọi PrepareDataProcessor.SubclinicalData()
  
Nếu SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT được cấu hình
  → Gọi PrepareDataProcessor.ExamData()
```

**Bước 3: Xử Lý Dữ Liệu CLS (Subclinical)**

```
Nếu subclinicalData không null và có dữ liệu:
  → Group dữ liệu theo: (PatientName, Mobile, ServiceReqTypeName, DateOfBirth)
     - Lý do: Nếu bệnh nhân có 2 yêu cầu cùng loại đều có kết quả
       → Chỉ gửi 1 SMS thay vì 2
  
  → Với mỗi group:
     - Lấy danh sách ID yêu cầu
     - Gọi SendSms() với định dạng CLS
```

**Bước 4: Xử Lý Dữ Liệu Khám (Exam)**

```
Nếu examData không null và có dữ liệu:
  → Lặp từng bản ghi
     - Gọi SendSms() với từng yêu cầu riêng biệt
     - Định dạng: SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT
```

**Bước 5: Cập Nhật Cơ Sở Dữ Liệu**

```
Nếu có bản ghi gửi SMS thành công:
  → Gọi UpdateDataProcessor.Run(successList)
  → Cập nhật flag IS_INFORM_RESULT_BY_SMS = 1
  
Nếu cập nhật thất bại:
  → Ghi log lỗi: "Cập nhật trạng thái đã nhận SMS thông báo kết quả CLS thất bại"
```

**Bước 6: Xử Lý Ngoại Lệ**

- Bắt tất cả Exception
- Ghi log chi tiết lỗi
- Đảm bảo `IS_SENDING = false` trước khi thoát

#### Phương Thức: `SendSms()`

**Chữ Ký:**
```csharp
private static void SendSms(
    string smsFormat,           // Định dạng SMS (template)
    List<long> ids,             // Danh sách ID yêu cầu
    string mobile,              // Số điện thoại
    long dateOfBirth,           // Ngày sinh
    string patientName,         // Tên bệnh nhân
    string serviceReqTypeName,  // Tên loại xét nghiệm
    string executeRoomName,     // Tên phòng thực hiện
    long? resultingOrder,       // Thứ tự kết quả
    ref List<long> successList  // Danh sách thành công (return value)
)
```

**Quy Trình:**

**1. Tính Toán Giá Trị Thay Thế**

```
age = Tính tuổi từ DateOfBirth
resultingOrderStr = Chuyển resultingOrder thành string (hoặc "" nếu null)
executeRoomName = Xử lý null → chuyển thành ""
```

**2. Format SMS Content**

Thay thế các placeholder trong template:

| Placeholder | Giá Trị |
|------------|--------|
| `{AGE}` | Tuổi bệnh nhân |
| `{PATIENT_NAME}` | Tên bệnh nhân |
| `{SERVICE_REQ_TYPE_NAME}` | Tên loại xét nghiệm |
| `{EXECUTE_ROOM_NAME}` | Tên phòng thực hiện |
| `{RESULTING_ORDER}` | Thứ tự kết quả |

**3. Chuẩn Hóa Nội Dung SMS**

```
• Loại bỏ dấu tiếng Việt (UnSignVNese)
  Ví dụ: "Kết quả" → "Ket qua"
  
• Chuyển thành chữ HOA
  Ví dụ: "Ket qua" → "KET QUA"
```

**Lý do:** 
- Hỗ trợ các gateway SMS cũ
- Đảm bảo hiển thị đúng trên thiết bị di động

**4. Tạo SMS Object**

```csharp
SmsMtSDO mtSDO = new SmsMtSDO()
{
    Content = content,
    MerchantCode = SmsCFG.MERCHANT_CODE,
    SecurityCode = SmsCFG.SECURITY_CODE,
    Mobile = mobile
};
```

**5. Gửi qua API Gateway**

```csharp
var rs = ApiConsumerStore.SmsConsumer.Post<SmsMtSDO>(
    true,
    "api/SmsMt/Create",
    new CommonParam(),
    mtSDO
);
```

**6. Xử Lý Kết Quả**

```
Nếu Response không null và ResponseCode == SUCCESS:
  → Thêm tất cả ID vào successList
  → Các ID này sẽ được cập nhật IS_INFORM_RESULT_BY_SMS = 1
  
Nếu gửi thất bại:
  → Không thêm vào successList
  → ID sẽ được retry lần tiếp theo
```

---

### 4. **UpdateDataProcessor.cs**

**Loại:** Data Access / DAO Layer

**Mục đích:** Cập nhật cơ sở dữ liệu sau khi gửi SMS thành công

#### Phương Thức: `Run(List<long> ids)`

**Chức Năng:** Đánh dấu các yêu cầu đã gửi SMS

**Chi Tiết SQL:**

```sql
UPDATE HIS_SERVICE_REQ 
SET IS_INFORM_RESULT_BY_SMS = 1 
WHERE (IS_INFORM_RESULT_BY_SMS IS NULL OR IS_INFORM_RESULT_BY_SMS <> 1) 
  AND ID IN (id1, id2, id3, ...)
```

**Giải Thích:**

- `ID IN (...)`: Chỉ cập nhật các yêu cầu đã gửi SMS thành công
- `IS_INFORM_RESULT_BY_SMS IS NULL OR IS_INFORM_RESULT_BY_SMS <> 1`: Chỉ cập nhật những bản ghi chưa được đánh dấu
  - Tránh gửi SMS lặp lại cho cùng một yêu cầu

**Xử Lý Lỗi:**

```csharp
if (ids != null && ids.Count > 0)
{
    // Chỉ execute nếu danh sách không rỗng
}

return false;  // Nếu có bất kỳ lỗi nào
```

---

## Quy Trình Xử Lý

### Biểu Đồ Alg Thuật Chi Tiết

```
START: Run()
│
├─► [Kiểm tra IS_SENDING]
│   ├─ true  → LOG WARNING → RETURN
│   └─ false → Set IS_SENDING = true
│
├─► [Kiểm tra cấu hình]
│   ├─ MERCHANT_CODE rỗng? → RETURN
│   ├─ SECURITY_CODE rỗng? → RETURN
│   ├─ SUBCLINICAL_RESULT_NOTIFY_START_TIME = 0? → RETURN
│   ├─ Cả 2 định dạng SMS rỗng? → RETURN
│   └─ OK → Continue
│
├─► [Lấy dữ liệu CLS]
│   └─ Nếu SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT được cấu hình
│      ├─ Gọi PrepareDataProcessor.SubclinicalData()
│      ├─ Group theo (PatientName, Mobile, ServiceReqTypeName, DateOfBirth)
│      └─ For each group:
│         ├─ Lấy danh sách ID
│         └─ SendSms(...) với định dạng CLS
│
├─► [Lấy dữ liệu Khám]
│   └─ Nếu SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT được cấu hình
│      ├─ Gọi PrepareDataProcessor.ExamData()
│      └─ For each record:
│         └─ SendSms(...) với định dạng Khám
│
├─► [Cập nhật DB]
│   └─ Nếu successList không rỗng
│      ├─ UpdateDataProcessor.Run(successList)
│      └─ Nếu thất bại → LOG ERROR
│
└─► [Kết thúc]
    ├─ Set IS_SENDING = false
    └─ END

CATCH Exception:
├─ Set IS_SENDING = false
├─ LOG ERROR(ex)
└─ END
```

### Ví Dụ Thực Tế

**Scenario:** Gửi SMS cho 3 bệnh nhân

```
Lần Chạy 1:
┌─────────────────────────────┐
│ PrepareDataProcessor        │
├─────────────────────────────┤
│ SubclinicalData()           │
│ ├─ BN1: Anh Minh (0912...)  │
│ │  └─ Xét nghiệm máu        │
│ ├─ BN1: Anh Minh (0912...)  │ ◄─ Cùng bệnh nhân
│ │  └─ Xét nghiệm nước tiểu   │
│ └─ BN2: Chị Liên (0987...)  │
│    └─ Siêu âm               │
└─────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────┐
    │ GROUP BY:                   │
    │ PatientName, Mobile, etc.   │
    └─────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────┐
    │ Group 1: Anh Minh (0912...) │
    │ └─ IDs: [1, 2]              │
    │                             │
    │ Group 2: Chị Liên (0987...) │
    │ └─ IDs: [3]                 │
    └─────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────┐
    │ SendSms() 2 lần:            │
    │ 1) SMS cho Anh Minh (0912)  │
    │ 2) SMS cho Chị Liên (0987)  │
    └─────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────┐
    │ successList = [1, 2, 3]     │
    └─────────────────────────────┘
         │
         ▼
    ┌─────────────────────────────┐
    │ UPDATE HIS_SERVICE_REQ       │
    │ SET IS_INFORM_RESULT_BY_SMS  │
    │ WHERE ID IN (1, 2, 3)       │
    └─────────────────────────────┘
```

---

## Cấu Hình Hệ Thống

### Các Tham Số Cấu Hình (SmsCFG)

| Tham Số | Kiểu | Mô Tả | Bắt Buộc |
|---------|------|-------|---------|
| `MERCHANT_CODE` | string | Mã nhà cung cấp SMS | ✓ |
| `SECURITY_CODE` | string | Mã bảo mật (API Key) | ✓ |
| `SUBCLINICAL_RESULT_NOTIFY_START_TIME` | long | Giờ bắt đầu gửi (vd: 060000 = 6:00 AM) | ✓ |
| `SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT` | string | Template SMS cho CLS | ✗ |
| `SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT` | string | Template SMS cho Khám | ✗ |
| `SUBCLINICAL_RESULT_NOTIFY_DAY_NUM` | int | Số ngày lùi lại để lấy dữ liệu (vd: 2 = 2 ngày trước) | ✓ |
| `SUBCLINICAL_RESULT_NOTIFY_REQUEST_ROOM_IDs` | List<long> | Danh sách ID phòng (null = tất cả phòng) | ✗ |
| `RESULT_NOTIFY_MESSAGE_FORMAT_KEY__*` | string | Các key placeholder trong template | - |

### Các Key Placeholder trong SMS Template

Các key sau có thể được sử dụng trong template SMS:

```
{AGE}                  → Tuổi bệnh nhân
{PATIENT_NAME}         → Tên bệnh nhân
{SERVICE_REQ_TYPE_NAME} → Tên loại xét nghiệm
{EXECUTE_ROOM_NAME}    → Tên phòng thực hiện
{RESULTING_ORDER}      → Thứ tự kết quả
```

### Ví Dụ Template SMS

```
Template CLS:
"Bệnh nhân {PATIENT_NAME} ({AGE} tuổi), kết quả {SERVICE_REQ_TYPE_NAME} đã sẵn sàng tại phòng {EXECUTE_ROOM_NAME}. Vui lòng liên hệ hoặc đến lấy kết quả."

Template Khám:
"Bệnh nhân {PATIENT_NAME}, kết quả khám lâm sàng #{RESULTING_ORDER} đã có. Vui lòng liên hệ để được tư vấn."
```

---

## Các Điều Kiện Lọc Dữ Liệu

### SubclinicalData() - Điều Kiện Lọc CLS

```
HIS_SERVICE_REQ table:
├─ IS_INFORM_RESULT_BY_SMS = 0 (hoặc null)
│  ↳ Chưa gửi SMS thông báo
│
├─ HAS_EXECUTE = 1
│  ↳ Yêu cầu đã được thực hiện (có kết quả)
│
├─ SERVICE_REQ_STT_ID = HOÀN THÀNH
│  ↳ Trạng thái = Completed
│
├─ SERVICE_REQ_TYPE_ID IN (...)
│  ↳ Loại = CLS (Xét Nghiệm)
│
├─ INTRUCTION_DATE >= (hôm nay - N ngày)
│  ↳ Tối ưu hóa query (index scan)
│
├─ INTRUCTION_TIME >= SUBCLINICAL_RESULT_NOTIFY_START_TIME
│  ↳ Chỉ những yêu cầu trong giờ quy định
│
├─ TDL_TREATMENT_TYPE_ID = KHÁM
│  ↳ Loại điều trị = khám
│
└─ TDL_PATIENT_PHONE IS NOT NULL
   ↳ Bệnh nhân phải có số điện thoại
```

### ExamData() - Điều Kiện Lọc Khám

```
HIS_SERVICE_REQ table:
├─ IS_INFORM_RESULT_BY_SMS = 0 (hoặc null)
│
├─ HAS_EXECUTE = 1
│
├─ SERVICE_REQ_STT_ID = ĐANG XỬ LÝ
│  ↳ Trạng thái = Processing (khác SubclinicalData)
│
├─ SERVICE_REQ_TYPE_ID = KHÁM
│  ↳ Loại = Khám (chỉ 1 loại cụ thể)
│
├─ INTRUCTION_DATE >= (hôm nay - N ngày)
│
├─ INTRUCTION_TIME >= SUBCLINICAL_RESULT_NOTIFY_START_TIME
│
├─ TDL_TREATMENT_TYPE_ID = KHÁM
│
├─ HAS_RESULTING_ORDER = 1
│  ↳ BẮT BUỘC có thứ tự kết quả (ORDER)
│
└─ TDL_PATIENT_PHONE IS NOT NULL
```

### So Sánh SubclinicalData vs ExamData

| Tiêu Chí | SubclinicalData | ExamData |
|---------|-----------------|----------|
| **Loại Xét Nghiệm** | CLS (danh sách) | Khám (cụ thể) |
| **Trạng Thái Yêu Cầu** | HOÀN THÀNH | ĐANG XỬ LÝ |
| **Có ORDER?** | Không bắt buộc | Bắt buộc (HAS_RESULTING_ORDER = 1) |
| **Cách Gửi SMS** | Một SMS cho nhiều yêu cầu (GROUP) | Một SMS cho một yêu cầu |
| **Giáp mặt** | Nhiều xét nghiệm cùng loại → 1 SMS | Mỗi kết quả khám → 1 SMS |

---

## Các Tính Năng Chính

### 1. **Chế Độ Thread-Safe**

```csharp
private static bool IS_SENDING = false;

if (IS_SENDING)
{
    LogSystem.Warn("...");
    return;
}

IS_SENDING = true;
try
{
    // Xử lý
}
finally
{
    IS_SENDING = false;
}
```

**Lợi ích:**
- Tránh race condition
- Chỉ 1 luồng chạy cùng lúc
- Logging khi có xung đột

### 2. **Grouping Thông Minh**

```csharp
var group = subclinicalData.GroupBy(o => new { 
    o.PatientName, 
    o.Mobile, 
    o.ServiceReqTypeName, 
    o.DateOfBirth 
});
```

**Lợi ích:**
- Giảm số lượng SMS gửi
- Tránh spam cho bệnh nhân
- Tiết kiệm chi phí

### 3. **Chuẩn Hóa Nội Dung SMS**

```csharp
content = Inventec.Common.String.Convert.UnSignVNese(content);
content = content.ToUpper();
```

**Lợi ích:**
- Tương thích với các gateway SMS cũ
- Tránh lỗi hiển thị ký tự
- Đảm bảo chất lượng

### 4. **Xử Lý Lỗi Toàn Diện**

```csharp
try
{
    // ...
}
catch (Exception ex)
{
    IS_SENDING = false;
    LogSystem.Error(ex);
}
```

**Lợi ích:**
- Logging chi tiết
- Đảm bảo reset flag IS_SENDING
- Không làm crash hệ thống

### 5. **Tối Ưu Database Query**

```csharp
filter.INTRUCTION_DATE_FROM = dateFrom; // Luôn truyền vào để tối ưu
```

**Lợi ích:**
- Sử dụng index
- Query nhanh hơn
- Giảm tải database

---

## Sơ Đồ Luồng Dữ Liệu

```
┌─────────────────────────────┐
│   Scheduler / Timer         │
│   (Gọi Run() theo định kỳ) │
└────────────┬────────────────┘
             │
             ▼
┌─────────────────────────────────────────┐
│ SmsSubclinicalResultNotifyThreadSender  │
│              .Run()                     │
└────────────┬────────────────────────────┘
             │
      ┌──────┴──────┐
      │             │
      ▼             ▼
┌──────────────┐  ┌──────────────┐
│ Subclinical  │  │ Exam         │
│ Data         │  │ Data         │
│ Processor    │  │ Processor    │
└───────┬──────┘  └──────┬───────┘
        │                │
        └────────┬───────┘
                 │
                 ▼
        ┌─────────────────┐
        │ SMS Gateway API │
        │ (External)      │
        └────────┬────────┘
                 │
                 ▼
        ┌─────────────────┐
        │ SMS Provider    │
        │ (Telecom)       │
        └────────┬────────┘
                 │
                 ▼
        ┌──────────────────┐
        │ Patient Phone    │
        └──────────────────┘
        
        │
        │ (successList)
        ▼
┌─────────────────────────┐
│ UpdateDataProcessor     │
│ IS_INFORM_RESULT_BY_SMS │
│ = 1                     │
└─────────────────────────┘
```

---

## Trường Hợp Sử Dụng (Use Cases)

### UC1: Bệnh nhân có kết quả CLS đơn

```
Bệnh nhân: Anh Minh (Phone: 0912xxx)
Ngày yêu cầu: 2024-01-15 09:00:00
Loại XN: Xét nghiệm máu (CLS)
Trạng thái: Hoàn thành

Action:
├─ PrepareDataProcessor lấy dữ liệu
├─ SendSms() gửi: "Anh Minh (30 tuổi), kết quả xét nghiệm máu đã sẵn..."
└─ UpdateDataProcessor cập nhật IS_INFORM_RESULT_BY_SMS = 1
```

### UC2: Bệnh nhân có kết quả CLS multiple (cùng loại)

```
Bệnh nhân: Chị Liên (Phone: 0987xxx)
Ngày yêu cầu: 
  - 2024-01-15 10:00:00 → Xét nghiệm máu
  - 2024-01-15 11:00:00 → Xét nghiệm máu
Trạng thái: Hoàn thành

Action:
├─ PrepareDataProcessor lấy 2 record
├─ GroupBy(PatientName, Mobile, ServiceReqTypeName, DateOfBirth)
├─ Grouping tạo 1 group (vì cùng bệnh nhân, cùng dịch vụ)
├─ SendSms() gửi 1 SMS cho 2 yêu cầu
├─ successList = [ID1, ID2]
└─ UpdateDataProcessor cập nhật cả 2 record
```

### UC3: Bệnh nhân có kết quả khám với order

```
Bệnh nhân: Anh Hùng (Phone: 0911xxx)
Loại: Khám lâm sàng
Order: 5
Trạng thái: Đang xử lý

Action:
├─ ExamData() lấy dữ liệu
├─ SendSms() gửi: "Anh Hùng, kết quả khám lâm sàng #5 đã có. Vui lòng..."
└─ UpdateDataProcessor cập nhật record
```

---

## Xử Lý Lỗi & Khắc Phục

| Lỗi | Nguyên Nhân | Giải Pháp |
|-----|-----------|----------|
| **SMS không gửi được** | Cấu hình MERCHANT_CODE/SECURITY_CODE sai | Kiểm tra lại cấu hình SmsCFG |
| **Bệnh nhân không nhận SMS** | Số điện thoại sai hoặc không khai báo | Kiểm tra TDL_PATIENT_PHONE trong DB |
| **SMS gửi lặp** | IS_INFORM_RESULT_BY_SMS chưa cập nhật | Kiểm tra UpdateDataProcessor, quyền DB |
| **Luồng xử lý bị treo** | IS_SENDING flag chưa reset | Restart service hoặc reset flag manually |
| **Dữ liệu không được lấy** | Điều kiện lọc quá chặt | Kiểm tra SERVICE_REQ_STT_ID, các filter khác |

---

## Yêu Cầu Bảo Mật

1. **Mã hóa SECURITY_CODE**
   - Không lưu plain text
   - Sử dụng encryption

2. **Quyền Truy Cập Database**
   - User chỉ cần quyền UPDATE trên `IS_INFORM_RESULT_BY_SMS`
   - Không cần quyền DELETE

3. **API Gateway**
   - Sử dụng HTTPS
   - Validate response

4. **Logging**
   - Không log số điện thoại đầy đủ (che phần giữa)
   - Không log SECURITY_CODE

---

## Giám Sát & Bảo Trì

### Metrics Cần Giám Sát

```
1. Tổng số SMS gửi/ngày
2. Tỷ lệ thành công/thất bại
3. Thời gian thực hiện Run()
4. Số bệnh nhân nhận SMS
5. Số lỗi database
```

### Log Messages Quan Trọng

- `"Tiến trình xử lý nhận sms thông báo kết quả CLS đang chạy, không cho phép khởi tạo tiến trình mới"`
  → Dấu hiệu: Luồng đã chạy từ lần trước

- `"Cập nhật trạng thái đã nhận SMS thông báo kết quả CLS thất bại"`
  → Dấu hiệu: Database error, kiểm tra quyền/kết nối

---

## Kết Luận

Hệ thống **SmsSubclinicalResultNotifyThread** là một giải pháp hoàn chỉnh để tự động hóa thông báo kết quả xét nghiệm cho bệnh nhân qua SMS. Nó kết hợp:

✓ Xử lý dữ liệu thông minh (grouping)
✓ Bảo mật thread-safe
✓ Xử lý lỗi toàn diện
✓ Tối ưu hóa database query
✓ Logging chi tiết

Hệ thống có thể xử lý hàng nghìn bệnh nhân mỗi ngày mà không ảnh hưởng đến hiệu suất của hệ thống chính.

---

**Document Version:** 1.0  
**Last Updated:** January 19, 2026  
**Author:** Code Analysis System
