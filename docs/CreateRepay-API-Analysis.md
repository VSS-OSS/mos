# Phân tích API: api/HisTransReq/CreateRepay

## 1. Tổng quan

**Endpoint:** `POST /api/HisTransReq/CreateRepay`
**Input:** `ApiParam<TransReqCreateSDO>`
**Output:** `ApiResultObject<HIS_TRANS_REQ>`
**Mục đích:** Tạo yêu cầu chuyển khoản hoàn ứng (repay) qua ngân hàng, đồng thời cập nhật liên kết giữa `HIS_TRANSACTION` và `HIS_TRANS_REQ`.

---

## 2. Luồng xử lý chính

```
Controller (HisTransReqController.CreateRepay)
  → Manager (HisTransReqManager.CreateRepay)
    → Business Logic (HisTransReqCreateRepay.Run)
```

### 2.1. Chi tiết từng bước trong `HisTransReqCreateRepay.Run()`

| Bước | Mô tả | File/Method |
|------|--------|-------------|
| 1 | **Validate required fields**: TransReqType, TreatmentId, BenAccount, BenAccountName, BenBankCode, BankCode, Amount > 0 | `HisTransReqCreateRepayCheck.VerifyRequireField()` |
| 2 | **Kiểm tra license** QR_PAYMENT theo branch của RequestRoom (nếu có) | `VerifyLicenseCheck.VerifyLicense()` |
| 3 | **Lấy Bank OAuth token**: Query `HIS_BANK_OAUTH` theo loginname + bankCode, chọn token có expiry mới nhất | `HisBankOauthGet.Get()` |
| 4 | **Verify Treatment**: Kiểm tra TreatmentId tồn tại | `HisTreatmentCheck.VerifyId()` |
| 5 | **Verify Transaction**: Kiểm tra TransactionId tồn tại (nếu có) | `HisTransactionCheck.VerifyId()` |
| 6 | **Business validation**: Token hợp lệ, transaction chưa có TRANS_REQ_ID, phải là loại HU (hoàn ứng) | `HisTransReqCreateRepayCheck.IsValidCheck()` |
| 7 | **Validate bank config**: Kiểm tra cấu hình repay bank, lấy URL | `HisTransReqCheck.ValidBankRepayConfig()` |
| 8 | **Gọi BankHub API**: `MakeTransfer` - chuyển khoản qua ngân hàng | `BankHubApiClient.MakeTransfer()` |
| 9 | **Tạo HIS_TRANS_REQ**: Lưu thông tin yêu cầu chuyển khoản vào DB | `ProcessTranReq()` → `HisTransReqCreate.Create()` |
| 10 | **Cập nhật HIS_TRANSACTION**: Gán `TRANS_REQ_ID`, đặt `IS_ACTIVE = 0` | `ProcessTransaction()` → `HisTransactionUpdate.Update()` |

---

## 3. Phân tích vấn đề: "Cập nhật TRANS_REQ_ID cho bảng HIS_TRANSACTION thất bại"

### 3.1. Vị trí lỗi

**File:** `MOS.MANAGER/HisTransReq/CreateRepay/HisTransReqCreateRepay.cs` (dòng 182-193)

```csharp
private void ProcessTransaction(HIS_TRANS_REQ tranReq, HIS_TRANSACTION transaction)
{
    if (IsNotNull(transaction) && tranReq != null)
    {
        transaction.TRANS_REQ_ID = tranReq.ID;       // Gán TRANS_REQ_ID
        transaction.IS_ACTIVE = Constant.IS_FALSE;    // Khóa transaction
        if (!this.hisTransactionUpdate.Update(transaction))
        {
            throw new Exception("Cap nhat thong tin TRANS_REQ_ID cho bang HIS_TRANSACTION that bai. Rollback du lieu");
        }
    }
}
```

### 3.2. Nguyên nhân có thể gây thất bại

| # | Nguyên nhân | Giải thích |
|---|-------------|------------|
| 1 | **DB connection error** | Mất kết nối database tại thời điểm update |
| 2 | **Concurrency conflict** | Transaction bị modify bởi request khác giữa lúc đọc và update |
| 3 | **Data integrity violation** | TRANS_REQ_ID (FK) trỏ tới bản ghi HIS_TRANS_REQ chưa commit xong |
| 4 | **DAO Update failure** | `HisTransactionDAO.Update()` trả về false do lỗi internal |

### 3.3. Hậu quả khi thất bại

Khi `ProcessTransaction()` throw exception:
- **HIS_TRANS_REQ đã được tạo** (bước 9 thành công) nhưng **HIS_TRANSACTION chưa được cập nhật**
- Dẫn đến **data inconsistency**: Có yêu cầu chuyển khoản nhưng transaction không liên kết

### 3.4. Cơ chế Rollback hiện tại

