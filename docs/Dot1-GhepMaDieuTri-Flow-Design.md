# Đợt 1 – Ghép mã điều trị khi "Tạo hồ sơ mới": luồng xử lý & phạm vi sửa

**Ngày:** 2026-08-03 (bản 2 – cập nhật theo trạng thái trigger đang chạy production)
**Tài liệu gốc:** [LuuTruBenhAnNgoaiTru-Analysis-Design.md](LuuTruBenhAnNgoaiTru-Analysis-Design.md) (phân tích & thiết kế tổng thể)
**Thành phần triển khai:** D2 + D3a + hoàn nguyên trigger | **Lỗi xử lý:** L1, L2, L3, L9 | **Đáp ứng:** mục 3, mục 4.1
**Trạng thái:** thiết kế, **chưa sửa code**

---

## 0. Thay đổi so với bản 1

Bản 1 giả định trigger `HIS_TREATMENT_11` **không chạy** ở nhánh INSERT. Kiểm tra lại mã nguồn trigger đang chạy production cho thấy **ngược lại**: nhánh nối mã **có** chạy khi INSERT, và đang **làm hỏng dữ liệu**. Vì vậy:

| | Bản 1 | Bản 2 |
|---|---|---|
| Bản chất lỗi | "Mất mã" – trigger không chạy | **"Hỏng dữ liệu"** – trigger chạy nhưng nối sai |
| Phạm vi Đợt 1 | 3 file code | 3 file code **+ 1 DDL hoàn nguyên trigger** |
| Mức cấp thiết | Trung bình | **Cao** – đang có mất dữ liệu ICD của hồ sơ |
| Rollback bù trừ | Chưa tính đến | Bổ sung `RollbackData()` cho helper |

---

## 1. Trạng thái production hiện tại – trigger đang gây hư hại

Trigger đã được sửa thành `BEFORE INSERT OR UPDATE`. Khi INSERT, **mọi `:OLD.*` đều NULL**, nên:

```sql
IF (:OLD.MEDI_RECORD_ID IS NULL OR :NEW.MEDI_RECORD_ID IS NOT NULL) THEN   -- TRUE khi INSERT
    V_CHECK := 1;
    SELECT ... INTO ... FROM HIS_MEDI_RECORD WHERE ID = :NEW.MEDI_RECORD_ID;  -- OK, dong da ton tai
    IF :OLD.MEDI_RECORD_ID IS NULL THEN                                    -- TRUE khi INSERT
        -- => NHANH NOI MA CO CHAY
```

Trace INSERT đợt điều trị mới (hồ sơ đã có `TDL_TREATMENT_CODES = 'T1'`, `TDL_TREATMENT_IN_CODES = 'IC1'`):

| Cột | `:NEW.*` lúc INSERT | Kết quả trigger ghi | Đánh giá |
|---|---|---|---|
| `TDL_TREATMENT_CODES` | `TREATMENT_CODE` = **NULL** nếu trigger sinh mã chạy sau | `'T1' \|\| ',' \|\| NULL` = **`'T1,'`** | ❌ Dấu phẩy thừa, mất mã |
| `TDL_TREATMENT_IN_CODES` | `IN_CODE` = **`'IC1'`** – trùng mã cũ, do các đợt cùng năm **dùng chung số vào viện** | `'IC1' \|\| ',' \|\| 'IC1'` = **`'IC1,IC1'`** | ❌ **Chắc chắn trùng** |
| `TDL_STORE_BORDEREAU_CODES` | NULL (mã bảng kê gán sau) | NULL hoặc `'ABC,'` | ❌ Mất / bẩn |
| `ICD_CODE`, `ICD_NAME`, `ICD_SUB_CODE`, `ICD_TEXT`, `END_ROOM_ID`, `END_DEPARTMENT_ID` | NULL (đợt mới chưa có chẩn đoán) | Ghi NULL vào hồ sơ | 🔴 **Xóa trắng dữ liệu hồ sơ** |

**Ba mức độ khác nhau:**

1. **`IN_CODE` trùng: chắc chắn đang xảy ra.** `IN_CODE` được gán ở tầng C# ([NewTreatmentMaker.cs:164](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L164)) nên `:NEW.IN_CODE` luôn có giá trị lúc INSERT, và bằng đúng số vào viện của đợt trước ⇒ nối mù là trùng. Không phụ thuộc thứ tự trigger.
2. **`TREATMENT_CODE` rỗng: phụ thuộc thứ tự trigger.** `TREATMENT_CODE` **không** được set ở tầng C# ([MANAGER/HisTreatmentCreate.cs:47-72](../MOS.MANAGER/HisTreatment/Create/HisTreatmentCreate.cs#L47-L72)) cũng **không** ở tầng DAO ([DAO/HisTreatmentCreate.cs](../MOS.DAO/HisTreatment/HisTreatmentCreate.cs)) ⇒ do DB sinh. Oracle không đảm bảo thứ tự giữa các trigger `BEFORE INSERT` cùng cấp trừ khi khai báo `FOLLOWS`.
3. **Xóa trắng ICD của hồ sơ: đang mất dữ liệu.** Đây là hạng mục cấp thiết nhất, và là lý do Đợt 1 phải bao gồm việc hoàn nguyên trigger.

**Kiểm tra ngay trên production:**

