# Plan: Bo sung thong tin PTTT vao API GetClinicalDetailForEmr

## 1. Tong quan

### Muc tieu
Bo sung 5 truong thong tin vao response `PhauThuatThuThuatEmrTDO` cua API `GetClinicalDetailForEmr` de dong bo sang he thong **vo benh an** (EMR):

| Field TDO | Nguon du lieu |
|-----------|---------------|
| `TenPhongMo` | `V_HIS_ROOM.ROOM_NAME` (tra cuu qua `HIS_SERVICE_REQ.EXECUTE_ROOM_ID`) |
| `MucDoCapCuu` | `V_HIS_SERE_SERV_PTTT.PTTT_PRIORITY_ID` |
| `MaICDChanDoanChinh` | `V_HIS_SERE_SERV_PTTT.ICD_CODE` |
| `MaICDTruoc` | `V_HIS_SERE_SERV_PTTT.BEFORE_PTTT_ICD_CODE` |
| `MaICDSau` | `V_HIS_SERE_SERV_PTTT.AFTER_PTTT_ICD_CODE` |

### API
| Thong tin | Gia tri |
|-----------|---------|
| HTTP | `GET api/HisTreatment/GetClinicalDetailForEmr` |
| Controller | [HisTreatmentControllerSql.cs](../MOS.API/Controllers/HisTreatmentControllerSql.cs) line 195-214 |
| Manager | [HisTreatmentManagerSql.cs](../MOS.MANAGER/HisTreatment/HisTreatmentManagerSql.cs) line 220-238 |
| Processor | [HisTreatmentGetSql.cs](../MOS.MANAGER/HisTreatment/Get/HisTreatmentGetSql.cs) — method `GetClinicalDetailForEmr` (line 916+), `ProgressPhauThuatThuThuat` (line 1267+) |
| TDO | [HisTreatmentClinicalDetailForEmrTDO.cs](../MOS.TDO/HisTreatmentClinicalDetailForEmrTDO.cs) — class `PhauThuatThuThuatEmrTDO` |

---

## 2. Hien trang (da khao sat code)

### TDO — `PhauThuatThuThuatEmrTDO`
File: [HisTreatmentClinicalDetailForEmrTDO.cs](../MOS.TDO/HisTreatmentClinicalDetailForEmrTDO.cs)

Da co cac field lien quan:
- `ChanDoanChinh` (string) — map tu `ICD_NAME`
- `ChanDoanTruocPhauThuatThuThuat` (string) — map tu `BEFORE_PTTT_ICD_NAME`
- `ChanDoanSauPhauThuatThuThuat` (string) — map tu `AFTER_PTTT_ICD_NAME`

**Chua co** 5 field spec yeu cau: `TenPhongMo`, `MucDoCapCuu`, `MaICDChanDoanChinh`, `MaICDTruoc`, `MaICDSau`.

### Entity `V_HIS_SERE_SERV_PTTT`
File: `MOS.EFMODEL\DataModels\V_HIS_SERE_SERV_PTTT.cs`

Cac field can dung da co san:
- `PTTT_PRIORITY_ID` (long?) — line ~24
- `ICD_CODE` (string)
- `BEFORE_PTTT_ICD_CODE` (string)
- `AFTER_PTTT_ICD_CODE` (string)
- `SERE_SERV_ID` (long) — link toi `HIS_SERE_SERV.ID`

> Chu y: View nay **khong co** `SERVICE_REQ_ID` truc tiep. Phai thong qua `HIS_SERE_SERV.SERVICE_REQ_ID`.

### Entity `HIS_SERVICE_REQ`
File: `MOS.EFMODEL\DataModels\HIS_SERVICE_REQ.cs` — line 64

Da co `EXECUTE_ROOM_ID` (long).

### Cache `HisRoomCFG`
File: `MOS.MANAGER\Config\CFG\HisRoomCFG.cs`

Pattern chuan de lay ROOM_NAME:
```csharp
V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(r => r.ID == serviceReq.EXECUTE_ROOM_ID);
string tenPhongMo = exeRoom != null ? exeRoom.ROOM_NAME : null;
```