```
Exception thrown tại ProcessTransaction()
  → catch block trong Run() (dòng 171-177)
    → this.Rollback()
      → hisTransactionUpdate.RollbackData()    // Khôi phục HIS_TRANSACTION về trạng thái trước update
      → hisTransReqCreate.RollbackData()        // Xóa HIS_TRANS_REQ vừa tạo
```

**Chi tiết Rollback:**

| Component | Method | Hành động |
|-----------|--------|-----------|
| `HisTransactionUpdate` | `RollbackData()` | Restore HIS_TRANSACTION về trạng thái ban đầu (trước khi set TRANS_REQ_ID và IS_ACTIVE=0). Sử dụng `beforeUpdateHisTransactions` đã lưu trước khi update. |
| `HisTransReqCreate` | `RollbackData()` | Xóa (Truncate) tất cả HIS_TRANS_REQ vừa tạo trong session. Sử dụng `recentHisTransReqs` đã lưu sau khi create. |

---

## 4. Bug fix: Cho phép hoàn tiền với hồ sơ đã duyệt tài chính

### 4.1. Nguyên nhân lỗi

`ProcessTransaction()` sử dụng `HisTransactionUpdate.Update()` (manager layer) để cập nhật HIS_TRANSACTION. Method này có business validation kiểm tra:
- `treatmentChecker.IsUnLock()` → chặn nếu hồ sơ **đã duyệt khóa tài chính**
- `treatmentChecker.IsUnTemporaryLock()` → chặn nếu đã tạm khóa
- `treatmentChecker.IsUnLockHein()` → chặn nếu đã duyệt khóa BHXH

→ Khi hồ sơ đã khóa viện phí, `Update()` return false → throw Exception → Rollback.

### 4.2. Cách sửa

Bypass business validation layer, gọi trực tiếp `DAOWorker.HisTransactionDAO.Update()` thay vì `HisTransactionUpdate.Update()`. Đây là pattern chuẩn đã được sử dụng trong các nghiệp vụ tương tự:
- `HisTransactionLock.cs` (BillLock/BillUnlock)
- `HisTransactionDepositLock.cs` (DepositLock/DepositUnlock)
- `HisTransactionRepayLock.cs` (RepayLock)

### 4.3. Chi tiết thay đổi

**File:** `MOS.MANAGER/HisTransReq/CreateRepay/HisTransReqCreateRepay.cs`

| Thay đổi | Trước | Sau |
|----------|-------|-----|
| Field | `HisTransactionUpdate hisTransactionUpdate` | `List<HIS_TRANSACTION> beforeUpdateHisTransactions` |
| ProcessTransaction | `hisTransactionUpdate.Update(transaction)` | `DAOWorker.HisTransactionDAO.Update(transaction)` (bypass validation) |
| Rollback | `hisTransactionUpdate.RollbackData()` | `DAOWorker.HisTransactionDAO.UpdateList(beforeUpdateHisTransactions)` |
| Lưu state trước update | Do HisTransactionUpdate quản lý | Tự lưu via `DAOWorker.HisTransactionDAO.GetById()` |

### 4.4. Đánh giá cơ chế Rollback

**Điểm mạnh:**
- Rollback cho cả 2 bảng: HIS_TRANSACTION và HIS_TRANS_REQ
- Lưu trạng thái trước update qua `beforeUpdateHisTransactions`
- Rollback cũng gọi DAO trực tiếp → không bị chặn bởi validation khóa hồ sơ

**Rủi ro tiềm ẩn:**

| # | Rủi ro | Mô tả | Mức độ |
|---|--------|-------|--------|
| 1 | **Bank đã chuyển tiền** | Tại thời điểm rollback, ngân hàng có thể đã xử lý lệnh MakeTransfer thành công. Rollback chỉ xóa record DB, KHÔNG hoàn tiền từ ngân hàng | **Cao** |
| 2 | **Rollback thất bại** | Nếu DB connection đã mất, rollback cũng sẽ thất bại → chỉ ghi log warn | **Cao** |
| 3 | **Không có DB transaction** | Các thao tác Create/Update/Rollback không nằm trong cùng một DB transaction | **Trung bình** |

---

## 5. Sơ đồ luồng hoàn chỉnh

