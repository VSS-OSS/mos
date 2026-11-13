# Plan: Luu thong tin CCCD/Passport vao 4 API

## 1. Tong quan

### Muc tieu
Cho phep 4 API luu thong tin so CCCD, so Ho chieu (Passport), ngay cap theo du lieu client gui len vao **HIS_TREATMENT** (TDL_PATIENT_CCCD_NUMBER, TDL_PATIENT_CCCD_DATE, TDL_PATIENT_PASSPORT_NUMBER, TDL_PATIENT_PASSPORT_DATE) va **HIS_PATIENT** (CCCD_NUMBER, CCCD_DATE, PASSPORT_NUMBER, PASSPORT_DATE).

### 4 API can sua

| # | API | Endpoint | SDO | File Processor |
|---|-----|----------|-----|----------------|
| 1.1 | Thong tin ket thuc khac | `api/HisTreatment/UpdateExtraEndInfo` | `HisTreatmentExtraEndInfoSDO` | `HisTreatmentUpdateExtraEndInfo.cs` |
| 1.2 | Xu ly kham | `api/HisServiceReq/ExamProcess` | `HisServiceReqExamUpdateSDO` | `HisServiceReqExamProcess.cs` |
| 1.3 | Ke don phong kham | `api/HisServiceReq/OutPatientPresCreate` | `OutPatientPresSDO` | `HisServiceReqOutPatientPresCreate.cs` |
| 1.4 | Ket thuc dieu tri | `api/HisTreatment/Finish` | `HisTreatmentFinishSDO` | `HisTreatmentFinish.cs` |

### Hien trang

- **Entity fields**: Da co san trong ca HIS_TREATMENT (TDL_PATIENT_CCCD_NUMBER, TDL_PATIENT_CCCD_DATE, TDL_PATIENT_PASSPORT_NUMBER, TDL_PATIENT_PASSPORT_DATE) va HIS_PATIENT (CCCD_NUMBER, CCCD_DATE, PASSPORT_NUMBER, PASSPORT_DATE).
- **HisTreatmentUtil.SetTdl()**: Da co logic copy tu HIS_PATIENT sang HIS_TREATMENT (line 91-112 cua HisTreatmentUtil.cs).
- **4 SDO**: Chua co field CCCD/Passport nao.
- **4 Processor**: Chua co logic cap nhat CCCD/Passport.

---

## 2. Thiet ke giai phap

### Nguyen tac
1. **Them field vao SDO** de client truyen du lieu len.
2. **Cap nhat HIS_PATIENT truoc** (CCCD_NUMBER, CCCD_DATE, PASSPORT_NUMBER, PASSPORT_DATE).
3. **Cap nhat HIS_TREATMENT sau** (TDL_PATIENT_CCCD_NUMBER, TDL_PATIENT_CCCD_DATE, TDL_PATIENT_PASSPORT_NUMBER, TDL_PATIENT_PASSPORT_DATE).
4. **Chi cap nhat khi client gui gia tri** — neu client khong gui (null) thi giu nguyen gia tri cu, tranh mat du lieu.
5. **Reuse pattern hien tai** cua tung API (AutoMapper clone before, goi hisPatientUpdate.Update).

### 4 field can them vao SDO

```csharp
public string CccdNumber { get; set; }
public long? CccdDate { get; set; }
public string PassportNumber { get; set; }
public long? PassportDate { get; set; }
```

> Kieu `long?` cho Date theo convention cua project (yyyyMMddHHmmss format).

---

## 3. Chi tiet thay doi theo tung API

### 3.1. API 1.1 — UpdateExtraEndInfo

#### File 1: SDO
- **File**: `MOS.SDO\HisTreatmentExtraEndInfoSDO.cs`
- **Thay doi**: Them 4 property CccdNumber, CccdDate, PassportNumber, PassportDate

#### File 2: Processor
- **File**: `MOS.MANAGER\HisTreatment\Update\HisTreatmentUpdateExtraEndInfo.cs`
- **Vi tri 1 — Method Run() (line 75-149)**: Them gan TDL_ fields vao treatment

