# Plan: Bo sung thong tin HT address + Amount vao API HisTestServiceReq

## 1. Tong quan

### Muc tieu
Bo sung thong tin dia chi hien tai (HT_ADDRESS) cua benh nhan va so luong dich vu (Amount) vao response cua 4 API lien quan `HisTestServiceReq`, phuc vu tich hop LIS / 3rd-party:

| # | API | Thay doi |
|---|-----|----------|
| 4.1.1 | `GET /api/HisTestServiceReq/List` | Bo sung `HtAddress` + `Amount` |
| 4.1.2 | `GET /api/HisTestServiceReq/GetByCode` | Tu dong huong loi (cung processor) |
| 4.1.3 | `GET /api/HisTestServiceReq/GetByTurnCode` | Tu dong huong loi (cung processor) |
| 4.1.4 | `GetByTreatmentCode` + cac API khac | Tu dong huong loi (cung processor) |

**Nguyen tac key**: Tat ca 4 API di qua **cung 1 method private** (`MakeData` trong `HisServiceReqTestGet`). Sua 1 lan → 4 API huong loi.

### Controller / Manager chung
| Thanh phan | File |
|-----------|------|
| Controller | `MOS.API\Controllers\HisServiceReqControllerTest.cs` |
| Manager (processor) | `MOS.MANAGER\HisServiceReq\Test\HisServiceReqTestGet.cs` |
| TDO chinh | `MOS.TDO\HisTestServiceReqTDO.cs` |
| TDO nested | `MOS.TDO\HisTestServiceTypeTDO.cs` |

---

## 2. Hien trang (da khao sat code)

### TDO — `HisTestServiceReqTDO`
File: `MOS.TDO\HisTestServiceReqTDO.cs`
- **Da co**: `HtAddress` (line 83) — nhung hien chua duoc populate tu HIS_PATIENT.HT_ADDRESS

### TDO — `HisTestServiceTypeTDO`
File: `MOS.TDO\HisTestServiceTypeTDO.cs`
- **Chua co**: `Amount`

### Entity `HIS_PATIENT` — field HT_ADDRESS (da co san)
File: `MOS.EFMODEL\DataModels\HIS_PATIENT.cs` — line 72
```csharp
public string HT_ADDRESS { get; set; }
```

### Entity `HIS_SERE_SERV.AMOUNT`
File: `MOS.EFMODEL\DataModels\HIS_SERE_SERV.cs` — line 59
```csharp
public decimal AMOUNT { get; set; }   // non-null
```
> Map sang TDO la `decimal?` theo spec (nullable de backward compatible).

### Method da co
File: `MOS.MANAGER\HisPatient\HisPatientGet.cs` — line 51-65
```csharp
internal List<HIS_PATIENT> GetByIds(List<long> ids) { ... }
```

### Flow hien tai trong `HisServiceReqTestGet.GetTdo`
File: `MOS.MANAGER\HisServiceReq\Test\HisServiceReqTestGet.cs`

- 4 API (`List`, `GetByCode`, `GetByTurnCode`, `GetByTreatmentCode`) deu goi chung private method:
  ```csharp
  private List<HisTestServiceReqTDO> GetTdo(long? createTimeFrom, long? createTimeTo, bool? isSpecimen, string serviceReqCode, string roomTypeCode, string turnCode, string kskContractCode, string executeDepartmentCode, bool? hasContract, long? start, long? limit, string treatmentCode = null)
  ```
- Sau khi load `hisServiceReqs` (List<HIS_SERVICE_REQ>), loop qua tung `sr` va goi:
  ```csharp
  HisTestServiceReqTDO tdo = this.MakeData(patientTypeAlter, testSampleType, ss, sr, kskContracts, paanPositions, paanLiquids, treat);
  ```
- `MakeData` (line 322+) la noi **build TDO** — day la cho can them logic populate HT va Amount.

---

## 3. Thiet ke giai phap

### Nguyen tac
1. **1 method, 4 API huong loi**: Sua `MakeData` + block setup batch-load 1 lan trong `GetTdo`.
2. **Additive only**: Chi them field + logic, khong sua field hien co.
3. **Batch-load** — khong N+1 query: 1 call `GetByIds()` cho toan bo danh sach benh nhan distinct.
4. **Null-safe**: Neu khong tim thay patient (data inconsistency) → cac field HT = null, khong throw.
5. **Output-only**: Khong co validate moi — tat ca field la read-only tu DB.

---

## 4. Chi tiet thay doi

### 4.1. TDO — Them field

#### File 1: `MOS.TDO\HisTestServiceTypeTDO.cs`
Them:
```csharp
public decimal? Amount { get; set; }
```

