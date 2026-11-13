# Kế hoạch triển khai API RepayLock

## 1. Tổng quan

Tạo API **RepayLock** cho giao dịch hoàn ứng (Repay - `TRANSACTION_TYPE_ID = ID__HU`), nghiệp vụ tương tự **BillLock** (khóa giao dịch thanh toán - `TRANSACTION_TYPE_ID = ID__TT`).

### Hiện trạng
- **BillLock / BillUnlock**: Đã có đầy đủ (khóa/mở khóa giao dịch thanh toán `ID__TT`)
- **RepayUnlock**: Đã có (mở khóa giao dịch hoàn ứng `ID__HU`)
- **RepayLock**: **CHƯA CÓ** - cần tạo mới

### Mục tiêu
Tạo endpoint `RepayLock` để khóa giao dịch hoàn ứng, đảm bảo logic nhất quán với BillLock nhưng áp dụng cho loại giao dịch hoàn ứng (`ID__HU`).

---

## 2. Phân tích nghiệp vụ BillLock (mẫu tham chiếu)

### Flow BillLock
1. Nhận `id` (transaction ID)
2. Kiểm tra `id > 0`
3. Lấy transaction theo ID
4. Validate:
   - `TRANSACTION_TYPE_ID == ID__TT` (phải là giao dịch thanh toán)
   - `IS_ACTIVE == TRUE` (đang mở khóa)
   - `IS_CANCEL != TRUE` (chưa bị hủy)
5. Cập nhật transaction:
   - `IS_ACTIVE = FALSE` (khóa)
   - `UNLOCK_TIME = null`
   - Khôi phục thông tin thu ngân trước đó (từ `BEFORE_UL_*`)
6. Cập nhật `HIS_SERE_SERV_BILL`: `SET IS_ACTIVE = 0 WHERE BILL_ID = {id}`
7. Ghi event log: `HisTransaction_KhoaGiaoDichThanhToan`

### Flow BillUnlock (tham khảo thêm)
- Nhận `TransactionLockSDO` (TransactionId, RequestRoomId)
- Validate SDO, workplace, QR payment
- Cập nhật `IS_ACTIVE = TRUE`, lưu thông tin thu ngân cũ, ghi thu ngân mới
- Cập nhật `HIS_SERE_SERV_BILL`: `SET IS_ACTIVE = 1`
- Ghi event log

---

## 3. Thiết kế API RepayLock

### 3.1. Endpoint

| Thuộc tính | Giá trị |
|---|---|
| **Route** | `api/HisTransaction/RepayLock` |
| **HTTP Method** | POST |
| **ActionName** | `RepayLock` |
| **Input** | `ApiParam<long>` (transaction ID) |
| **Output** | `ApiResultObject<HIS_TRANSACTION>` |

### 3.2. Logic nghiệp vụ RepayLock

1. Nhận `id` (transaction ID)
2. Kiểm tra `id > 0`
3. Lấy transaction theo ID từ DB
4. **Validate**:
   - `TRANSACTION_TYPE_ID == ID__HU` (phải là giao dịch hoàn ứng)
   - `IS_ACTIVE == TRUE` (đang ở trạng thái mở khóa)
   - `IS_CANCEL != TRUE` (chưa bị hủy)
5. **Cập nhật transaction**:
   - `IS_ACTIVE = FALSE` (khóa)
   - `UNLOCK_TIME = null`
   - Khôi phục thông tin thu ngân gốc từ `BEFORE_UL_CASHIER_*` (nếu có):
     - `CASHIER_ROOM_ID = BEFORE_UL_CASHIER_ROOM_ID` (khôi phục phòng thu ngân gốc)
     - `CASHIER_LOGINNAME = BEFORE_UL_CASHIER_LOGINNAME` (khôi phục login thu ngân gốc)
     - `CASHIER_USERNAME = BEFORE_UL_CASHIER_USERNAME` (khôi phục tên thu ngân gốc)
   - Xóa các trường backup sau khi khôi phục:
     - `BEFORE_UL_CASHIER_ROOM_ID = null`
     - `BEFORE_UL_CASHIER_LOGINNAME = null`
     - `BEFORE_UL_CASHIER_USERNAME = null`
6. Ghi **event log**: `HisTransaction_KhoaGiaoDichHoanUng`
7. Trả về transaction đã cập nhật

> **Lưu ý**: Khác với BillLock, RepayLock **KHÔNG** cần cập nhật bảng `HIS_SERE_SERV_BILL` vì giao dịch hoàn ứng không liên kết trực tiếp với sere_serv_bill (RepayUnlock hiện tại cũng không cập nhật bảng này).

---

## 4. Danh sách file cần tạo/sửa

### 4.1. File cần TẠO MỚI