```csharp
// Them sau cac dong gan TDL_ hien co (khoang line 130-149)
treatment.TDL_PATIENT_CCCD_NUMBER = data.CccdNumber ?? treatment.TDL_PATIENT_CCCD_NUMBER;
treatment.TDL_PATIENT_CCCD_DATE = data.CccdDate ?? treatment.TDL_PATIENT_CCCD_DATE;
treatment.TDL_PATIENT_PASSPORT_NUMBER = data.PassportNumber ?? treatment.TDL_PATIENT_PASSPORT_NUMBER;
treatment.TDL_PATIENT_PASSPORT_DATE = data.PassportDate ?? treatment.TDL_PATIENT_PASSPORT_DATE;
```

- **Vi tri 2 — Method ProcessPatient() (line 234-259)**: Them gan CCCD/Passport vao patient

```csharp
// Them sau cac dong gan patient hien co (truoc if Update)
hisPatient.CCCD_NUMBER = data.CccdNumber ?? hisPatient.CCCD_NUMBER;
hisPatient.CCCD_DATE = data.CccdDate ?? hisPatient.CCCD_DATE;
hisPatient.PASSPORT_NUMBER = data.PassportNumber ?? hisPatient.PASSPORT_NUMBER;
hisPatient.PASSPORT_DATE = data.PassportDate ?? hisPatient.PASSPORT_DATE;
```

---

### 3.2. API 1.2 — ExamProcess (Xu ly kham)

#### File 1: SDO
- **File**: `MOS.SDO\HisServiceReqExamUpdateSDO.cs`
- **Thay doi**: Them 4 property CccdNumber, CccdDate, PassportNumber, PassportDate

#### File 2: Processor
- **File**: `MOS.MANAGER\HisServiceReq\Exam\Process\HisServiceReqExamProcess.cs`
- **Vi tri 1 — Method ProcessPatient() (line 215-231)**: Mo rong de cap nhat CCCD/Passport

```csharp
private void ProcessPatient(HisServiceReqExamUpdateSDO data, HIS_SERVICE_REQ beforeUpdate)
{
    HIS_PATIENT patient = new HisPatientGet().GetById(beforeUpdate.TDL_PATIENT_ID);

    // Kiem tra co thay doi CCCD/Passport khong
    bool hasCccdChange = (data.CccdNumber != null && data.CccdNumber != patient.CCCD_NUMBER)
        || (data.CccdDate.HasValue && data.CccdDate != patient.CCCD_DATE)
        || (data.PassportNumber != null && data.PassportNumber != patient.PASSPORT_NUMBER)
        || (data.PassportDate.HasValue && data.PassportDate != patient.PASSPORT_DATE);

    if (patient.PT_PATHOLOGICAL_HISTORY != data.PathologicalHistory
        || patient.PT_PATHOLOGICAL_HISTORY_FAMILY != data.PathologicalHistoryFamily
        || patient.NOTE != data.NotePatient
        || hasCccdChange)  // <-- them dieu kien
    {
        Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
        HIS_PATIENT patientBefore = Mapper.Map<HIS_PATIENT>(patient);
        patient.PT_PATHOLOGICAL_HISTORY = data.PathologicalHistory;
        patient.PT_PATHOLOGICAL_HISTORY_FAMILY = data.PathologicalHistoryFamily;
        patient.NOTE = data.NotePatient;

        // Them gan CCCD/Passport
        patient.CCCD_NUMBER = data.CccdNumber ?? patient.CCCD_NUMBER;
        patient.CCCD_DATE = data.CccdDate ?? patient.CCCD_DATE;
        patient.PASSPORT_NUMBER = data.PassportNumber ?? patient.PASSPORT_NUMBER;
        patient.PASSPORT_DATE = data.PassportDate ?? patient.PASSPORT_DATE;

        if (!this.hisPatientUpdate.Update(patient, patientBefore))
        {
            throw new Exception("Cap nhat thong tin benh nhan that bai");
        }
    }
}
```

- **Vi tri 2 — Method ProcessTreatment() hoac Run()**: Them gan TDL_ vao treatment truoc khi update

```csharp
// Trong phan update treatment (can xac dinh chinh xac vi tri)
treatment.TDL_PATIENT_CCCD_NUMBER = data.CccdNumber ?? treatment.TDL_PATIENT_CCCD_NUMBER;
treatment.TDL_PATIENT_CCCD_DATE = data.CccdDate ?? treatment.TDL_PATIENT_CCCD_DATE;
treatment.TDL_PATIENT_PASSPORT_NUMBER = data.PassportNumber ?? treatment.TDL_PATIENT_PASSPORT_NUMBER;
treatment.TDL_PATIENT_PASSPORT_DATE = data.PassportDate ?? treatment.TDL_PATIENT_PASSPORT_DATE;
```

