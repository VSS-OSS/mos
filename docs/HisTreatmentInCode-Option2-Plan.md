# Ke hoach sua logic sinh IN_CODE (Option 2 - tai su dung IN_CODE theo BA chua dong)

## 1. Tong quan

Bo sung option 2 cho cau hinh `MOS.TREATMENT.USE_OUTPATIENT_IN_CODE_BY_YEAR` de tai su dung lai so vao vien (IN_CODE) cua lan treatment ngoai tru dau tien trong HIS_MEDI_RECORD chua dong (IS_NOT_STORED = 1) cua cung chuong trinh, thay vi chi tai su dung theo nam (option 1 hien tai).

### Mapping gia tri cau hinh (enum)

| Enum | Gia tri | Hanh vi |
|---|---|---|
| (khong khai bao) | null / khac (1,2) | TAT - getInCodeTreatment tra ve null → sinh IN_CODE moi nhu logic goc (giu nguyen) |
| `BY_YEAR` | 1 | Logic cu: Lay IN_CODE cua treatment dau tien trong nam hien tai cho cap PATIENT + PROGRAM + TDL_TREATMENT_TYPE_ID = ID__DTNGOAITRU |
| `BY_OPEN_MEDI_RECORD` | 2 | Logic moi: Tim HIS_MEDI_RECORD chua dong (IS_NOT_STORED=1) cua PATIENT + PROGRAM → lay IN_CODE cua treatment ngoai tru sam nhat (IN_TIME ASC) thuoc BA do |

### Nguyen tac early exit

Khi config khong nam trong {1, 2}, return null ngay → zero overhead va dung hanh vi cu.
Khi config = 2 nhung treatment khong co PROGRAM_ID hoac treatmentTypeId khong phai DTNGOAITRU → return null (khong ap dung option 2).

---

## 2. File anh huong

| File | Thay doi |
|---|---|
| `MOS.MANAGER/Config/CFG/HisTreatmentCFG.cs` (line 720, 781-793, 2072) | Them `enum UseOutpatientInCodeByYearOption`, doi tu bool `IS_USE_OUTPATIENT_IN_CODE_BY_YEAR` sang int `USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION` |
| `MOS.MANAGER/HisTreatment/Update/HisTreatmentInCode.cs` (line 150-171) | Refactor `getInCodeTreatment` - branch theo enum |
| `MOS.Filter/HisMediRecordFilter.cs` | Them `public short? IS_NOT_STORED__EQUAL` (hoac tuong tu) |
| `MOS.MANAGER/HisMediRecord/HisMediRecordFilterQuery.cs` | Map `IS_NOT_STORED__EQUAL` vao expression `o => o.IS_NOT_STORED == value` |

---

## 3. Thay doi HisTreatmentCFG

### 3.1 Dinh nghia enum (theo pattern `InCodeFormatOption` line 234)

```csharp
// Dat canh `InCodeFormatOption` (line ~234) cho dong nhat
/// <summary>
/// Cau hinh tai su dung IN_CODE cho treatment ngoai tru.
/// MOS.TREATMENT.USE_OUTPATIENT_IN_CODE_BY_YEAR
/// </summary>
public enum UseOutpatientInCodeByYearOption
{
    /// <summary>
    /// Tai su dung IN_CODE cua treatment ngoai tru sam nhat trong nam hien tai
    /// theo cap PATIENT + PROGRAM.
    /// </summary>
    BY_YEAR = 1,

    /// <summary>
    /// Tai su dung IN_CODE cua treatment ngoai tru sam nhat thuoc HIS_MEDI_RECORD
    /// chua dong (IS_NOT_STORED = 1) cua cap PATIENT + PROGRAM.
    /// </summary>
    BY_OPEN_MEDI_RECORD = 2
}
```

### 3.2 Doi property tu bool sang int (kieu giong `IN_CODE_FORMAT_OPTION` line 1141)

```csharp
// Line ~720 - giu nguyen key config
private const string USE_OUTPATIENT_IN_CODE_BY_YEAR_CFG = "MOS.TREATMENT.USE_OUTPATIENT_IN_CODE_BY_YEAR";

// Line ~781 - thay the isUseOutPatientInCodeByYear (bool?) bang int?
private static int? useOutpatientInCodeByYearOption;

public static int USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION
{
    get
    {
        if (!useOutpatientInCodeByYearOption.HasValue)
        {
            useOutpatientInCodeByYearOption = ConfigUtil.GetIntConfig(USE_OUTPATIENT_IN_CODE_BY_YEAR_CFG);
        }
        return useOutpatientInCodeByYearOption.Value;
    }
}
```