| # | File | Mô tả |
|---|---|---|
| 1 | `MOS.MANAGER/HisTransaction/Repay/RepayLock/HisTransactionRepayLock.cs` | Logic nghiệp vụ khóa giao dịch hoàn ứng |
| 2 | `MOS.MANAGER/HisTransaction/Repay/RepayLock/HisTransactionRepayLockCheck.cs` | Validation cho RepayLock |

### 4.2. File cần SỬA

| # | File | Thay đổi |
|---|---|---|
| 1 | `MOS.API/Controllers/HisTransactionController.cs` | Thêm endpoint `RepayLock` |
| 2 | `MOS.MANAGER/HisTransaction/HisTransactionManager.cs` | Thêm method `RepayLock()` |

### 4.3. File có thể cần sửa (tùy thuộc vào EventLog)

| # | File | Thay đổi |
|---|---|---|
| 1 | `MOS.LibraryEventLog/EventLog.cs` | Thêm enum `HisTransaction_KhoaGiaoDichHoanUng` (nếu chưa có) |

---

## 5. Chi tiết triển khai

### 5.1. Controller - `HisTransactionController.cs`

Thêm endpoint mới (đặt gần endpoint RepayUnlock, khoảng dòng 788):

```csharp
[HttpPost]
[ActionName("RepayLock")]
public ApiResult RepayLock(ApiParam<long> param)
{
    ApiResultObject<HIS_TRANSACTION> result = new ApiResultObject<HIS_TRANSACTION>();
    if (param != null)
    {
        HisTransactionManager mng = new HisTransactionManager(param.CommonParam);
        result = mng.RepayLock(param.ApiData);
    }
    return new ApiResult(result, this.ActionContext);
}
```

### 5.2. Manager - `HisTransactionManager.cs`

Thêm method (đặt trước method RepayUnlock):

```csharp
[Logger]
public ApiResultObject<HIS_TRANSACTION> RepayLock(long id)
{
    ApiResultObject<HIS_TRANSACTION> result = null;
    try
    {
        bool valid = true;
        bool isSuccess = true;
        valid = valid && IsNotNull(param);
        HIS_TRANSACTION resultData = null;
        if (valid)
        {
            isSuccess = new HisTransactionRepayLock(param).Run(id, ref resultData);
        }
        result = this.PackResult(resultData, isSuccess);
    }
    catch (Exception ex)
    {
        LogSystem.Error(ex);
        param.HasException = true;
    }
    return result;
}
```

### 5.3. Logic - `HisTransactionRepayLock.cs` (TẠO MỚI)

```csharp
using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransaction.Repay.RepayLock
{
    class HisTransactionRepayLock : BusinessBase
    {
        private List<HIS_TRANSACTION> lstRecentTransaction = new List<HIS_TRANSACTION>();

        internal HisTransactionRepayLock(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(long id, ref HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRANSACTION transaction = null;
                HisTransactionRepayLockCheck checker = new HisTransactionRepayLockCheck(param);
                valid = valid && IsGreaterThanZero(id);
                valid = valid && checker.VerifyTransaction(id, ref transaction);

                if (valid)
                {
                    this.ProcessTransaction(transaction);
                    resultData = transaction;
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisTransaction_KhoaGiaoDichHoanUng)
                        .TreatmentCode(transaction.TDL_TREATMENT_CODE)
                        .TransactionCode(transaction.TRANSACTION_CODE)
                        .Run();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                resultData = null;
                result = false;
            }
            return result;
        }

        private void ProcessTransaction(HIS_TRANSACTION transaction)
        {
            Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
            var recent = Mapper.Map<HIS_TRANSACTION>(transaction);
            lstRecentTransaction.Add(recent);

            transaction.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
            transaction.UNLOCK_TIME = null;

            // Khôi phục thông tin thu ngân gốc từ BEFORE_UL_* (nếu có)
            if (transaction.BEFORE_UL_CASHIER_ROOM_ID != null)
            {
                transaction.CASHIER_ROOM_ID = transaction.BEFORE_UL_CASHIER_ROOM_ID ?? 0;
            }
            if (transaction.BEFORE_UL_CASHIER_LOGINNAME != null)
            {
                transaction.CASHIER_LOGINNAME = transaction.BEFORE_UL_CASHIER_LOGINNAME;
            }
            if (transaction.BEFORE_UL_CASHIER_USERNAME != null)
            {
                transaction.CASHIER_USERNAME = transaction.BEFORE_UL_CASHIER_USERNAME;
            }

            // Xóa BEFORE_UL_* sau khi đã khôi phục, để cycle Lock/Unlock tiếp theo hoạt động đúng
            transaction.BEFORE_UL_CASHIER_ROOM_ID = null;
            transaction.BEFORE_UL_CASHIER_LOGINNAME = null;
            transaction.BEFORE_UL_CASHIER_USERNAME = null;

            if (!DAOWorker.HisTransactionDAO.Update(transaction))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_CapNhatThatBai);
                throw new Exception("Cap nhat thong tin HisTransaction that bai." + LogUtil.TraceData("Data", transaction));
            }
        }

        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(lstRecentTransaction))
                {
                    if (!new HisTransactionUpdate(param).UpdateList(this.lstRecentTransaction))
                    {
                        LogSystem.Warn("Rollback du lieu HisTransaction that bai, can kiem tra lai."
                            + LogUtil.TraceData("HisTransactions", this.lstRecentTransaction));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
```

