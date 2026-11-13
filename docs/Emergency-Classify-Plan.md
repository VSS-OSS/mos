# Plan: Phan loai cap cuu (Emergency Classify)

## 1. Tong quan

### Muc tieu
Cho phep luu thong tin phan loai cap cuu vao ho so dieu tri (HIS_TREATMENT) thong qua 3 luong:
- **Luong 1**: Xu ly kham → luu `EMERGENCY_CLASSIFY_ID_1`
- **Luong 2**: Ket thuc dieu tri → luu `EMERGENCY_CLASSIFY_ID_2`
- **Luong 3**: Nhap vien → luu `EMERGENCY_CLASSIFY_ID_2`

Toan bo logic moi **chi chay khi config `MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY` = 1**.

---

## 2. Hien trang (da khao sat code)

### Entity
| Entity | Field can | Hien trang |
|--------|-----------|------------|
| `HIS_TREATMENT` | `EMERGENCY_CLASSIFY_ID_1` (long?) | **CHUA CO** — can them |
| `HIS_TREATMENT` | `EMERGENCY_CLASSIFY_ID_2` (long?) | **CHUA CO** — can them |
| `HIS_PATIENT_CLASSIFY` | `IS_EMERGENCY` (short?) | **CHUA CO** — can them |

> HIS_TREATMENT hien chi co: `IS_EMERGENCY` (short?, line 149), `EMERGENCY_WTIME_ID` (long?, line 150), `TDL_PATIENT_CLASSIFY_ID` (long?, line 286).

### Filter
| File | Hien trang |
|------|------------|
| `MOS.Filter\HisPatientClassifyFilter.cs` | Class rong, chi ke thua FilterBase |
| `MOS.MANAGER\HisPatientClassify\HisPatientClassifyFilterQuery.cs` | Co filter: ID, IDs, IS_ACTIVE, KEY_WORD, time range. **Chua co IS_EMERGENCY** |

### SDO
| SDO | File | Hien trang |
|-----|------|------------|
| Exam Update | `MOS.SDO\HisServiceReqExamUpdateSDO.cs` | **Chua co** EmergencyClassifyId1 |
| Treatment Finish | `MOS.SDO\HisTreatmentFinishSDO.cs` | **Chua co** EmergencyClassifyId2 |
| Hospitalize | `MOS.SDO\HisDepartmentTranHospitalizeSDO.cs` | **Chua co** EmergencyClassifyId2 |

### Config
- Config key `MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY` **chua ton tai** trong `HisTreatmentCFG.cs`.
- Config pattern: khai bao const string → property static voi lazy-load qua `ConfigUtil.GetIntConfig()` → reload trong method Reload.

### Processor (3 luong)
| # | Luong | Processor file | Method chinh |
|---|-------|----------------|--------------|
| 1 | Xu ly kham | `MOS.MANAGER\HisServiceReq\Exam\Process\HisServiceReqExamProcess.cs` | `ProcessTreatment()` (line 253) — gan cac field vao `this.recentTreatment` truoc khi update |
| 2 | Ket thuc dieu tri | `MOS.MANAGER\HisTreatment\Update\Finish\HisTreatmentFinish.cs` | `SetGeneralInfo()` (line 840) — gan cac field vao `hisTreatment` |
| 3 | Nhap vien | `MOS.MANAGER\HisDepartmentTran\Hospitalize\HisDepartmentTranHospitalize.cs` | `ProcessTreatment()` (line 251) — gan field vao `treatment`, vd: `treatment.IS_EMERGENCY = ...` (line 289) |

---

## 3. Thiet ke giai phap

### Nguyen tac
1. **Config-gated**: Doc config `MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY`. Neu != 1 → skip toan bo logic moi.
2. **Additive only**: Them field moi vao SDO, entity, filter. Khong sua/xoa field cu.
3. **Validation**: Neu ID gui len → verify record ton tai trong `HIS_PATIENT_CLASSIFY` voi `IS_EMERGENCY = 1`, `IS_ACTIVE = 1`, `IS_DELETE != 1`. ID co the null (BS bo qua).
4. **Backward compatible**: Tat ca field moi nullable → client cu khong gui → null → khong break.

