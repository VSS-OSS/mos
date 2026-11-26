# 57943 — BVNTP: Giấy ra viện riêng (sửa được, không ảnh hưởng XML)

**Phạm vi:** Backend MOS (`backend/mos`, nhánh `feature/57943-giay-ra-vien`), DB `HIS_RS`, frontend `hisnguonmo` (plugin mới + Buồng bệnh + Kết thúc điều trị).

**Yêu cầu gốc:** BVNTP cần cấp lại / điều chỉnh nội dung giấy ra viện (phần ghi chú, lời dặn...) cả khi chưa và đã kết thúc điều trị, **không ảnh hưởng XML130** và **không ảnh hưởng chức năng Kết thúc điều trị**.

---

## 1. Nguyên tắc

| | Nguồn dữ liệu | Ghi chú |
|---|---|---|
| Màn **Giấy ra viện** (mới) | Bảng mới `HIS_TREATMENT_OUT_PAPER` | Sửa, lưu, in bản riêng |
| Màn **Kết thúc điều trị** | Cột gốc `HIS_TREATMENT` / `HIS_TREATMENT_EXT` | Giữ nguyên logic lưu |
| **XML130** | Cột gốc | Không đổi |
| In giấy ra viện từ màn Kết thúc điều trị và các màn khác | Cột gốc | Không đổi, **không** sửa thư viện `PrintTreatmentFinish` |

**Hai bên không đồng bộ qua lại.** Chỉ chép một lần lúc tạo:

| Thứ tự | Hành vi |
|---|---|
| Kết thúc điều trị trước, giấy ra viện sau | Mở màn Giấy ra viện lần đầu: điền sẵn từ cột gốc |
| Giấy ra viện trước, kết thúc điều trị sau | Mở màn Kết thúc điều trị (hồ sơ chưa kết thúc, ô đang trống): điền sẵn từ giấy ra viện |
| Sau đó | Sửa bên nào chỉ lưu bên đó |

---

## 2. CSDL — bảng `HIS_TREATMENT_OUT_PAPER`

Quan hệ 1-1 với `HIS_TREATMENT` (UNIQUE `TREATMENT_ID`). Script: `docs/SQL_57943_HIS_TREATMENT_OUT_PAPER.sql`.

| Cột | Kiểu | Lấy theo cột gốc |
|---|---|---|
| ID | NUMBER(19) PK | sequence `HIS_TREATMENT_OUT_PAPER_SEQ`, trigger `_1` |
| CREATE_TIME, MODIFY_TIME | NUMBER(14) | trigger `_1`, `_2` |
| CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER | VARCHAR2(50) | |
| IS_ACTIVE, IS_DELETE | NUMBER(2) default 1 / 0 | |
| GROUP_CODE | VARCHAR2(50) | |
| TREATMENT_ID | NUMBER(19) NOT NULL, UNIQUE, FK → HIS_TREATMENT(ID) ON DELETE CASCADE | |
| TREATMENT_METHOD | VARCHAR2(3000) | HIS_TREATMENT.TREATMENT_METHOD — Phương pháp điều trị |
| ADVISE | VARCHAR2(4000) | HIS_TREATMENT.ADVISE (gốc 500, nới vì không vào XML) — Lời dặn bác sĩ |
| SURGERY | VARCHAR2(3000) | HIS_TREATMENT.SURGERY — Giải phẫu bệnh |
| CLINICAL_NOTE | CLOB | HIS_TREATMENT_EXT.CLINICAL_NOTE — Quá trình bệnh lý và diễn biến lâm sàng |
| SUBCLINICAL_RESULT | CLOB | HIS_TREATMENT_EXT.SUBCLINICAL_RESULT — Kết quả xét nghiệm, cận lâm sàng |

Tên cột trùng cột gốc để khi in chỉ cần chép đè sang bản sao `HIS_TREATMENT`, mẫu `Mps000008` không phải đổi key.

FK dùng `ON DELETE CASCADE` để các luồng xóa hồ sơ hiện có (không biết bảng mới) không bị chặn.

---

## 3. MOS

### 3.1 Entity, DAO, Manager (theo khuôn gencode, giống `HisTreatmentExt`)

- `MOS.EFMODEL`: `HIS_TREATMENT_OUT_PAPER.cs`, `DbSet`, edmx (SSDL/CSDL/MSL), `DenyUpdateDecoratorLoad/LoadHisTreatmentOutPaper.cs`.
  **Không** tạo navigation property sang `HIS_TREATMENT`, để không đổi lớp `HIS_TREATMENT` (dùng ở khắp nơi, đổi sẽ làm JSON của hồ sơ có thêm mảng rỗng).
- `MOS.DAO`: `HisTreatmentOutPaper/*` (Check, Create, DAO, Delete, Get, Truncate, Update), `StagingObject/HisTreatmentOutPaperSO.cs`.
- `MOS.Filter`: `HisTreatmentOutPaperFilter` (`TREATMENT_ID`, `TREATMENT_IDs`).
- `MOS.MANAGER`: `HisTreatmentOutPaper/*`, đăng ký `DAOWorker`.
- `MOS.LibraryBug`: `HisTreatmentOutPaper_ThemMoiThatBai` (MOS1100), `HisTreatmentOutPaper_CapNhatThatBai` (MOS1101).