```sql
-- (a) Chuoi bi ban: dau phay thua hoac phan tu rong
SELECT ID, STORE_CODE, TDL_TREATMENT_CODES, TDL_TREATMENT_IN_CODES
FROM   HIS_MEDI_RECORD
WHERE  TDL_TREATMENT_CODES    LIKE '%,,%' OR TDL_TREATMENT_CODES    LIKE '%,'
   OR  TDL_TREATMENT_IN_CODES LIKE '%,,%' OR TDL_TREATMENT_IN_CODES LIKE '%,';

-- (b) So vao vien bi lap trong cung mot ho so
SELECT ID, STORE_CODE, TDL_TREATMENT_IN_CODES
FROM   HIS_MEDI_RECORD
WHERE  REGEXP_COUNT(TDL_TREATMENT_IN_CODES, '[^,]+') >
       (SELECT COUNT(DISTINCT C) FROM (
            SELECT REGEXP_SUBSTR(TDL_TREATMENT_IN_CODES, '[^,]+', 1, LEVEL) C
            FROM DUAL CONNECT BY LEVEL <= REGEXP_COUNT(TDL_TREATMENT_IN_CODES, '[^,]+')));

-- (c) Ho so bi xoa trang ICD nhung cac dot dieu tri van co ICD
SELECT M.ID, M.STORE_CODE, M.ICD_CODE
FROM   HIS_MEDI_RECORD M
WHERE  M.ICD_CODE IS NULL
AND    EXISTS (SELECT 1 FROM HIS_TREATMENT T
               WHERE T.MEDI_RECORD_ID = M.ID AND T.ICD_CODE IS NOT NULL);

-- (d) Thu tu trigger tren HIS_TREATMENT
SELECT TRIGGER_NAME, TRIGGERING_EVENT, TRIGGER_TYPE, STATUS
FROM   USER_TRIGGERS WHERE TABLE_NAME = 'HIS_TREATMENT';
SELECT * FROM USER_TRIGGER_ORDERING WHERE TRIGGER_NAME = 'HIS_TREATMENT_11';
```

---

## 2. Vì sao sửa phần này trước

| Tiêu chí | Đánh giá |
|---|---|
| Đang mất dữ liệu | 🔴 **Có** – ICD của hồ sơ bị xóa trắng mỗi lần "Tạo hồ sơ mới" |
| Đúng phàn nàn của khoa | ✅ Lỗi mục 3 – mã điều trị không vào Tủ bệnh án |
| Phủ bao nhiêu ca thực tế | ✅ 11/12 tháng trong năm (trừ ca chuyển năm – Đợt 2) |
| Phụ thuộc câu hỏi nghiệp vụ đang chờ | ✅ **Không** – không cần Q1/Q2/Q3 |
| Thay đổi hành vi đang chạy | ✅ Chỉ hoàn nguyên về trạng thái trước khi sửa trigger |
| Chạm dữ liệu lịch sử | ✅ Không (việc dọn dữ liệu thuộc Đợt 4) |

---

## 3. Phạm vi Đợt 1

### 3.1. Làm

| # | Việc | Mục đích |
|---|---|---|
| **1** | **Hoàn nguyên trigger về `BEFORE UPDATE`** | Dừng ngay việc xóa trắng ICD, dấu phẩy thừa, trùng `IN_CODE` |
| **2** | Thêm `HisMediRecordTdlCodeUpdater` – nối mã **idempotent**, có `RollbackData()` | Bù đúng phần việc mà trigger vừa bị hoàn nguyên không còn làm |
| **3** | `NewTreatmentMaker`: ghép mã sau INSERT (giới hạn cùng năm) + đăng ký rollback | Đóng lỗi L1 một cách tin cậy, không phụ thuộc thứ tự trigger |

Việc 1 và 2+3 **phải đi cùng nhau**: hoàn nguyên trigger mà không có 2+3 sẽ quay lại đúng lỗi ban đầu (mất mã).

### 3.2. Không làm (để các đợt sau)

| Không làm | Lý do | Đợt |
|---|---|---|
| Viết lại trigger cho đúng và đủ (L3, L4, L5, L10) | Ảnh hưởng toàn hệ thống → tách đợt riêng | 3 |
| Sửa gán `MEDI_RECORD_ID` khi chuyển năm (L8) | Cần tạo dòng lưu trữ + số lưu trữ năm mới → phụ thuộc Q1, Q3 | 2 |
| Ràng buộc năm khi tái dùng số vào viện (L6, L6b) | Thay đổi hành vi đang chạy → cần thông báo trước | 2 |
| Sửa khóa tìm hồ sơ lưu trữ (L7) | Phụ thuộc Q1 | 2 |
| Cảnh báo trùng hồ sơ trong năm | Cần bổ sung message vào danh mục | 3 |
| Dọn dữ liệu đã hỏng (mục 1), ràng buộc unique | Phải sau khi code đã đúng | 4 |
| Mã loại KCB 08 | Phụ thuộc Q5, Q6 | 5 |

---

## 4. Mô hình giao dịch của API – nền tảng cho thiết kế

API kết thúc điều trị **không chạy trong một DB transaction**. Không có `TransactionScope`; thay vào đó là **rollback bù trừ thủ công** ([RollBackData:2022-2040](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L2022-L2040)):

```csharp
internal void RollBackData()
{
    this.ssUpdateProcessor.RollbackData();
    this.newTreatmentMaker.Rollback();        // xoa dot dieu tri moi
    this.hisTreatmentUpdate.RollbackData();
    this.hisMediRecordCreate.RollbackData();  // xoa ho so benh an vua tao
    ...
}
```

⇒ Mỗi bước ghi là một đơn vị độc lập, đã có hiệu lực ngay. **Mọi phần ghi mới phải có nhánh bù trừ tương ứng**, nếu không sẽ để lại dữ liệu rác khi nghiệp vụ rollback. Đây là lý do thành phần mới bắt buộc phải có `RollbackData()` (xem P1 ở mục 8).

---

## 5. Luồng xử lý hiện tại (as-is)