#### File 2: `MOS.TDO\HisTestServiceReqTDO.cs`
`HtAddress` da co san — **khong can them field moi**. Chi can populate gia tri trong processor.

---

### 4.2. Processor — Batch-load HIS_PATIENT + map field

#### File 3: `MOS.MANAGER\HisServiceReq\Test\HisServiceReqTestGet.cs`

**Buoc 1 — Them using**:
```csharp
using MOS.MANAGER.HisPatient;
```

**Buoc 2 — Batch-load trong method `GetTdo` (sau khi load `hisServiceReqs`)**:
Dat sau block load `kskContracts` (khoang line 159-164):
```csharp
//Batch-load HIS_PATIENT de lay HT_ADDRESS
List<HIS_PATIENT> patients = null;
List<long> patientIds = hisServiceReqs.Select(o => o.TDL_PATIENT_ID).Distinct().ToList();
if (IsNotNullOrEmpty(patientIds))
{
    patients = new HisPatientGet().GetByIds(patientIds);
}
```

**Buoc 3 — Truyen `patients` vao `MakeData`**:
Tai line ~230:
```csharp
HisTestServiceReqTDO tdo = this.MakeData(patientTypeAlter, testSampleType, ss, sr, kskContracts, paanPositions, paanLiquids, treat, patients);
```

**Buoc 4 — Sua signature `MakeData`** (them parameter cuoi):
```csharp
private HisTestServiceReqTDO MakeData(
    HIS_PATIENT_TYPE_ALTER patientTypeAlter, 
    HIS_TEST_SAMPLE_TYPE testSampleType, 
    List<HIS_SERE_SERV> vHisSereServs, 
    HIS_SERVICE_REQ o, 
    List<HIS_KSK_CONTRACT> kskContracts, 
    List<HIS_PAAN_POSITION> paanPositions, 
    List<HIS_PAAN_LIQUID> paanLiquids, 
    V_HIS_TREATMENT_FEE_1 treat,
    List<HIS_PATIENT> patients)
```

**Buoc 5 — Populate `HtAddress`** (trong `MakeData`, truoc `tdo.TestServiceTypeList = ...`):
```csharp
//Populate dia chi HT tu HIS_PATIENT
HIS_PATIENT patient = patients != null ? patients.FirstOrDefault(p => p.ID == o.TDL_PATIENT_ID) : null;
if (patient != null)
{
    tdo.HtAddress = patient.HT_ADDRESS;
}
```

**Buoc 6 — Them `Amount` vao object initializer `HisTestServiceTypeTDO`**:
Trong method `MakeData`, tai vi tri `tdo.TestServiceTypeList = vHisSereServs.Select(...)`:
```csharp
tdo.TestServiceTypeList = vHisSereServs
    .Select(s => new HisTestServiceTypeTDO
    {
        TestServiceTypeCode = s.TDL_SERVICE_CODE,
        TestServiceTypeName = s.TDL_SERVICE_NAME,
        IsSpecimen = s.IS_SPECIMEN.HasValue && s.IS_SPECIMEN.Value == MOS.UTILITY.Constant.IS_TRUE,
        SearchCode = string.Format("{0}-{1}-{2}", s.TDL_TREATMENT_CODE, s.TDL_SERVICE_REQ_CODE, s.ID),
        Amount = s.AMOUNT    // <-- THEM
    }).ToList();
```

---

## 5. Tong hop file can sua

| File | Thay doi |
|------|----------|
| `MOS.TDO\HisTestServiceTypeTDO.cs` | +`Amount` (decimal?) |
| `MOS.TDO\HisTestServiceReqTDO.cs` | **Khong sua** — `HtAddress` da co san |
| `MOS.MANAGER\HisServiceReq\Test\HisServiceReqTestGet.cs` | +using HisPatient, batch-load HIS_PATIENT, sua signature + body `MakeData`, populate `HtAddress` + `Amount` |

### Khong can sua
| Thanh phan | Ly do |
|-----------|-------|
| Controller `HisServiceReqControllerTest.cs` | Khong thay doi input/output type |
| TDO `HisTestServiceReqTDO.cs` | `HtAddress` da co san |
| Entity `HIS_PATIENT.cs` | Co san HT_ADDRESS |
| Entity `HIS_SERE_SERV.cs` | Co san AMOUNT |
| `HisPatientGet.GetByIds()` | Co san |

---

## 6. Pham vi anh huong (4 API huong loi)

