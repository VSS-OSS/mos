# TÀI LIỆU THIẾT KẾ KỸ THUẬT
## Việc PT-55625 – Chỉnh sửa hiển thị cảnh báo phiếu yêu cầu sử dụng kháng sinh khi kê đơn nhiều ngày

| Thông tin | Nội dung |
|---|---|
| Việc | PT-55625 – Chỉnh sửa hiển thị cảnh báo phiếu yêu cầu sử dụng kháng sinh |
| Cấu hình liên quan | `MOS.HIS_ANTIBIOTIC_REQUEST.POLICY_OPTION` = **2** (quản lý theo đợt điều trị) |
| Cấu hình phụ thuộc | `MOS.HIS_ANTIBIOTIC_REQ.GET_BY_DATE` (1 = so theo ngày dự trù, khác 1 = so theo ngày y lệnh) |
| Tài liệu nghiệp vụ | Tài liệu 3282 – PT-55625 |
| Phạm vi code | **Backend** `MOS.MANAGER` + **Frontend** `HIS.Desktop.Plugins.AssignPrescriptionPK` |
| Nguyên tắc thiết kế | Không sửa thuật toán tách đơn theo ngày đang chạy production; chỉ **bổ sung bước đồng bộ sau khi tạo phiếu** và **sửa vòng lặp hiển thị ở client** |

---

## 1. Mục tiêu

Khi `POLICY_OPTION = 2` và bác sĩ kê đơn nhiều ngày trong một lần thao tác: sau khi bác sĩ tạo phiếu yêu cầu sử dụng kháng sinh cho ngày đầu với phạm vi ngày điều trị bao trùm cả đợt kê, phần mềm **không hỏi tạo phiếu cho các ngày còn lại nằm trong phạm vi đó**, đồng thời **các đơn thuốc của những ngày đó phải được liên kết đúng với phiếu** để không vướng khi thực xuất và khi sửa đơn.

**Ngoài phạm vi:** mẫu phiếu, nội dung phiếu, quy trình phê duyệt; hành vi khi `POLICY_OPTION ≠ 2`; tự động sinh phiếu thay bác sĩ.

---

## 2. Hiện trạng

### 2.1. Nơi thực thi

| Thành phần | Vị trí |
|---|---|
| Đọc cấu hình | `MOS.MANAGER/Config/CFG/HisAntibioticRequestCFG.cs:22` (`POLICY_OPTION`), `:23` (`GET_BY_DATE`) |
| Tách đơn theo phiếu kháng sinh – nội trú | `HisServiceReqInPatientPresCreateList.SplitPresBySpecialMedicineAntibiotic:266`, gọi tại `:74` |
| Tách đơn theo phiếu kháng sinh – ngoại trú | `HisServiceReqOutPatientPresCreateList.SplitPresBySpecialMedicineAntibiotic:269`, gọi tại `:172` |
| Kiểm tra phiếu phủ ngày | `HisServiceReqInPatientPresCreateList.GetAntibioticNewReg:496` / `HisServiceReqOutPatientPresCreateList.GetAntibioticNewReg:495` |
| Điều kiện lọc theo phạm vi ngày | `HisAntibioticNewRegViewFilterQuery.cs:87-101` |
| Gán `ANTIBIOTIC_REQUEST_ID` cho phiếu xuất | `Prescription/*/Create/HisExpMestProcessor.cs:61-86` |
| Lưu phiếu yêu cầu sử dụng kháng sinh | `HisAntibioticRequest/Request/HisAntibioticRequestSdo.cs:75` (`Run`), `:289` (`ProcessExpMest`), `:298` (`ProcessCreateAntibioticNewRegs`) |
| Hiển thị cảnh báo (client) | `HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs:1287-1289`, `:1349`, `:1870` (`CreateRequestTicket`) |

### 2.2. Cơ chế kiểm tra theo ngày (đã có sẵn)

`GetAntibioticNewReg` **đã duyệt từng ngày** trong `UseTimes` / `InstructionTimes`. Với mỗi ngày, query `V_HIS_ANTIBIOTIC_NEW_REG`:

| Điều kiện lọc | Ý nghĩa |
|---|---|
| `TREATMENT_ID` | Cùng hồ sơ điều trị |
| `IS_APPROVAL_REQUIRED = 1` | Hoạt chất "KS cần phê duyệt" |
| `IS_ANTIBIOTIC_REQUEST_STT_REQ_APP = true` | Phiếu ở trạng thái **1 – yêu cầu** hoặc **2 – đã duyệt** |
| `START_DATE ≤ ngày ≤ END_DATE` | Ngày đơn nằm trong phạm vi đợt điều trị trên phiếu |

Kết quả:

| Trường hợp | Xử lý |
|---|---|
| Ngày **có** phiếu phủ | Đơn ngày đó được gán `HIS_EXP_MEST.ANTIBIOTIC_REQUEST_ID` (`HisExpMestProcessor.cs:61-86`) |
| Ngày **không** có phiếu phủ | Ngày đó vào `lstUseTimeNew` / `lstIntructionTimeNew` → tách thành đơn riêng, `ANTIBIOTIC_REQUEST_ID = null` |

`END_DATE` được backend tính khi tạo phiếu: `END_DATE = START_DATE + USE_DAY − 1` (`HisAntibioticRequestSdo.cs:303-310`). Khi `POLICY_OPTION = 2`, bắt buộc nhập `START_DATE` và `USE_DAY` (`HisAntibioticRequestCheck.cs:491`).

### 2.3. Cơ chế hiển thị cảnh báo ở client

```
ProcessSaveData()
 └─ ListExpMestResult = <ExpMests trong response lưu đơn>            (:1230 / :1246)
 └─ ListExpMestMedicineAntibioticRequired =
        Medicines thuộc các exp_mest có ANTIBIOTIC_REQUEST_ID == null (:1287-1289)   ← CHỐT 1 LẦN
 └─ CreateRequestTicket(actionType)                                   (:1349)
      ├─ XtraMessageBox "Bạn có muốn tạo yêu cầu ...?"  – hỏi 1 lần   (:1886)
      └─ foreach (var em in ExpMestId)                                (:1902)
             frmAntibioticRequest.ShowDialog()                        (:1968)   ← MỞ N LẦN
```

Vòng lặp chạy trên **ảnh chụp danh sách tại thời điểm lưu đơn**, không đọc kết quả `ShowDialog()`, không truy vấn lại giữa các vòng.

### 2.4. Kết luận hiện trạng

| Kịch bản (theo tài liệu nghiệp vụ) | Hiện trạng |
|---|---|
| KB1 – Kê 15–18, chưa có phiếu, tạo phiếu 15→18 ở ngày đầu | **SAI** – vẫn hỏi tiếp ngày 16, 17, 18 |
| KB2 – Đã có phiếu 15→17, kê 15–18 | Đúng – chỉ ngày 18 bị hỏi |
| KB3 – Đã có phiếu 10→20, kê 15–18 | Đúng – không hỏi |
| KB4 – Kê riêng lẻ từng ngày | Đúng |
| KB5 – `POLICY_OPTION ≠ 2` | Đúng – không đụng tới |

---

## 3. Nguyên nhân gốc

Nguyên tắc "kiểm tra theo từng ngày" ở mục 3.1 tài liệu nghiệp vụ **đã được cài đặt đúng**. Lỗi nằm ở **thời điểm** kiểm tra, không phải ở quy tắc kiểm tra:

1. Kê nhiều ngày là **một lần gọi API duy nhất**; `SplitPresBySpecialMedicineAntibiotic` chạy **một lần ở đầu** giao dịch, khi trong DB **chưa có** `HIS_ANTIBIOTIC_NEW_REG` nào.
2. ⇒ Cả 15, 16, 17, 18 đều bị xếp vào nhóm "chưa có phiếu", 4 đơn được lưu với `ANTIBIOTIC_REQUEST_ID = null`.
3. Bác sĩ tạo phiếu 15→18 từ đơn ngày 15. Backend **chỉ cập nhật đúng một `HIS_EXP_MEST` được truyền lên** (`HisAntibioticRequestSdo.cs:113` → `:289`). Ba đơn 16, 17, 18 vẫn `null`.
4. Client thì lặp trên ảnh chụp cũ ⇒ tiếp tục mở form phiếu cho 3 ngày còn lại.

Đây cũng là lý do kê riêng lẻ từng ngày lại đúng: mỗi lần gọi API là một lần truy vấn lại DB, khi đó phiếu ngày 15 đã tồn tại.