### 3.2 API

| API | Vào | Ra | Ghi chú |
|---|---|---|---|
| `GET api/HisTreatmentOutPaper/Get` | `HisTreatmentOutPaperFilter` | `List<HIS_TREATMENT_OUT_PAPER>` | Bắt buộc có ít nhất 1 điều kiện `*_ID` (chống quét cả bảng như các bảng khác) |
| `POST api/HisTreatmentOutPaper/Save` | `HisTreatmentOutPaperSDO` | `HIS_TREATMENT_OUT_PAPER` | Tạo hoặc cập nhật theo `TreatmentId` |

Controller **chỉ mở 2 API trên**, không mở Create/Update/Delete/ChangeLock chung, để mọi thao tác ghi đều qua bước kiểm tra của `Save`.

`HisTreatmentOutPaperSDO`: `TreatmentId`, `TreatmentMethod`, `Advise`, `Surgery`, `ClinicalNote`, `SubclinicalResult`.

### 3.3 Nghiệp vụ `Save` (`HisTreatmentOutPaper/Save/HisTreatmentOutPaperSave.cs`)

1. Kiểm tra `TreatmentId` > 0 và hồ sơ tồn tại.
2. **Không** kiểm tra khóa viện phí, khóa BHYT, khóa tạm, trạng thái kết thúc: được sửa ở mọi trạng thái.
3. Phân quyền: theo module ACS của plugin `HIS.Desktop.Plugins.TreatmentOutPaper` (giống `UpdateDoctorInfo`, BE chỉ kiểm tra token). Nếu sau này viện cần chặn ở BE thì thêm kiểm tra ACS_CONTROL bằng `AcsAuthorizeGet().GetControlInRoles()` như `HisImpMestCheck`.
4. Đọc dòng hiện có theo `TREATMENT_ID`:
   - Chưa có → tạo mới.
   - Đã có → **chỉ gán 5 trường** lên bản ghi đọc từ DB rồi cập nhật (không ghi đè theo dữ liệu client).
5. Ghi `SDA_EVENT_LOG` (`HisTreatment_SuaGiayRaVien`): mã hồ sơ + các mục thay đổi (`tên mục: cũ => mới`, mỗi giá trị cắt tối đa 200 ký tự).
6. Không gọi `Finish`, không ghi `HIS_TREATMENT` / `HIS_TREATMENT_EXT`, không xuất lại XML.

---

## 4. Frontend (làm sau BE)

| Việc | Chỗ |
|---|---|
| Nút "Giấy ra viện" cuối menu chuột phải Buồng bệnh, mọi trạng thái hồ sơ | `BedRoomPartial/Processor/BedRoomPopupMenuProcessor.cs` (sau "Phân loại bệnh nhân"), `Run/UCBedRoomPartial__Pluss__Popup.cs` |
| Plugin mới `HIS.Desktop.Plugins.TreatmentOutPaper`: 5 ô MemoEdit, Lưu, In, Lấy lại từ hồ sơ | Plugin mới |
| In: chép đè 5 trường lên bản sao `HIS_TREATMENT` + `HIS_TREATMENT_EXT` rồi in `Mps000008` | Plugin mới |
| Kết thúc điều trị: hồ sơ chưa kết thúc, ô trống, có giấy ra viện → điền sẵn | `TreatmentFinish/FormTreatmentFinish.cs` (load dữ liệu) |

---

## 5. Triển khai

1. CSDL: script phát hành là `database/HIS_RS/0618.0/37.sql` (MR database !5), HisSetup chạy ở bước Database; trigger do `97.sql`, `98.sql` của đợt tạo. `docs/SQL_57943_HIS_TREATMENT_OUT_PAPER.sql` chỉ là bản đã chạy tay trên HKPRO ngày 23/11/2026 (kèm trigger), không dùng để phát hành.
2. Build MOS, cài lên máy APP, Recycle Application Pool `MOS`.
3. Chép `MOS.EFMODEL.dll`, `MOS.SDO.dll`, `MOS.Filter.dll` mới sang `frontend/lib` để build plugin.
4. Khai báo module `HIS.Desktop.Plugins.TreatmentOutPaper` trong ACS và gán cho vai trò được phép sửa giấy ra viện.

## 6. Kiểm thử

- [ ] Hồ sơ đang điều trị, chưa có giấy ra viện → Save tạo mới; Get trả 1 dòng.
- [ ] Save lần 2 → cập nhật đúng dòng cũ, không tạo dòng mới (UNIQUE).
- [ ] Hồ sơ đã kết thúc, đã khóa viện phí → Save vẫn thành công.
- [ ] Sau Save: `HIS_TREATMENT.ADVISE/TREATMENT_METHOD/SURGERY` và `HIS_TREATMENT_EXT` không đổi; XML130 xuất lại không đổi.
- [ ] `SDA_EVENT_LOG` có dòng "Sửa giấy ra viện" với các mục thay đổi.
- [ ] Get không truyền điều kiện → trả rỗng.
- [ ] Tài khoản không được gán module → không thấy / không mở được màn Giấy ra viện.
