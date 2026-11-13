# Chuyển SQL động sang bind variable trong MOS.MANAGER

> **Cập nhật lần cuối: 27/10/2026 (mục 2i).** Tài liệu này ghi trạng thái **thật** được xác minh bằng grep trên mã nguồn hiện tại, không phải trạng thái mong muốn. Đừng tin dấu `[x]` của bất kỳ tài liệu cũ nào — hãy chạy lại các lệnh grep ở mục *Cách xác minh* trước khi kết luận.

## 1. Quy ước bắt buộc

Hàm hỗ trợ dùng chung: `SqlBind.AddP(Dictionary<string, object> ps, object value)` — đặt trong `MOS.MANAGER/Base/BusinessBase.cs`, thuộc namespace `MOS.MANAGER.Base`. Hàm này gán `ps["p" + ps.Count] = value` rồi trả về tên khoá, nên khoá luôn duy nhất trong toàn khối `BEGIN ... END`.

1. **Bind mọi giá trị động, không phân biệt kiểu.** Lý do kép: chống SQL injection (chuỗi đến từ request, token, hệ thống ngoài) và chống hard parse (ID, số, thời gian nội suy làm văn bản câu lệnh đổi theo từng bản ghi, Oracle không dùng lại được cursor).
   - Chỉ được nội suy trực tiếp: hằng biên dịch (`IMSys.DbConfig.HIS_RS...`, `Constant.IS_TRUE`, literal cố định); danh sách IN gồm ID số nội bộ qua `AddInClause`/`AddNotInClause` (độ dài danh sách thay đổi thì văn bản câu lệnh vẫn đổi dù có bind từng phần tử, nên giữ nội suy và ghi chú tại chỗ).
   - Decimal bind trực tiếp giá trị, bỏ `ToString("G27", CultureInfo...)`.
   - **Bind cả mẫu `LIKE`**: viết `LIKE :key` với giá trị `"%" + keyword + "%"`, không viết `LIKE '%{0}%'`.
2. **Không dùng `string.Format` để đưa giá trị vào SQL.** Xây văn bản câu lệnh bằng nối chuỗi với `:tenkhoa`. Trường hợp một câu lệnh có nhiều nhánh (ví dụ cụm xuất XML) được phép giữ `string.Format`, **nhưng tham số truyền vào phải là TÊN KHOÁ** (`:{0}` trong khuôn + `SqlBind.AddP(...)` ở từng nhánh), tuyệt đối không phải giá trị.
3. **Hàm nào sinh SQL thì tự định nghĩa khoá và gán giá trị tại chỗ.** Hàm sinh SQL nhận thêm tham số `ref Dictionary<string, object> sqlParams`. Bên gọi (orchestrator) chỉ làm hai việc: tạo `Dictionary<string, object> sqlParams = new Dictionary<string, object>();` ở đầu luồng và gọi `DAOWorker.SqlDAO.Execute(sqls, sqlParams)` ở cuối. Không được có "hợp đồng tên khoá ngầm" giữa hàm sinh SQL và bên gọi.
   - Trong vòng lặp (danh sách SDO, nhiều phiếu, `sessionKey` mỗi vòng một khác): khoá sinh theo `Count` nên tự duy nhất mỗi vòng. Tuyệt đối không dùng khoá cố định cho giá trị đổi theo vòng lặp.

### Cơ chế của lớp DAO (đã có sẵn trong `MOS.DAO/Sql/`)

| Hàm | Cách bind | Ghi chú |
|---|---|---|
| `Execute(string, Dictionary)`, `Execute(List<string>, Dictionary)`, `GetSql<T>(sql, Dictionary)`, `GetSqlSingle<T>(sql, Dictionary)` | Theo **tên** | Nên dùng. Một `:key` xuất hiện nhiều lần chỉ cần một entry |
| `Execute(..., params object[])` | Theo **vị trí** xuất hiện | Cơ chế cũ, không dùng cho mã mới; gặp luồng nào đang dùng thì chuyển sang Dictionary |
| `AddInClause` / `AddNotInClause(List<long>, sql, "%IN_CLAUSE%", col)` | Nội suy số trực tiếp | Không sinh placeholder |

`Execute(List<string>, Dictionary)` gộp các câu thành `BEGIN s1; s2; ... END;` và cả khối dùng chung một bộ tham số. Vì vậy: tham số thừa không có placeholder sẽ gây **ORA-01036**, còn placeholder thiếu tham số gây **ORA-01008**. Quy ước "hàm sinh SQL tự gán khoá" triệt tiêu cả hai lỗi này.

## 2. Trạng thái hiện tại (xác minh 14/08/2026)

Cây nguồn đã bị **revert diện rộng**: 9.618 file `.cs` bị ghi lại sau 13:00 ngày 12/08, và thư mục `docs/` bị thay ở 14:03 (bản checklist trước đó mất). Phần lớn công việc bind đã làm trong phiên ngày 12/08 **không còn**.

| Lệnh grep | Kết quả hiện tại |
|---|---|
| `(SESSION_KEY\|LOGINNAME\|USERNAME\|MODIFIER)\s*=\s*'\{[0-9]+\}'` | **63 chỗ / 33 file** (mục tiêu: 0) |
| `= '\{[0-9]+\}'` | **111 chỗ / 63 file** (mục tiêu: chỉ còn chỗ đã ghi chú chủ đích) |
| `EXP_MEST_(MEDICINE\|MATERIAL)_ID = \{0\}` | **56 chỗ / 55 file** (mục tiêu: 0) |
| `SqlBind.AddP` (phần còn sót lại của đợt trước) | **27 file** |

Build `MOS.MANAGER`: **0 lỗi** (dll ghi mới 14/08 19:29). csproj đã được bổ sung 8 dòng `PacsCarestream` nên vấn đề `CS0234` trước đây không còn.

### Phần còn giữ được của đợt 12/08 (27 file)

Các cụm sau vẫn còn dùng `SqlBind.AddP`, không cần làm lại:

- `HisDispense` — Packing/Create, Packing/Update, Handler/Create, Handler/Update
- `HisMediStock/Inventory` và `HisMediStockPeriod/Approve` — ExpMedicine/ExpMaterial
- `HisVaccination` — Assign/Create, Assign/Update, React/UnReact, ChangeMedicine, UploadYdt
- `HisMedicineBean/Handle/HisMedicineBeanAddToExpMest.cs`
- `HisEcdsDiseaseCase/HisEcdsDiseaseCasePushResultUpdate.cs`
- `HisTreatment/Update/Finish/HisTreatmentFinish.cs`, `HisTreatment/Ksk/Approve`, `HisTreatment/Ksk/Unapprove`
- `HisTransaction/Uncancel`, `HisTransaction/Repay/HisTransactionRepayCreate.cs`
- `HisImpMest/Moba/Sale/TransactionProcessor.cs`, `HisImpMest/Common/Delete/TransactionProcessor.cs`
- `HisSereServ/CheckExecuteTimes`, `HisServiceReq/CheckAssignSimultaneity`

Hàm hỗ trợ `SqlBind` trong `Base/BusinessBase.cs` vẫn còn (dòng ~239), nên các file trên biên dịch bình thường.

## 2b. Đợt 17/08/2026 — thư mục `MOS.MANAGER/HisTreatment` (đã xong, build 0 lỗi)

Làm riêng theo yêu cầu: quét toàn bộ 210 file `.cs` của `HisTreatment`, trong đó 59 file có gọi `SqlDAO`. Đã chuyển sang bind variable ở 21 file (các file còn lại đã tham số hoá sẵn hoặc chỉ nội suy hằng biên dịch).

| Cụm | File | Nội dung đã sửa |
|---|---|---|
| XML 4210/2076/check-in | `Xml/ExportXml.cs` (2 chỗ), `Xml/ExportXmlCheckIn.cs`, `Util/HisTreatmentAutoExportXmlProcessor.cs` (2 chỗ), `Update/HisTreatmentHeinApproval.cs`, `Update/Finish/AutoExportXml4210Collinear.cs`, `Update/Finish/AutoExportXml2076Processor.cs`, `Update/HisTreatmentUpdateXmlResult.cs` (2 chỗ) | Khuôn `string.Format` giữ nguyên nhưng tham số truyền vào là **tên khoá** (`:{0}`) thay vì giá trị; `URL`/`DESC` (thông điệp lỗi từ cổng giám định) trước đây nằm trong `'{n}'` — đây là injection thật |
| Hủy kết thúc điều trị | `Update/Unfinish/HisTreatmentUnfinish.cs` | 3 hàm sinh SQL nhận thêm `ref Dictionary sqlParams`; `REPLACE(JSON_PATIENT_TYPE_ALTER, …)` và `LIKE '%"ID":{3}%'` chuyển sang bind (mẫu LIKE bind cả chuỗi `%…%`) |
| Giường tạm tính | `Update/Finish/TemporaryBedProcessor.cs` | Bind `FINISH_TIME`, `AMOUNT` (decimal), `ID` trong vòng lặp; danh sách `BED_LOG_ID` giữ nội suy + ghi chú |
| Lẻ | `Update/HisTreatmentUpdateCommonInfo.cs`, `Update/HisTreatmentUpdateEmrCover.cs`, `Update/Lock/HisTreatmentLock.cs` | `CARE_LEVEL_ID`, `EMR_COVER_TYPE_ID` (dùng chung 1 khoá cho 2 câu trong khối `BEGIN…END`), `HasBhyt` |
| Cổng 4750 / VLG | `Csdl4750/Csdl4750SyncProcessor.cs`, `Csdl4750/Csdl4750RetryScan.cs`, `VlgKdlyt/VlgKdlytSyncProcessor.cs`, `VlgKdlyt/VlgKdlytRetryScan.cs` | Chuyển từ positional sang Dictionary; `prefix`/`column`/`MAX_TREATMENT_PER_RUN` là hằng của mã nguồn nên vẫn nội suy, có ghi chú |
| Đồng bộ tử vong | `Sync/HisTreatmentSyncDeath.cs` | Một câu cũ dùng `:param1` **hai lần** với hai cột khác nhau — chạy đúng nhờ bind theo vị trí nhưng cực dễ vỡ khi refactor; đã đổi sang khoá riêng từng cột |
| Tra cứu QLPK / phát thuốc | `Get/HisTreatmentGetQlpk.cs` (4 chỗ), `Get/HisTreatmentGetPhatThuoc.cs`, `Get/HisTreatmentGetTrangThaiPhatThuoc.cs` | Bind `IN_TIME`/`IN_DATE` (đầu vào request), IN-list `TDL_PATIENT_CODE` và `TDL_TREATMENT_CODE` (**chuỗi** từ request — trước đây chỉ chặn bằng whitelist regex, nay bind thật) |
| Báo cáo đếm/tài chính | `Get/HisTreatmentGetSql.cs` (3 hàm) | `betweenTime` (`FROM_TIME`/`TO_TIME` từ request) dùng lại ở 5–9 câu con → bind theo tên nên chỉ cần 1 cặp khoá |
| Kiểm tra trùng | `HisTreatmentCheck.cs` (2 chỗ) | Ngoài việc chuyển sang Dictionary, sửa lỗi viết sai `=: param1` (thiếu/thừa khoảng trắng quanh dấu hai chấm) |