> **Hệ quả về phạm vi:** chỉ **KB1** là lỗi cần sửa. KB2/KB3 hiện đã đúng và phải được giữ nguyên (đưa vào bộ test hồi quy).

---

## 4. Giải pháp tổng thể

Sửa **cả hai phía**, mỗi phía giải một nửa vấn đề khác nhau:

| Phía | Giải quyết | Nếu thiếu |
|---|---|---|
| **A – Backend**: back-fill `ANTIBIOTIC_REQUEST_ID` cho các đơn cùng đợt sau khi lưu phiếu | Dữ liệu: đơn 16, 17, 18 liên kết đúng phiếu | Ba đơn vĩnh viễn `null` ⇒ **chặn thực xuất** (`HisExpMestExportCheck.cs:127-140`) và **đòi tạo phiếu lại khi sửa đơn** (`HisServiceReqPresCheck.cs:452`) |
| **B – Frontend**: bỏ ngày đã được phủ ra khỏi vòng lặp hiển thị | Trải nghiệm: không hỏi lại trong cùng lần lưu | Bác sĩ vẫn phải bấm hủy N−1 lần – đúng nỗi đau mà PT-55625 muốn bỏ |

---

## 5. Thiết kế phương án A – Backend

### 5.1. Vị trí sửa

`MOS.MANAGER/HisAntibioticRequest/Request/HisAntibioticRequestSdo.cs`

- Nhánh **tạo mới** (`data.AntibioticRequest.ID == 0`): thêm bước back-fill **ngay sau** `ProcessExpMest(expMest, antibioticRequest.ID)` tại `:113`.
- Nhánh **cập nhật** (`data.AntibioticRequest.ID > 0`): thêm bước back-fill sau `ProcessUpdateAntibioticNewRegs`, phục vụ trường hợp bác sĩ **mở rộng đợt điều trị** trên phiếu đã có.

Toàn bộ chạy trong cùng giao dịch/rollback sẵn có của `Run` (các `ProcessXxx` đã ném `Exception` để rollback).

### 5.2. Thuật toán

```
ProcessBackfillExpMestInRange(antibioticRequestId, treatmentId, newRegs, loginname):

  0. Nếu HisAntibioticRequestCFG.POLICY_OPTION != OPTION2  →  return    // KB5: không đụng
     Nếu newRegs rỗng, hoặc mọi newReg đều thiếu START_DATE/END_DATE  →  return

  1. rangeByAcin = { ACTIVE_INGREDIENT_ID → (START_DATE, END_DATE) } của các newReg vừa lưu
     minStart = min(START_DATE), maxEnd = max(END_DATE)

  2. Lấy ứng viên:
       HisExpMestFilterQuery {
          TDL_TREATMENT_ID  = treatmentId                    // FilterQuery:120
          EXP_MEST_STT_IDs  = [REQUEST, APPROVE]             // FilterQuery:172 – loại DONE/đã thực xuất
          // giới hạn thô theo phạm vi ngày để giảm tải:
          GET_BY_DATE=1 ? TDL_USE_TIME_FROM/TO              // FilterQuery:518-524
                        : TDL_INTRUCTION_DATE_FROM/TO        // FilterQuery:297-303
       }
     Lọc thêm trong bộ nhớ:
          ANTIBIOTIC_REQUEST_ID == null
          IS_USING_APPROVAL_REQUIRED == 1
          REQ_LOGINNAME == loginname                          // xem §8, câu hỏi Q2

  3. medicines = HisExpMestMedicineGet().GetByExpMestIds(ids ứng viên)
     acinOf(expMest) = { ACTIVE_INGREDIENT_ID }  suy từ TDL_MEDICINE_TYPE_ID
                       qua HisMedicineTypeAcinCFG.APPROVAL_REQUIRED

  4. foreach expMest in ứng viên:
        ngayDon = GET_BY_DATE=1 && TDL_USE_TIME.HasValue
                     ? TDL_USE_TIME  : TDL_INTRUCTION_TIME
        ngayDon = ngayDon - ngayDon % 1000000                 // cắt về ngày

        acins = acinOf(expMest)
        if (acins rỗng) continue
        // BẮT BUỘC: phiếu phải phủ TOÀN BỘ hoạt chất cần phê duyệt của đơn
        if (acins.All(a => rangeByAcin có a
                           && rangeByAcin[a].START_DATE <= ngayDon <= rangeByAcin[a].END_DATE))
              expMest.ANTIBIOTIC_REQUEST_ID = antibioticRequestId
              DAOWorker.HisExpMestDAO.Update(expMest)   // thất bại → throw để rollback
```