Kịch bản: kết thúc điều trị **có tích "Tạo hồ sơ mới"**.

```
[FE] Man hinh "Ket thuc dieu tri"
     IsCreateNewTreatment = true
     NewTreatmentInTime   = 01/<thang sau> 06:00:00
              |
              v
HisTreatmentFinish.FinishWithoutValidate            (HisTreatmentFinish.cs:171)
              |
   (1) ProcessMediRecord                            (:232 -> :720)
       - Tim HIS_MEDI_RECORD cua BN theo PROGRAM_ID + PATIENT_ID + nam
       - Khong co thi INSERT moi (co sinh STORE_CODE)
       - Gan treatment.MEDI_RECORD_ID vao object in-memory       (:849)
              |
              v
   (2) ProcessTreatment                             (:234 -> :662)
       - UPDATE HIS_TREATMENT cho dot DANG ket thuc              (:699)
              |
              +---> TRIGGER FIRE (UPDATE): :OLD.MEDI_RECORD_ID = NULL
              |     -> noi ma dot nay vao TDL_TREATMENT_CODES     [OK]
              v
   (3) MakeNewTreatment                             (:240)
       -> NewTreatmentMaker.ProcessTreatment                     (NewTreatmentMaker.cs:94)
              |
              +-- newTreat.MEDI_RECORD_ID = mediRecord.ID        (:170)  <-- gan san
              +-- newTreat.STORE_CODE     = mediRecord.STORE_CODE(:168)
              +-- SetInCode(...)  -> IN_CODE = DUNG LAI so cua dot truoc  (:164)
              |
              v
       INSERT HIS_TREATMENT                                      (:175)
              |
              +---> TRIGGER FIRE (INSERT): moi :OLD.* deu NULL
              |     -> vao nhanh noi ma, nhung:
              |        TREATMENT_CODE co the con NULL  -> 'T1,'       [X] ban
              |        IN_CODE trung so cu             -> 'IC1,IC1'   [X] trung
              |        ICD_* cua :NEW deu NULL         -> ghi NULL    [!] MAT DU LIEU
              v
   (4) Dong benh an (neu tich)                      (:255)
       - UPDATE HIS_MEDI_RECORD SET IS_NOT_STORED = NULL
       - CHAY SAU buoc (3) => dot dieu tri moi bi gan vao ho so DA DONG KHO
```

---

## 6. Luồng xử lý sau khi sửa (to-be)

Bước (1), (2), (4) **giữ nguyên hoàn toàn**. Trigger không còn chạy ở INSERT. Bước (3) được bổ sung:

```
   (3) MakeNewTreatment -> NewTreatmentMaker.ProcessTreatment
              |
              +-- (GIU NGUYEN) gan MEDI_RECORD_ID / STORE_CODE / EMR_COVER_TYPE_ID
              +-- (GIU NGUYEN) SetInCode(newTreat, newTreat.IN_TIME, ...)
              |
              v
       INSERT HIS_TREATMENT                                      (:175)
              |
              +---> TRIGGER: da hoan nguyen ve BEFORE UPDATE -> KHONG chay
              |             => khong con xoa trang ICD, khong con lam ban chuoi
              v
       HisTreatmentInCode.FinishDB(newTreat)                     (:179)
              |
              v
   +==========================================================================+
   |  [MOI]  newTreat.MEDI_RECORD_ID co gia tri VA mediRecord != null ?       |
   +==========================================================================+
              |                                       |
             CO                                    KHONG
              |                                       |
              v                                       v
   +==========================================================================+   Bo qua
   |  [MOI]  nam(newTreat.IN_TIME) == nam luu tru cua mediRecord ?            |
   |         (nguyen tac D0: dot dieu tri thuoc dong luu tru cua nam bat dau) |
   +==========================================================================+
              |                                       |
             CUNG NAM                            KHAC NAM
              |                                       |
              v                                       v
   Truy van lai dot vua tao                    Bo qua + LogSystem.Warn
   HisTreatmentGet().GetById(newTreat.ID)      Ly do: khong ghi ma cua nam moi
   -> lay TREATMENT_CODE do DB sinh             vao dong luu tru nam cu
              |                                 (yeu cau 4.4 - Dot 2 xu ly)
              v
   HisMediRecordTdlCodeUpdater.AppendCodes(mediRecordId, created)
     - chuan hoa chuoi (bo phan tu rong: 'T1,' -> 'T1')
     - noi TREATMENT_CODE      neu chua co
     - noi IN_CODE             neu chua co   (khu trung - L9)
     - noi STORE_BORDEREAU_CODE neu chua co
     - khong doi -> khong phat UPDATE
     - GHI NHAN nhung ma DA THUC SU them, phuc vu rollback
              |
              v
       UPDATE HIS_MEDI_RECORD
       SET TDL_TREATMENT_CODES, TDL_TREATMENT_IN_CODES, TDL_STORE_BORDEREAU_CODES

   --- Khi nghiep vu that bai ---
   HisTreatmentFinish.RollBackData() -> newTreatmentMaker.Rollback()
              |
              +--> [MOI] tdlCodeUpdater.RollbackData()
                        - go DUNG nhung ma minh da them (khong go ma cua dot khac)
```

### Bảng quyết định

| `MEDI_RECORD_ID` | năm(`IN_TIME`) vs năm lưu trữ | Hành động Đợt 1 | Kết quả |
|---|---|---|---|
| Có | **Bằng nhau** | Ghép mã (idempotent) + ghi nhận để rollback | ✅ Mã mới lên Tủ bệnh án, chuỗi được chuẩn hóa |
| Có | Khác nhau | Bỏ qua + ghi log cảnh báo | ⚠️ Giữ nguyên hiện trạng – Đợt 2 xử lý |
| Không (null) | – | Bỏ qua | Không có hồ sơ để ghép |