Chỗ **chủ đích giữ nội suy** trong thư mục này (đã ghi chú tại chỗ): danh sách IN gồm ID số nội bộ ở `MediRecord/OutOfMediRecord/HisTreatmentOutOfMediRecord.cs`, `Get/HisTreatmentGetKioskInformation.cs`, `Update/Finish/TemporaryBedProcessor.cs`; tên bảng/tên cột/alias và hằng `DbConfig`/`Constant` ở `Get/HisTreatmentGetSql.cs`, `Get/HisTreatmentGetServiceReqForRecordChecking.cs`, `Get/HisTreatmentGetGiuongHienDien.cs`.

Xác minh: 4 lệnh grep ở mục *Cách xác minh* đều **bằng 0** trên thư mục `HisTreatment`; build `MOS.MANAGER` **0 lỗi**, dll ghi mới 17/08/2026 17:38. **Chưa chạy kiểm thử thực tế** (mục 4.3) — đây là bước còn thiếu.

## 2c. Đợt 16/10/2026 — khởi động lại, API `api/HisExpMest/Export` (đã xong, build 0 lỗi)

Quy ước mới (người dùng chốt): **bind cả IN-list ID**, không giữ `AddInClause` nữa. Dùng `DAOWorker.SqlDAO.BuildInClause` có sẵn ở DAO, gọi qua lớp bọc mỏng `SqlBind.AddIn(ps, col, values)` (`Base/BusinessBase.cs`) để: ghi thẳng vào Dictionary chung, prefix duy nhất `"in" + ps.Count`, filler = giá trị cuối (thay vì `0`), danh sách rỗng/null → `1 = 0`. Danh sách API ảnh hưởng: `docs/SqlBind-ApiAnhHuong-HisExpMestExport.md`.

| File | Nội dung đã sửa |
|---|---|
| `HisExpMest/Common/Export/HisExpMestExport.cs` | Tạo `sqlParams` rỗng, truyền xuống processor, `Execute(sqls, sqlParams)` |
| `HisExpMest/Common/Export/MedicineProcessor.cs`, `MaterialProcessor.cs` | `EXP_LOGINNAME/EXP_USERNAME/EXP_TIME` + IN-list `ID` → bind; gọi overload Dictionary của Bean export |
| `HisExpMest/Common/Export/BloodProcessor.cs` | Khoá túi máu, gắn `PARENT_ID` dịch vụ con (trước là `string.Format` + CSV), rollback (trước là `:param1` positional) → Dictionary + `AddIn` |
| `HisMedicineBean/Handle/HisMedicineBeanExport.cs`, `HisMaterialBean/Handle/HisMaterialBeanExport.cs` | Overload Dictionary: bind cả IN-list. Overload cũ (nội suy) **giữ lại** vì Aggr/AggrExam/InPres/BaseHandler Export còn gọi |

Ảnh hưởng ngoài phạm vi: overload Dictionary của Bean export cũng được `HisDispense/{Handler,Packing}/Confirm` dùng → các luồng này giờ bind cả IN-list (chữ ký không đổi).

Chưa làm: kiểm thử Postman + đối chiếu log `MOS.API/Logs`.

## 2d. Đợt 19/10/2026 — API `HisExpMest/Approve`, `AggrApprove`, `TestCreate` (đã xong, build 0 lỗi)

Cùng khuôn 2c: hàm sinh SQL tự gán khoá bằng `SqlBind.AddP/AddIn`, orchestrator chỉ tạo `sqlParams` rỗng rồi `Execute(sqls, sqlParams)`; bind cả IN-list ID.

| File | Nội dung đã sửa |
|---|---|
| `HisExpMest/Common/Approve/HisExpMestApprove.cs` | `IS_BEING_APPROVED`, `TDL_TOTAL_PRICE` (decimal) + `ID` → bind; truyền `sqlParams` xuống 4 processor |
| `Common/Approve/{Medicine,Material,MaterialReuse,Blood}Processor.cs` | Đổi chữ ký truyền tiếp `sqlParams`; `MaterialReuse.SqlUpdateBean` bind + `AddIn` |
| `HisExpMestMedicine/HisExpMestMedicineMaker.cs`, `HisExpMestMaterial/HisExpMestMaterialMaker.cs` | `SqlUpdateBean`: `EXP_MEST_*_ID` + IN-list bean ID → bind (bỏ `AddInClause`) |
| `HisExpMestBlood/HisExpMestBloodMaker.cs` | `TDL_BLOOD_CODE` (hai nhánh) + `ID` → bind |
| `HisExpMest/Aggr/Approve/*` (Children, Medicine, Material, OddMedicine, OddMaterial, orchestrator) | `LAST_APPROVAL_*`, `APPROVAL_*`, `EXECUTE_*`, `AGGR_EXP_MEST_ID`, `IS_BEING_APPROVED/HAS_NOT_PRES` (hai nhánh), IN-list bean → bind |
| `HisExpMest/Test/{HisExpMestTestCreate,MaterialProcessor}.cs` | `UpdateSereServTein` bind + `AddIn`; truyền `sqlParams` qua Maker |

Ba Maker chỉ được ba API này gọi nên đổi chữ ký an toàn. Giữ nguyên: `BloodProcessor.cs` dòng `UPDATE HIS_SERVICE_REQ ... :param1..3` (đã tham số hoá, positional đơn câu — nhóm 15). Auto test khứ hồi 19/10/2026 (`tools/sqlbind-autotest/run.ps1 -Cases Approve,AggrApprove,TestCreate`, đã thêm 3 case): **3 PASS**, log không có ORA-/lỗi SQL — Approve phiếu 84772 (duyệt + Unapprove), AggrApprove phiếu 84795 (duyệt + AggrUnapprove), TestCreate tạo phiếu 84803/84804 rồi Delete. Chưa phủ: Approve với túi máu/vật tư tái sử dụng/tự động thực xuất, TestCreate nhánh gán `SERE_SERV_TEIN` (DB không có TEIN chưa gán phiếu).

## 2e. Đợt 19/10/2026 — API `HisExpMest/SaleCreate`, `SaleCreateList`, `SaleCreateListSdo`, `SaleUpdate`, `SaleUpdateList`, `SaleUpdateListSdo` (đã xong, build 0 lỗi; chưa test Postman)

Cùng khuôn 2c/2d. Thêm helper `SqlBind.AddNotIn` (`Base/BusinessBase.cs`, bọc `DAO.BuildNotInClause`; danh sách rỗng → `1 = 1` như `AddNotInClause` cũ) cho câu "bean không dùng".

| File | Nội dung đã sửa |
|---|---|
| `Sale/Create/{Medicine,Material}Processor.cs` | `Run`/`SqlUpdateBean` nhận `ref sqlParams`; `EXP_MEST_*_ID`, `SESSION_KEY`, IN-list và NOT IN bean ID → bind; `Rollback` dùng `Execute(sql, Dictionary)` + `AddIn` |
| `Sale/Update/{Medicine,Material}Processor.cs` | Như trên + `SqlDeleteExpMest*` (`AddIn` ID) và câu nhả bean của dòng bị xoá (`EXP_MEST_*_ID` IN-list) |
| `Sale/Create/HisExpMestSaleCreate.cs`, `Update/HisExpMestSaleUpdate.cs` | Bỏ `List<object> listParams` positional → `Dictionary sqlParams`; `ProcessUpdateExpMest` (BILL_ID, CASHIER_ROOM_ID, CASHIER_LOGINNAME/USERNAME, PAY_FORM_ID, ID) và `ProcessTdlTotalPrice` (decimal + ID) bind |
| `Sale/Create/{CreateList,CreateListSdo}.cs`, `Update/{UpdateList,UpdateListSdo}.cs` | Tạo `sqlParams`, truyền xuống processor; `ProcessTdlTotalPrice`/`ProcessUpdateExpMest` bind; `Execute(sqls, sqlParams)` |
| `HisServiceReq/Prescription/PresReserve/HisServiceReqPresReserveUtil.cs` | `AddSqlReleaseBySale` nhận `ref sqlParams`; thêm overload `SqlRelease(id, ref sqlParams)` bind `SESSION_KEY`. Bản `SqlRelease(id)` cũ giữ lại vì `HisServiceReqTruncate` còn dùng (chưa làm) |