### Flow trong Processor
Method `ProgressPhauThuatThuThuat` (line 1267) da co san:
- Input: `List<V_HIS_SERE_SERV_PTTT> sereServPttts`, `List<HIS_SERE_SERV> sereServAlls`, `List<HIS_SERVICE_REQ> serviceReqs`
- Foreach qua tung `sspttt` (V_HIS_SERE_SERV_PTTT):
  - Lay `ss = sereServAlls.FirstOrDefault(o => o.ID == sspttt.SERE_SERV_ID)`
  - Lay `serviceReq = serviceReqs.FirstOrDefault(o => o.ID == ss.SERVICE_REQ_ID)` (line 1280)
  - Tao `PhauThuatThuThuatEmrTDO` tai line 1419
- → Cac bien `sspttt` va `serviceReq` da co san, chi can map them 5 field moi.

---

## 3. Thiet ke giai phap

### Nguyen tac
1. **Additive only** — chi them field moi, khong sua logic hien co.
2. **Null-safe** — neu khong tim thay room / pttt record → field = null (khong throw).
3. **Pattern nhat quan** — dung pattern tra cuu `HisRoomCFG.DATA.FirstOrDefault(...)` giong cac cho khac.
4. **Scope** — Spec noi "Voi moi thong tin xu ly PTTT" → chi sua trong `ProgressPhauThuatThuThuat` (method dung cho list `PhauThuatThuThuat`).
   - **Khong sua** `ProgressChanDoanHinhAnh` (CDHA khong phai PTTT).
   - **Khong sua** `ProcessSSHasNoPttt` (day la SERE_SERV khong co record PTTT → khong co du lieu PTTT de map, chi co `TenPhongMo` la map duoc; nhung spec chi yeu cau PTTT → de lam sau neu can).

---

## 4. Chi tiet thay doi

### 4.1. TDO — Them 5 property moi

**File**: `MOS.TDO\HisTreatmentClinicalDetailForEmrTDO.cs`

Them vao class `PhauThuatThuThuatEmrTDO`:
```csharp
//Thong tin bo sung cho EMR vo benh an
public string TenPhongMo { get; set; }
public long? MucDoCapCuu { get; set; }
public string MaICDChanDoanChinh { get; set; }
public string MaICDTruoc { get; set; }
public string MaICDSau { get; set; }
```

> Kieu `long?` cho `MucDoCapCuu` theo spec `PTTT_PRIORITY_ID` (Nullable<long>). Neu EMR can ten cap cuu (string) → co the mo rong sau.

---

### 4.2. Processor — Map du lieu trong `ProgressPhauThuatThuThuat`

**File**: `MOS.MANAGER\HisTreatment\Get\HisTreatmentGetSql.cs`

**Vi tri**: line 1419-1451 — noi tao `new PhauThuatThuThuatEmrTDO() { ... }`

**Truoc do (trong foreach)**, them lookup room (sau line 1280 `HIS_SERVICE_REQ serviceReq = ...`):
```csharp
V_HIS_ROOM exeRoom = (serviceReq != null) 
    ? HisRoomCFG.DATA.FirstOrDefault(r => r.ID == serviceReq.EXECUTE_ROOM_ID) 
    : null;
```

**Sau do trong object initializer** `new PhauThuatThuThuatEmrTDO() { ... }` (truoc line 1451, sau `EKipMo = lstEKipMo`):
```csharp
//Thong tin bo sung cho EMR
TenPhongMo = exeRoom != null ? exeRoom.ROOM_NAME : null,
MucDoCapCuu = sspttt.PTTT_PRIORITY_ID,
MaICDChanDoanChinh = sspttt.ICD_CODE,
MaICDTruoc = sspttt.BEFORE_PTTT_ICD_CODE,
MaICDSau = sspttt.AFTER_PTTT_ICD_CODE,
```

---

## 5. Tong hop file can sua

| File | Thay doi |
|------|----------|
| `MOS.TDO\HisTreatmentClinicalDetailForEmrTDO.cs` | +5 property vao class `PhauThuatThuThuatEmrTDO` |
| `MOS.MANAGER\HisTreatment\Get\HisTreatmentGetSql.cs` | +lookup `V_HIS_ROOM` trong `ProgressPhauThuatThuThuat`, +map 5 field moi trong object initializer line ~1419 |