---

## 4. Chi tiet thay doi

### 4.1. Entity — Them field (DBA / EF Model)

#### File 1: `MOS.EFMODEL\DataModels\HIS_TREATMENT.cs`
Them 2 field:
```csharp
public Nullable<long> EMERGENCY_CLASSIFY_ID_1 { get; set; }
public Nullable<long> EMERGENCY_CLASSIFY_ID_2 { get; set; }
```
> Vi tri: them gan cac field EMERGENCY hien co (sau line 150 — `EMERGENCY_WTIME_ID`).

#### File 2: `MOS.EFMODEL\DataModels\HIS_PATIENT_CLASSIFY.cs`
Them 1 field:
```csharp
public Nullable<short> IS_EMERGENCY { get; set; }
```
> Vi tri: them sau `MILITARY_RANK_IDS` (line 42).

> **Luu y**: Ca 2 file nay la auto-generated tu EF Model. Neu project dung DB-first, can ALTER TABLE truoc roi update model. Neu project co partial class thi them vao partial class.

---

### 4.2. Filter & FilterQuery

#### File 3: `MOS.Filter\HisPatientClassifyFilter.cs`
Them property:
```csharp
public short? IS_EMERGENCY { get; set; }
```

#### File 4: `MOS.MANAGER\HisPatientClassify\HisPatientClassifyFilterQuery.cs`
Them expression filter trong method `Query()`, sau block KEY_WORD (line 76):
```csharp
if (this.IS_EMERGENCY.HasValue)
{
    listHisPatientClassifyExpression.Add(o => o.IS_EMERGENCY == this.IS_EMERGENCY.Value);
}
```

---

### 4.3. SDO — Them field

#### File 5: `MOS.SDO\HisServiceReqExamUpdateSDO.cs`
Them:
```csharp
//Phan loai cap cuu
public long? EmergencyClassifyId1 { get; set; }
```
> Vi tri: them truoc block `//Thong tin ket thuc dieu tri` (truoc line 163 — `TreatmentFinishSDO`).

#### File 6: `MOS.SDO\HisTreatmentFinishSDO.cs`
Them:
```csharp
//Phan loai cap cuu
public long? EmergencyClassifyId2 { get; set; }
```
> Vi tri: them cuoi class (truoc dong `}`).

#### File 7: `MOS.SDO\HisDepartmentTranHospitalizeSDO.cs`
Them:
```csharp
//Phan loai cap cuu
public long? EmergencyClassifyId2 { get; set; }
```
> Vi tri: them sau `IsCAPD` (line 28).

---

### 4.4. Config — Them config key

#### File 8: `MOS.MANAGER\Config\CFG\HisTreatmentCFG.cs`

**Buoc 1 — Khai bao const** (vung khai bao config key, khoang line 600-660):
```csharp
/// <summary>
/// Bat/tat tinh nang phan loai cap cuu (1 = bat, khac 1 = tat)
/// </summary>
private const string EMERGENCY_CLASSIFY_CFG = "MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY";
```

**Buoc 2 — Property lazy-load** (vung property, khoang line 1500+):
```csharp
private static bool? emergencyClassify;
public static bool EMERGENCY_CLASSIFY
{
    get
    {
        if (!emergencyClassify.HasValue)
        {
            emergencyClassify = ConfigUtil.GetIntConfig(EMERGENCY_CLASSIFY_CFG) == 1;
        }
        return emergencyClassify.Value;
    }
}
```

**Buoc 3 — Reload** (trong method Reload, khoang line 1980+):
```csharp
emergencyClassify = ConfigUtil.GetIntConfig(EMERGENCY_CLASSIFY_CFG) == 1;
```

---

### 4.5. Business Logic — 3 Processor

#### Validation helper (dung chung cho ca 3 luong)