Auto test khứ hồi 19/10/2026 (`tools/sqlbind-autotest/run.ps1 -Cases SaleCreate,SaleUpdate,SaleCreateList,SaleCreateListSdo,SaleUpdateList,SaleUpdateListSdo`, đã thêm 6 case): **6 PASS**, log không có ORA-. Mỗi ca Take bean vật tư (kho 367, bean `TDL_IS_SALE_EQUAL_IMP_PRICE=1`) → gọi API → kiểm `TDL_TOTAL_PRICE > 0`, bean gắn chi tiết `IS_ACTIVE=0` không còn `SESSION_KEY`; ca Update kèm một bean dư (Take khác loại) phải được nhả (nhánh NOT IN) → xoá phiếu bằng `HisExpMest/Delete`. Phiếu test 84817–84822 đã xoá. Chưa phủ: `CreateBill` (CASHIER_*), thuốc (chỉ test vật tư), nhánh nhà thuốc giữ chỗ.

Ngoài phạm vi, chưa động: `Sale/Get/HisExpMestGetForSale.cs` (nhóm 15), `SaleCreateBillList`, `HisExpMestSaleCheck`. Cần test: bán có/không hoá đơn, `SaleUpdate` bớt/thêm dòng, nhánh nhà thuốc giữ chỗ (`AddSqlReleaseBySale`), đối chiếu log ORA-01008/01036.

## 2f. Đợt 21/10/2026 — API `HisServiceReq/OutPatientPresCreate`, `OutPatientPresCreateList`, `OutPatientPresUpdate`, `InPatientPresCreate`, `InPatientPresUpdate` (đã xong, build 0 lỗi, auto test 5/5 PASS)

Cùng khuôn 2c–2e: hàm sinh SQL tự gán khoá bằng `SqlBind.AddP/AddIn/AddNotIn`, orchestrator tạo `sqlParams` rỗng rồi `Execute(sqls, sqlParams)`; bind cả IN-list ID, `SESSION_KEY`, `TDL_TOTAL_PRICE` (decimal). `OutPatientPresCreate` (một đơn) chỉ bọc `OutPatientPresCreateList` nên hai API dùng chung toàn bộ mã.

| File | Nội dung đã sửa |
|---|---|
| `Prescription/HisServiceReqPresUtil.cs` | Thêm overload `SqlUpdateExpMest(..., ref sqls, ref sqlParams)`: `TDL_TOTAL_PRICE`, `HAS_NOT_PRES`, `IS_USING_APPROVAL_REQUIRED` (bind giá trị `null` khi không có), `ID`. Overload cũ **giữ lại** vì `Subclinical/CreateByConfig/ExpendPresCreateByConfig` còn gọi |
| `InPatient/{Create,Update}/{Medicine,Material,MaterialBySerialNumber}Processor.cs` | `SqlUpdateBean` / `SqlDeleteExpMest*`: `EXP_MEST_*_ID` + IN-list bean ID → bind (bỏ `AddInClause` + `string.Format`) |
| `InPatient/Update/HisServiceReq{Mety,Maty}Processor.cs`, `HisExpMestProcessor.cs` | `DELETE ... WHERE ID IN` và `DELETE FROM HIS_EXP_MEST WHERE ID = :p` bind |
| `OutPatient/{Create,Update}/{Medicine,Material}Processor.cs` | Như trên + `SESSION_KEY = :p AND NOT IN (bean dùng)` (`AddNotIn`) cho câu "nhả bean đã khoá nhưng không dùng" |
| `OutPatient/Update/HisServiceReq{Mety,Maty}Processor.cs`, `HisExpMestProcessor.cs` | Như InPatient |
| `{InPatient,OutPatient}/{Create,Update}/SaleExpMest/*` | Phiếu xuất bán tự sinh khi kê thuốc ngoài kho: `SqlUpdateBean`, `SqlDeleteExpMest*`, `TDL_TOTAL_PRICE` + `ID` bind; `SaleExpMestProcessor` truyền `sqlParams` qua danh sách `sql` cục bộ |
| 4 orchestrator `HisServiceReq{In,Out}PatientPres{Create,Update}.cs` | Tạo `sqlParams`, truyền xuống mọi processor (`ref sqls, ref sqlParams`), `Execute(sqls, sqlParams)` |
| `PresReserve/PresReserveProcessor.cs` | `Run` nhận `ref sqlParams`; `SESSION_KEY` + IN-list bean của giữ chỗ nhà thuốc bind; `Release`, `ClearReservedSessionKey`, `RollbackRelease`, `ReserveShortage` dùng Dictionary riêng của từng lần thực thi (không lệch thứ tự với luồng chính) |

Giữ nguyên (ngoài phạm vi): `PresReserve/HisServiceReqPresReserveUtil.cs` bản `SqlRelease(id)` và `SqlMoveBeansOfExpMestToReserve` (do `HisServiceReqTruncate`/`HisExpMestTruncate` dùng); `GetSql ... :param1 [, :param2]` trong `PresReserveProcessor.Release/ReserveShortage` (đã tham số hoá, positional đơn câu — nhóm 15); toàn bộ `Subclinical`, `Blood`, `CreateByConfig` (nhóm 8 còn lại).

Auto test khứ hồi 21/10/2026 (`tools/sqlbind-autotest/run.ps1 -Cases OutPatientPresCreate,OutPatientPresCreateList,OutPatientPresUpdate,InPatientPresCreate,InPatientPresUpdate`, MOS.API Release x86, DB test): **5 PASS**, log không có ORA-/lỗi SQL. Mỗi ca Take bean thuốc → gọi API → kiểm phiếu xuất (`TDL_TOTAL_PRICE` ≠ null), `exp_mest_medicine`, bean (`IS_ACTIVE=0`, hết `SESSION_KEY`, gắn đúng chi tiết) → ca Update đổi sang bean/thuốc khác và kiểm bean cũ được nhả (nhánh `DELETE`/`NOT IN`) → xoá đơn bằng `HisServiceReq/Delete`. Dữ liệu mặc định: ngoại trú hồ sơ 164951 / phòng khám 1 (2373) / kho 485; nội trú hồ sơ 164953 / buồng nội trú 2 (2379) / kho 366 (kho tủ trực không cho kê nội trú); đổi bằng `-PresOut`, `-PresIn`.

Chưa phủ: vật tư, serial, đơn ngoài kho (`ServiceReqMeties/Maties`) và phiếu xuất bán tự sinh (`SaleExpMest`), giữ chỗ nhà thuốc (`PresReserve`), đơn YHCT, kê kèm kết thúc điều trị, `InPatientPresCreateList` (dùng chung mã nhưng chưa gọi riêng). Bẫy khi dựng test: thuốc có `IS_KIDNEY=1` bị tách đơn chạy thận nên vướng `HIS_SERVICE_REQ_CHK35` (cần `KidneyTimes`) — chọn thuốc khác; `OutPatientPresUpdate` ném `NullReferenceException` nếu `ServiceReqMeties` = null (hành vi cũ, client luôn gửi danh sách rỗng); cấu hình tách nhóm đơn (`SPLIT_PRES_BY_GROUP_OPTION`) không cho sửa đơn sang thuốc khác nhóm.

## 2g. Đợt 21/10/2026 (tiếp) — `Subclinical` (Create/Update/CreateByConfig) và `UpdatePresInApprove` (đã xong, build 0 lỗi; chưa test)

Cùng khuôn 2c–2f. Auto test khứ hồi 21/10/2026 (`run.ps1 -Cases SubclinicalPresCreate,SubclinicalPresUpdate,UpdatePresInApprove`, MOS.API Release x86): **SubclinicalPresCreate PASS** (phiếu 887669) và **SubclinicalPresUpdate PASS** (887670), log không có ORA-; đơn CLS gắn vào một sere_serv của hồ sơ 164951 (case tự chọn), Update đổi sang bean khác cùng loại và kiểm bean cũ được nhả. **UpdatePresInApprove PASS** (đơn 887673): bật tạm `IS_CHANGE_AMOUNT_APPROVE=1` ở kho 485 (giá trị gốc NULL, đã trả lại NULL sau khi chạy), tăng +1 (cấp thêm bean) → giảm −1 (nhả bean) → xóa đơn qua `DeleteServiceReqIds`; số lượng, tổng bean khớp, log không có ORA-, không còn đơn autotest nào chưa xóa. Muốn chạy lại phải bật cờ này ở kho test rồi trả về như cũ. Chưa phủ: `Subclinical` vật tư, `CreateByConfig` (PACS tự kê).