### 3.3 Xoa property bool cu

Da xac nhan grep toan BE (`MOS.MANAGER`, `MOS.ApiConsumer`, `MOS.SDO`, `MOS.Filter`, `MOS.DynamicDTO`):
- Property `IS_USE_OUTPATIENT_IN_CODE_BY_YEAR` (bool) chi co **1 callsite** duy nhat: [HisTreatmentInCode.cs:152](../MOS.MANAGER/HisTreatment/Update/HisTreatmentInCode.cs#L152).
- Khong expose qua DTO/SDO → FE khong goi duoc.

→ **Xoa han property bool cu** (`IS_USE_OUTPATIENT_IN_CODE_BY_YEAR`) va field `isUseOutPatientInCodeByYear`. Callsite duy nhat sua thanh so sanh voi enum trong muc 4.1.

FE khong bi anh huong vi:
- Key string `MOS.TREATMENT.USE_OUTPATIENT_IN_CODE_BY_YEAR` giu nguyen.
- DB schema `HIS_CONFIG.VALUE` (string) khong doi.
- Migration `Database/HIS_RS/0555.0/11.sql` da update mo ta cho option 2.

### 3.4 Reset cache

Line 2072 `isUseOutPatientInCodeByYear = ConfigUtil.GetIntConfig(...) == 1` → doi thanh `useOutpatientInCodeByYearOption = ConfigUtil.GetIntConfig(USE_OUTPATIENT_IN_CODE_BY_YEAR_CFG);` (khong check `== 1` nua).

---

## 4. Thay doi HisTreatmentInCode.getInCodeTreatment

### 4.1 Skeleton moi

```csharp
private static string getInCodeTreatment(HIS_TREATMENT treatment, long? treatmentTypeId)
{
    // Early exit: chi ap dung cho treatment ngoai tru va khi IN_CODE chua co
    if (!treatmentTypeId.HasValue
        || treatmentTypeId.Value != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
        || !string.IsNullOrWhiteSpace(treatment.IN_CODE))
    {
        return null;
    }

    int option = HisTreatmentCFG.USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION;

    if (option == (int)HisTreatmentCFG.UseOutpatientInCodeByYearOption.BY_YEAR)
    {
        return GetInCodeByYear(treatment);                // logic cu
    }
    if (option == (int)HisTreatmentCFG.UseOutpatientInCodeByYearOption.BY_OPEN_MEDI_RECORD)
    {
        return GetInCodeByOpenMediRecord(treatment);      // logic moi
    }

    return null; // cac gia tri khac → tat tinh nang
}
```

### 4.2 GetInCodeByYear (giu nguyen logic cu, chi trich xuat ra)

```csharp
private static string GetInCodeByYear(HIS_TREATMENT treatment)
{
    HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
    filter.PATIENT_ID = treatment.PATIENT_ID;
    filter.TREATMENT_ID_OTHER = treatment.ID;
    filter.PROGRAM_ID = treatment.PROGRAM_ID;
    filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU;
    filter.IN_DATE_FROM = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(new DateTime(DateTime.Now.Year, 1, 1));

    List<HIS_TREATMENT> lst = new HisTreatmentGet().Get(filter);
    if (lst == null || lst.Count == 0) return null;

    lst = lst.Where(o => !string.IsNullOrWhiteSpace(o.IN_CODE)
                         && (treatment.PROGRAM_ID.HasValue || !o.PROGRAM_ID.HasValue)).ToList();
    if (lst.Count == 0) return null;

    return lst.OrderBy(o => o.IN_TIME).FirstOrDefault().IN_CODE;
}
```

### 4.3 GetInCodeByOpenMediRecord (logic moi - option 2)

```csharp
private static string GetInCodeByOpenMediRecord(HIS_TREATMENT treatment)
{
    // Option 2 bat buoc co PROGRAM_ID (vi logic tim BA theo PROGRAM)
    if (!treatment.PROGRAM_ID.HasValue || !treatment.PATIENT_ID.HasValue)
    {
        return null;
    }

    // B1: Tim BA chua dong cua cap PATIENT + PROGRAM
    HisMediRecordFilterQuery mrFilter = new HisMediRecordFilterQuery();
    mrFilter.PATIENT_ID = treatment.PATIENT_ID.Value;
    mrFilter.PROGRAM_ID = treatment.PROGRAM_ID.Value;
    mrFilter.IS_NOT_STORED__EQUAL = Constant.IS_TRUE;   // xem muc 5
    List<HIS_MEDI_RECORD> lstMr = new HisMediRecordGet().Get(mrFilter);

    if (lstMr == null || lstMr.Count == 0)
    {
        return null; // khong co BA chua dong → cap so moi
    }

    // Neu co nhieu BA chua dong → uu tien BA co CREATE_TIME som nhat (tuy chinh neu can)
    HIS_MEDI_RECORD mediRecord = lstMr.OrderBy(o => o.CREATE_TIME).FirstOrDefault();

    // B2: Lay treatment ngoai tru sam nhat trong BA do da co IN_CODE
    HisTreatmentFilterQuery trFilter = new HisTreatmentFilterQuery();
    trFilter.MEDI_RECORD_ID = mediRecord.ID;
    trFilter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU;
    trFilter.TREATMENT_ID_OTHER = treatment.ID;
    // Khong co truong filter IN_CODE IS NOT NULL trong HisTreatmentFilter → filter trong memory

    List<HIS_TREATMENT> lst = new HisTreatmentGet().Get(trFilter);
    if (lst == null || lst.Count == 0) return null;

    lst = lst.Where(o => !string.IsNullOrWhiteSpace(o.IN_CODE)).ToList();
    if (lst.Count == 0) return null;

    return lst.OrderBy(o => o.IN_TIME).FirstOrDefault().IN_CODE;
}
```

### 4.4 Luong trong SetInCode (line 21-147) giu nguyen

`SetInCode` da co logic: `treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetXxx(...)`. Chi can `getInCodeTreatment` tra ve dung IN_CODE mong muon la da dap ung yeu cau "SetInCode dung IN_CODE nay thay vi sinh moi".

---

## 5. Bo sung filter IS_NOT_STORED cho HIS_MEDI_RECORD

### 5.1 MOS.Filter/HisMediRecordFilter.cs

```csharp
public class HisMediRecordFilter : FilterBase
{
    // ... cac truong cu
    public short? IS_NOT_STORED__EQUAL { get; set; }
}
```

### 5.2 MOS.MANAGER/HisMediRecord/HisMediRecordFilterQuery.cs

Them trong `Query()`, truoc `search.listHisMediRecordExpression.AddRange(...)`:

```csharp
if (this.IS_NOT_STORED__EQUAL.HasValue)
{
    listHisMediRecordExpression.Add(o => o.IS_NOT_STORED == this.IS_NOT_STORED__EQUAL.Value);
}
```

Entity `HIS_MEDI_RECORD.IS_NOT_STORED` co kieu `Nullable<short>`. `Constant.IS_TRUE` = 1 kieu short → map truc tiep.

### 5.3 Neu khong muon sua Filter/FilterQuery

Phuong an backup: goi `HisMediRecordGet().Get(...)` voi PATIENT_ID + PROGRAM_ID, roi filter `.Where(o => o.IS_NOT_STORED == Constant.IS_TRUE)` trong memory. Nhuoc diem: keo them row khong can thiet. Uu diem: khong sua Filter chung.

**Khuyen nghi**: Sua Filter (5.1 + 5.2) vi truong IS_NOT_STORED la co ban, co ich cho cac cho khac.

---

## 6. Test cases

### 6.1 Config = null hoac 0 (tat)

| Input | Expected |
|---|---|
| Bat ky treatment | `getInCodeTreatment` tra ve null → `SetInCode` sinh IN_CODE moi qua `InCodeGenerator` |

### 6.2 Config = 1 (logic cu)

| Case | PATIENT | PROGRAM | Nam | Expected |
|---|---|---|---|---|
| Khong co treatment cu trong nam | P1 | PR1 | 2026 | null → sinh moi |
| Co treatment cu cung PATIENT + PROGRAM trong nam | P1 | PR1 | 2026 | Tra ve IN_CODE cua treatment sam nhat |
| Co treatment cu khac PROGRAM | P1 | PR2 | 2026 | null |

### 6.3 Config = 2 (logic moi)

| Case | Setup | Expected |
|---|---|---|
| Khong co HIS_MEDI_RECORD chua dong | PATIENT=P1, PROGRAM=PR1, khong co MR IS_NOT_STORED=1 | null → sinh IN_CODE moi |
| Co MR chua dong, khong co treatment ngoai tru co IN_CODE | MR (P1, PR1, IS_NOT_STORED=1) nhung TREATMENT ngoai tru trong MR chua co IN_CODE | null → sinh moi |
| Co MR chua dong, co 2 treatment ngoai tru voi IN_CODE | MR chua 2 treatment: T1 IN_TIME=08:00 IN_CODE="001", T2 IN_TIME=10:00 IN_CODE="002" | Tra ve "001" (T1 som hon) |
| Treatment khong co PROGRAM_ID | treatment.PROGRAM_ID = null | null |
| Treatment khong phai ngoai tru | treatmentTypeId != DTNGOAITRU | null |
| Treatment da co IN_CODE | treatment.IN_CODE != null | null (skip, giu IN_CODE cu) |

### 6.4 Regression

- `HisTreatmentCFG.IS_MANUAL_IN_CODE = true` → `SetInCode` return ngay (line 29-32), khong cham `getInCodeTreatment`.
- Cac option IN_CODE_FORMAT_OPTION 1-5: luong set `treatment.IN_CODE = incode ?? InCodeGenerator.GetXxx(...)` phai giu nguyen. Kiem tra ca 5 nhanh.

---

## 7. Checklist trien khai

- [ ] Sua `HisTreatmentCFG.cs`: them `enum UseOutpatientInCodeByYearOption { BY_YEAR=1, BY_OPEN_MEDI_RECORD=2 }`, them property `USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION` (int), cap nhat callsite reset cache line 2072.
- [ ] **Xoa han** property `IS_USE_OUTPATIENT_IN_CODE_BY_YEAR` (bool) + field `isUseOutPatientInCodeByYear` - da xac nhan chi co 1 callsite trong `HisTreatmentInCode.cs`, FE khong goi qua API.
- [ ] Sua `HisMediRecordFilter.cs` + `HisMediRecordFilterQuery.cs`: them `IS_NOT_STORED__EQUAL`.
- [ ] Refactor `HisTreatmentInCode.getInCodeTreatment`: early exit + branch option 1 / option 2.
- [ ] Tach helper `GetInCodeByYear` va `GetInCodeByOpenMediRecord`.
- [ ] Build MOS.MANAGER, MOS.Filter → khong co error.
- [ ] Smoke test 3 nhanh config: null, 1, 2 (dung du lieu mau).
- [ ] Regression: treatment noi tru, treatment da co IN_CODE, IS_MANUAL_IN_CODE = true.

---

## 8. Rui ro & luu y

| Rui ro | Giam thieu |
|---|---|
| Co nhieu HIS_MEDI_RECORD chua dong cho cung PATIENT + PROGRAM | Plan chon BA CREATE_TIME som nhat. Can xac nhan voi nghiep vu: dung BA som nhat hay BA moi nhat? |
| IN_CODE cu cua treatment ngoai tru som nhat da bi trung voi BA khac | Do la hanh vi mong muon - re-use so vao vien trong cung BA |
| Callsite doc property bool cu sau khi xoa | Da xac nhan grep toan BE chi co 1 callsite, FE khong goi qua API → xoa an toan |
| Cache config - khi nguoi dung doi tu 1 sang 2 tren UI can restart/recache | Hien tai line 2072 da co cho reset → dam bao duoc goi khi config thay doi |

---

## 9. Cau hoi can xac nhan voi nghiep vu

1. Khi co NHIEU HIS_MEDI_RECORD chua dong cua cung PATIENT + PROGRAM thi chon BA nao? (CREATE_TIME som nhat / moi nhat / bat ky)
2. Truong hop BA chua dong nhung khong co treatment ngoai tru nao da co IN_CODE → cap so moi (return null) co dung mong muon khong?
3. Option 2 co yeu cau giu them dieu kien loc theo nam (`IN_DATE_FROM = Jan 1`) nhu option 1 khong? Plan hien tai khong loc theo nam voi option 2 vi da loc qua MEDI_RECORD_ID.

---

## 10. Task 2.3 - Sua API api/HisTreatment/Finish

### 10.1 Phan tich yeu cau

Yeu cau gom 2 phan tai [HisTreatmentFinish.cs](../MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs):

- **2.3.1 (line 693-818, `ProcessMediRecord`)**: Sua logic tim BA co san tai block line 743-764. Them cau hinh moi `MOS.TREATMENT.USE_OUTPATIENT_STORE_CODE_BY_PROGRAM` de chuyen tu loc theo nam (`VIR_STORE_YEAR__EQUAL`) sang loc theo BA chua dong (`IS_NOT_STORED = 1`), ket hop voi PATIENT + PROGRAM.
- **2.3.2**: Sau `ProcessMediRecord` tra ve `mediRecord` hop le va `data.IsCloseMediRecord == true` → goi `HisMediRecordStore.Store(sdo)` de dong BA. That bai **khong rollback** finish, chi log warning.

### 10.2 Config moi `MOS.TREATMENT.USE_OUTPATIENT_STORE_CODE_BY_PROGRAM`

| Gia tri | Hanh vi |
|---|---|
| 1 | Tai su dung STORE_CODE cua BA ngoai tru chua dong theo PATIENT + PROGRAM, bat ke nam. Neu khong co BA chua dong → cap so moi. |
| khac 1 (0 / null) | Giu nguyen logic cu: loc theo `VIR_STORE_YEAR__EQUAL` |

SQL migration **da san sang**: [Database/HIS_RS/0555.0/13.sql](../../../Database/HIS_RS/0555.0/13.sql) (INSERT key vao `HIS_CONFIG`).

Key chi co 2 trang thai (1 / khac 1) → dung **bool property** theo pattern cua `AUTO_STORE_MEDI_RECORD_BY_PROGRAM` ([HisTreatmentCFG.cs:999](../MOS.MANAGER/Config/CFG/HisTreatmentCFG.cs#L999)), khong can enum.

#### Thay doi trong [HisTreatmentCFG.cs](../MOS.MANAGER/Config/CFG/HisTreatmentCFG.cs)

```csharp
// canh line ~720, nhom cac const cua treatment
private const string USE_OUTPATIENT_STORE_CODE_BY_PROGRAM_CFG = "MOS.TREATMENT.USE_OUTPATIENT_STORE_CODE_BY_PROGRAM";

// canh line ~781
private static bool? useOutpatientStoreCodeByProgram;
public static bool USE_OUTPATIENT_STORE_CODE_BY_PROGRAM
{
    get
    {
        if (!useOutpatientStoreCodeByProgram.HasValue)
        {
            useOutpatientStoreCodeByProgram = ConfigUtil.GetIntConfig(USE_OUTPATIENT_STORE_CODE_BY_PROGRAM_CFG) == 1;
        }
        return useOutpatientStoreCodeByProgram.Value;
    }
}

// canh line ~2072 - reset cache
useOutpatientStoreCodeByProgram = ConfigUtil.GetIntConfig(USE_OUTPATIENT_STORE_CODE_BY_PROGRAM_CFG) == 1;
```

### 10.3 Refactor `ProcessMediRecord` (2.3.1)

Block hien tai line 743-764:

```csharp
if (data.CreateOutPatientMediRecord || (HisTreatmentCFG.AUTO_STORE_MEDI_RECORD_BY_PROGRAM && ...))
{
    HisMediRecordFilterQuery filter = new HisMediRecordFilterQuery();
    filter.PROGRAM_ID = program.ID;
    filter.VIR_STORE_YEAR__EQUAL = decimal.Parse(storeTime.ToString().Substring(0, 4));
    filter.PATIENT_ID = treatment.PATIENT_ID;
    var storeSuffix = "CAPD/" + storeTime.ToString().Substring(2, 2);
    if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION10
        && treatment.IS_CAPD == Constant.IS_TRUE)
    {
        filter.STORE_CODE__END_WITH = storeSuffix;
    }
    List<HIS_MEDI_RECORD> mediRecords = new HisMediRecordGet().Get(filter);
    if (IsNotNullOrEmpty(mediRecords)) { ... mediRecord = mediRecords[0]; }
}
```

#### Thay the bang nhanh theo config

```csharp
if (data.CreateOutPatientMediRecord || (HisTreatmentCFG.AUTO_STORE_MEDI_RECORD_BY_PROGRAM && ...))
{
    HisMediRecordFilterQuery filter = new HisMediRecordFilterQuery();
    filter.PROGRAM_ID = program.ID;
    filter.PATIENT_ID = treatment.PATIENT_ID;

    if (HisTreatmentCFG.USE_OUTPATIENT_STORE_CODE_BY_PROGRAM)
    {
        // Logic moi: loc theo BA chua dong, bat ke nam
        filter.IS_NOT_STORED__EQUAL = Constant.IS_TRUE;
    }
    else
    {
        // Logic cu: loc theo nam
        filter.VIR_STORE_YEAR__EQUAL = decimal.Parse(storeTime.ToString().Substring(0, 4));
    }

    // Giu nguyen logic CAPD suffix
    var storeSuffix = "CAPD/" + storeTime.ToString().Substring(2, 2);
    if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION10
        && treatment.IS_CAPD == Constant.IS_TRUE)
    {
        filter.STORE_CODE__END_WITH = storeSuffix;
    }

    List<HIS_MEDI_RECORD> mediRecords = new HisMediRecordGet().Get(filter);
    if (IsNotNullOrEmpty(mediRecords))
    {
        if (treatment.IS_CAPD == null)
        {
            mediRecords = mediRecords.Where(o => o.STORE_CODE != null && !o.STORE_CODE.EndsWith(storeSuffix)).ToList();
        }
        if (IsNotNullOrEmpty(mediRecords))
        {
            mediRecord = mediRecords[0];
        }
    }
}

// Nhanh tao BA moi (line 766-793) giu nguyen
if (mediRecord == null) { ... }
```

**Ghi chu:**
- Tan dung filter `IS_NOT_STORED__EQUAL` da them o task 2.2 (muc 5.1 + 5.2) → khong can sua them Filter/FilterQuery.
- `Constant.IS_TRUE` (short = 1) gan truc tiep cho `short? IS_NOT_STORED__EQUAL` hop le.
- Nhanh tao BA moi (line 766-793) khong doi — van chay bthg khi khong tim thay BA chua dong.

### 10.4 Dong BA sau khi Finish (2.3.2)

#### Vi tri chen goi `Store`

Goi ngay sau khi `ProcessMediRecord` tra ve `mediRecord` hop le va truoc cac buoc con lai (treatment update, etc.). Tuy nhien vi yeu cau "failure khong block finish", dat sau `PassResult` (line 249) ben trong block `if (resultData != null)` line 251-266 cho an toan — luc nay finish da commit.

**Phuong an chon**: chen vao ngay sau `ProcessMediRecord` (line 231) de test ngay trong cung transaction — neu Store fail chi tac dong IS_NOT_STORED flag, khong rollback transaction vi ta `param.HasException = false`.

Tuy nhien vi code xu ly transaction chinh dung `try/catch` o `Update(...)` (line 287), neu Store() bi exception ma ta nuot → an toan. Neu Store() chi return false khong throw → can reset `param.HasException = false` de khong bi catch o line 287.

#### Code chen (ngay sau dong 231 `this.ProcessMediRecord(...)`)

```csharp
this.ProcessMediRecord(data, histreamentUpdate, program, workPlace, ref mediRecord);

// Task 2.3.2: Dong BA ngay khi finish neu co yeu cau
if (data.IsCloseMediRecord == true && mediRecord != null && mediRecord.ID > 0)
{
    try
    {
        HisMediRecordStoreSDO storeSdo = new HisMediRecordStoreSDO
        {
            id = mediRecord.ID
            // LocationStoreId = ? -- xem muc 10.5
        };
        HIS_MEDI_RECORD stored = null;
        bool storeOk = new HisMediRecordStore.HisMediRecordStore(param).Store(storeSdo, ref stored);
        if (!storeOk)
        {
            LogSystem.Warn("Finish treatment OK nhung dong BA (HisMediRecordStore.Store) that bai. MediRecordId=" + mediRecord.ID);
            param.HasException = false; // Khong block finish
        }
        else
        {
            mediRecord = stored;
        }
    }
    catch (Exception ex)
    {
        LogSystem.Error(ex);
        param.HasException = false; // Khong block finish
    }
}

this.ProcessPatientProgram(data, histreamentUpdate);
```

### 10.5 Can xac nhan: `LocationStoreId` khi Store

`HisMediRecordStoreSDO` co 2 field: `id` va `LocationStoreId`. Khi finish tu dong dong BA, `LocationStoreId` hien tai **khong biet truyen gi**:
- Neu truyen `null` → `IS_NOT_STORED` set thanh null, `LOCATION_STORE_ID` null → BA coi nhu da dong nhung khong gan vi tri → co the anh huong bao cao luu tru.
- Truyen default tu cau hinh? Hoi nghiep vu.
- Can them field moi `CloseMediRecordLocationStoreId` trong `HisTreatmentFinishSDO` de FE gui len?

**Khuyen nghi**: Hoi PM/QA truoc khi code. Hien plan gia dinh truyen null.

### 10.6 File anh huong task 2.3

| File | Thay doi |
|---|---|
| `MOS.MANAGER/Config/CFG/HisTreatmentCFG.cs` | Them const + property `USE_OUTPATIENT_STORE_CODE_BY_PROGRAM` (bool), cap nhat reset cache |
| `MOS.MANAGER/HisTreatment/Update/Finish/HisTreatmentFinish.cs` | 2 vi tri: (a) refactor block line 743-764, (b) chen goi Store sau line 231 |

Khong can sua Filter/FilterQuery vi **da co** `IS_NOT_STORED__EQUAL` tu task 2.2 (muc 5.1/5.2).

### 10.7 Test cases

| Case | Setup | Expected |
|---|---|---|
| Config `USE_OUTPATIENT_STORE_CODE_BY_PROGRAM` = 0, khong co BA nam hien tai | program + patient | Tao BA moi (nhu hien tai) |
| Config = 0, co BA nam hien tai | program + patient, co BA cung nam | Reuse BA (nhu hien tai) |
| Config = 1, khong co BA chua dong | program + patient, chi co BA da dong | Tao BA moi + STORE_CODE moi |
| Config = 1, co BA chua dong (IS_NOT_STORED=1) | program + patient | Reuse BA chua dong → STORE_CODE cu |
| Config = 1, co BA chua dong nhung CAPD suffix khong match | IS_CAPD = null, BA STORE_CODE ket thuc "CAPD/25" | Tao BA moi (filter loai CAPD theo logic cu) |
| `IsCloseMediRecord = true`, Store thanh cong | mediRecord hop le | BA chuyen sang `IS_NOT_STORED = null`, finish thanh cong |
| `IsCloseMediRecord = true`, Store that bai | Store tra false hoac throw | Log warning, `param.HasException = false`, finish van thanh cong |
| `IsCloseMediRecord = false` hoac null | mediRecord hop le | Khong goi Store, finish binh thuong |
| `IsCloseMediRecord = true`, mediRecord = null (BA khong duoc tao) | Treatment khong thuoc chuong trinh | Khong goi Store (skip guard), finish binh thuong |

### 10.8 Checklist trien khai task 2.3

- [ ] Them const + property `USE_OUTPATIENT_STORE_CODE_BY_PROGRAM` trong `HisTreatmentCFG.cs`, cap nhat reset cache.
- [ ] Refactor block line 743-764 trong `ProcessMediRecord` theo muc 10.3.
- [ ] Them goi `HisMediRecordStore.Store(...)` sau `ProcessMediRecord` (line 231) theo muc 10.4.
- [ ] Xac nhan voi PM: truyen gi cho `LocationStoreId` khi tu dong dong BA (muc 10.5).
- [ ] Build MOS.MANAGER → 0 error.
- [ ] Smoke test: 4 nhanh config (0/1) x (co/khong BA chua dong) + 3 nhanh IsCloseMediRecord (true OK, true fail, false).
- [ ] Regression: treatment noi tru, treatment khong thuoc program, `data.CreateOutPatientMediRecord = false` + `AUTO_STORE_MEDI_RECORD_BY_PROGRAM = false` (khong chay vao block).

### 10.9 Rui ro task 2.3

| Rui ro | Giam thieu |
|---|---|
| BA chua dong cua patient thuoc nam khac (e.g. BA cu 2024 chua dong, finish 2026) → reuse STORE_CODE cu bat ke nam | Do la y dinh cua config = 1 (DESCRIPTION moi SQL 13.sql noi "bat ke nam"). Xac nhan voi PM. |
| Store() that bai am tham khong ai biet → BA van open ma FE tuong da dong | Log warning + hien thi o UI cho nguoi dung dong tay qua Tu benh an. Theo yeu cau: uu tien finish hon dong BA. |
| `HisMediRecordStoreCheck.IsNotStored(...)` co the reject neu BA da dong (race condition) → Store tra false | Da co try/catch + `param.HasException = false` → finish van thanh cong |
| Nhieu BA chua dong match filter moi → chon cai nao? | Code cu lay `mediRecords[0]` (khong sort explicit) → giu nguyen. Neu can chinh → sort theo `CREATE_TIME ASC` hoac `STORE_TIME ASC`. Hoi PM. |