---

### 3.3. API 1.3 — OutPatientPresCreate (Ke don phong kham)

#### File 1: SDO
- **File**: `MOS.SDO\OutPatientPresSDO.cs`
- **Thay doi**: Them 4 property CccdNumber, CccdDate, PassportNumber, PassportDate

#### File 2: Processor Create
- **File**: `MOS.MANAGER\HisServiceReq\Prescription\OutPatient\Create\HisServiceReqOutPatientPresCreate.cs`
- **Thay doi**: Them method ProcessPatientCccd (hoac mo rong logic hien co) de cap nhat HIS_PATIENT va HIS_TREATMENT

Hien tai file nay **KHONG co ProcessPatient** rieng. Can:
1. Them logic cap nhat patient CCCD/Passport (tuong tu pattern cua UpdateExtraEndInfo)
2. Them gan TDL_ vao treatment trong ProcessTreatment

```csharp
// Them method moi trong class
private void ProcessPatientCccd(OutPatientPresSDO data, HIS_TREATMENT treatment)
{
    if (data.CccdNumber == null && !data.CccdDate.HasValue
        && data.PassportNumber == null && !data.PassportDate.HasValue)
    {
        return; // Client khong gui CCCD/Passport → bo qua
    }

    HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
    if (patient != null)
    {
        Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
        HIS_PATIENT before = Mapper.Map<HIS_PATIENT>(patient);

        patient.CCCD_NUMBER = data.CccdNumber ?? patient.CCCD_NUMBER;
        patient.CCCD_DATE = data.CccdDate ?? patient.CCCD_DATE;
        patient.PASSPORT_NUMBER = data.PassportNumber ?? patient.PASSPORT_NUMBER;
        patient.PASSPORT_DATE = data.PassportDate ?? patient.PASSPORT_DATE;

        if (!this.hisPatientUpdate.Update(patient, before))
        {
            throw new Exception("Cap nhat CCCD/Passport cho patient that bai");
        }
    }

    // Dong bo TDL_ vao treatment
    treatment.TDL_PATIENT_CCCD_NUMBER = data.CccdNumber ?? treatment.TDL_PATIENT_CCCD_NUMBER;
    treatment.TDL_PATIENT_CCCD_DATE = data.CccdDate ?? treatment.TDL_PATIENT_CCCD_DATE;
    treatment.TDL_PATIENT_PASSPORT_NUMBER = data.PassportNumber ?? treatment.TDL_PATIENT_PASSPORT_NUMBER;
    treatment.TDL_PATIENT_PASSPORT_DATE = data.PassportDate ?? treatment.TDL_PATIENT_PASSPORT_DATE;
}
```

- Goi method nay trong Run() truoc hoac sau ProcessTreatment.
- Can them khai bao `private HisPatientUpdate hisPatientUpdate;` va khoi tao trong Init().

#### File 3: Processor Update
- **File**: `MOS.MANAGER\HisServiceReq\Prescription\OutPatient\Update\HisServiceReqOutPatientPresUpdate.cs`
- **Thay doi**: Tuong tu nhu Create — them ProcessPatientCccd

---

### 3.4. API 1.4 — Treatment Finish (Ket thuc dieu tri)

#### File 1: SDO
- **File**: `MOS.SDO\HisTreatmentFinishSDO.cs`
- **Thay doi**: Them 4 property CccdNumber, CccdDate, PassportNumber, PassportDate

#### File 2: Processor
- **File**: `MOS.MANAGER\HisTreatment\Update\Finish\HisTreatmentFinish.cs`
- **Vi tri 1 — Method SetGeneralInfo() (line 840-965)**: Them gan TDL_ vao treatment

```csharp
// Them cuoi method SetGeneralInfo, truoc khi dong method
hisTreatment.TDL_PATIENT_CCCD_NUMBER = data.CccdNumber ?? hisTreatment.TDL_PATIENT_CCCD_NUMBER;
hisTreatment.TDL_PATIENT_CCCD_DATE = data.CccdDate ?? hisTreatment.TDL_PATIENT_CCCD_DATE;
hisTreatment.TDL_PATIENT_PASSPORT_NUMBER = data.PassportNumber ?? hisTreatment.TDL_PATIENT_PASSPORT_NUMBER;
hisTreatment.TDL_PATIENT_PASSPORT_DATE = data.PassportDate ?? hisTreatment.TDL_PATIENT_PASSPORT_DATE;
```

