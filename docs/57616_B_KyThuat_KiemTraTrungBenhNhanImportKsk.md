# 57616 — Kiểm tra trùng bệnh nhân khi import danh sách KSK theo hợp đồng

**Phạm vi:** Backend MOS (`E:\svn\IMSys\BACKEND\MOS`) và frontend `HIS.Desktop.Plugins.HisImportKsk` (`FRONTEND/hisnguonmo`).

**API bị ảnh hưởng:** `POST api/HisKskContract/Import`

---

## 1. Hiện trạng trước khi sửa

Luồng import: `HisKskContractImport.Run` → `HisKskContractImportPrepare.Prepare` → mỗi dòng
`HisKskContractImportDetail.Run` → `PatientProcessor` → `TreatmentProcessor` → …

Cơ chế "gắn đợt khám vào bệnh nhân đã có" **đã tồn tại**, nhưng chỉ chạy khi người dùng tự điền
cột *Mã bệnh nhân* trong file Excel:

| Trạng thái `PATIENT_CODE` | Hành vi cũ |
|---|---|
| Có giá trị | `HisPatientGet.GetByCode` → `prepareData.Patient` có `ID > 0` → `PatientProcessor` chỉ `Update`, không `Create` |
| Rỗng | `prepareData.Patient` có `ID = 0` → sinh mã bệnh nhân mới |

Frontend luôn ép `item.ID = 0` trước khi gửi, nên định danh bệnh nhân hoàn toàn dựa vào `PATIENT_CODE`.

---

## 2. Thay đổi

### 2.1 Danh sách file

| Assembly | File | Nội dung |
|---|---|---|
| MOS.SDO | `HisKskPatientSDO.cs` | Thêm `IsNewPatient`, `MatchedPatientId`, `MatchedPatientCode`, `MatchedBy`, `Warnings`, `IsDuplicatedInFile`; thêm class hằng `KskPatientMatchType` |
| MOS.SDO | `HisKskContractSDO.cs` | Thêm `ImportSummary`; thêm class `KskImportSummarySDO` |
| MOS.Filter | `HisPatientFilter.cs` | Thêm `IDENTIFICATION_NUMBERs__EXACT` |
| MOS.MANAGER | `HisPatient/HisPatientFilterQuery.cs` | Dịch tiêu chí mới thành expression. **Đồng thời sửa lỗi có sẵn**: `CCCD_NUMBER__EXACT` trước đây không được dịch thành điều kiện query |
| MOS.MANAGER | `HisPatient/HisPatientGet.cs` | Thêm `GetByIdentificationNumbers` (tra cứu theo lô, chunk 500) |
| MOS.MANAGER | `HisKskContract/Import/KskPatientMatcher.cs` | **File mới** — toàn bộ logic đối chiếu trùng |
| MOS.MANAGER | `HisKskContract/Import/HisKskContractImportPrepare.cs` | Tích hợp matcher, dedupe trong file, bổ sung thông tin thiếu cho bệnh nhân cũ |
| MOS.MANAGER | `HisKskContract/Import/HisKskContractImport.cs` | Thêm `BuildSummary` |
| MOS.LibraryMessage | 6 file enum/resource | Thêm 3 message cảnh báo (vi + en) |
| MOS.MANAGER | `MOS.MANAGER.csproj` | Khai báo `KskPatientMatcher.cs` |

### 2.2 Lỗi có sẵn được sửa kèm

`HisPatientFilterQuery.Query()` không xử lý `CCCD_NUMBER__EXACT`. Hệ quả: query không có điều kiện
nào → rơi vào nhánh chặn `o.ID == NEGATIVE_ID` của `ExpressionPropertySuffixChecker` → **luôn trả về rỗng**.

Vì vậy `HisPatientCheck.ValidCccdNumber()` (cấu hình `MOS.HIS_PATIENT.CCCD_NUMBER.CHECK_DUPLICATION`)
chưa bao giờ phát hiện được trùng CCCD. Nay đã hoạt động.

> **Cần lưu ý khi test hồi quy:** bệnh viện nào đang đặt `CHECK_DUPLICATION = 1` (BLOCK_IMPORT)
> sẽ bắt đầu thực sự bị chặn khi tạo bệnh nhân trùng CCCD qua `HisPatientCreate.CreateList`.
> Hành vi này trước đây tồn tại trên giấy nhưng không chạy.