### Vì sao phải khử trùng

Các đợt điều trị ngoại trú trong cùng năm **dùng chung một số vào viện** – thiết kế nghiệp vụ có chủ đích ([HisTreatmentInCode.cs:151-172](../MOS.MANAGER/HisTreatment/Update/HisTreatmentInCode.cs#L151-L172)). Nối mù thì sau 12 tháng `TDL_TREATMENT_IN_CODES` thành:

```
000322/K35/02/26,000322/K35/02/26, ... (lap 12 lan)
```

Đây **không phải rủi ro giả định** – trigger hiện tại đang tạo ra đúng chuỗi này. ⇒ Idempotent là **bắt buộc**.

---

## 7. Danh sách thay đổi cụ thể

### 7.1. DDL – hoàn nguyên trigger về `BEFORE UPDATE`

Chỉ đổi dòng khai báo, **giữ nguyên toàn bộ phần thân** (thân hiện tại đã chạy đúng cho mọi luồng UPDATE trước khi có thay đổi):

```sql
CREATE OR REPLACE TRIGGER "HIS_RS"."HIS_TREATMENT_11"
BEFORE UPDATE ON HIS_TREATMENT FOR EACH ROW   -- bo "INSERT OR"
DECLARE
    ...  -- giu nguyen phan than hien tai
```

Hiệu lực ngay: dừng xóa trắng ICD, dừng làm bẩn chuỗi, dừng trùng `IN_CODE`.

> Việc viết lại phần thân cho đúng và đủ (xử lý được cả INSERT, gỡ mã khi chuyển hồ sơ, không nuốt lỗi) là **D6, Đợt 3**. Đợt 1 chỉ hoàn nguyên để dừng thiệt hại.

### 7.2. File mới – `MOS.MANAGER/HisTreatment/Util/HisMediRecordTdlCodeUpdater.cs`

```csharp
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediRecord;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Util
{
    /// <summary>
    /// Cap nhat danh sach ma cua ho so benh an (HIS_MEDI_RECORD):
    /// TDL_TREATMENT_CODES, TDL_TREATMENT_IN_CODES, TDL_STORE_BORDEREAU_CODES.
    ///
    /// Idempotent: chi noi them khi ma chua ton tai. Bat buoc phai idempotent vi
    /// (1) trigger HIS_TREATMENT_11 cung ghi cac cot nay,
    /// (2) cac dot dieu tri ngoai tru trong cung nam DUNG CHUNG mot IN_CODE.
    ///
    /// Co RollbackData() vi API ket thuc dieu tri khong chay trong DB transaction,
    /// moi phan ghi phai co nhanh bu tru tuong ung.
    /// </summary>
    class HisMediRecordTdlCodeUpdater : BusinessBase
    {
        /// <summary>Cac ma DA THUC SU duoc them vao, phuc vu rollback bu tru</summary>
        private List<AppendedItem> appendedItems = new List<AppendedItem>();

        private class AppendedItem
        {
            internal long MediRecordId { get; set; }
            internal string TreatmentCode { get; set; }
            internal string InCode { get; set; }
            internal string StoreBordereauCode { get; set; }
        }

        internal HisMediRecordTdlCodeUpdater() : base() { }

        internal HisMediRecordTdlCodeUpdater(CommonParam param) : base(param) { }

        /// <summary>Noi ma dot dieu tri / ma vao vien / ma bang ke cua treatment vao ho so benh an</summary>
        internal bool AppendCodes(long mediRecordId, HIS_TREATMENT treatment)
        {
            bool result = false;
            try
            {
                if (!IsGreaterThanZero(mediRecordId) || treatment == null)
                {
                    return true;//khong co du lieu de cap nhat
                }

                HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(mediRecordId);
                if (mediRecord == null)
                {
                    LogSystem.Warn("Khong tim thay HIS_MEDI_RECORD de cap nhat danh sach ma. MediRecordId=" + mediRecordId);
                    return false;
                }

                bool addedTreatmentCode, addedInCode, addedBordereauCode;
                string treatmentCodes = AppendCode(mediRecord.TDL_TREATMENT_CODES,       treatment.TREATMENT_CODE,        out addedTreatmentCode);
                string inCodes        = AppendCode(mediRecord.TDL_TREATMENT_IN_CODES,    treatment.IN_CODE,               out addedInCode);
                string bordereauCodes = AppendCode(mediRecord.TDL_STORE_BORDEREAU_CODES, treatment.STORE_BORDEREAU_CODE,  out addedBordereauCode);

                //Khong co gi thay doi thi khong update (tranh khoa hang ho so vo ich)
                if (string.Equals(treatmentCodes, mediRecord.TDL_TREATMENT_CODES)
                    && string.Equals(inCodes, mediRecord.TDL_TREATMENT_IN_CODES)
                    && string.Equals(bordereauCodes, mediRecord.TDL_STORE_BORDEREAU_CODES))
                {
                    return true;
                }

                if (!DAOWorker.SqlDAO.Execute(
                        "UPDATE HIS_MEDI_RECORD SET TDL_TREATMENT_CODES = :param1, TDL_TREATMENT_IN_CODES = :param2, TDL_STORE_BORDEREAU_CODES = :param3 WHERE ID = :param4",
                        treatmentCodes, inCodes, bordereauCodes, mediRecordId))
                {
                    throw new Exception("Cap nhat danh sach ma cua HIS_MEDI_RECORD that bai. MediRecordId=" + mediRecordId);
                }

                //Chi ghi nhan nhung ma MINH them vao.
                //Vi du IN_CODE da co san (dung chung giua cac dot) thi khong ghi nhan
                //-> rollback se khong go mat so vao vien cua cac dot khac.
                if (addedTreatmentCode || addedInCode || addedBordereauCode)
                {
                    this.appendedItems.Add(new AppendedItem
                    {
                        MediRecordId = mediRecordId,
                        TreatmentCode = addedTreatmentCode ? treatment.TREATMENT_CODE : null,
                        InCode = addedInCode ? treatment.IN_CODE : null,
                        StoreBordereauCode = addedBordereauCode ? treatment.STORE_BORDEREAU_CODE : null
                    });
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Bu tru: go dung nhung ma da them vao (API khong chay trong DB transaction).
        /// Khong go nhung ma von da ton tai truoc do.
        /// </summary>
        internal void RollbackData()
        {
            if (!IsNotNullOrEmpty(this.appendedItems))
            {
                return;
            }
            try
            {
                for (int i = this.appendedItems.Count - 1; i >= 0; i--)
                {
                    AppendedItem item = this.appendedItems[i];

                    HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(item.MediRecordId);
                    if (mediRecord == null)
                    {
                        continue;//dong ho so da bi processor khac xoa -> khong con gi de go
                    }

                    string treatmentCodes = RemoveCode(mediRecord.TDL_TREATMENT_CODES,       item.TreatmentCode);
                    string inCodes        = RemoveCode(mediRecord.TDL_TREATMENT_IN_CODES,    item.InCode);
                    string bordereauCodes = RemoveCode(mediRecord.TDL_STORE_BORDEREAU_CODES, item.StoreBordereauCode);

                    if (!DAOWorker.SqlDAO.Execute(
                            "UPDATE HIS_MEDI_RECORD SET TDL_TREATMENT_CODES = :param1, TDL_TREATMENT_IN_CODES = :param2, TDL_STORE_BORDEREAU_CODES = :param3 WHERE ID = :param4",
                            treatmentCodes, inCodes, bordereauCodes, item.MediRecordId))
                    {
                        LogSystem.Warn("Rollback danh sach ma cua HIS_MEDI_RECORD that bai, can kiem tra lai. MediRecordId=" + item.MediRecordId);
                    }
                }
                this.appendedItems = new List<AppendedItem>();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>So sanh nam bat dau dieu tri voi nam luu tru cua ho so benh an (nguyen tac D0)</summary>
        internal static bool IsSameStoreYear(long inTime, HIS_MEDI_RECORD mediRecord)
        {
            if (mediRecord == null || inTime <= 0)
            {
                return false;
            }

            decimal treatYear;
            if (!decimal.TryParse(inTime.ToString().Substring(0, 4), out treatYear))
            {
                return false;
            }

            decimal storeYear = 0;
            if (mediRecord.VIR_STORE_YEAR.HasValue)
            {
                storeYear = mediRecord.VIR_STORE_YEAR.Value;
            }
            else if (mediRecord.STORE_TIME > 0)
            {
                decimal.TryParse(mediRecord.STORE_TIME.ToString().Substring(0, 4), out storeYear);
            }

            return storeYear > 0 && treatYear == storeYear;
        }

        /// <summary>
        /// Noi mot ma vao chuoi CSV. Bo qua neu ma rong hoac da ton tai.
        /// Dong thoi chuan hoa chuoi: loai bo phan tu rong dang "A,,B" hoac "A,"
        /// (chinh la dang hong do trigger tao ra).
        /// Giu nguyen thu tu cu -> ma moi luon nam cuoi (dung "trinh tu thoi gian phat sinh").
        /// </summary>
        private static string AppendCode(string codes, string code, out bool added)
        {
            added = false;

            List<string> exists = Split(codes);

            if (!string.IsNullOrWhiteSpace(code) && !exists.Contains(code.Trim()))
            {
                exists.Add(code.Trim());
                added = true;
            }

            return Join(exists);
        }

        /// <summary>Go mot ma khoi chuoi CSV</summary>
        private static string RemoveCode(string codes, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return string.IsNullOrWhiteSpace(codes) ? codes : Join(Split(codes));
            }

            List<string> exists = Split(codes);
            exists.RemoveAll(o => o == code.Trim());
            return Join(exists);
        }

        private static List<string> Split(string codes)
        {
            return string.IsNullOrWhiteSpace(codes)
                ? new List<string>()
                : codes.Split(',').Select(o => o.Trim()).Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
        }

        private static string Join(List<string> codes)
        {
            return codes != null && codes.Count > 0 ? string.Join(",", codes) : null;
        }
    }
}
```

### 7.3. Sửa – `NewTreatmentMaker` (3 điểm)

**(a) Thêm field và khởi tạo** – [NewTreatmentMaker.cs:21-49](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L21-L49)

```csharp
        private HisTreatmentCreate hisTreatmentCreate;
        private HisPatientTypeAlterCreate hisPatientTypeAlterCreate;
        private HisDepartmentTranCreate hisDepartmentTranCreate;
        private HisTreatmentBedRoomCreate hisTreatmentBedRoomCreate;
        private HisMediRecordTdlCodeUpdater tdlCodeUpdater;      // MOI
        ...
        private void Init()
        {
            this.hisTreatmentCreate = new HisTreatmentCreate(param);
            this.hisPatientTypeAlterCreate = new HisPatientTypeAlterCreate(param);
            this.hisDepartmentTranCreate = new HisDepartmentTranCreate(param);
            this.hisTreatmentBedRoomCreate = new HisTreatmentBedRoomCreate(param);
            this.tdlCodeUpdater = new HisMediRecordTdlCodeUpdater(param);   // MOI
        }
```

**(b) Ghép mã sau INSERT** – chèn tại [NewTreatmentMaker.cs:179](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L179)

```csharp
            HisTreatmentInCode.FinishDB(newTreat);//xac nhan da xu ly DB (phuc vu nghiep vu sinh so vao vien)

            //Ho so benh an duoc gan ngay khi INSERT (da co MEDI_RECORD_ID, STORE_CODE).
            //Trigger HIS_TREATMENT_11 chi con bat UPDATE nen khong noi ma -> phai tu cap nhat.
            //TREATMENT_CODE do DB sinh => can truy van lai sau khi tao moi lay duoc.
            if (newTreat.MEDI_RECORD_ID.HasValue && mediRecord != null)
            {
                //Nguyen tac: dot dieu tri thuoc dong luu tru cua NAM BAT DAU DIEU TRI.
                //Khac nam thi khong ghi ma nam moi vao dong luu tru nam cu (yeu cau 4.4).
                if (HisMediRecordTdlCodeUpdater.IsSameStoreYear(newTreat.IN_TIME, mediRecord))
                {
                    HIS_TREATMENT created = new HisTreatmentGet().GetById(newTreat.ID);
                    if (created != null)
                    {
                        newTreat.TREATMENT_CODE = created.TREATMENT_CODE;
                        if (!this.tdlCodeUpdater.AppendCodes(newTreat.MEDI_RECORD_ID.Value, created))
                        {
                            //Day la du lieu du thua, khong chan nghiep vu ket thuc dieu tri
                            Inventec.Common.Logging.LogSystem.Warn(
                                "Tao dot dieu tri moi OK nhung cap nhat danh sach ma vao HIS_MEDI_RECORD that bai. MediRecordId="
                                + newTreat.MEDI_RECORD_ID.Value + ", TreatmentId=" + newTreat.ID);
                        }
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Warn(
                        "Dot dieu tri moi khac nam luu tru cua ho so benh an, khong ghep ma. TreatmentId="
                        + newTreat.ID + ", InTime=" + newTreat.IN_TIME + ", MediRecordId=" + mediRecord.ID);
                }
            }

            this.recentTreatment = newTreat;
```

**(c) Đăng ký rollback** – [NewTreatmentMaker.cs:278-291](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L278-L291)

```csharp
        internal void Rollback()
        {
            try
            {
                this.tdlCodeUpdater.RollbackData();   // MOI - go truoc khi xoa dot dieu tri
                this.hisTreatmentBedRoomCreate.RollbackData();
                this.hisPatientTypeAlterCreate.RollbackData();
                this.hisDepartmentTranCreate.RollbackData();
                this.hisTreatmentCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
```

`using MOS.MANAGER.HisTreatment.Util;` đã có sẵn tại [:8](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L8) – không cần thêm.

### 7.4. Sửa – `MOS.MANAGER.csproj`

csproj kiểu cũ, phải khai báo file thủ công. Thêm cạnh dòng 7728:

```xml
<Compile Include="HisTreatment\Util\HisMediRecordTdlCodeUpdater.cs" />
```

### 7.5. Tổng hợp

| # | Đối tượng | Loại | Khối lượng |
|---|---|---|---|
| 1 | Trigger `HIS_RS.HIS_TREATMENT_11` | DDL | Đổi 1 dòng khai báo |
| 2 | `MOS.MANAGER/HisTreatment/Util/HisMediRecordTdlCodeUpdater.cs` | Mới | ~200 dòng |
| 3 | `MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs` | Sửa | 3 điểm, ~35 dòng |
| 4 | `MOS.MANAGER/MOS.MANAGER.csproj` | Sửa | 1 dòng |

Không sửa FE, không sửa danh mục, không sửa dữ liệu lịch sử.

---

## 8. Phân tích luồng – bốn phát hiện

### P1 – Rollback bù trừ không phủ phần ghi `TDL_*`

`AppendCodes` ghi bằng `SqlDAO.Execute`, nằm ngoài mọi processor có `RollbackData()`. Nếu một bước sau [:240](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L240) thất bại:

| Tình huống | Hệ quả nếu không có rollback |
|---|---|
| Hồ sơ **vừa được tạo** | `hisMediRecordCreate.RollbackData()` xóa cả dòng → phần ghi mất theo, vô hại |
| Hồ sơ **dùng lại** (đúng ca hàng tháng của khoa) | Dòng vẫn còn, đợt điều trị bị xóa → **mã của đợt không còn tồn tại vẫn nằm trong CSV** |

Đây cũng là điểm yếu **có sẵn của trigger**: trigger chỉ bắt `INSERT OR UPDATE`, không bắt `DELETE`, nên xóa đợt điều trị không bao giờ gỡ mã khỏi CSV.

⇒ Đã xử lý ở mục 7.2 (`RollbackData()`) và 7.3c. Điểm tinh tế: **chỉ gỡ những mã mình thực sự thêm**. Nếu `IN_CODE` vốn đã có (dùng chung giữa các đợt) thì không ghi nhận, nên rollback không làm mất số vào viện của đợt khác.

### P2 – Đổi chương trình giữa chu kỳ làm mã treo

Nếu tháng sau FE gửi `ProgramId` khác, luồng đi vào [:730-734](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L730-L734): hồ sơ cũ bị đánh dấu xóa, `MEDI_RECORD_ID` trỏ sang hồ sơ mới. Trigger vào nhánh 1 nhưng `:OLD.MEDI_RECORD_ID IS NULL` = false → **không thêm vào hồ sơ mới, không gỡ khỏi hồ sơ cũ**. Hồ sơ cũ lại không xóa được vì đợt đầu tiên còn tham chiếu ([:859-871](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L859-L871)) → mã treo vĩnh viễn. Đây là **L5**, cần trigger viết lại (Đợt 3).

### P3 – Tích đồng thời "Tạo hồ sơ mới" + "Đóng BA" tạo trạng thái nghịch lý

Đóng bệnh án chạy **sau** bước tạo đợt mới ([:255](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L255) so với [:240](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L240)), nên đợt điều trị mới được gắn vào hồ sơ **rồi hồ sơ đó bị đóng kho**. Tháng sau, `ProcessMediRecord` return sớm tại [:723](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L723) và tiếp tục dùng chính hồ sơ đã đóng kho, bồi thêm đợt mới. Hồ sơ "đã lưu kho" cứ thế phình ra.

Khớp chính xác yêu cầu 4.1 của khoa: *"nếu có hồ sơ đã lưu kho trong năm thì cảnh báo cho người dùng"* ⇒ khoa đã gặp hiện tượng này trong thực tế. Củng cố mức ưu tiên của D7 (Đợt 3).

### P4 – Phép so năm của Đợt 1 đúng ở cả hai cấu hình

`RESET_DATE_WITH_OUTPATIENT` ([:744-783](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L744-L783)) có thể đẩy `STORE_TIME` sang 01/01 năm sau:

| Cấu hình | Kết thúc 28/12/2026, đợt mới 01/01/2027 | Đợt 1 xử lý |
|---|---|---|
| Có cấu hình reset | Hồ sơ là **2027** → cùng năm với đợt mới | ✅ Ghép – đúng |
| Không cấu hình | Hồ sơ là **2026** → khác năm | ✅ Bỏ qua + log – đúng |

⇒ Đợt 1 **không bị chặn bởi Q3**: cả hai kịch bản đều cho kết quả đúng.

---

## 9. Chu kỳ hàng tháng – kiểm chứng Đợt 1 đóng đủ

| Tháng | Việc xảy ra | Mã được ghép bởi |
|---|---|---|
| 1 | T1 tạo ở tiếp đón (chưa có `MEDI_RECORD_ID`) → kết thúc: tạo hồ sơ MR(2026), **UPDATE** T1 | ✅ Trigger (`:OLD` null) |
| 1 | Cùng lượt: tạo T2 với `MEDI_RECORD_ID = MR` bằng **INSERT** | ✅ **Code mới Đợt 1** |
| 2 | Kết thúc T2: `ProcessMediRecord` **return sớm** tại [:723](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs#L723) (cùng chương trình, đã có hồ sơ) → UPDATE T2, trigger **không** ghép | Không cần – T2 đã ghép ở tháng 1 |
| 2 | Tạo T3 bằng INSERT | ✅ Code mới Đợt 1 |
| 3…12 | Lặp lại | ✅ |

⇒ Mỗi mã được ghép **đúng một lần, ngay lúc đợt điều trị được tạo**. Vòng lặp khép kín, không trùng, không thiếu.

---

## 10. Trạng thái sau Đợt 1

| Kịch bản | Trước Đợt 1 | Sau Đợt 1 |
|---|---|---|
| ICD của hồ sơ bị xóa trắng khi tạo đợt mới | 🔴 **Đang mất dữ liệu** | ✅ Dừng hẳn |
| `TDL_TREATMENT_IN_CODES` trùng số vào viện | 🔴 **Đang trùng** | ✅ Dừng + tự chuẩn hóa khi có lần ghép sau |
| Chuỗi có dấu phẩy thừa / phần tử rỗng | 🔴 Đang phát sinh | ✅ Dừng + tự chuẩn hóa |
| "Tạo hồ sơ mới" cùng năm – ghép mã | ❌ Không tin cậy (phụ thuộc thứ tự trigger) | ✅ Tin cậy, không trùng |
| Lặp 12 tháng trong năm | ❌ Thiếu / bẩn | ✅ Đủ 12 mã, `IN_CODE` chỉ một |
| Rollback khi nghiệp vụ lỗi | ❌ Để lại mã rác | ✅ Gỡ đúng mã đã thêm |
| Kết thúc thường / kết thúc tạm / lưu trữ thủ công | ✅ Đúng | ✅ Không đổi |
| **"Tạo hồ sơ mới" chuyển sang năm mới** | ❌ Số vào viện năm cũ; đợt mới dính dòng năm cũ | ⚠️ **Không đổi** – Đợt 2 |
| `TDL_STORE_BORDEREAU_CODES` | ❌ Không bao giờ ghi đúng | ⚠️ Chỉ ghi nếu mã bảng kê đã có lúc tạo đợt (thường chưa) – Đợt 3 |
| Đổi chương trình giữa chu kỳ (P2) | ❌ Mã treo | ⚠️ **Không đổi** – Đợt 3 |
| Dữ liệu đã hỏng từ trước | ❌ | ⚠️ **Không đổi** – Đợt 4 |

**Không có hồi quy.** Việc hoàn nguyên trigger đưa hành vi UPDATE về đúng trạng thái đã chạy ổn định trước đây; phần INSERT được code ứng dụng đảm nhiệm tin cậy hơn.

---

## 11. Kiểm thử Đợt 1

### 11.1. Chức năng

| # | Kịch bản | Bước | Kỳ vọng |
|---|---|---|---|
| 1 | Ghép mã cùng năm | BN có hồ sơ 2026 → kết thúc điều trị, tích "Tạo hồ sơ mới", ngày bắt đầu 01/09/2026 | `TDL_TREATMENT_CODES` có **cả 2** mã, mã mới ở cuối |
| 2 | Lặp nhiều tháng | Lặp kịch bản 1 sáu lần | 7 mã, đúng thứ tự thời gian, không trùng – giống ví dụ `002743/26` của khoa |
| 3 | **Khử trùng số vào viện** | Sau kịch bản 2, xem `TDL_TREATMENT_IN_CODES` | **Chỉ một** số vào viện |
| 4 | **ICD không bị xóa** | Hồ sơ đang có ICD → tạo đợt mới (ICD rỗng) | ICD của hồ sơ **giữ nguyên** |
| 5 | **Tự chuẩn hóa chuỗi hỏng** | Hồ sơ đang có `TDL_TREATMENT_CODES = "A,,B,"` → ghép mã C | Kết quả `"A,B,C"` |
| 6 | Idempotent | Chạy lại thao tác trên cùng hồ sơ | Chuỗi không đổi, không phát UPDATE |
| 7 | Diện khám (`IN_CODE` null) | Đợt mới không thuộc diện điều trị ([:151-165](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L151-L165)) | Không có dấu phẩy thừa / phần tử rỗng |
| 8 | **Chặn ghi sai năm** | Kết thúc 31/12/2026, "Tạo hồ sơ mới" ngày bắt đầu 01/01/2027 | Mã 2027 **không** vào dòng lưu trữ 2026; có log cảnh báo |

### 11.2. Rollback (P1)

| # | Kịch bản | Kỳ vọng |
|---|---|---|
| 9 | Giả lập lỗi ở bước sau `MakeNewTreatment`, hồ sơ **dùng lại** | Mã của đợt bị xóa **được gỡ** khỏi `TDL_*`; các mã cũ nguyên vẹn |
| 10 | Như trên, nhưng `IN_CODE` dùng chung với đợt trước | `IN_CODE` **không bị gỡ** (đợt trước vẫn cần) |
| 11 | Giả lập lỗi, hồ sơ **vừa được tạo** | Dòng hồ sơ bị xóa; không lỗi phụ khi rollback (GetById trả null → bỏ qua) |

### 11.3. Không hồi quy

| # | Kịch bản | Kỳ vọng |
|---|---|---|
| 12 | Kết thúc điều trị **không** tích "Tạo hồ sơ mới" | Như trước khi sửa |
| 13 | Kết thúc **tạm** (`IsTemporary = true`) | `NewTreatmentMaker` return sớm ([:56](../MOS.MANAGER/HisTreatment/Update/Finish/NewTreatmentMaker.cs#L56)), không đụng `HIS_MEDI_RECORD` |
| 14 | Lưu trữ tủ bệnh án thủ công (`HisTreatmentStore`) | Như trước khi sửa |
| 15 | Gán mã bảng kê (`SetStoreBordereauCode`) | Như trước khi sửa |
| 16 | `AppendCodes` thất bại | Kết thúc điều trị **vẫn thành công**, có `LogSystem.Warn` |

---

## 12. Điều kiện nghiệm thu

1. Kịch bản 1–8 đạt: khoa mở Tủ bệnh án, tìm theo mã đợt điều trị mới → thấy đúng dòng hồ sơ.
2. Kịch bản 4 đạt: **không còn hồ sơ nào bị xóa trắng ICD** sau khi triển khai.
3. Kịch bản 9–11 đạt: rollback không để lại mã rác.
4. Kịch bản 12–16 đạt: không hồi quy.
5. Chạy đối chiếu trên dữ liệu thật sau 1 chu kỳ đầu tháng:

```sql
-- So sanh chuoi dang luu voi nguon su that (HIS_TREATMENT.MEDI_RECORD_ID)
SELECT M.ID, M.STORE_CODE, M.PATIENT_ID, M.VIR_STORE_YEAR,
       M.TDL_TREATMENT_CODES AS DANG_LUU,
       (SELECT LISTAGG(T.TREATMENT_CODE, ',') WITHIN GROUP (ORDER BY T.IN_TIME, T.ID)
        FROM   HIS_TREATMENT T
        WHERE  T.MEDI_RECORD_ID = M.ID AND T.TREATMENT_CODE IS NOT NULL) AS DUNG_PHAI_LA
FROM   HIS_MEDI_RECORD M
WHERE  M.PROGRAM_ID = <program_than_nhan_tao>
AND    M.VIR_STORE_YEAR = <nam_hien_tai>
AND    NVL(M.TDL_TREATMENT_CODES, '#') <>
       NVL((SELECT LISTAGG(T.TREATMENT_CODE, ',') WITHIN GROUP (ORDER BY T.IN_TIME, T.ID)
            FROM   HIS_TREATMENT T
            WHERE  T.MEDI_RECORD_ID = M.ID AND T.TREATMENT_CODE IS NOT NULL), '#');
```

Kỳ vọng: các hồ sơ **phát sinh sau khi triển khai** không xuất hiện trong kết quả. Hồ sơ cũ vẫn còn lệch – thuộc Đợt 4.

---

## 13. Bước tiếp theo

**Làm ngay, song song với Đợt 1** – chạy 4 truy vấn ở mục 1 để định lượng thiệt hại hiện tại và biết thứ tự trigger.

**Để mở Đợt 2** (ca chuyển năm – yêu cầu 4.4 / mục 8), cần tra bảng cấu hình bệnh viện:

| # | Câu hỏi | Ảnh hưởng |
|---|---|---|
| **Q1** | `USE_OUTPATIENT_STORE_CODE_BY_PROGRAM` bật hay tắt? | Khóa tìm hồ sơ lưu trữ (D5) |
| **Q2** | `USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION` = `BY_YEAR` hay `BY_OPEN_MEDI_RECORD`? | Ràng buộc năm cho số vào viện (D4) |
| **Q3** | `RESET_DATE_WITH_OUTPATIENT` cấu hình ngày nào? | Năm của dòng lưu trữ (D0, D5) |

Cả ba tra được từ hệ thống, **không cần chờ khoa**.