- **Vi tri 2 — Them method ProcessPatientCccd hoac mo rong logic hien co**: Cap nhat HIS_PATIENT

```csharp
// Trong luong Finish, sau khi update treatment, cap nhat patient
private void ProcessPatientCccd(HisTreatmentFinishSDO data, HIS_TREATMENT treatment)
{
    if (data.CccdNumber == null && !data.CccdDate.HasValue
        && data.PassportNumber == null && !data.PassportDate.HasValue)
    {
        return;
    }

    HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
    if (patient != null)
    {
        Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
        HIS_PATIENT before = Mapper.Map<HIS_PATIENT>(patient);

        patient.CCCD_NUMBER = data.CccdNumber ?? patient.CCCD_NUMBER;
        patient.CCCD_DATE = data.CccdDate ?? patient.CCCD_DATE;
        patient.PASSPORT_NUMBER = data.PassportNumber ?? patient.PASSPORT_NUMBER;
        patient.PASSPORT_DATE = data.PassportDate ?? patient.PASSPORT_DATE;

        if (!this.hisPatientUpdate.Update(patient, before))
        {
            throw new Exception("Cap nhat CCCD/Passport cho patient that bai");
        }
    }
}
```

> Luu y: File HisTreatmentFinish.cs rat lon (1917 dong). Can xac dinh chinh xac vi tri goi ProcessPatientCccd — nen goi trong FinishWithoutValidate(), sau khi SetGeneralInfo va truoc khi DAOWorker update treatment.

---

## 4. Tong hop file can sua

### SDO (4 file — them property)

| File | Them |
|------|------|
| `MOS.SDO\HisTreatmentExtraEndInfoSDO.cs` | 4 property |
| `MOS.SDO\HisServiceReqExamUpdateSDO.cs` | 4 property |
| `MOS.SDO\OutPatientPresSDO.cs` | 4 property |
| `MOS.SDO\HisTreatmentFinishSDO.cs` | 4 property |

### Processor (5 file — them logic)

| File | Thay doi |
|------|---------|
| `MOS.MANAGER\HisTreatment\Update\HisTreatmentUpdateExtraEndInfo.cs` | Sua Run() + sua ProcessPatient() |
| `MOS.MANAGER\HisServiceReq\Exam\Process\HisServiceReqExamProcess.cs` | Sua ProcessPatient() + sua ProcessTreatment() |
| `MOS.MANAGER\HisServiceReq\Prescription\OutPatient\Create\HisServiceReqOutPatientPresCreate.cs` | Them ProcessPatientCccd() + them hisPatientUpdate |
| `MOS.MANAGER\HisServiceReq\Prescription\OutPatient\Update\HisServiceReqOutPatientPresUpdate.cs` | Them ProcessPatientCccd() + them hisPatientUpdate |
| `MOS.MANAGER\HisTreatment\Update\Finish\HisTreatmentFinish.cs` | Sua SetGeneralInfo() + them ProcessPatientCccd() |

### Khong can sua (da co san)

| Thanh phan | File | Ghi chu |
|-----------|------|---------|
| HIS_TREATMENT entity | `MOS.EFMODEL\DataModels\HIS_TREATMENT.cs` | Da co TDL_PATIENT_CCCD_NUMBER (line 312), TDL_PATIENT_CCCD_DATE (313), TDL_PATIENT_PASSPORT_NUMBER (332), TDL_PATIENT_PASSPORT_DATE (333) |
| HIS_PATIENT entity | `MOS.EFMODEL\DataModels\HIS_PATIENT.cs` | Da co CCCD_NUMBER (106), CCCD_DATE (107), PASSPORT_NUMBER (143), PASSPORT_DATE (144) |
| SetTdl utility | `MOS.MANAGER\HisTreatment\Util\HisTreatmentUtil.cs` | Da copy CCCD/Passport tu patient sang treatment (line 91-112) |
| HisPatientUpdate | `MOS.MANAGER\HisPatient\HisPatientUpdate.cs` | Da co overload Update(data, before) |

---

## 5. Luu y quan trong