| File | Nội dung đã sửa |
|---|---|
| `Subclinical/{Create,Update,CreateByConfig}/{Medicine,Material}Processor.cs` | `SqlUpdateBean`, `SqlDeleteExpMest*`: `EXP_MEST_*_ID`, `SESSION_KEY`, IN-list bean/ID và NOT IN → `SqlBind.AddP/AddIn/AddNotIn`; chữ ký nhận thêm `ref sqlParams` |
| `Subclinical/Create/HisServiceReqSubclinicalPresCreate.cs`, `Update/HisServiceReqSubclinicalPresUpdate.cs` | Tạo `sqlParams`, truyền xuống processor; `ProcessTdlTotalPrice` bind decimal + ID; `Execute(sqls, sqlParams)` |
| `Subclinical/Update/HisExpMestProcessor.cs` | `DELETE FROM HIS_EXP_MEST WHERE ID` bind |
| `Subclinical/CreateByConfig/ExpendPresCreateByConfig.cs` | Tạo `sqlParams`; dùng overload `HisServiceReqPresUtil.SqlUpdateExpMest(..., ref sqlParams)` đã có từ 2f. Hai caller: `HisServiceReqManagerPres`, `PacsServiceReqUpdateResult` |
| `Common/UpdatePresInApprove/HisExpMestUpdatePresInApprove.cs` | 28 câu `sqls.Add(string.Format(...))` đổi sang helper `BuildBoundSql(sqlParams, template, args)` (đổi `{n}` / `'{n}'` thành `:khoá` theo thứ tự xuất hiện); 4 câu `IN ({n})` dùng `AddIn`; số lượng truyền decimal thay vì chuỗi; 2 câu SELECT (`HasPaidBill`, `CheckAvailableAmount`) bind giá trị, tên bảng/cột là hằng mã nguồn nên giữ nội suy |

Lưu ý khi grep: `UpdatePresInApprove` vẫn còn 30 khuôn `'{n}'` vì khuôn được `BuildBoundSql` đổi thành bind lúc chạy — grep 1 và 2 sẽ báo dương tính giả ở file này. Chưa phủ: `PresReserve/HisServiceReqPresReserveUtil.cs` (4 chỗ), `Subclinical/Blood` (nếu có).

## 2h. Đợt 27/10/2026 — API Get lọc theo giá trị request: `GetExpMestDetail1`, `GetExpMestTutorial`, `GetExpMestGroupByTreatment` (HisExpMest/Sql), `PharmacyCashierGet` (đã xong; chưa build đầy đủ, chưa test)

Chọn vì đây là injection thật mức cao nhất còn lại: chuỗi `*_CODE__EXACT`, `KEY_WORD`, `ACCOUNT_BOOK_NAME`, `SYMBOL_CODE`... từ filter request đi thẳng vào SQL của API đọc (không cần quyền ghi). Hai file liên quan nhau (cùng nhóm Get phiếu xuất/thu ngân nhà thuốc).

| File | Nội dung đã sửa |
|---|---|
| `Common/Get/HisExpMestGetSql.cs` | `GetExpMestDetail1` (trước đây `EXP_MEST_CODE = ` + chuỗi **không có nháy**, grep 1/2 không bắt được), `GetExpMestTutorial`, `GetExpMestGroupByTreatment` (mã phiếu/hồ sơ/bệnh nhân, `KEYWORD` LIKE ×3, thời gian, ID, IN-list) chuyển sang `SqlBind.AddP/AddIn` + `GetSql(sql, Dictionary)`. Sửa luôn `GetBcsMoreInfo`: câu UNION dùng `:param1` **4 lần** với một giá trị (ORA-01008 nếu bind theo vị trí) → 4 khoá riêng |
| `PharmacyCashier/Get/PharmacyCashierGet.cs` | Toàn bộ điều kiện (11 chỗ, gồm `LIKE` ×10 và `KEY_WORD` ×7 placeholder) bind; mẫu LIKE bind cả chuỗi `%…%` |

Lưu ý: mỗi lần xuất hiện placeholder dùng một khoá riêng (DAO bind theo vị trí, mục 5.8). Hằng `Constant.IS_TRUE` giữ nội suy.

**Tình trạng build 27/10/2026:** cây nguồn đổi ngày 22/10 09:02 — `MOS.Filter.csproj` khai báo `HisFundAllocation{,View,Dt}Filter.cs` nhưng file không tồn tại, `MOS.DAO` thiếu `HisFundAllocation`, `MOS.EFMODEL` thiếu `HIS_FUND_ALLOCATION` → build toàn solution lỗi (112 dòng, **tất cả** thuộc FundAllocation, 0 lỗi ở file đã sửa; build `/p:BuildProjectReferences=false`). Cần user cập nhật/sync đủ file trước khi build lại và chạy autotest. Còn lại cùng nhóm: `AggrExam/Approve/{Medicine,Material,Children}Processor` (LOGINNAME từ token, có 2 overload `Run`), `HisExpMestTestInfoUpdate`, `UnexportAndUnapprove/MaterialProcessor`, `Bcs/ByPrescription/*/HisExpMestBcsCreate`, `AggrExam/Create`, `AggrExam/ByTreatAndStock`, `Aggr/Create`, `HisDebate/HisDebateGetSql`.

**Bổ sung 27/10/2026 — `HisExpMest/AggrExam/Approve` xong** (`ChildrenProcessor`, `MedicineProcessor`, `MaterialProcessor` nhận `ref sqlParams`; hai overload `Run` của `HisExpMestAggrExamApprove` đều tạo `sqlParams` và `Execute(sqls, sqlParams)`; `IS_BEING_APPROVED` ... `ID` bind trong cả vòng lặp danh sách). Chỉ còn `{0}` là hằng `DbConfig`. Cùng tình trạng build như trên (0 lỗi ngoài FundAllocation), chưa autotest.

## 2i. Đợt 27/10/2026 (tiếp) — cụm còn lại của HisExpMest (đã xong; build 0 lỗi ngoài FundAllocation; chưa test)

Đã grep lại trước khi sửa, xác nhận từng file còn lỗi.

| File | Nội dung đã sửa |
|---|---|
| `HisExpMest/TestInfo/HisExpMestTestInfoUpdate.cs` | `UPDATE HIS_TREATMENT` (mã nhóm máu ABO/RH, ID hồ sơ) → `AddP` + `Execute(sql, sqlParams)` |
| `HisExpMest/Common/UnexportAndUnapprove/MaterialProcessor.cs` | `SERIAL_NUMBER` (chuỗi từ dữ liệu vật tư, trước đây nháy nội suy) → `AddP` + `GetSql(sql, sqlParams)` |
| `HisExpMest/Bcs/ByPrescription/{ByType,ByPackage}/HisExpMestBcsCreate.cs` | 2 câu `UPDATE HIS_EXP_MEST` (ID + mã phiếu BCS, IN-list ID phiếu DTT/BCS) → `AddP`/`AddIn`; `sqlParams` tạo cạnh `sqls`, `Execute(sqls, sqlParams)` |
| `HisExpMest/AggrExam/Create/HisExpMestAggrExamCreate.cs` (2 hàm), `AggrExam/CreateByTreatAndStock/…` (2 chỗ), `AggrExam/ByTreatAndStock/…`, `Aggr/Create/HisExpMestAggrCreate.cs` | Bộ 3 câu UPDATE `HIS_EXP_MEST` / `_MEDICINE` / `_MATERIAL` (ID + mã phiếu tổng hợp, IN-list ID phiếu con) → `AddP`/`AddIn`; mỗi nơi tạo `sqlParams` ngay sau `sqls` |
| `HisDebate/HisDebateGetSql.cs` | **Không cần sửa**: thân hàm toàn mã bị comment, hàm trả `null`; không có SQL sống |

Ghi chú: không còn `AddInClause`/`string.Format` trong các file trên. Không đụng stored proc, `tools/`. Thứ tự `AddP` trùng thứ tự placeholder (mỗi câu sinh và `sqls.Add` ngay tại chỗ).

**Chưa phủ test:** cả 7 file `.cs` trên chưa chạy autotest/Postman (build đầy đủ bị chặn bởi FundAllocation). Luồng cần thử khi build được: cập nhật thông tin xét nghiệm máu (TestInfo), hủy xuất/duyệt vật tư có serial (Unexport), tạo phiếu BCS theo đơn (ByType/ByPackage), tạo phiếu tổng hợp / tổng hợp xét nghiệm (Aggr, AggrExam Create/ByTreatAndStock).

## 2j. Đợt 28/10/2026 — cụm `HisServiceReq` lẻ của nhóm 14 (đã xong; chưa test)

Injection thật: `Barcode` từ request, `IntructionNote` từ request, `BIIN_TEST_RESULT` từ hệ thống Biin, `messageError`/URL từ thư viện xuất XML, `ASSIGN_TURN_CODE` (chuỗi) từ y lệnh.

| File | Nội dung đã sửa |
|---|---|
| `HisServiceReq/Test/HisServiceReqTestUpdateLabconn.cs` | `UPDATE ... SET BARCODE` + `ID` → `AddP` + `Execute(sql, sqlParams)` |
| `HisServiceReq/Test/SendResultToBiin/UpdateDataProcessor.cs` | Vòng lặp `BIIN_TEST_RESULT` + `ID` → `AddP` (khoá theo `Count`), `Execute(lstSql, sqlParams)` |
| `HisServiceReq/Test/SendResultToLabconn/LisLabconnProcessor.cs` | Bỏ ghép `('a','b') OR ... IN` thủ công → `SqlBind.AddIn` trên `ASSIGN_TURN_CODE` (chuỗi), `GetSql(sql, sqlParams)` |
| `HisServiceReq/Util/HisServiceReqAutoExportXmlProcessor.cs` | Khuôn `string.Format` ×3 nhánh → hàm `BuildUpdateSql(sqlParams, url, desc, id)` |
| `HisServiceReq/Common/Update/Paan/HisServiceReqUpdatePaanIntructionNote.cs` | `INSTRUCTION_NOTE` bind + `AddIn` thay `AddInClause` |