```
Client gửi POST /api/HisTransReq/CreateRepay
│
├─ [Validation Phase]
│   ├─ Validate required fields (TransReqType, BenAccount, Amount, ...)
│   ├─ Verify license QR_PAYMENT
│   ├─ Lấy Bank OAuth token (chưa hết hạn)
│   ├─ Verify Treatment tồn tại
│   ├─ Verify Transaction tồn tại (nếu BY_REPAY_BY_TRANSACTION)
│   │   └─ Transaction.TRANS_REQ_ID phải NULL (chưa có yêu cầu trước đó)
│   │   └─ Transaction.TRANSACTION_TYPE_ID phải = ID__HU (hoàn ứng)
│   └─ Validate bank repay config
│
├─ [Bank Transfer Phase]
│   └─ Gọi BankHub.MakeTransfer()
│       ├─ NULL response → Thất bại "Gọi ngân hàng thất bại"
│       ├─ Error 401 → "Token không hợp lệ"
│       ├─ Error khác → Hiển thị error description từ bank
│       ├─ result.ok = false → Hiển thị message từ bank
│       └─ Có refNo → Tiếp tục xử lý DB ✓
│
├─ [DB Processing Phase]
│   ├─ Tạo HIS_TRANS_REQ
│   │   ├─ AMOUNT = transaction.AMOUNT hoặc sdo.Amount
│   │   ├─ TRANS_REQ_STT_ID = REQUEST
│   │   ├─ BANK_REF_NO = refNo từ bank
│   │   ├─ BANK_QUERY_STATUS = PENDING_APPROVAL
│   │   └─ TDL_* fields từ treatment
│   │
│   └─ Cập nhật HIS_TRANSACTION  ← **Điểm có thể thất bại**
│       ├─ TRANS_REQ_ID = HIS_TRANS_REQ.ID
│       └─ IS_ACTIVE = 0 (khóa)
│
├─ [Success] → Trả về HIS_TRANS_REQ
│
└─ [Failure/Exception] → Rollback
    ├─ hisTransactionUpdate.RollbackData()  → Khôi phục HIS_TRANSACTION
    └─ hisTransReqCreate.RollbackData()     → Xóa HIS_TRANS_REQ đã tạo
```

---

## 6. Các bảng DB liên quan

| Bảng | Vai trò | Thay đổi trong CreateRepay |
|------|---------|---------------------------|
| `HIS_TRANS_REQ` | Yêu cầu chuyển khoản | **INSERT** mới record |
| `HIS_TRANSACTION` | Giao dịch tài chính | **UPDATE** set TRANS_REQ_ID, IS_ACTIVE=0 |
| `HIS_TREATMENT` | Hồ sơ điều trị | **READ** only (lấy TDL_* fields) |
| `HIS_BANK_OAUTH` | Token xác thực ngân hàng | **READ** only |

---

## 7. Input/Output chi tiết

### 7.1. TransReqCreateSDO (Input)

| Field | Type | Bắt buộc | Mô tả |
|-------|------|----------|-------|
| TreatmentId | long? | Có | ID hồ sơ điều trị |
| TransReqType | long | Có | `BY_REPAY_BY_TRANSACTION` hoặc `BY_REPAY_REQ` |
| TransactionId | long? | Có (nếu BY_REPAY_BY_TRANSACTION) | ID giao dịch cần hoàn ứng |
| Amount | decimal? | Có (> 0) | Số tiền hoàn ứng |
| BankCode | string | Có | Mã ngân hàng nguồn |
| SourceAccount | string | Không | Tài khoản nguồn |
| BenAccount | string | Có | Tài khoản thụ hưởng |
| BenAccountName | string | Có | Tên tài khoản thụ hưởng |
| BenBankCode | string | Có | Mã ngân hàng thụ hưởng |
| BenDescription | string | Không | Nội dung chuyển khoản |
| RequestRoomId | long? | Không | Phòng yêu cầu |

### 7.2. HIS_TRANS_REQ (Output)

Record được tạo mới với các thông tin:
- `AMOUNT`: Số tiền (từ transaction hoặc SDO)
- `TRANS_REQ_STT_ID`: REQUEST (đang yêu cầu)
- `BANK_REF_NO`: Mã tham chiếu từ ngân hàng
- `BANK_QUERY_STATUS`: PENDING_APPROVAL
- `TDL_*`: Thông tin bệnh nhân/điều trị

---

## 8. File liên quan

| File | Vị trí | Vai trò |
|------|--------|---------|
| Controller | `MOS.API/Controllers/HisTransReqController.cs` (dòng 620-640) | Endpoint API |
| Manager | `MOS.MANAGER/HisTransReq/HisTransReqManager.cs` (dòng 691-713) | Điều phối |
| Business Logic | `MOS.MANAGER/HisTransReq/CreateRepay/HisTransReqCreateRepay.cs` | Xử lý chính |
| Validation | `MOS.MANAGER/HisTransReq/CreateRepay/HisTransReqCreateRepayCheck.cs` | Kiểm tra đầu vào |
| TransReq Create | `MOS.MANAGER/HisTransReq/HisTransReqCreate.cs` | Tạo record HIS_TRANS_REQ |
| Transaction Update | `MOS.MANAGER/HisTransaction/HisTransactionUpdate.cs` | Cập nhật HIS_TRANSACTION |
| SDO | `MOS.SDO/TransReqCreateSDO.cs` | Data transfer object |
| Entity | `MOS.EFMODEL/DataModels/HIS_TRANS_REQ.cs` | Entity model |
| Entity | `MOS.EFMODEL/DataModels/HIS_TRANSACTION.cs` | Entity model |