| # | API | Method goi `GetTdo` | Goi `MakeData` |
|---|-----|---------------------|----------------|
| 4.1.1 | `List` | `GetTdo(createTimeFrom, createTimeTo, isSpecimen, roomTypeCode, kskContractCode, executeDepartmentCode, hasContract, start, limit)` | Co |
| 4.1.2 | `GetByCode` | `GetTdo(serviceReqCode, isSpecimen)` | Co |
| 4.1.3 | `GetByTurnCode` | `GetTdoByTurnCode(turnCode, isSpecimen)` | Co |
| 4.1.4 | `GetByTreatmentCode` | `GetTdoByTreatmentCode(treatmentCode, isSpecimen)` | Co |

Tat ca deu goi toi **private method `GetTdo(...)` trung tam** → loop qua `hisServiceReqs` → goi `MakeData(...)`.
> **Sua 1 lan trong `MakeData` + 1 lan trong `GetTdo` → 4 API deu co data moi.**

---

## 7. Luu y quan trong

### 7.1. Null-safe
- `patients` co the null (neu `patientIds` rong hoac query loi) → check `patients != null` truoc khi `FirstOrDefault`
- `patient` co the null (data inconsistency: serviceReq tro toi patient khong ton tai) → khong set `HtAddress` (= null mac dinh)
- `o.TDL_PATIENT_ID` la `long` non-null → khong can `HasValue`

### 7.2. Performance
- **1 call GetByIds** cho tat ca patient distinct → tranh N+1 query.
- `FirstOrDefault` tren `patients` (list nho) trong moi vong loop → O(n*m) voi n = serviceReq count, m = patient count. Neu can toi uu → dung Dictionary:
  ```csharp
  Dictionary<long, HIS_PATIENT> patientDict = patients != null 
      ? patients.GroupBy(p => p.ID).ToDictionary(g => g.Key, g => g.First()) 
      : null;
  ```
  Pattern hien tai (FirstOrDefault) nhat quan voi cac lookup khac trong method → **khong can toi uu**.

### 7.3. Backward compatible
- Field moi nullable → client cu khong doc → khong anh huong.
- Khong thay doi URL / query string / controller signature.
- Khong co validate moi → khong block request.

### 7.4. Amount la non-null trong DB
`HIS_SERE_SERV.AMOUNT` la `decimal` (non-null trong DB). Map sang `decimal?` trong TDO de tuan thu spec (nullable, khong bat buoc). Implicit conversion `decimal → decimal?` OK.

---

## 8. Thu tu thuc hien

| Buoc | Hanh dong |
|------|-----------|
| 1 | Them `Amount` vao `HisTestServiceTypeTDO` |
| 2 | Them `using MOS.MANAGER.HisPatient` vao `HisServiceReqTestGet` |
| 3 | Batch-load patient trong `GetTdo` |
| 4 | Sua signature `MakeData` (+List<HIS_PATIENT> patients) |
| 5 | Truyen `patients` vao loi goi `MakeData` |
| 6 | Populate `HtAddress` + `Amount` trong `MakeData` |
| 7 | Build `MOS.TDO` + `MOS.MANAGER` — kiem tra 0 error |
| 8 | Test 4 API |

---

## 9. Ke hoach test

| # | API | Kich ban | Ky vong |
|---|-----|---------|---------|
| 1 | `List` | Goi voi treatment co patient day du HT_ADDRESS | `HtAddress` + `Amount` duoc populate |
| 2 | `List` | Patient co HT_ADDRESS = null | `HtAddress` = null, khong throw |
| 3 | `List` | `HIS_SERVICE_REQ.TDL_PATIENT_ID` tro toi patient khong ton tai (inconsistency) | `HtAddress` = null, khong throw |
| 4 | `GetByCode` | Goi voi serviceReqCode hop le | Co `HtAddress` + `Amount` |
| 5 | `GetByTurnCode` | Goi voi turnCode hop le | Co `HtAddress` + `Amount` |
| 6 | `GetByTreatmentCode` | Goi voi treatmentCode hop le | Co `HtAddress` + `Amount` |
| 7 | Bat ky API nao | `TestServiceTypeList` co nhieu dich vu voi AMOUNT khac nhau | `Amount` cua moi dich vu map dung |
| 8 | Client cu (khong parse field moi) | 4 API | Khong anh huong (backward compatible) |
| 9 | Goi `List` voi `limit=100`, 100 ho so co 100 benh nhan distinct | Log query | Chi 1 call `HisPatientGet.GetByIds` — khong N+1 |

---

## 10. DLL can build lai sau khi sua
1. `MOS.TDO.dll`
2. `MOS.MANAGER.dll`
3. `MOS.API.dll` (tham chieu MOS.MANAGER)