### 2.3 Tại sao đặt tên filter có hậu tố `__EXACT`

`ExpressionPropertySuffixChecker.AnyExpressionHasSuffix` chỉ chấp nhận expression tham chiếu member
kết thúc bằng `ID`, `IDs`, `_EXACT`, `_CODE`, `_TIME`, `_DATE`, `_MONTH`. Không thỏa thì query bị ép
`ID == -1`. Đặt tên `IDENTIFICATION_NUMBERs__EXACT` là bắt buộc, không phải tùy ý.

---

## 3. Thuật toán đối chiếu

### 3.1 Nạp dữ liệu — 1 lần gọi DB cho cả file

`KskPatientMatcher.Prepare(rows)` chạy **một lần trước vòng lặp**:

1. Gom số giấy tờ của từng dòng — ưu tiên CCCD, không có thì lấy CMND → `GetByIdentificationNumbers`
   (chunk 500, tránh vượt giới hạn IN của Oracle). Query đối chiếu **cả hai cột** `CCCD_NUMBER` và
   `CMND_NUMBER` bằng `OR`.
2. Dựng `Dictionary` tra cứu, bỏ bệnh nhân đã xóa mềm (`IS_DELETE = 1`),
   sắp theo `CREATE_TIME` rồi `ID` tăng dần nên **phần tử giữ chỗ luôn là bệnh nhân tạo sớm nhất**.
   Mỗi bệnh nhân được đánh chỉ mục theo **cả hai** số của mình, nên dòng import ghi số ở CMND vẫn
   khớp được bệnh nhân lưu số đó ở CCCD và ngược lại. Bệnh nhân cùng số xuất hiện sau bị bỏ qua.

> Ràng buộc bắt buộc giữ: **không được tra cứu DB theo từng dòng import**. File KSK theo hợp đồng
> thường vài trăm đến vài nghìn dòng.

### 3.2 Đối chiếu từng dòng — `TryMatch`

```
Có PATIENT_CODE nhập tay     → dùng luôn (giữ nguyên hành vi cũ)
Có CCCD hoặc CMND            → tra matchByIdentification
                               trùng → gắn vào bệnh nhân đã có
                               không → bệnh nhân mới
Không có cả CCCD lẫn CMND    → bệnh nhân mới, kèm cảnh báo
```

`GetIdentificationNumber` lấy số giấy tờ của một dòng: **ưu tiên CCCD, không có thì lấy CMND**.

Chuẩn hóa (`KskPatientMatcher.Normalize`): trim, gộp khoảng trắng liên tiếp thành một, `ToLowerInvariant`.

**Số giấy tờ tùy thân là căn cứ định danh duy nhất.** Không đối chiếu theo Họ tên / Giới tính /
Ngày sinh / Nơi làm việc. CCCD và CMND có giá trị ngang nhau — chỉ cần một trong hai.

### 3.3 Trùng trong cùng một file — `IsDuplicatedInFile`

Chạy **sau** `ValidatePatientInfo` để khóa được lấy theo bệnh nhân đã xác định:

- Khớp được bệnh nhân đã có → khóa `PATIENT_ID|{ID}`
- Chưa khớp → khóa `IDENTIFICATION|{số giấy tờ}`

Khóa theo `PATIENT_ID` bắt được cả trường hợp một dòng khớp theo mã bệnh nhân nhập tay, một dòng
khớp theo số CCCD, nhưng cùng trỏ về một bệnh nhân.

**Dòng không có cả CCCD lẫn CMND không bao giờ bị đánh trùng trong file** — không có căn cứ nào
để khẳng định hai dòng như vậy là cùng một người.

Dòng trùng bị `continue` — **không** đưa vào `prepareData`, **không** set `validate = false`.
Đây là điểm quan trọng: `Prepare` trả `false` nếu bất kỳ dòng nào lỗi, khi đó **cả file không import**.
Dòng trùng trong file chỉ là cảnh báo nên không được đi vào nhánh lỗi.

---

## 4. Cập nhật thông tin bệnh nhân cũ

`FillMissingPatientInfo` chỉ ghi vào các trường **đang để trống** trên hồ sơ cũ:
`CCCD_NUMBER`, `CMND_NUMBER`, `WORK_PLACE`, `PHONE`, `EMAIL`, `ADDRESS`.