Tao method validation (co the dat trong class rieng hoac inline):
```csharp
/// <summary>
/// Kiem tra EmergencyClassifyId co hop le hay khong.
/// Tra ve true neu hop le (hoac null).
/// Tra ve false neu ID khong ton tai hoac khong phai cap cuu / khong active / da xoa.
/// </summary>
private bool IsValidEmergencyClassify(long? emergencyClassifyId, CommonParam param)
{
    if (!emergencyClassifyId.HasValue)
    {
        return true; // Khong gui → hop le (khong bat buoc)
    }
    HIS_PATIENT_CLASSIFY classify = new HisPatientClassifyGet().GetById(emergencyClassifyId.Value);
    if (classify == null || classify.IS_EMERGENCY != Constant.IS_TRUE 
        || classify.IS_ACTIVE != Constant.IS_TRUE || classify.IS_DELETE == Constant.IS_TRUE)
    {
        // Set message loi theo convention cua project
        // MessageUtil.SetMessage(param, ...);
        return false;
    }
    return true;
}
```

> **Luu y**: Error code / message format — DEV quyet dinh theo convention `MOS.LibraryMessage.Message.Enum` hien co. Co the them enum moi hoac reuse message chung (vd: `HisPatientClassify_KhongHopLe`).

---

#### Luong 1 — Xu ly kham (ExamProcess)

**File 9**: `MOS.MANAGER\HisServiceReq\Exam\Process\HisServiceReqExamProcess.cs`

**Vi tri 1 — ProcessTreatment()** (line 253+):
Them gan `EMERGENCY_CLASSIFY_ID_1` vao treatment, sau cac dong gan field hien co (khoang line 260):
```csharp
// Sau dong: this.recentTreatment.PROVISIONAL_DIAGNOSIS = data.ProvisionalDiagnosis;

//Phan loai cap cuu
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    this.recentTreatment.EMERGENCY_CLASSIFY_ID_1 = data.EmergencyClassifyId1 ?? this.recentTreatment.EMERGENCY_CLASSIFY_ID_1;
}
```

**Vi tri 2 — Validation trong Run()** (truoc khi goi ProcessTreatment):
Them validation:
```csharp
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    valid = valid && this.IsValidEmergencyClassify(data.EmergencyClassifyId1, param);
}
```
> Vi tri: them trong block `if (valid)` truoc khi chay nghiep vu chinh, hoac them vao block validate hien co (line 100-200 khu vuc valid = valid && ...).

---

#### Luong 2 — Ket thuc dieu tri (TreatmentFinish)

**File 10**: `MOS.MANAGER\HisTreatment\Update\Finish\HisTreatmentFinish.cs`

**Vi tri 1 — SetGeneralInfo()** (line 840-965):
Them cuoi method, sau block CCCD/Passport (da them o task truoc):
```csharp
//Phan loai cap cuu
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    hisTreatment.EMERGENCY_CLASSIFY_ID_2 = data.EmergencyClassifyId2 ?? hisTreatment.EMERGENCY_CLASSIFY_ID_2;
}
```

**Vi tri 2 — Validation**:
Trong `FinishWithoutValidate()` hoac trong `HisTreatmentFinishCheck`, them:
```csharp
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    valid = valid && this.IsValidEmergencyClassify(data.EmergencyClassifyId2, param);
}
```

---

#### Luong 3 — Nhap vien (Hospitalize)

**File 11**: `MOS.MANAGER\HisDepartmentTran\Hospitalize\HisDepartmentTranHospitalize.cs`

**Vi tri 1 — ProcessTreatment()** (line 251):
Them sau dong `treatment.IS_EMERGENCY = data.IsEmergency ? ...` (line 289):
```csharp
//Phan loai cap cuu
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    treatment.EMERGENCY_CLASSIFY_ID_2 = data.EmergencyClassifyId2 ?? treatment.EMERGENCY_CLASSIFY_ID_2;
}
```

**Vi tri 2 — Validation**:
Trong method `Create()` (line 143+) hoac trong `HisDepartmentTranHospitalizeCheck`, them:
```csharp
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    valid = valid && this.IsValidEmergencyClassify(data.EmergencyClassifyId2, param);
}
```

---