Build `/p:BuildProjectReferences=false`: 0 lỗi ở 5 file trên; lỗi còn lại chỉ thuộc `HisFundAllocation*` và `HisSeseBillRepay*` (thiếu file Filter/DAO/EFMODEL do sync nguồn). Chưa test. Lưu ý: `BIIN_TEST_RESULT` có thể dài — nếu cột là CLOB mà chuỗi >4000 ký tự thì cần kiểm bind kiểu CLOB khi test. Chưa làm: `HisServiceReqGetServiceReqCLSAlert.cs` (đã `EscapeSql`, INSERT dùng lại `{1}`/`{2}` nhiều lần), `Exam/Register/Dkk`, cụm `HisTransReq/QrPayment/AutoQueryOrder` ×3 (`BANK_QUERY_RESPONSE` từ ngân hàng, `BANK_QUERY_AMOUNT` là mảnh có điều kiện).

## 2k. Đợt 28/10/2026 — 10 API HisExpMest còn `EXP_MEST_*_ID = {0}` + `AddInClause`: BaseApprove, ChmsCreate/CreateList/Update, ManuCreate/Update, OtherCreate/Update, RecoverNotTaken, VitaminACreate (đã xong; **chưa test**)

Cùng khuôn 2c–2i: hàm sinh SQL nhận `ref Dictionary<string, object> sqlParams`, tự gán khoá bằng `SqlBind.AddP/AddIn`; `sqls.Add` ngay sau khi sinh nên thứ tự `AddP` = thứ tự placeholder; orchestrator tạo `sqlParams` rỗng rồi `Execute(sqls, sqlParams)`. Các processor trong các thư mục này chỉ do orchestrator cùng nhánh gọi (đã grep) nên đổi chữ ký an toàn.

| File | Nội dung đã sửa |
|---|---|
| `Base/BaseHandler/Approve/{Medicine,Material}Processor.cs`, `HisExpMestBaseApprove.cs` | `SqlUpdateBean`: `EXP_MEST_*_ID` + IN-list bean ID bind; `IS_BEING_APPROVED = NULL ... ID` bind |
| `Chms/CreateChms/{Medicine,Material}Processor.cs`, `HisExpMestChmsCreate.cs` | `SqlUpdateBean` bind (`SESSION_KEY = NULL ...`) |
| `Chms/CreateList/{Medicine,Material}Processor.cs`, `HisExpMestChmsCreateList.cs` | Như trên |
| `Chms/UpdateChms/{Medicine,Material}Processor.cs`, `HisExpMestChmsUpdate.cs` | `SqlUpdateBean` (nhả bean theo `EXP_MEST_*_ID`, gắn bean mới), `SqlDeleteExpMest*`, `DELETE ..._REQ` (METY/MATY/BLTY) → `AddP/AddIn`; `ProcessExpMestBltyReq` nhận thêm `sqlParams` |
| `Manu/Create/{Medicine,Material}Processor.cs`, `Manu/Update/{Medicine,Material,Blood}Processor.cs`, `HisExpMestManuCreate.cs`, `HisExpMestManuUpdate.cs` | Bean/blood/`DELETE` IN-list bind; `ProcessTdlTotalPrice` bind decimal + `ID` (trước đây `ToString("G27")` nội suy) |
| `Other/Create/{Medicine,Material,MaterialReuse,Blood}Processor.cs`, `Other/Update/{Medicine,Material,MaterialReuse,Blood}Processor.cs`, `HisExpMestOtherCreate.cs`, `HisExpMestOtherUpdate.cs` | Như Manu; `Other/Create/BloodProcessor` bind `LAST_EXP_MEST_BLOOD_ID` + `BLOOD_ID` (trước là `string.Format`) |
| `Common/RecoverNotTaken/{Medicine,Material}Processor.cs`, `HisExpMestRecoverNotTaken.cs` | `SqlUpdateBean`, `SqlDeleteExpMest*` bind. `SereServProcessor` không có SQL bind nên giữ nguyên chữ ký |
| `VitaminA/Create/MedicineProcessor.cs`, `HisExpMestVitaminACreate.cs` | `SqlUpdateBean` bind; `ProcessTdlTotalPrice` bind |

Không đụng: `Manu/Create/BloodProcessor`, `*/HisExpMestProcessor`, `ExpMestProcessor` (không có SQL tự viết).

Build `/p:BuildProjectReferences=false` (2>&1): 33 dòng lỗi, tất cả thuộc `HisFundAllocation*` và `HisSeseBillRepay*` (thiếu file sync), **0 lỗi ở file đã sửa**; dll không ghi mới nên chỉ xét lỗi biên dịch, không chạy được. Grep `EXP_MEST_(MEDICINE|MATERIAL)_ID = \{0\}` và `AddInClause` trong các thư mục trên = 0.

**Chưa test.** Cần thử khi build được: duyệt phiếu thay đổi cơ sở (BaseApprove), tạo/sửa phiếu chuyển kho (Chms: Create, CreateList, Update — có nhánh nhả bean và xoá yêu cầu), tạo/sửa phiếu xuất nhà cung cấp (Manu) và phiếu xuất khác (Other, kèm tái sử dụng vật tư và túi máu), thu hồi thuốc chưa lấy (RecoverNotTaken), tạo phiếu vitamin A. Đối chiếu log tìm ORA-01008/01036.

**Kết quả autotest 28/10/2026 cho 10 API mục 2k** (MOS.API Release x86 build lại 11:09 từ MANAGER 11:06; chi tiết trong mục 2l, `run.ps1 -Cases BaseApprove,ChmsCreate,ChmsCreateList,ChmsUpdate,ManuCreate,ManuUpdate,OtherCreate,OtherUpdate,VitaminACreate`): **8 PASS**, 1 SKIP (VitaminACreate), RecoverNotTaken chưa phủ. Log `MOS.API/Logs` không có ORA-/`sql: ` ở case nào; không phát hiện lỗi bind cần báo.

## 2l. Đợt 28/10/2026 — case autotest viết thêm; ĐÃ CHẠY 28/10 (MOS.API Release x86 build lại 10:14, DB test)

**Kết quả chạy 28/10/2026** (bảng bên dưới viết trước khi chạy, cột "Trạng thái" cũ không còn đúng):

| Case | Kết quả | Ghi chú |
|---|---|---|
| `ExpMestGetSql` | **PASS** (phiếu 85034) | 13 lần gọi, log không ORA-; chuỗi có dấu nháy trả 0 dòng; truy vấn thật trả 1 dòng (Detail1, Tutorial, GetBcsMoreInfo). Lưu ý: `HisExpMest/Get` không có bộ lọc trả 0 dòng nên case lấy phiếu mẫu theo trạng thái. Chưa có phiếu BCS thật nên `GetBcsMoreInfo` chạy trên phiếu bất kỳ (vẫn chạy đủ 4 placeholder, không ORA-01008) |
| `PharmacyCashierGet` | **PASS** | 10 lần gọi, 7 trường chuỗi + đủ cả 7 đều 0 dòng, truy vấn trống 26 dòng, log sạch |
| `UpdateTestInfo` | **PASS** (phiếu 84889, túi máu 3718) | cập nhật + trả giá trị gốc, hồ sơ 164918 không đổi |
| `AggrExamByTreatAndStock` | SKIP | không có đơn phòng khám chưa tổng hợp. Case đã được bổ sung nhánh tự kê đơn ngoại trú (`-PresOut`, hồ sơ 164951/kho 485 chỉ có phiếu type 11 nên sạch) rồi xoá sau test, nhưng lần chạy 28/10 token hiện tại (user `haitv`) không phải bác sĩ → `OutPatientPresCreate` bị từ chối (cấu hình 00351). Cần token bác sĩ (hoặc đơn phòng khám có sẵn) rồi chạy lại |
| `PaanIntructionNote` | **PASS** (y lệnh 888319) | y lệnh có **0 `sere_serv_ext`** nên cầu `UPDATE HIS_SERE_SERV_EXT` chạy với `IN` bind nhưng không có dòng để kiểm giá trị; nhánh `TDL_INSTRUCTION_NOTE` đã kiểm |
| `UpdateBarcode` | **PASS** (y lệnh 888317) | route thật là `api/HisTestServiceReq/UpdateBarcode` (class `HisTestServiceReqController`, không phải `HisServiceReq`) — đã sửa trong script |
| `TrackingCreateUpdate` | **PASS** (tờ 30804, y lệnh 887672) | lần đầu FAIL vì `Update` bắt buộc `DEPARTMENT_ID` (lỗi dựng test, không phải bind; tờ 30803 đã xoá); đã sửa script. ICD y lệnh không đổi |
| `AggrCreate` | **PASS** (phiếu 85037) | tạo + `AggrDelete` OK |
| `AggrExamApprove`, `AggrExamApproveList` | **PASS** (phiếu 84926) | duyệt + hủy duyệt, log sạch |
| `AggrExamCreate` | SKIP | DB chỉ còn đơn phòng khám `IS_NOT_TAKEN=1` |

Chưa chạy/phủ: các API đã liệt kê ở bảng "cố ý không tạo case" bên dưới.

Chỉ sửa `tools/sqlbind-autotest/run.ps1` (không đụng `.cs`). 7 case mới nằm trong `ValidateSet`, `$caseDefs` (khoá `Fn`) và hàm `Invoke-*Case`; chạy: `.un.ps1 -StartServer -Cases ExpMestGetSql,PharmacyCashierGet,...` sau khi build Release x86 lại được. Cùng khuôn cũ: mốc log trước/sau từng lệnh, ORA-/`sql: ` = FAIL, ghi rồi hoàn tác, thất bại hoàn tác thì in `pendingUndo`. Ngoại lệ trong thân case được bắt và báo FAIL (không làm dừng cả lượt).