Không ghi đè giá trị đã có. Theo pattern sẵn có ở
`HisServiceReqExamRegisterDkk.ProcessUpadatePatientInfo`.

---

## 5. Dữ liệu trả về frontend

`HisKskContractManager.Import` gán `resultData = data` (chính SDO đầu vào đã được mutate), nên các
trường mới về tới client mà không phải đổi chữ ký API.

`ImportSummary` được tính ở cuối `HisKskContractImport.Run`, **kể cả khi import thất bại**:

| Trường | Ý nghĩa |
|---|---|
| `TotalRow` | Tổng số dòng trong file |
| `NewPatientRow` | Số dòng sinh mã bệnh nhân mới |
| `MergedPatientRow` | Số dòng gắn vào mã bệnh nhân đã có |
| `MergedPatientCodes` | Danh sách mã bệnh nhân đã có được gắn thêm đợt khám |
| `ErrorRow` | Số dòng lỗi |
| `WarningRow` | Số dòng có cảnh báo (vẫn import được) |
| `DuplicatedInFileRow` | Số dòng bị loại vì trùng dòng khác trong file |

`Warnings` tách riêng khỏi `Descriptions`: `Descriptions` là lỗi làm dòng thất bại, `Warnings` không.

> `ImportSummary` vẫn được backend tính và trả về, nhưng **frontend không còn hiển thị hộp thoại
> tổng hợp** (bỏ theo yêu cầu). Dữ liệu này để dành cho báo cáo hoặc màn hình khác nếu cần sau này.

---

## 6. Cấu hình

**Không có key cấu hình.** Tính năng luôn bật cho mọi đơn vị, không có công tắc tắt/mở.

Hệ quả cần nắm khi triển khai:

- Ngay khi deploy, **mọi bệnh viện** đang dùng chức năng import KSK đều đổi hành vi. Đơn vị nào
  trước đây cố ý để một người có nhiều mã bệnh nhân theo từng hợp đồng sẽ không còn như vậy nữa.
- Không có đường lui bằng cấu hình. Nếu một đơn vị gắn nhầm bệnh nhân hàng loạt thì phải xử lý
  bằng dữ liệu, hoặc rollback bản deploy.
- `HisKskContractImportDetail` chỉ rollback trong phạm vi một dòng khi dòng đó lỗi. Import xong
  mà gắn sai thì phải gỡ thủ công.

Vì vậy phần kiểm thử ở mục 10 và việc rà soát cảnh báo sau import (mục 5) là bắt buộc,
không phải tùy chọn.

---

## 7. Quyết định kỹ thuật cần nghiệp vụ xác nhận

Đặc tả có mâu thuẫn và điểm chưa rõ. Các mục dưới đây đang cài theo giả định, **cần chốt lại**:

| # | Vấn đề | Đang cài |
|---|---|---|
| 1 | **Điều kiện 2 của đặc tả (Họ tên + Giới tính + Ngày sinh + Nơi làm việc) đã được bỏ theo yêu cầu.** Hệ quả: Kịch bản 3 trong đặc tả gốc không còn được đáp ứng | Chỉ đối chiếu theo số giấy tờ tùy thân. Dòng không có cả CCCD lẫn CMND luôn sinh mã bệnh nhân mới |
| 2 | Mục 3.1 đặc tả nói "file import bắt buộc nhập CCCD" | Backend **không** chặn dòng thiếu số giấy tờ, chỉ ghi cảnh báo. Việc bắt buộc nhập (nếu cần) thuộc về frontend |
| 3 | CMND 9 số có được dùng làm căn cứ định danh không | **Có.** CCCD và CMND ngang nhau, chỉ cần một trong hai. Đặc tả chỉ nhắc CCCD nhưng dữ liệu thực tế có cả hai |
| 4 | Độ ưu tiên khi người dùng điền tay cột *Mã bệnh nhân* mà kết quả đối chiếu ra bệnh nhân khác | `PATIENT_CODE` nhập tay thắng |
| 5 | Mục 3.2 nói "thông tin của đợt khám ghi nhận theo dữ liệu import của đợt đó" — ghi vào đâu | Chỉ bổ sung trường đang trống trên `HIS_PATIENT`, xem mục 4 |

---

## 8. Frontend — `HIS.Desktop.Plugins.HisImportKsk`

Repo: `FRONTEND/hisnguonmo`. Đã sửa cùng đợt với backend.

### 8.1 Danh sách file