## 5. Tong hop file can sua

### Entity (2 file — them field)
| File | Them |
|------|------|
| `MOS.EFMODEL\DataModels\HIS_TREATMENT.cs` | +EMERGENCY_CLASSIFY_ID_1 (long?), +EMERGENCY_CLASSIFY_ID_2 (long?) |
| `MOS.EFMODEL\DataModels\HIS_PATIENT_CLASSIFY.cs` | +IS_EMERGENCY (short?) |

> **Quan trong**: Day la file auto-generated. Can ALTER TABLE trong DB truoc, sau do update EF Model (hoac them vao partial class neu co).

### Filter (2 file)
| File | Them |
|------|------|
| `MOS.Filter\HisPatientClassifyFilter.cs` | +IS_EMERGENCY (short?) property |
| `MOS.MANAGER\HisPatientClassify\HisPatientClassifyFilterQuery.cs` | +expression filter IS_EMERGENCY |

### SDO (3 file — them field)
| File | Them |
|------|------|
| `MOS.SDO\HisServiceReqExamUpdateSDO.cs` | +EmergencyClassifyId1 (long?) |
| `MOS.SDO\HisTreatmentFinishSDO.cs` | +EmergencyClassifyId2 (long?) |
| `MOS.SDO\HisDepartmentTranHospitalizeSDO.cs` | +EmergencyClassifyId2 (long?) |

### Config (1 file)
| File | Them |
|------|------|
| `MOS.MANAGER\Config\CFG\HisTreatmentCFG.cs` | +const EMERGENCY_CLASSIFY_CFG, +property EMERGENCY_CLASSIFY, +reload |

### Processor (3 file — them logic)
| File | Thay doi |
|------|---------|
| `MOS.MANAGER\HisServiceReq\Exam\Process\HisServiceReqExamProcess.cs` | +validation + gan EMERGENCY_CLASSIFY_ID_1 trong ProcessTreatment |
| `MOS.MANAGER\HisTreatment\Update\Finish\HisTreatmentFinish.cs` | +validation + gan EMERGENCY_CLASSIFY_ID_2 trong SetGeneralInfo |
| `MOS.MANAGER\HisDepartmentTran\Hospitalize\HisDepartmentTranHospitalize.cs` | +validation + gan EMERGENCY_CLASSIFY_ID_2 trong ProcessTreatment |

### Khong can sua (da co san)
| Thanh phan | File | Ghi chu |
|-----------|------|---------|
| HisPatientClassifyGet | `MOS.MANAGER\HisPatientClassify\HisPatientClassifyGet.cs` | Da co GetById() — dung cho validation |
| ConfigUtil | `MOS.MANAGER\Config\ConfigUtil.cs` | Da co GetIntConfig() |

---

## 6. DB Migration (truoc khi code)

```sql
-- 1. Them field vao HIS_PATIENT_CLASSIFY
ALTER TABLE HIS_PATIENT_CLASSIFY ADD IS_EMERGENCY NUMBER(1);

-- 2. Them field vao HIS_TREATMENT
ALTER TABLE HIS_TREATMENT ADD EMERGENCY_CLASSIFY_ID_1 NUMBER(19);
ALTER TABLE HIS_TREATMENT ADD EMERGENCY_CLASSIFY_ID_2 NUMBER(19);

-- 3. Them config (tat mac dinh)
INSERT INTO HIS_CONFIG (KEY, VALUE, DESCRIPTION)
VALUES ('MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY', '0', 'Bat/tat tinh nang phan loai cap cuu. 1=bat, 0=tat');
```

> Sau khi chay migration, update EF Model de sinh field trong entity.

---

## 7. Thu tu thuc hien