| Case | API | Dữ liệu dùng | Cách dọn | Trạng thái |
|---|---|---|---|---|
| `ExpMestGetSql` | `HisExpMest/GetExpMestDetail1`, `GetExpMestTutorial`, `GetExpMestGroupByTreatment`, `GetBcsMoreInfo` | Phiếu xuất bất kỳ trên DB (mã phiếu/hồ sơ/BN/kho); chuỗi `sbtest' OR '1'='1` vào từng trường chuỗi (`*_CODE__EXACT`, `KEYWORD`), thêm `%' OR 1=1 --`; `GetBcsMoreInfo` ưu tiên phiếu BCS thật (nếu có hằng `ID__BCS`) | Chỉ đọc, không cần dọn | CHƯA CHẠY. PASS = log không ORA-/`sql: `, chuỗi có dấu nháy trả 0 dòng, số dòng truy vấn thật chỉ in ra (không bắt buộc ≥ 1) |
| `PharmacyCashierGet` | `HisExpMest/PharmacyCashierGet` | Kho đầu tiên user có quyền + phòng thu ngân đầu tiên (`HisCashierRoom/Get`); thử riêng từng trường chuỗi (7), một lần đủ cả 7, một lần chỉ số/danh sách | Chỉ đọc | CHƯA CHẠY. Nếu DB không có phòng thu ngân/kho thì kết quả rỗng vì điều kiện không khớp (case ghi chú trong dòng kết quả) |
| `UpdateTestInfo` | `HisExpMest/UpdateTestInfo` | Đơn máu (`ID__DM`) có túi máu `IS_ACTIVE=1`, BN đã có ABO+RH và hồ sơ đã có `TDL_PATIENT_BLOOD_*` trùng BN (để nhánh `UPDATE HIS_TREATMENT` chạy mà không đổi dữ liệu BN/hồ sơ) | Gọi lại API với giá trị gốc của túi máu (PUC, SCANGEL, COOMBS, TEST_TUBE, NOTE…), kiểm khớp | CHƯA CHẠY. Chỉ SKIP khi không có đơn máu an toàn; không phủ nhánh đổi nhóm máu BN (không hoàn tác được bằng API) |
| `AggrExamByTreatAndStock` | `HisExpMest/AggrExamByTreatAndStock` (+ `AggrExamDelete` để dọn) | (hồ sơ, kho) mà MỌI phiếu xuất là đơn phòng khám chưa gán tổng hợp, chưa có THPK (vì API UPDATE tất cả phiếu con của cặp đó) | `AggrExamDelete`, kiểm phiếu con hết `AGGR_EXP_MEST_ID`/`TDL_AGGR_EXP_MEST_ID` | CHƯA CHẠY. Hiện DB chỉ còn đơn phòng khám `IS_NOT_TAKEN=1` (ghi chú ở case `AggrExamCreate` trong run.ps1) nên nhiều khả năng SKIP |
| `PaanIntructionNote` | `HisServiceReq/PaanIntructionNote` | Y lệnh giải phẫu bệnh (`ID__GPBL`) chưa xử lý, mọi `sere_serv_ext.INSTRUCTION_NOTE` = `TDL_INSTRUCTION_NOTE` | Gọi lại với ghi chú gốc (rỗng → null), kiểm cả y lệnh lẫn ext | CHƯA CHẠY. Test dùng `sbtest' OR '1'='1 autotest`; cần y lệnh GPBL CXL trên DB |
| `UpdateBarcode` | `HisTestServiceReq/UpdateBarcode` | Y lệnh xét nghiệm CXL, chưa lấy mẫu, đã có BARCODE sẵn; thử tìm theo mã y lệnh rồi theo barcode (cờ `IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE` chưa biết) | Gọi lại với barcode gốc (API không nhận barcode rỗng nên bắt buộc có barcode gốc) | CHƯA CHẠY |
| `TrackingCreateUpdate` | `HisTracking/Create`, `Update`, `Delete` | 1 y lệnh của hồ sơ `-PresOut` chưa gắn tờ điều trị, các cờ `IS_NOT_SHOW_*` rỗng; ICD tờ điều trị copy từ y lệnh (nhánh `SERVICE_REQ_ICD_OPTION` không đổi ICD) | `HisTracking/Delete` trong `finally`; kiểm hết `TRACKING_ID` và ICD y lệnh không đổi | CHƯA CHẠY. Có thể SKIP nếu hồ sơ đã khoá/ra viện (TRACKING_TIME bị chặn) hoặc `Update` đòi thêm trường |

**API cố ý KHÔNG tạo case (lý do):**

| API | Lý do |
|---|---|
| `HisExpMest/BcsCreate` (ByType/ByPackage) | Cần dựng chuỗi đơn → DTT → phiếu bù; mỗi lần tạo sinh phiếu BCS gắn nhiều phiếu DTT và cập nhật chéo bằng IN-list, đã đọc code: tạo BCS ghi `XBTT_EXP_MEST_ID` lên các phiếu DTT/BCS nguồn và không có đường xoá nào gỡ lại cột này → không hoàn tác được bằng API, một lần chạy làm hỏng dữ liệu test. Nên test tay trên DB test |
| `HisExpMest/Unexport*` nhánh vật tư serial | Phải thực xuất vật tư có số serial thật rồi huỷ; DB chưa biết có vật tư serial ở kho user có quyền, và thực xuất serial có thể tự sinh nhập/chuyển kho |
| `HisServiceReq/Start`, `Unstart` | Còn là `:paramN` vị trí (không phải bind theo tên của đợt này); `Start` kích hoạt tự xuất XML/Hoc3176/PACS-LIS gửi ra ngoài, không hoàn tác được bằng `Unstart` |
| `HisDispense/Confirm`, `PackingConfirm` | Cần phiếu bào chế đủ trạng thái; xác nhận sinh phiếu xuất/nhập và đổi tồn kho, chưa có API huỷ tương ứng trong test; ngoài `Export` bean đã được phủ qua 2c |
| `HisTreatment/Finish`, `Unfinish`, `ExportXmlCheckIn` | Kết thúc điều trị chạy cả chuỗi (viện phí, BHYT, giường, tự xuất XML, đồng bộ cổng ngoài); `ExportXmlCheckIn` gửi ra ngoài. Không có cách dựng an toàn trên DB dùng chung |
| 9 API "Get" còn lại của `HisExpMestGetSql` | Đề bài ghi 13 API, nhưng `MOS.API/Controllers/HisExpMestControllerSql.cs` chỉ có 4 action Get (đã phủ); không thấy thêm action khác gọi `HisExpMestGetSql` |

**Case cho 10 API mục 2k (chạy 28/10/2026):**

| Case | API | Kết quả | Dữ liệu dùng / cách dọn / ghi chú |
|---|---|---|---|
| `BaseApprove` | `HisExpMest/BaseApprove` (+ `BaseUnapprove`) | **PASS** (phiếu 84263) | Phiếu bù cơ số STT yêu cầu; duyệt hết dòng yêu cầu rồi hủy duyệt, kiểm `APPROVAL_*`, trạng thái về cũ |
| `ChmsCreate` | `ChmsCreate` | **PASS** (85038) | Kho xuất 365 → kho nhận do user có quyền (cặp qua `HIS_MEST_ROOM`); xuất theo lô 1 thuốc + 1 vật tư; kiểm bean `IS_ACTIVE=0`/hết `SESSION_KEY`; `HisExpMest/Delete`, kiểm bean trả về |
| `ChmsCreateList` | `ChmsCreateList` | **PASS** (85039) | Như trên, 1 phiếu trong danh sách |
| `ChmsUpdate` | `ChmsUpdate` | **PASS** (85040/85065) | Tạo bằng ChmsCreate rồi sửa; kiểm bean cũ được nhả khi đổi lô, `Delete` |
| `ManuCreate` | `ManuCreate` | **PASS** (85062) | Phiếu nhập NCC đã nhập (kho 366), 1 thuốc (không có vật tư cùng phiếu nhập nên chưa phủ `Manu/*/MaterialProcessor`); `Price`=1000 để chạy `ProcessTdlTotalPrice` bind |
| `ManuUpdate` | `ManuUpdate` | **PASS** (85064) | Như trên + sửa |
| `OtherCreate` | `OtherCreate` | **PASS** (85055) | Kho 485 là kho tự duyệt/tự thực xuất → phiếu STT DONE, bean đã tiêu thụ nên chỉ kiểm chi tiết + `TDL_TOTAL_PRICE`; dọn bằng `Unexport` → `Unapprove` → `Delete` |
| `OtherUpdate` | `OtherUpdate` | **PASS** (85060/85066) | Chọn kho không tự duyệt (366) để phiếu ở STT yêu cầu mới sửa được; kiểm nhả bean khi đổi lô |
| `VitaminACreate` | `VitaminACreate` | **SKIP** | Mọi ban ghi `HIS_VITAMIN_A` đều "chưa được xử lý" (thiếu `EXECUTE_TIME`), API từ chối trước khi chạy SQL bind. Cần dữ liệu vitamin A đã xử lý |
| — | `RecoverNotTaken` | **chưa phủ** | Cần đơn thuốc (phiếu kê) ở trạng thái `IS_NOT_TAKEN`; token hiện tại không phải bác sĩ nên không kê đơn mới được, và đảo ngược trên đơn thật `IS_NOT_TAKEN=1` làm đổi dữ liệu thật |

Chưa phủ cho 10 API này: túi máu (Blood), `MaterialReuse`, serial, xuất theo loại (không bean). Sự cố trong lúc dựng test: các phiếu `Other` 85043/85044 (kho tự duyệt) tạo ra lúc đầu bị kẹt vì `Delete` không nhận phiếu đã duyệt/thực xuất — đã dọn bằng `Unexport` + `Unapprove` + `Delete`, hiện không còn phiếu autotest nào sót (`pendingUndo` rỗng ở lượt cuối). Bẫy khi chạy lại: iisexpress cũ còn treo (cổng 12117 listen nhưng không đáp) làm `-StartServer` báo "không lên sau 3 phút" — kill `iisexpress` rồi chạy lại.