### Khong can sua
| Thanh phan | Ghi chu |
|-----------|---------|
| Controller `HisTreatmentControllerSql.cs` | Khong thay doi signature |
| Manager `HisTreatmentManagerSql.cs` | Chi wrap result, khong can sua |
| Entity `V_HIS_SERE_SERV_PTTT.cs` | Cac field can dung da co san |
| Entity `HIS_SERVICE_REQ.cs` | `EXECUTE_ROOM_ID` da co san |
| `HisRoomCFG` | Cache da co, chi su dung |

---

## 6. Luu y quan trong

### 6.1. Null-safe
- `serviceReq` co the null (SERE_SERV khong lien ket service_req) → phai check truoc khi lookup room
- `HisRoomCFG.DATA.FirstOrDefault(...)` co the null → check `exeRoom != null` truoc khi truy cap `ROOM_NAME`
- `sspttt.PTTT_PRIORITY_ID` la `Nullable<long>` → map truc tiep vao `long?`, khong can convert

### 6.2. Performance
- `HisRoomCFG.DATA` la **static cache** (da load 1 lan, khong hit DB moi vong loop).
- Lookup `FirstOrDefault` tren collection nho → O(n) nhung n nho (chi cac room trong he thong).
- **Khong can batch-load** — pattern hien tai da toi uu.

### 6.3. Khong anh huong `ProgressChanDoanHinhAnh`
Method `ProgressChanDoanHinhAnh` (line 1464) cung tao `PhauThuatThuThuatEmrTDO` nhung map sang `ChanDoanHinhAnh` list. Neu client EMR chi doc `PhauThuatThuThuat` list → khong anh huong. Neu sau nay EMR can 5 field cho ca CDHA → lam tuong tu (1 vi tri).

### 6.4. Khong anh huong `ProcessSSHasNoPttt`
Method `ProcessSSHasNoPttt` (line 1035) xu ly SERE_SERV **khong co** V_HIS_SERE_SERV_PTTT record. Cac field PTTT mac dinh null. Chi `TenPhongMo` co the map duoc (tu serviceReq.EXECUTE_ROOM_ID). **Spec khong yeu cau** → bo qua. Mo rong sau neu can.

### 6.5. Backward compatible
- 5 field moi la **nullable/string** → client cu khong doc → khong anh huong.
- Khong sua signature API / controller / manager → client goi nhu cu.

---

## 7. Thu tu thuc hien

| Buoc | Hanh dong |
|------|-----------|
| 1 | Them 5 property vao `PhauThuatThuThuatEmrTDO` |
| 2 | Sua `ProgressPhauThuatThuThuat` — lookup room + map 5 field |
| 3 | Build `MOS.TDO` + `MOS.MANAGER` — kiem tra 0 error |
| 4 | Test thu cong voi treatment_code co PTTT |

---

## 8. Ke hoach test

| # | Kich ban | Ky vong |
|---|---------|---------|
| 1 | Goi API voi treatment_code co PTTT co du thong tin (ICD, priority, room) | 5 field moi duoc tra ve dung |
| 2 | Goi API voi treatment_code co PTTT thieu PTTT_PRIORITY_ID | `MucDoCapCuu` = null, cac field khac van OK |
| 3 | Goi API voi treatment_code co PTTT thieu BEFORE/AFTER_PTTT_ICD_CODE | `MaICDTruoc`/`MaICDSau` = null |
| 4 | Goi API voi serviceReq co EXECUTE_ROOM_ID khong ton tai trong HisRoomCFG | `TenPhongMo` = null, khong throw exception |
| 5 | Goi API voi treatment_code khong co PTTT | List `PhauThuatThuThuat` cua cac record tu `ProcessSSHasNoPttt` khong co 5 field moi (van null) — khong anh huong hien tai |
| 6 | Client EMR cu (khong parse 5 field moi) | Khong anh huong (backward compatible) |

---

## 9. DLL can build lai sau khi sua
1. `MOS.TDO.dll`
2. `MOS.MANAGER.dll`
3. `MOS.API.dll` (tham chieu MOS.MANAGER)