### 5.3. Vì sao dùng "phủ toàn bộ hoạt chất"

Thuật toán tách đơn hiện tại đảm bảo mỗi `HIS_EXP_MEST` sau khi tách chỉ chứa thuốc thuộc **cùng một nhóm phiếu**. Nếu back-fill chỉ cần khớp *một* hoạt chất, đơn chứa hai kháng sinh mà phiếu chỉ phủ một sẽ **mất cảnh báo** cho hoạt chất còn lại – sai nghiêm trọng hơn lỗi đang sửa. Quy tắc `All()` giữ đúng ngữ nghĩa hiện có.

### 5.4. Điểm phải khớp tuyệt đối với luồng kê đơn

| Hạng mục | Bắt buộc |
|---|---|
| Tiêu chí ngày | Dùng **cùng** logic `GET_BY_DATE_OPTION` như `GetAntibioticNewReg:496`. Lệch tiêu chí ⇒ lệch ngày ⇒ back-fill sai đơn |
| Cắt giờ phút giây | `time − time % 1000000`, giống `intructionDate` trong `SplitPresBySpecialMedicineAntibiotic` |
| Trạng thái phiếu | Chỉ back-fill khi phiếu ở trạng thái 1 hoặc 2 (đúng bằng phiếu vừa lưu) |

### 5.5. Sửa kèm – tính lại `END_DATE` ở nhánh cập nhật

`ProcessCreateAntibioticNewRegs:298-318` có tính `END_DATE = START_DATE + USE_DAY − 1`, nhưng `ProcessUpdateAntibioticNewRegs:170-191` **không** tính lại – hoàn toàn tin vào giá trị client gửi lên (client hiện có tính đúng tại `frmAntibioticRequest.cs:1837-1845`). Đề xuất bổ sung cùng công thức vào nhánh cập nhật để `END_DATE` không phụ thuộc client.

### 5.6. Ảnh hưởng phụ cần review

| Nơi | Ảnh hưởng | Xử lý |
|---|---|---|
| `HisAntibioticRequestCheck.IsValidExpMest:453` | Sau khi một phiếu gắn N đơn, hàm này lấy `expMests.FirstOrDefault()` để chặn duyệt khi "đã thực xuất" ⇒ kết quả không xác định | Sửa thành duyệt toàn bộ danh sách (`Any(o => o.EXP_MEST_STT_ID == DONE)`) |
| `HisExpMestExportCheck:127-140` | Không đổi hành vi; sau khi có A thì các đơn 16–18 hết bị chặn thực xuất – đúng mong muốn | Không sửa |
| `HisServiceReqPresCheck:409-455` | Luồng sửa đơn: đơn đã có `ANTIBIOTIC_REQUEST_ID` ⇒ rẽ nhánh so khớp hoạt chất thay vì đòi tạo phiếu – đúng mong muốn | Không sửa |
| `HisAntibioticRequestCheck.IsValidExpMestId:371` | Chỉ kiểm đơn được client truyền lên, back-fill không đi qua hàm này | Điều kiện lọc ở §5.2 bước 2 phải tự siết tương đương |

---

## 6. Thiết kế phương án B – Frontend

### 6.1. Vị trí sửa

`HIS.Desktop.Plugins.AssignPrescriptionPK/AssignPrescription/frmAssignPrescription__Save.cs` – hàm `CreateRequestTicket:1870`.

### 6.2. Vòng lặp mới

```
foreach (var em in ExpMestId)
{
    // MỚI: bỏ qua đơn đã được phiếu vừa tạo phủ (backend đã back-fill ở §5)
    if (daDuocPhu(em)) continue;

    ... dựng ado như hiện tại ...
    ((Form)extenceInstance).ShowDialog();

    // MỚI: sau mỗi lần đóng form, truy vấn lại trạng thái các đơn CÒN LẠI
    lamMoiTrangThai(ExpMestId còn lại);
}
```

`lamMoiTrangThai` gọi `api/HisExpMest/Get` với `IDs` = các exp_mest chưa xử lý, đánh dấu những cái đã có `ANTIBIOTIC_REQUEST_ID != null`.

**Vì sao chọn truy vấn lại, không dùng giá trị trả về của form:**