**Rà 4 case sẵn có chưa ghi kết quả** (`AggrCreate`, `AggrExamCreate`, `AggrExamApprove`, `AggrExamApproveList`; chỉ đọc code, chưa chạy):

- `AggrCreate` / `AggrExamCreate` (`Invoke-AggrCreateCase`): SDO `{ReqRoomId, Description, ExpMestIds}` đúng `HisExpMestAggrSDO`; chỉ thử phiếu con đã có chi tiết, kiểm `AGGR_EXP_MEST_ID`, `TDL_AGGR_EXP_MEST_ID` rồi xoá bằng `AggrDelete`/`AggrExamDelete`, kiểm cả hai về trạng thái cũ → hợp lý. Đã sửa lỗi cú pháp lệnh ở nhánh SKIP "không tìm thấy phiếu con" (dấu `+` giữa hai chuỗi bị coi là tham số thừa nên mất nửa thông báo — nay đặt trong ngoặc). `AggrExamCreate` hiện sẽ SKIP vì DB chỉ còn đơn phòng khám `IS_NOT_TAKEN=1`.
- `AggrExamApprove` / `AggrExamApproveList`: dùng vòng chung; SDO `{ExpMestId, ReqRoomId[, ExpMestIds]}` đúng `HisExpMestSDO`; chỉ chọn phiếu tổng hợp đã có chi tiết (vì `AggrExamUnapprove` từ chối phiếu rỗng nên duyệt xong sẽ không hoàn tác được); kiểm `APPROVAL_LOGINNAME/TIME` rồi `AggrExamUnapprove(List)`, kiểm trạng thái về lại. Hợp lý. Rủi ro còn lại: nếu phiếu con thiếu tồn thì API từ chối (SKIP, không phải lỗi bind); chưa phủ trường hợp tự động thực xuất sau duyệt.

## 2m. Đợt 28/10/2026 (tiếp) — dọn 10 dòng "Chưa xử lý" của `API-BindVariable-MOS.xlsx`

- `HisSereServ/UnacceptNoExecuteByServiceReq`: `HisSereServAcceptNoExecuteByServiceReq.Unaccept` còn `string.Format` ID → bind (`AddP` + `Execute(sqls, sqlParams)`). Chưa có autotest.
- 9 dòng Get của `HisExpMest` (`Get`, `GetView`, `GetSummary`, `GetView1`–`GetView5`, `GetView5Dynamic`): đã kiểm, đi qua DAO/EF predicate, không có SQL thô (`HisExpMest/Common/Get` chỉ `HisExpMestGetSql.cs` chứa SQL, 4 hàm đã bind). Chuyển sang "Không áp dụng", không cần sửa.
- Build `MOS.MANAGER` đầy đủ (không dùng `BuildProjectReferences=false`) **thoát 0, 0 dòng lỗi** lúc 12:04 28/10/2026 — các file `HisFundAllocation*`/`HisSeseBillRepay*` đã có đủ, ghi chú "build hỏng" ở các mục 2h–2k không còn đúng.

## 2n. Đợt 28/10/2026 — cụm lẻ chạy song song (đã xong phần ghi bên dưới; chưa test)

- `HisServiceReq/Exam/Register/Dkk/HisServiceReqExamRegisterDkk.cs` (`UpdateServiceReqInfo`, thread cập nhật triệu chứng/lý do khám): `UPDATE HIS_SERVICE_REQ SET HOSPITALIZATION_REASON='{0}', NOTE='{1}' WHERE ID={2}` là injection thật (văn bản tự do từ SDO) → bind cả 3 giá trị bằng `SqlBind.AddP` (thứ tự reason, note, id; `sqls.Add` ngay sau khi sinh), `Execute(sqls, sqlParams)`. Câu `SELECT ... HIS_PATIENT ... :param1` ở dòng ~229 đã bind sẵn. Không còn SQL động khác trong file.

- `HisServiceReq/Prescription/PresReserve/HisServiceReqPresReserveUtil.cs`: xoá `SqlRelease(id)` cũ (không còn ai gọi); `SqlRelease(id, ref sqlParams)` và `SqlMoveBeansOfExpMestToReserve(expMestId, prescriptionId, ref sqlParams)` bind `SESSION_KEY` + `EXP_MEST_ID` (mỗi câu một khoá riêng, thứ tự AddP = thứ tự placeholder). Nơi gọi: `HisServiceReq/Common/Truncate/HisServiceReqTruncate.cs` `ProcessDetail` (3 câu DELETE/UPDATE theo `raw.ID` cũng bind, `Execute(sqls, sqlParams)`); `HisExpMest/Common/Delete/HisExpMestTruncate.cs` (khối `BEGIN...END` của `Execute(sql, sqlParams)`; câu bean chèn đầu danh sách nên các câu inline còn lại không có placeholder, không lệch thứ tự). MOS.MANAGER Debug build 0 lỗi. Đã thêm case `ServiceReqTruncate` vào `tools/sqlbind-autotest/run.ps1` (tạo đơn ngoại trú rồi `HisServiceReq/Delete`); **chưa chạy** (chưa build được MOS.API Release x86 theo csproj AnyCPU, tránh đụng bin của phiên khác). Nhánh giữ chỗ nhà thuốc (`IS_RESERVE_DRUG_STORE_AVAILABLE`) và xoá phiếu bán theo đơn (`HisExpMestTruncate` + `SqlMoveBeansOfExpMestToReserve`) cần cấu hình riêng — chưa test.

- `HisServiceReq/Common/Get/HisServiceReqGetServiceReqCLSAlert.cs` (`CreateAlertForServiceReqCLS`): bỏ `string.Format` + `EscapeSql`; `INSERT INTO HIS_ALERT ... SELECT :p0..:p6 FROM DUAL WHERE NOT EXISTS (... AL.TITLE = :p7 ...)` bind ROOM_ID, DEPARTMENT_ID, TITLE, CONTENT, RECEIVE_DEPARTMENT_IDS (chuỗi), CREATE_TIME, CREATOR và TITLE lần hai (AddP riêng cho từng lần xuất hiện, một Dictionary chung cho cả lô), `Execute(sqls, sqlParams)`. Build `MOS.MANAGER` Debug thoát 0 (13:58 28/10). **Chưa test**: hàm không có nơi gọi nào trong repo (không có route) nên không thêm case autotest.

## 3. Việc cần làm lại (đã bị revert)

Danh sách theo nhóm thư mục, làm tuần tự; mỗi nhóm: grep lấy hiện trạng → sửa hàm sinh SQL trước rồi tới orchestrator → build 0 lỗi → grep xác minh → sang nhóm kế.