| File | Nội dung |
|---|---|
| `ADO/KskImportADO.cs` | Thêm `WARNING`, `IMPORT_RESULT`, `MATCHED_PATIENT_CODE`, `IsNewPatient`, `IsDuplicatedInFile`; đọc kết quả từ `HisKskPatientSDO` trong constructor |
| `FormLoad/frmKsk.Designer.cs` | Thêm 3 cột *Kết quả* / *Mã BN khớp* / *Cảnh báo* ở **cuối grid** (`VisibleIndex` 35–37), không đụng thứ tự 35 cột nghiệp vụ |
| `FormLoad/frmKsk.cs` | Thêm `FillResultToGrid`; cảnh báo khi thiếu cả CCCD lẫn CMND; export thêm dòng có cảnh báo |
| `Resources/Message.Lang.vi.resx` · `.en.resx` | Thêm 4 key |
| `Resources/Message.Lang.resx` | **File mới** — bản neutral, xem 8.3 |
| `Resources/ResourceMessage.cs` | Viết lại theo 4 key mới; sửa tên resource bị thừa dấu cách |
| `HIS.Desktop.Plugins.HisImportKsk.csproj` | Khai báo `Message.Lang.resx` |

### 8.2 Hiển thị kết quả

Trước đây form chỉ đổ lại danh sách **khi import lỗi**; import thành công thì chỉ hiện thông báo chung.
Nay `FillResultToGrid` chạy ở **cả hai nhánh**, nên người dùng luôn thấy từng dòng được xử lý thế nào.

**Không có hộp thoại tổng hợp sau khi lưu** — bỏ theo yêu cầu. Người dùng đối chiếu trực tiếp trên
ba cột của danh sách.

Dòng thiếu **cả CCCD lẫn CMND** được ghi cảnh báo ngay khi đọc file — **không chặn import**, đúng
với cách backend xử lý. Dòng chỉ có CMND **không** bị cảnh báo.

### 8.3 Bản resource neutral — bắt buộc