| Buoc | Hanh dong | Ghi chu |
|------|-----------|---------|
| 1 | Chay DB Migration (ALTER TABLE + INSERT config) | Can lam truoc |
| 2 | Update EF Model (hoac them field vao entity file) | HIS_TREATMENT, HIS_PATIENT_CLASSIFY |
| 3 | Them field vao Filter + FilterQuery | HisPatientClassifyFilter, HisPatientClassifyFilterQuery |
| 4 | Them field vao 3 SDO | ExamUpdateSDO, FinishSDO, HospitalizeSDO |
| 5 | Them config vao HisTreatmentCFG | const + property + reload |
| 6 | Sua ExamProcess (Luong 1) | validation + ProcessTreatment |
| 7 | Sua HisTreatmentFinish (Luong 2) | validation + SetGeneralInfo |
| 8 | Sua HisDepartmentTranHospitalize (Luong 3) | validation + ProcessTreatment |
| 9 | Build MOS.EFMODEL + MOS.Filter + MOS.SDO + MOS.MANAGER | Kiem tra 0 error |
| 10 | Test thu cong | Xem muc 8 |

---

## 8. Ke hoach test

| # | Kich ban | Ky vong |
|---|---------|---------|
| 1 | Config = 0, goi API xu ly kham voi EmergencyClassifyId1 | Logic moi **SKIP**, field bi bo qua, khong loi |
| 2 | Config = 1, goi API xu ly kham voi EmergencyClassifyId1 hop le (IS_EMERGENCY=1, IS_ACTIVE=1) | `EMERGENCY_CLASSIFY_ID_1` duoc luu vao HIS_TREATMENT |
| 3 | Config = 1, goi API xu ly kham voi EmergencyClassifyId1 khong hop le (IS_EMERGENCY != 1) | Tra loi loi validation |
| 4 | Config = 1, goi API xu ly kham KHONG gui EmergencyClassifyId1 (null) | Giu nguyen gia tri cu, khong loi |
| 5 | Config = 1, goi API ket thuc dieu tri voi EmergencyClassifyId2 hop le | `EMERGENCY_CLASSIFY_ID_2` duoc luu |
| 6 | Config = 1, goi API nhap vien voi EmergencyClassifyId2 hop le | `EMERGENCY_CLASSIFY_ID_2` duoc luu |
| 7 | Config = 1, goi API nhap vien KHONG gui EmergencyClassifyId2 | Giu nguyen, khong loi |
| 8 | Client cu goi API — khong co field moi | Khong anh huong (backward compatible) |
| 9 | Filter HisPatientClassify voi IS_EMERGENCY = 1 | Chi tra ve ban ghi co IS_EMERGENCY = 1 |
| 10 | Filter HisPatientClassify KHONG gui IS_EMERGENCY | Tra ve toan bo (backward compatible) |

---

## 9. Luu y quan trong

### 9.1. Config-gated — zero overhead khi tat
```csharp
if (HisTreatmentCFG.EMERGENCY_CLASSIFY)
{
    // Logic moi chi chay o day
}
```
Neu config != 1: khong truy van DB, khong validate, khong set field.

### 9.2. Null-coalescing pattern
```csharp
treatment.EMERGENCY_CLASSIFY_ID_1 = data.EmergencyClassifyId1 ?? treatment.EMERGENCY_CLASSIFY_ID_1;
```
- Client gui gia tri → cap nhat
- Client khong gui (null) → giu nguyen gia tri cu

### 9.3. Validation chi khi co gia tri
```csharp
if (!emergencyClassifyId.HasValue) return true; // null la hop le
```
Field khong bat buoc — BS co the bo qua.

### 9.4. Entity file la auto-generated
`HIS_TREATMENT.cs` va `HIS_PATIENT_CLASSIFY.cs` co comment `// auto-generated`. Neu project dung DB-first workflow:
1. ALTER TABLE trong DB truoc
2. Update Model from Database trong Visual Studio
3. Neu project dung partial class → them field vao partial class (khong sua file auto-generated)

### 9.5. ExamProcess co nested HospitalizeSDO
`HisServiceReqExamUpdateSDO` chua `HisDepartmentTranHospitalizeSDO HospitalizeSDO` (line 168). Khi xu ly kham kem nhap vien, `EmergencyClassifyId2` co the duoc gui qua `data.HospitalizeSDO.EmergencyClassifyId2`. Logic nhap vien se tu xu ly qua Luong 3.