| Tiêu chí | Truy vấn lại | Trừ theo kết quả form |
|---|---|---|
| Bác sĩ bấm **Hủy / đóng form** | Tự nhiên đúng: không có back-fill ⇒ vẫn hỏi ngày tiếp theo | Phải xử lý riêng case hủy |
| Thay đổi hợp đồng API | Không | Phải bổ sung trường vào `HisAntibioticRequestResultSDO` |
| Phụ thuộc form trả kết quả | Không (hiện `ShowDialog()` đang bị bỏ qua giá trị trả về) | Có |
| Số lần gọi API | Nhiều hơn (tối đa N lần) | Ít hơn |

### 6.3. Hai lỗi mặc định dữ liệu phải sửa cùng

Không sửa hai điểm này thì phương án A **không có tác dụng thực tế**, vì phiếu do bác sĩ tạo sẽ không phủ được cả đợt:

| # | Vị trí | Hiện tại | Đề xuất |
|---|---|---|---|
| 1 | `frmAssignPrescription__Save.cs:1919` | `NewReg.USE_DAY = item.UseDays` – *số ngày dùng khai báo trên thuốc*, không phải số ngày kê. Nếu `UseDays = 1` thì `END_DATE = START_DATE` ⇒ phiếu chỉ phủ 1 ngày ⇒ vẫn hỏi đủ N lần | Mặc định `USE_DAY` = **max(số ngày dùng của thuốc, số ngày kê trong đợt)** – phủ hết đợt kê nhưng không thu hẹp phiếu khi kê 1 ngày cho thuốc dùng dài ngày; bác sĩ vẫn sửa được trên form |
| 2 | `frmAssignPrescription__Save.cs:1938` | `ado.InstructionDate = intructionTimeSelecteds.OrderByDescending(o => o).Last()` – lấy **ngày nhỏ nhất của cả đợt** và dùng chung cho **mọi** vòng lặp ⇒ ở KB2, form phiếu cho ngày 18 vẫn mặc định `START_DATE` = ngày 15 | Truyền ngày của **chính exp_mest `em`** đang xử lý |

### 6.4. Phạm vi lan tỏa

Chỉ **2** nơi mở module `HIS.Desktop.Plugins.AntibioticRequest`:

| Nơi | Có sửa? |
|---|---|
| `HIS.Desktop.Plugins.AssignPrescriptionPK` – luồng kê đơn | **Có** |
| `HIS.Desktop.Plugins.ServiceReqList` – mở thủ công từ danh sách đơn | Không (không thuộc luồng kê nhiều ngày) |

Các form `AssignPrescriptionYHCT` / `AssignPrescriptionKidney` / `AssignPrescriptionCLS` **không** có `CreateRequestTicket` ⇒ không ảnh hưởng.

---

## 7. Ma trận kịch bản sau khi sửa

| KB | Tình huống | Trước | Sau | Do phần nào giải |
|---|---|---|---|---|
| 1 | Kê 15–18, chưa có phiếu, tạo phiếu 15→18 ở ngày đầu | Hỏi 4 lần | Hỏi **1 lần**; đơn 16–18 gắn phiếu | A + B (+ §6.3) |
| 2 | Đã có phiếu 15→17, kê 15–18 | Hỏi ngày 18 | Giữ nguyên: hỏi ngày 18, `START_DATE` mặc định = 18 | Giữ nguyên (+ §6.3-2) |
| 3 | Đã có phiếu 10→20, kê 15–18 | Không hỏi | Giữ nguyên | Giữ nguyên |
| 4 | Kê riêng lẻ từng ngày | Đúng | Giữ nguyên | Giữ nguyên |
| 5 | `POLICY_OPTION ≠ 2` | Đúng | Giữ nguyên (chặn ngay ở §5.2 bước 0) | Giữ nguyên |
| 6 | Kê 15–18, tạo phiếu 15→18 rồi **bấm Hủy** ở form phiếu | Hỏi tiếp | Vẫn hỏi tiếp – đúng | B |
| 7 | Kê 15–18, phiếu chỉ phủ 1 trong 2 hoạt chất cần phê duyệt | Hỏi tiếp | Vẫn hỏi tiếp cho hoạt chất chưa phủ | A (§5.3) |

---

## 8. Câu hỏi cần chốt với nghiệp vụ