### 5.4. Check - `HisTransactionRepayLockCheck.cs` (TẠO MỚI)

```csharp
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;

namespace MOS.MANAGER.HisTransaction.Repay.RepayLock
{
    class HisTransactionRepayLockCheck : BusinessBase
    {
        internal HisTransactionRepayLockCheck()
            : base()
        {
        }

        internal HisTransactionRepayLockCheck(CommonParam param)
            : base(param)
        {
        }

        public bool VerifyTransaction(long id, ref HIS_TRANSACTION transaction)
        {
            bool valid = true;
            try
            {
                transaction = new HisTransactionGet().GetById(id);
                if (transaction == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    LogSystem.Warn("Khong tim thay giao dich hoan ung voi id: " + id);
                    return false;
                }

                // Phải là giao dịch hoàn ứng (ID__HU)
                if (transaction.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhaiHoanUng);
                    LogSystem.Warn("Khong phai giao dich hoan ung");
                    return false;
                }

                // Phải đang ở trạng thái mở khóa (IS_ACTIVE = TRUE)
                if (transaction.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                    LogSystem.Warn("Giao dich dang bi khoa");
                    return false;
                }

                // Không được hủy
                if (transaction.IS_CANCEL == Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TonTaiGiaoDichDaBiHuy, transaction.TRANSACTION_CODE);
                    LogSystem.Warn("Giao dich da bi huy");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
```

---

## 6. So sánh BillLock vs RepayLock

| Tiêu chí | BillLock | RepayLock |
|---|---|---|
| Transaction Type | `ID__TT` (Thanh toán) | `ID__HU` (Hoàn ứng) |
| Input | `long id` | `long id` |
| Output | `HIS_TRANSACTION` | `HIS_TRANSACTION` |
| Set IS_ACTIVE | `FALSE` | `FALSE` |
| Clear UNLOCK_TIME | `null` | `null` |
| Restore CASHIER_* tu BEFORE_UL_* | Co | Co |
| Clear BEFORE_UL_* sau restore | **Khong** | **Co** (reset ve null) |
| Update HIS_SERE_SERV_BILL | **Co** (`IS_ACTIVE = 0`) | **Khong** (khong lien ket) |
| Event Log | `KhoaGiaoDichThanhToan` | `KhoaGiaoDichHoanUng` |
| Rollback mechanism | Khong co | **Co** (theo mau RepayUnlock) |
| Tach file rieng | Khong (trong HisTransactionLock.cs) | **Co** (RepayLock folder rieng) |

---

## 7. Thứ tự triển khai

1. Kiểm tra EventLog enum `HisTransaction_KhoaGiaoDichHoanUng` đã tồn tại chưa, tạo nếu cần
2. Tạo `HisTransactionRepayLockCheck.cs`
3. Tạo `HisTransactionRepayLock.cs`
4. Thêm method `RepayLock()` vào `HisTransactionManager.cs`
5. Thêm using namespace `MOS.MANAGER.HisTransaction.Repay.RepayLock` vào Manager
6. Thêm endpoint `RepayLock` vào `HisTransactionController.cs`
7. Build và kiểm tra lỗi compile
8. Test API qua Postman/Swagger

---

## 8. Test plan

### Test cases:
1. **Happy path**: Gọi RepayLock với transaction ID hợp lệ (loại HU, IS_ACTIVE=TRUE, chưa hủy) -> Thành công, IS_ACTIVE=FALSE
2. **Sai loại giao dịch**: Gọi với transaction loại TT -> Thất bại, message "Không phải giao dịch hoàn ứng"
3. **Đã khóa**: Gọi với transaction IS_ACTIVE=FALSE -> Thất bại, message "Dữ liệu đang bị khóa"
4. **Đã hủy**: Gọi với transaction IS_CANCEL=TRUE -> Thất bại, message "Giao dịch đã bị hủy"
5. **ID không tồn tại**: Gọi với ID không có trong DB -> Thất bại
6. **ID <= 0**: Gọi với ID = 0 hoặc âm -> Thất bại
7. **Lock rồi Unlock**: RepayLock -> RepayUnlock -> Kiểm tra flow hoàn chỉnh