### 5.1. Xu ly null — chi cap nhat khi client gui gia tri
```csharp
// Pattern: null-coalescing — giu gia tri cu neu client khong gui
patient.CCCD_NUMBER = data.CccdNumber ?? patient.CCCD_NUMBER;
```
Dieu nay dam bao:
- Client gui `CccdNumber = "123456789"` → cap nhat
- Client gui `CccdNumber = null` (hoac khong gui) → giu nguyen gia tri cu
- Client gui `CccdNumber = ""` → cap nhat thanh rong (cho phep xoa)

### 5.2. API 1.2 va 1.3 co chua TreatmentFinishSDO
ExamProcess va OutPatientPres deu chua nested object `TreatmentFinishSDO`. Tuy nhien, CCCD/Passport can duoc them **truc tiep vao SDO chinh** (khong phai vao TreatmentFinishSDO) vi:
- Xu ly kham co the luu CCCD ma khong can ket thuc dieu tri
- Ke don co the luu CCCD ma khong can ket thuc dieu tri
- TreatmentFinishSDO la optional (null khi khong ket thuc)

### 5.3. HisPatientUpdate trong OutPatientPresCreate
File `HisServiceReqOutPatientPresCreate.cs` hien **CHUA co** `HisPatientUpdate`. Can:
- Them `using MOS.MANAGER.HisPatient;`
- Them field `private HisPatientUpdate hisPatientUpdate;`
- Khoi tao trong Init(): `this.hisPatientUpdate = new HisPatientUpdate(param);`
- Them vao Rollback (neu HisPatientUpdate co RollbackData)

Tuong tu cho `HisServiceReqOutPatientPresUpdate.cs`.

### 5.4. Backward compatible
- Client cu khong gui CCCD/Passport → 4 field = null → null-coalescing giu nguyen gia tri cu → khong anh huong.
- Khong can feature flag.

---

## 6. Thu tu thuc hien

| Buoc | Hanh dong | Thoi luong uoc tinh |
|------|-----------|---------------------|
| 1 | Them 4 property vao 4 file SDO | Nhanh |
| 2 | Sua HisTreatmentUpdateExtraEndInfo.cs (API 1.1) | Trung binh |
| 3 | Sua HisServiceReqExamProcess.cs (API 1.2) | Trung binh |
| 4 | Sua HisServiceReqOutPatientPresCreate.cs + Update.cs (API 1.3) | Phuc tap nhat (can them HisPatientUpdate) |
| 5 | Sua HisTreatmentFinish.cs (API 1.4) | Trung binh (file lon 1917 dong) |
| 6 | Build MOS.MANAGER + MOS.SDO | Nhanh |
| 7 | Test thu cong 4 API | Can thuc hien |

---

## 7. Ke hoach test

| # | Kich ban | Ky vong |
|---|---------|---------|
| 1 | Goi API 1.1 voi CccdNumber + CccdDate | HIS_PATIENT.CCCD_NUMBER + CCCD_DATE duoc cap nhat, HIS_TREATMENT.TDL_PATIENT_CCCD_NUMBER + TDL_PATIENT_CCCD_DATE duoc cap nhat |
| 2 | Goi API 1.1 voi PassportNumber + PassportDate | Tuong tu cho Passport |
| 3 | Goi API 1.1 KHONG gui CCCD/Passport (null) | Gia tri cu giu nguyen |
| 4 | Goi API 1.2 (ExamProcess) voi CCCD | HIS_PATIENT + HIS_TREATMENT duoc cap nhat |
| 5 | Goi API 1.2 khi KHONG co TreatmentFinishSDO | CCCD van duoc luu (khong phu thuoc ket thuc dieu tri) |
| 6 | Goi API 1.3 (OutPatientPres Create) voi CCCD | HIS_PATIENT + HIS_TREATMENT duoc cap nhat |
| 7 | Goi API 1.3 (OutPatientPres Update) voi Passport | HIS_PATIENT + HIS_TREATMENT duoc cap nhat |
| 8 | Goi API 1.4 (Finish) voi CCCD + Passport | Ca 2 duoc luu |
| 9 | Client cu goi API khong co field CCCD | Khong anh huong (backward compatible) |
| 10 | Goi API 1.1 voi CccdNumber = "" (rong) | CCCD_NUMBER = "" (cho phep xoa) |