| # | Câu hỏi | Đề xuất |
|---|---|---|
| Q1 | Đơn của **ngày trong đợt nhưng do bác sĩ khác kê** (cùng hồ sơ điều trị) có được tự gắn vào phiếu không? | **Không** – chỉ back-fill đơn do chính người tạo phiếu chỉ định (`REQ_LOGINNAME`), đồng bộ với điều kiện đang có ở `IsValidExpMestId:371` |
| Q2 | Đơn kê **trước đó** (không thuộc lần lưu này) nhưng có ngày nằm trong đợt điều trị của phiếu mới, chưa thực xuất – có back-fill không? | **Có** – đúng tinh thần "quản lý theo đợt" ở mục 3.1 tài liệu nghiệp vụ |
| Q3 | Bác sĩ **sửa phiếu thu hẹp** đợt điều trị (15→18 thành 15→16): có gỡ `ANTIBIOTIC_REQUEST_ID` của đơn ngày 17, 18 không? | **Giai đoạn 1: không gỡ** (rủi ro gỡ nhầm đơn được gắn thủ công). Nếu nghiệp vụ yêu cầu gỡ, cần thêm cột đánh dấu nguồn gán |
| Q4 | Phiếu cũ tạo khi `POLICY_OPTION ≠ 2`, không có `START_DATE`/`END_DATE`: coi là phủ hay không phủ? | **Không phủ** – giữ nguyên hành vi hiện tại (`HisAntibioticNewRegViewFilterQuery.cs:95-98` yêu cầu `END_DATE.HasValue`) |
| Q5 | `USE_DAY` mặc định trên form phiếu lấy theo **max(số ngày dùng của thuốc, số ngày kê trong đợt)** (§6.3-1) có đúng mong muốn không? | **Có** – nếu để nguyên số ngày dùng của thuốc thì mục 2 tài liệu nghiệp vụ ("phiếu đã nhập ngày điều trị bao gồm cả những ngày trong đợt") không tự đạt được. Lấy max để không thu hẹp phiếu ở luồng kê 1 ngày |

---

## 9. Rủi ro và phạm vi hồi quy

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Back-fill gắn nhầm đơn không thuộc phạm vi phiếu | Cao | Điều kiện `All()` theo hoạt chất (§5.3) + siết `REQ_LOGINNAME`, trạng thái đơn, phạm vi ngày |
| Một phiếu gắn N đơn làm sai kiểm tra khi duyệt phiếu | Trung bình | Sửa `IsValidExpMest:453` (§5.6) |
| Client gọi API nhiều lần khi kê 10+ ngày | Thấp | Chỉ truy vấn các exp_mest **còn lại**, mỗi vòng 1 call; số vòng giảm mạnh sau khi có A |
| Ảnh hưởng luồng kê đơn ngoại trú | Trung bình | Back-fill nằm ở phía lưu phiếu, dùng chung cho cả nội trú và ngoại trú; test cả hai |

**Bộ test hồi quy bắt buộc:** KB2, KB3, KB4, KB5 (đang đúng, không được đổi) + thực xuất đơn có kháng sinh + duyệt phiếu + sửa đơn đã có phiếu.

---

## 10. Checklist triển khai

**Backend**
- [ ] Thêm `ProcessBackfillExpMestInRange` vào `HisAntibioticRequestSdo.cs`, gọi ở cả nhánh tạo mới (sau `:113`) và nhánh cập nhật
- [ ] Bổ sung tính lại `END_DATE` trong `ProcessUpdateAntibioticNewRegs:170` (§5.5)
- [ ] Sửa `HisAntibioticRequestCheck.IsValidExpMest:453` duyệt toàn bộ danh sách đơn (§5.6)
- [ ] Ghi log các exp_mest được back-fill để đối soát hiện trường

**Frontend**
- [ ] Bỏ qua / làm mới trạng thái trong vòng lặp `CreateRequestTicket:1902` (§6.2)
- [ ] Sửa mặc định `USE_DAY` (§6.3-1) và `InstructionDate` theo từng exp_mest (§6.3-2)

**Kiểm thử**
- [ ] KB1–KB7 tại §7, cả nội trú và ngoại trú
- [ ] Chạy với `GET_BY_DATE = 1` và `GET_BY_DATE ≠ 1`
- [ ] Chạy với `POLICY_OPTION = 1` để xác nhận không đổi hành vi