Plugin trước đây chỉ có `Message.Lang.vi.resx` và `Message.Lang.en.resx`. Khi deploy DLL lẻ mà không
kèm thư mục satellite `vi\`, `ResourceMessage` trả về **chuỗi rỗng** — giao diện mất chữ.

Nay có thêm `Message.Lang.resx` (neutral, nội dung tiếng Việt) nhúng thẳng vào DLL chính. Đã kiểm
chứng: bỏ cả `vi\` và `en\` thì vẫn đọc ra tiếng Việt.

Cũng sửa một lỗi có sẵn: `ResourceManager` được khởi tạo với tên `" HIS.Desktop..."` — **thừa một
dấu cách ở đầu**, không khớp tên resource thật trong assembly.

### 8.4 Việc chưa làm ở frontend

- **Template `IMPORT_KSK.xlsx`**: chưa cập nhật ghi chú về CCCD. File nằm ở
  `HIS.Desktop/bin/Debug/Tmp/Imp/`, không được quản lý trong git.
- **Template `EXPORT_KSK.xlsx`**: cần thêm tag `{%ErrorList%}.{WARNING}`, `{...}.{IMPORT_RESULT}`,
  `{...}.{MATCHED_PATIENT_CODE}` thì file xuất mới hiện các cột mới. Dữ liệu đã có sẵn trên ADO.
- **Caption 3 cột mới**: đặt trực tiếp trong Designer như 32 cột còn lại của form. Form này chưa có
  `SetCaptionByLanguageKey`, chuẩn hóa toàn bộ nằm ngoài phạm vi việc 57616.
- **Kiểm thử**: xem mục 10.

---

## 9. Tình trạng build

Biên dịch thành công, **0 error**, trên working copy đầy đủ:

| Assembly | Kết quả |
|---|---|
| `MOS.SDO` | OK |
| `MOS.Filter` | OK |
| `MOS.LibraryMessage` | OK |
| `MOS.MANAGER` | OK (PostSharp 4.2 — 0 errors) |

Lệnh dùng để kiểm chứng:

```
MSBuild.exe MOS.MANAGER\MOS.MANAGER.csproj -t:Build -p:Configuration=Debug
```

---

## 10. Kiểm thử cần chạy

Chưa chạy trên dữ liệu thật. Tính năng luôn bật nên **không có bản "tắt" để so sánh đối chứng** —
phần hồi quy ở 10.2 vì thế càng quan trọng.

### 10.1 Bảy kịch bản của đặc tả

| # | Kịch bản | Kết quả mong đợi |
|---|---|---|
| 1 | Bệnh nhân mới hoàn toàn | Sinh mã BN mới + mã điều trị mới. `IsNewPatient = true` |
| 2 | Trùng CCCD với BN đã có | Không sinh mã BN mới. `MatchedBy = CCCD`, `MatchedPatientCode` có giá trị |
| 3 | Không CCCD **và không CMND**, trùng đủ 4 thông tin hành chính | **Sinh BN mới** + cảnh báo. Điều kiện 2 đã bỏ — kịch bản này của đặc tả không còn được đáp ứng |
| 4 | Không CCCD và không CMND, lệch *Nơi làm việc* | Sinh BN mới + cảnh báo |
| 4b | Dòng import chỉ có **CMND 9 số**, khớp BN cũ | **Gắn vào BN cũ**, KHÔNG cảnh báo |
| 4c | Dòng import có CCCD, BN cũ lưu số đó ở cột `CMND_NUMBER` | **Gắn vào BN cũ** — đối chiếu chéo hai cột |
| 5 | Trùng CCCD nhưng khác nơi làm việc | Vẫn gắn vào BN cũ theo CCCD |
| 6 | Hai dòng cùng CCCD trong một file | Nhận dòng đầu; dòng sau `IsDuplicatedInFile = true` + cảnh báo. **Các dòng còn lại của file vẫn import bình thường** |
| 6b | Hai dòng **không có cả CCCD lẫn CMND**, thông tin giống hệt nhau | **Cả hai đều được nhận**, mỗi dòng sinh một mã BN. Không có căn cứ để coi là trùng |
| 7 | Xem lịch sử sau import | Một mã BN gắn nhiều mã điều trị |

### 10.2 Các trường hợp cần test thêm

| Trường hợp | Điểm cần khẳng định |
|---|---|
| File import mà **không dòng nào** trùng BN cũ | Kết quả phải y hệt bản cũ: mọi dòng sinh mã BN mới, không cảnh báo thừa |
| Trùng nhiều hơn một BN đã có | Gắn vào BN có `CREATE_TIME` sớm nhất, không cảnh báo |
| Một dòng khớp theo mã BN nhập tay, dòng khác khớp theo CCCD, cùng một BN | Khóa `PATIENT_ID` bắt được, chỉ nhận một dòng |
| BN đã xóa mềm (`IS_DELETE = 1`) | Không được chọn làm đích gắn |
| File > 1000 dòng có CCCD | Chunk 500 hoạt động, không lỗi giới hạn IN của Oracle |
| Bổ sung trường thiếu | Hồ sơ cũ trống SĐT → được ghi; đã có SĐT khác → **giữ nguyên**, không ghi đè |
| Hồi quy `CHECK_DUPLICATION = 1` | Xem mục 2.2 — nhánh chặn trùng CCCD nay mới thực sự chạy |
| Hồi quy file có cột *Mã bệnh nhân* | Vẫn ưu tiên mã nhập tay, mã sai vẫn báo lỗi như cũ |

---

## 11. Thứ tự triển khai

Không có bước chạy SQL cấu hình — tính năng không dùng key.

| Bước | Việc | Ghi chú |
|---|---|---|
| 1 | Chạy đủ mục 10 trên môi trường test | Bắt buộc trước khi lên thật, vì không có công tắc tắt |
| 2 | Deploy `MOS.SDO`, `MOS.Filter`, `MOS.LibraryMessage`, `MOS.MANAGER` | Bốn assembly, deploy **cùng lúc** — thiếu một cái sẽ lệch kiểu SDO |
| 3 | Theo dõi kết quả import ở vài đợt đầu | Đặc biệt các dòng `MatchedBy = IDENTIFICATION` và các dòng thiếu cả hai số giấy tờ |
| 4 | Đồng bộ `MOS.SDO.dll` sang `FRONTEND/lib/MOS/` | **Đã làm** khi build frontend. Bản mới là superset của bản cũ, không mất type nào |
| 5 | Deploy `HIS.Desktop.Plugins.HisImportKsk.dll` kèm satellite `vi\`, `en\` | Thiếu satellite vẫn chạy được nhờ bản neutral ở 8.3, nhưng nên deploy đủ |