- [ ] **Nhóm 1 — Chuỗi máu (xuyên thư mục).** `HisExpMestBlood/HisExpMestBloodMaker.cs` (`TDL_BLOOD_CODE`, hai nhánh) ↔ `HisExpMest/Common/Approve/BloodProcessor.cs` (chỉ truyền tiếp) ↔ orchestrator `HisExpMestApprove.cs`; kèm `MaterialReuseProcessor` cùng thư mục.
- [ ] **Nhóm 2 — `HisExpMest/Aggr/Approve`.** Children/Medicine/Material/OddMedicine/OddMaterial + orchestrator (`IS_BEING_APPROVED`, `HAS_NOT_PRES`, hai nhánh).
- [ ] **Nhóm 3 — `HisExpMest/AggrExam/Approve`.** Có **hai overload `Run`** (một phiếu và danh sách nhiều phiếu), không được bỏ sót overload danh sách.
- [ ] **Nhóm 4 — `HisExpMest/Aggr/Export` + `AggrExam/Export`.** Hai thư mục giống nhau; overload danh sách của AggrExamExport dùng stored proc `PRO_AGGR_EXAM_EXPORT` — **không sửa**.
- [ ] **Nhóm 5 — `HisExpMest/InPres`** (Approve và Export, gồm `ServiceReqProcessor`).
- [ ] **Nhóm 6 — `HisExpMest/Common/Export` + `Base/BaseHandler/Export`** (gồm `MediStockMety/MediStockMaty`).
- [x] **Nhóm 7 — `HisExpMest/Sale`** *(xong 19/10/2026, mục 2e)* (Create và Update). Bốn hàm sinh SQL dùng chung bởi **sáu orchestrator**; `SESSION_KEY` là dữ liệu request nên là injection thật. `HisExpMestSaleCreate`/`SaleUpdate` đang dùng `List<object> listParams` positional, chuyển hẳn sang Dictionary.
- [ ] **Nhóm 8 — `HisServiceReq/Prescription/OutPatient` + `Subclinical`** (Create và Update): 8 hàm sinh SQL + 4 orchestrator. *(OutPatient + InPatient xong 21/10/2026, mục 2f; `Subclinical` + `CreateByConfig` xong mục 2g, chưa test; còn `Blood`.)*
- [x] **Nhóm 9 — `HisExpMest/Common/UpdatePresInApprove`** *(xong 21/10/2026, mục 2g; chưa test)* (một file, khoảng 30 câu — nặng nhất; `MODIFIER` lấy từ token, bind cả amount/modifyTime/id).
- [ ] **Nhóm 10 — `HisServiceReq/CheckAssignSimultaneity` + `HisSereServ/CheckExecuteTimes`.** *(Hai file này hiện vẫn còn `SqlBind.AddP` — kiểm lại trước khi làm.)*
- [ ] **Nhóm 11 — `HisVaccination` + `HisVaccinationExam`.** *(Phần `HisVaccination` còn giữ; cần kiểm `HisVaccinationExam/Register`.)*
- [ ] **Nhóm 12 — Lẻ:** `HisTreatment/Update/Finish/HisTreatmentFinish.cs` *(còn giữ)*, `HisImpMest/Moba/Sale/TransactionProcessor.cs` *(còn giữ)*.
- [ ] **Nhóm 13 — Quét rộng:** `EXP_MEST_(MEDICINE|MATERIAL)_ID = {0} %IN_CLAUSE%` ở khoảng 55 file (`Prescription/InPatient` và cả ba nhánh `SaleExpMest`, `Subclinical/CreateByConfig`, `HisExpMest/{Chms,Manu,Other,VitaminA}`, `Common/RecoverNotTaken`, `Base/BaseHandler/Approve`, hai `Maker` dùng chung là `HisExpMestMedicineMaker`/`HisExpMestMaterialMaker`…).
- [ ] **Nhóm 14 — Ngoài phạm vi 13 nhóm ban đầu** (đợt 12/08 đã làm xong rồi bị revert): `HisTracking` ×3 (ICD và TRADITIONAL_ICD từ request; `processUpdateClob` đang bind positional), cụm XML của `HisTreatment` ×8 (`ExportXml`, `ExportXmlCheckIn`, `HeinApproval`, `AutoExportXmlProcessor`, `AutoExportXml4210Collinear`, `AutoExportXml2076Processor`, `UpdateXmlResult`, `Unfinish`), `HisServiceReq` ×4 (`Paan`, `TestUpdateLabconn`, `SendResultToBiin`, `Util/AutoExportXml`), `HisSereServ/AcceptNoExecute`, `HisTransReq/QrPayment` ×2 (`BANK_QUERY_AMOUNT` là mảnh SQL có điều kiện, phải ghép riêng nhưng giá trị vẫn bind), `Aggr/AggrExam/Bcs *Create` ×6, `HisExpMestGetSql`, `PharmacyCashierGet`, `HisExpMestTestInfoUpdate`, `Common/UnexportAndUnapprove/MaterialProcessor`.
- [ ] **Nhóm 15 — Cơ chế positional cũ (ưu tiên thấp, không phải lỗ hổng).** Các file vẫn dùng `Execute/GetSql(sql, listParams.ToArray())` với `:paramN`: đã tham số hoá nên không có injection, nhưng bind theo vị trí nên dễ lệch khi refactor. Ví dụ: `HisExpMest/Common/ApproveNotTaken`, `HisPatient/HisPatientGetSql.cs` (2 chỗ), `HisAccountBook/HisAccountBookGetSql.cs`, `HisBedLog/TakeBedsInUse`, `HisNumOrderBlock/HisNumOrderBlockGetSql.cs`, `StockByWarehouse/*` (5 chỗ), `HisExpMest/Sale/Get/HisExpMestGetForSale.cs`.

## 4. Cách xác minh

### Build

```
& "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe" "D:\IMSys\BACKEND\MOS\MOS.MANAGER\MOS.MANAGER.csproj" /t:Build /p:Configuration=Debug /v:m /nologo > "$env:TEMP\mos.log" 2>&1; "EXIT=$LASTEXITCODE"
```

**Bắt buộc có `2>&1`.** MSBuild ghi dòng `error` ra stderr; nếu chỉ `> log` thì log không chứa lỗi, mà dòng cuối stdout vẫn là `MOS.MANAGER -> ...\bin\Debug\MOS.MANAGER.dll`, rất dễ kết luận sai là "0 lỗi". Luôn kiểm thêm `$LASTEXITCODE` và thời điểm sửa của `bin\Debug\MOS.MANAGER.dll` (phải là lúc vừa build).

### Grep

```
grep 1: (SESSION_KEY|LOGINNAME|USERNAME|MODIFIER)\s*=\s*'\{[0-9]+\}'    → phải bằng 0
grep 2: = '\{[0-9]+\}'                                                  → chỉ còn chỗ đã ghi chú chủ đích
grep 3: EXP_MEST_(MEDICINE|MATERIAL)_ID = \{0\}                         → phải bằng 0
grep 4: LIKE '%\{[0-9]+\}%'                                             → phải bằng 0 (grep 2 KHÔNG bắt được mẫu này)
```

### Kiểm thử thực tế

Chạy `docs/SqlBindVariable-Audit.postman_collection.json` với giá trị chứa dấu nháy đơn (`'`), rồi **đối chiếu log ở `MOS.API/Logs`**. Lớp DAO nuốt exception nên HTTP 200 không đủ tin — lệch bind (ORA-01008/01036) chỉ lộ trong log. Đây là bước quan trọng nhất và build xanh không thay thế được.

## 5. Bẫy đã gặp

1. `Execute(List<string>, Dictionary)` gộp `BEGIN...END`: khoá trùng tên nhưng giá trị khác nhau sẽ đè nhau. Khoá sinh theo `Count` triệt tiêu rủi ro này.
2. Không bao giờ thêm khoá "phòng hờ" vào Dictionary khi chưa có placeholder tương ứng — sẽ bị ORA-01036.
3. `AggrExam` Approve và Export đều có hai overload `Run`; overload dùng stored proc thì không sửa.
4. Hàm sinh SQL ở `Sale` và `Prescription` được nhiều orchestrator gọi: đổi chữ ký xong phải grep tên hàm để sửa hết nơi gọi rồi mới build.
5. PowerShell `.Replace()` nhiều dòng dễ trượt vì CRLF — dùng công cụ Edit với khớp chính xác, hoặc thay từng dòng đơn.
6. Mẫu `LIKE '%{0}%'` không bị grep 2 bắt, nhưng vẫn là injection thật (phát hiện ở `HisExpMestGetSql` và `PharmacyCashierGet`).
7. `MOS.MANAGER.csproj` từng thiếu `<Compile Include>` cho 7 file `Pacs\PacsProcessor\PacsCarestream\*` khiến toàn bộ project không biên dịch được; hiện đã được bổ sung.

9. **Khối `BEGIN...END` nhiều bind: trần 32.768 (PLS-00183) và biên dịch chậm theo bình phương** — việc 62262, 09/11/2026. `AddIn` đệm IN-list lên mẫu (tối thiểu 50) nên mỗi dòng phiếu tốn ≥ 51 bind; phiếu BCS 1469 dòng = 74.970 bind trong một khối → PLS-00183. Đo trên DB dev (câu cập nhật bean 51 bind): 2.550 bind 1,2 s; 7.650 bind 11,3 s; 15.300 bind 43,8 s (bản literal cũ 300 câu: 2,6 s); chia 3 khối ≤ 30.000 bind cho 1.470 câu: 317 s → chia khối KHÔNG dùng được. **Nghiêm trọng hơn: khối lớn bind theo vị trí bị LỆCH âm thầm** — khuôn bean 515 câu: 441/515 câu nhận nhầm giá trị (từ câu 58), 300 câu: 163/300 (từ câu 131), 100 câu: đúng hết → `EXP_MEST_*_ID` nhận ID bean → ORA-02291 `HIS_*_BEAN_FK6` (mục 6 báo cáo 62262); câu không có FK có thể ghi sai mà không báo lỗi. Vá ở DAO: `SqlExecute.Execute(List<string>, Dictionary)` hễ có tham số là chạy **từng câu** trên một connection + một transaction (lỗi câu nào → rollback hết, như một khối); mỗi câu chỉ nhận tham số của nó, **bind theo tên** (`BindByName = true`), placeholder đổi tên về `:bv0, :bv1...` theo thứ tự xuất hiện để các câu cùng khuôn dùng lại cursor; câu DML chạy như SQL thường, câu khác hoặc chuỗi chứa nhiều lệnh (`;` bên trong) bọc `BEGIN ...; END;`. Kết quả DB dev: 1.470 câu / 74.920 bind = 2,7 s; khuôn 515 câu bind đúng 100% trong 1,3 s. Còn bind theo vị trí (chưa vá, cần rà nếu khối/câu lớn): `Execute(string, Dictionary)` (vd `HisExpMestTruncate` truyền nguyên khối `BEGIN...END`), `GetSql/GetSqlSingle(sql, Dictionary)`, các overload `params object[]`.

8. **Lớp DAO KHÔNG đặt `BindByName`** (grep toàn repo = 0, trừ nhánh chạy từng câu ở mục 9). Đường Dictionary thực chất bind theo **thứ tự thêm vào Dictionary**: câu SQL đơn bind theo từng lần xuất hiện, khối `BEGIN...END` bind theo tên duy nhất theo thứ tự xuất hiện. Vì vậy: mỗi khoá chỉ xuất hiện một lần trong câu SQL đơn, và **thứ tự gọi `AddP`/`AddIn` phải trùng thứ tự placeholder trong text** (kể cả thứ tự `sqls.Add` giữa các câu). Sinh SQL rồi `sqls.Add` ngay tại chỗ là cách an toàn.

## 6. Lỗi tiềm ẩn đã phát hiện khi bind

`HisTransaction/Uncancel/HisTransactionUncancel.cs`, hàm `ProcessExpMest`: khuôn `string.Format` cũ dùng `{1}` cho **cả** `CASHIER_LOGINNAME` và `CASHIER_USERNAME`, tham số `CASHIER_USERNAME` truyền vào nhưng không được dùng. Bản đã bind gán đúng từng cột. Nếu muốn giữ nguyên hành vi cũ thì cho hai cột dùng chung một khoá.