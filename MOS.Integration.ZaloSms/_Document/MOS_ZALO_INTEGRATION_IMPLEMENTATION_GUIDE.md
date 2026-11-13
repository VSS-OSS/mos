# Hướng Dẫn Tích Hợp Thư Viện MOS.Integration.ZaloSms vào Hệ Thống MOS

**Tài Liệu:** Dành cho BackEnd Developer  
**Phiên Bản:** v1.0 (2026-01-22)  
**Trạng Thái:** Ready for Implementation

## Mục Lục

1. [Tổng Quan](#tổng-quan)
2. [Yêu Cầu Tiên Quyết](#yêu-cầu-tiên-quyết)
3. [Kiến Trúc Tích Hợp](#kiến-trúc-tích-hợp)
4. [Các Bước Thực Hiện](#các-bước-thực-hiện)
5. [Configuration Setup](#configuration-setup)
6. [Monitoring & Logging](#monitoring--logging)
7. [Troubleshooting](#troubleshooting)
8. [Rollback Plan](#rollback-plan)
9. [Checklist Hoàn Thành](#checklist-hoàn-thành)

**📄 Lưu ý:** Phần Code Implementation chi tiết được tách riêng ra file [MOS_ZALO_CODE_IMPLEMENTATION.md](MOS_ZALO_CODE_IMPLEMENTATION.md) để tài liệu này tập trung vào thiết kế và cấu hình.

---

## Tổng Quan

### Mục Đích

Tích hợp kênh gửi **Zalo SMS** vào hệ thống MOS mà **không thay đổi logic SMS cũ**:

```
Trước:  SmsSubclinicalResultNotifyThreadSender → SMS Gateway → Bệnh nhân (SMS only)

Sau:    SmsSubclinicalResultNotifyThreadSender → [Zalo (nếu enable) → Zalo API]
                                              ↓
                                            [SMS → SMS Gateway] (fallback hoặc khi Zalo disable)
```

### Quy Tắc Vàng

- ✅ **SMS logic cũ 100% giữ nguyên**
- ✅ **Zalo là tuỳ chọn, có thể disable qua config**
- ✅ **Không có breaking changes**
- ✅ **Backward compatible 100%**

### Phạm Vi Tích Hợp

| Thành Phần | Hành Động |
|-----------|---------|
| **SmsSubclinicalResultNotifyThreadSender.cs** | ✏️ Chỉnh sửa (thêm Zalo logic) |
| **Web.config** | ✏️ Chỉnh sửa (thêm Zalo settings) |
| **ZaloWebhookController.cs** | 🆕 Tạo mới (nếu dùng MODE 2) |
| **PrepareDataProcessor.cs** | ✅ Giữ nguyên |
| **UpdateDataProcessor.cs** | ✅ Giữ nguyên |
| **Database Schema** | ✅ Không cần thay đổi |

---

## Yêu Cầu Tiên Quyết

### 1. Kiến Thức Cần Có

```
✅ C# / .NET Framework 4.5 (hoặc cao hơn)
✅ Async/Await (Task<T> pattern)
✅ Dependency Injection (DI) - Autofac hoặc Structuremap
✅ REST API integration (HttpClient)
✅ Web.config configuration
✅ SQL Server (read/update HIS_SERVICE_REQ)
✅ ASP.NET Web API (nếu dùng webhook)
```

### 2. Setup Conek Account

```
1. Đăng ký tại https://conek.vn
   
2. Tạo Official Account (Zalo Business Account)
   ├─ Khai báo thông tin doanh sở
   ├─ Verify số điện thoại/email
   └─ Chờ duyệt từ Conek
   
3. Lấy API Credentials
   ├─ Username: [lưu vào Web.config - CONEK_USERNAME]
   ├─ Password: [lưu vào Web.config - CONEK_PASSWORD, ENCRYPTED]
   └─ Lưu trữ an toàn!
   
4. Đăng ký & duyệt Template
   ├─ Tạo template message (ví dụ: "Kết quả xét nghiệm {ho_ten} đã sẵn sàng")
   ├─ Chờ Zalo duyệt template (1-2 ngày)
   ├─ Nhận ZALO_TEMPLATE_ID (ví dụ: "353934")
   └─ Lưu vào Web.config
   
5. Nhận thông tin Official Account
   ├─ Lấy OA ID / Brandname (ví dụ: "ONESMS")
   └─ Lưu vào Web.config - ZALO_BRANDNAME
```

### 3. Môi Trường Phát Triển

```
✅ Visual Studio 2015+ (hoặc Visual Studio Code)
✅ Git (để clone MOS.Integration.ZaloSms repository)
✅ Postman hoặc Fiddler (để test API)
✅ SQL Server Management Studio (để query DB)
✅ Test environment database (không phải production)
✅ MOS codebase (MOS.MANAGER project)
```

---

## Kiến Trúc Tích Hợp

### Sơ Đồ Luồng (Hybrid Mode)

```
┌────────────────────────────────────────────────────────┐
│  SmsSubclinicalResultNotifyThread.Run()                │
│  Main Orchestrator (KHÔNG THAY ĐỔI LOGIC CŨ)          │
└──────────────┬──────────────────────────────────────────┘
               │
         PrepareDataProcessor.SubclinicalData()
         (Lấy danh sách bệnh nhân cần notify)
               │
       ┌───────┴───────┐
       │               │
       ▼ (IF ZALO_ENABLE=true)      ▼ (Always backup)
   ┌─────────────┐              ┌──────────────┐
   │ Zalo Logic  │              │  SMS Logic   │
   │ (MỚI)       │              │  (CŨ)        │
   └──────┬──────┘              └──────────────┘
          │
    ┌─────┴─────┐
    ▼           ▼
  Success      Failure
    │           │
    ├─OK         ├─Log error
    │           └─SMS fallback
    │
  ┌─┴──────────────┐
  │ Update DB      │
  │ IS_INFORM_...  │
  │ = 1            │
  └────────────────┘
```

### Các Component Cần Tích Hợp

| Component | Loại | Mục Đích | Tác Tử |
|-----------|------|---------|-------|
| **MOS.Integration.ZaloSms.dll** | Library | Thư viện Zalo SMS | Nuget or Local |
| **SmsSubclinicalResultNotifyThreadSender.cs** | Service | Main orchestrator | ✏️ Chỉnh sửa |
| **ZaloWebhookController.cs** | API | Webhook callback | 🆕 Mới (MODE 2) |
| **Web.config** | Config | Settings & credentials | ✏️ Chỉnh sửa |
| **HIS_SERVICE_REQ table** | Database | Tracking status | ✅ Reuse |

---

## Các Bước Thực Hiện

### Bước 1: Thêm Library Reference

#### Cách 1: Từ NuGet Package (Nếu có)
```bash
# Trong Package Manager Console
Install-Package MOS.Integration.ZaloSms -Version 1.0.0
```

#### Cách 2: Local Reference (Nếu không có NuGet)
```
1. Clone repository: git clone [repo-url]
2. Build MOS.Integration.ZaloSms.csproj
3. Lấy file MOS.Integration.ZaloSms.dll từ bin folder
4. Thêm Reference trong Visual Studio
   → Project → Add Reference → Browse → chọn .dll
```

### Bước 2: Cập Nhật Web.config

**Thêm vào section `<appSettings>` trong Web.config:**

```xml
<!-- ======================== SMS GATEWAY (CŨ - Giữ Nguyên) ======================== -->
<add key="MERCHANT_CODE" value="your_merchant_code" />
<add key="SECURITY_CODE" value="your_security_code" />

<!-- ======================== ZALO SMS (MỚI - Chỉnh Sửa Phần Này) ======================== -->

<!-- Bắt Buộc -->
<add key="ZALO_ENABLE" value="false" /> 
<!-- false = SMS only (default), true = kích hoạt Zalo -->

<add key="ZALO_API_BASE_URL" value="https://zaloapi.conek.vn" />

<add key="CONEK_USERNAME" value="[lấy từ https://conek.vn account]" />
<!-- ⚠️ ENCRYPT password này! Không được để plaintext -->
<add key="CONEK_PASSWORD" value="[encrypted password from Conek]" />

<add key="ZALO_BRANDNAME" value="ONESMS" />
<!-- Official Account name được duyệt bởi Zalo -->

<add key="ZALO_TEMPLATE_ID" value="353934" />
<!-- Template ID được duyệt bởi Zalo (sau khi submit & chờ approval) -->

<add key="ZALO_OA_ID" value="7844" />
<!-- Official Account ID -->

<!-- Mode Selection -->
<add key="ZALO_MODE" value="1" />
<!-- 1 = Simple (code=0 → success, không chờ webhook)
     2 = Advanced (code=0 → SENT, chờ dlvr_status từ webhook) -->

<!-- Tuỳ Chọn -->
<add key="ZALO_MESSAGE_TYPE" value="2" />
<!-- 1 = Follower, 2 = ZNS (default), 3 = Hybrid -->

<add key="ZALO_USE_UNICODE" value="true" />
<!-- true = hỗ trợ tiếng Việt (dấu), false = không dấu -->

<add key="ZALO_REQUEST_TIMEOUT_SECONDS" value="30" />
<!-- Timeout cho mỗi request (seconds) -->

<!-- ======================== END ZALO ======================== -->
```

### Bước 3: Register Services & Config Helper

**📄 Chi tiết tìm trong:** [MOS_ZALO_CODE_IMPLEMENTATION.md](MOS_ZALO_CODE_IMPLEMENTATION.md)

Phần này bao gồm:
- ✅ Cấu hình Autofac/Structuremap DI container
- ✅ Tạo `ZaloSmsModule.cs`
- ✅ Tạo `SmsCFG.cs` helper class
- ✅ Setup trong Global.asax

---

## Configuration Setup

```csharp
/// <summary>
/// Log Zalo SMS events
/// </summary>
private static void LogZaloEvent(
    string message,
    string level = "INFO",
    Exception ex = null)
{
    var logMessage = string.Format(
        "[{0:yyyy-MM-dd HH:mm:ss}] [ZALO_SMS] {1}",
        DateTime.Now,
        message
    );
    
    if (level == "INFO")
        LogSystem.Info(logMessage);
    else if (level == "WARN")
        LogSystem.Warn(logMessage);
    else if (level == "ERROR")
        LogSystem.Error(logMessage, ex);
}

// Usage:
LogZaloEvent(string.Format(
    "Zalo SMS sent: Phone={0}, Channel={1}, TemplateID={2}",
    phone,
    channelUsed,
    SmsCFG.ZALO_TEMPLATE_ID
));
```

### Bước 6: Monitoring Metrics (SQL Query)

```sql
-- Query để monitoring Zalo SMS effectiveness
SELECT 
    CONVERT(date, CreatedDate) AS NotificationDate,
    COUNT(*) AS TotalCount,
    SUM(CASE WHEN IS_INFORM_RESULT_BY_SMS = 1 THEN 1 ELSE 0 END) AS SuccessCount,
    ROUND(
        100.0 * SUM(CASE WHEN IS_INFORM_RESULT_BY_SMS = 1 THEN 1 ELSE 0 END)
        / COUNT(*),
        2
    ) AS SuccessRate
FROM HIS_SERVICE_REQ
WHERE CreatedDate >= DATEADD(DAY, -7, GETDATE())
GROUP BY CONVERT(date, CreatedDate)
ORDER BY NotificationDate DESC;
```

---

## Troubleshooting

### Các Lỗi Thường Gặp & Giải Pháp

| Lỗi | Nguyên Nhân | Giải Pháp |
|-----|-----------|---------|
| `ZaloSmsException: Invalid phone format` | Format số điện thoại sai | Kiểm tra: `0987654321` hoặc `84987654321` |
| `code=3` từ Conek | Username/Password sai | Xác minh CONEK_USERNAME & CONEK_PASSWORD |
| `code=8` | Template ID hoặc Brandname sai | Kiểm tra ZALO_TEMPLATE_ID & ZALO_BRANDNAME tại Conek |
| `code=9` | Template data không khớp schema | Validate keys trong BuildZaloTemplateData() |
| `Timeout error` | Zalo API chậm hoặc timeout | Tăng ZALO_REQUEST_TIMEOUT_SECONDS |
| `No Zalo sent, only SMS` | ZALO_ENABLE = false | Đổi thành true trong Web.config |
| `NullReferenceException: _zaloSmsService` | DI không register service | Kiểm tra ZaloSmsModule registration |

### Debug Mode

```csharp
// Thêm vào Run() để enable detailed logging
private static void RunWithDebug()
{
    LogSystem.Info(string.Format(
        "DEBUG CONFIG: ZALO_ENABLE={0}, MODE={1}, TEMPLATE_ID={2}, BRANDNAME={3}",
        SmsCFG.ZALO_ENABLE,
        SmsCFG.ZALO_MODE,
        SmsCFG.ZALO_TEMPLATE_ID,
        SmsCFG.ZALO_BRANDNAME
    ));
}
```

---

## Rollback Plan

### Nếu Cần Disable Zalo (Emergency)

#### Cách 1: Qua Web.config (Nhanh nhất - < 30 giây)

```xml
<!-- Đổi thành false để disable Zalo -->
<add key="ZALO_ENABLE" value="false" />
<!-- Restart website hoặc chờ app recycle -->
```

#### Cách 2: Code Rollback

```bash
# Revert commit
git log --oneline | grep "Zalo integration"
git revert <commit-hash>
git push

# Redeploy version cũ
```

#### Cách 3: Database Recovery

```sql
-- Kiểm tra notification chưa gửi
SELECT COUNT(*) AS UnsendCount
FROM HIS_SERVICE_REQ
WHERE IS_INFORM_RESULT_BY_SMS = 0
AND CreatedDate > DATEADD(HOUR, -2, GETDATE());

-- Trigger job để gửi lại
EXEC SomeJobToResendNotifications;
```

---

## Checklist Hoàn Thành

### Trước Khi Deploy

```
Preparation:
□ Đã đăng ký Conek account & có credentials
□ Đã nhận template ID từ Zalo (hoặc đang pending)
□ Đã chuẩn bị test environment database

Code Changes:
□ Đã thêm MOS.Integration.ZaloSms reference
□ Đã update Web.config (ZALO_ENABLE = false initially)
□ Đã chỉnh sửa SmsSubclinicalResultNotifyThreadSender.cs
□ Đã tạo SmsCFG.cs helper class
□ Đã register DI services (Autofac/Structuremap)
□ Đã thêm Unit tests

Testing:
□ Đã pass unit tests (ZALO_ENABLE=false)
□ Đã test với Postman (ZALO_ENABLE=false)
□ Đã verify backward compatibility (SMS only)
□ Đã compile code không có lỗi

Documentation:
□ Đã setup logging & monitoring
□ Đã document Web.config settings
□ Đã prepare rollback script
□ Đã document credentials (in secure place)
```

### Sau Khi Deploy

```
Monitoring (Trong 1 giờ đầu):
□ Monitor logs mỗi 5 phút
□ Kiểm tra database - IS_INFORM_RESULT_BY_SMS được update
□ Check success rate notification
□ Verify SMS fallback logic (nếu cần)

Activate Zalo (Khi confident):
□ Đổi ZALO_ENABLE = true trong Web.config
□ Test gửi tới số thực (test phone)
□ Verify Zalo message được nhận bởi bệnh nhân
□ Check success rate: nên > 95%
□ Monitor Zalo error codes
□ Setup alerting (if success rate < 90%)

Gradual Rollout (Optional):
□ Phase 1: 20% notification via Zalo
□ Phase 2: 50% notification via Zalo
□ Phase 3: 100% notification via Zalo
```

## Tóm Tắt Các File Cần Tạo/Chỉnh Sửa

| File | Loại | Mô Tả |
|-----|------|------|
| **SmsSubclinicalResultNotifyThreadSender.cs** | ✏️ Chỉnh sửa | Thêm Zalo integration logic |
| **ZaloSmsModule.cs** | 🆕 Tạo mới | DI container configuration |
| **SmsCFG.cs** | 🆕 Tạo mới | Config helper class |
| **Web.config** | ✏️ Chỉnh sửa | Thêm Zalo settings |
| **Global.asax** | ✏️ Chỉnh sửa | Register ZaloSmsModule |

👉 **Xem chi tiết code:** [MOS_ZALO_CODE_IMPLEMENTATION.md](MOS_ZALO_CODE_IMPLEMENTATION.md)

## Risk Assessment

**Risk Level:** 🟢 **LOW**

**Tại Sao:**
- ✅ Zalo là optional (có thể disable qua 1 dòng config)
- ✅ SMS fallback luôn có sẵn
- ✅ Không thay đổi database schema
- ✅ SMS logic cũ 100% giữ nguyên
- ✅ Rollback có thể thực hiện trong 30 giây

---

**Document Version:** v1.0  
**Last Updated:** 2026-01-22  
**Contact:** [Team Lead Email / Slack]  
**Repository:** [GitHub/GitLab Repository URL]

---

---

**Document Version:** v2.0 (Code Implementation tách riêng)  
**Last Updated:** 2026-01-22  
**Related Files:**
- 📄 [MOS_ZALO_CODE_IMPLEMENTATION.md](MOS_ZALO_CODE_IMPLEMENTATION.md) - Chi tiết code implementation
- 📄 [MOS_ZALO_INTEGRATION_TEST.postman_collection.json](_Document/Zalo%20SMS%20API%20Integration%20Test.postman_collection.json) - Postman test cases
- 📄 [ZALO_SMS_Document.md](ZALO_SMS_Document.md) - API documentation
- 📄 [ZALO_SMS_INTEGRATION.md](ZALO_SMS_INTEGRATION.md) - Tài liệu thêm

**Contact:** [Team Lead Email / Slack]  
**Repository:** [GitHub/GitLab Repository URL]
