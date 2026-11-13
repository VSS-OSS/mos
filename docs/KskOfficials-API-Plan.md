# Ke hoach trien khai API KskOfficials

## 1. Tong quan

Tao endpoint moi `api/HisServiceReq/KskOfficials` de xu ly luu ket qua kham suc khoe can bo cong chuc, bao gom:
- Luu thong tin tong hop vao bang **HIS_KSK_GENERAL**
- Luu ket qua chi tiet benh tat vao bang **HIS_DISEASE_DETAIL_RESULT** (moi gia tri check/nhap = 1 dong)
- Luu/cap nhat dau hieu sinh ton vao bang **HIS_DHST**

### Tham chieu
- API mau: `HisServiceReq/KskExecute` va `KskExecuteV2`
- Controller: `MOS.API/Controllers/HisServiceReqControllerKsk.cs`
- Manager: `MOS.MANAGER/HisServiceReq/HisServiceReqManagerKsk.cs`
- Processor: `MOS.MANAGER/HisServiceReq/Ksk/KskExecute/HisServiceReqKskExecute.cs`

---

## 2. Hien trang

| Thanh phan | Trang thai |
|---|---|
| HIS_KSK_GENERAL - Entity Model | DA CO |
| HIS_KSK_GENERAL - Manager/DAO (Create, Update, Get) | DA CO |
| HIS_DISEASE_DETAIL_RESULT - Entity Model | DA CO |
| HIS_DISEASE_DETAIL_RESULT - Manager/DAO | **CHUA CO** - Can tao moi |
| HIS_DISEASE_DETAIL - Entity Model (bang danh muc) | DA CO |
| HIS_DHST - Entity Model, Manager/DAO | DA CO |

---

## 3. Thiet ke API

### Endpoint

| Thuoc tinh | Gia tri |
|---|---|
| **Route** | `api/HisServiceReq/KskOfficials` |
| **HTTP Method** | POST |
| **ActionName** | `KskOfficials` |
| **Input** | `ApiParam<HisServiceReqKskOfficialsSDO>` |
| **Output** | `ApiResultObject<KskOfficialsResultSDO>` |

### Input SDO - HisServiceReqKskOfficialsSDO

```csharp
public class HisServiceReqKskOfficialsSDO
{
    public long ServiceReqId { get; set; }          // ID yeu cau dich vu (bat buoc)
    public long RequestRoomId { get; set; }         // ID phong chi dinh
    public bool isFinish { get; set; }              // Hoan thanh yeu cau sau khi xu ly

    // Thong tin KSK tong hop
    public HIS_KSK_GENERAL KskGeneral { get; set; }

    // Ket qua chi tiet benh tat - danh sach cac dong check/nhap
    public List<HIS_DISEASE_DETAIL_RESULT> DiseaseDetailResults { get; set; }

    // Dau hieu sinh ton
    public HIS_DHST Dhst { get; set; }
}
```

### Output SDO - KskOfficialsResultSDO

```csharp
public class KskOfficialsResultSDO
{
    public HIS_KSK_GENERAL KskGeneral { get; set; }
    public List<HIS_DISEASE_DETAIL_RESULT> DiseaseDetailResults { get; set; }
    public HIS_DHST Dhst { get; set; }
    public HIS_SERVICE_REQ ServiceReq { get; set; }
}
```

### Cau truc HIS_DISEASE_DETAIL_RESULT (moi dong)

| Truong | Kieu | Mo ta |
|---|---|---|
| DISEASE_DETAIL_ID | NUMBER(19,0) | FK tu bang HIS_DISEASE_DETAIL (danh muc benh) |
| OTHER | VARCHAR2(4000) | Noi dung nhap tu do (voi loai IS_OTHER) |
| IS_CHECK | NUMBER(2,0) | 1 = Co check, null/0 = Khong check |
| KSK_GENERAL_ID | NUMBER(19,0) | FK tu bang HIS_KSK_GENERAL (gan sau khi tao KskGeneral) |

---

## 4. Luong xu ly (Processing Flow)

```
Client POST /api/HisServiceReq/KskOfficials
    |
    v
[1] Validate input
    - ServiceReqId bat buoc
    - Kiem tra HIS_SERVICE_REQ ton tai (HisServiceReqCheck.VerifyId)
    - Kiem tra loai yeu cau la KH (kham benh)
    |
    v
[2] Restart neu can
    - Neu trang thai = CXL (da huy) -> goi HisServiceReqUpdateStart de khoi dong lai
    |
    v
[3] Xu ly HIS_KSK_GENERAL
    - Kiem tra da co ban ghi KSK_GENERAL theo SERVICE_REQ_ID chua
    - Neu CHUA CO -> Create moi (HisKskGeneralCreate)
    - Neu DA CO -> Update (HisKskGeneralUpdate)
    - Lay KSK_GENERAL_ID sau khi luu
    |
    v
[4] Xu ly HIS_DHST
    - Kiem tra da co DHST_ID trong KSK_GENERAL hoac input chua
    - Neu CHUA CO -> Create moi (HisDhstCreate), gan DHST_ID vao KSK_GENERAL
    - Neu DA CO -> Update (HisDhstUpdate)
    - Set thong tin: EXECUTE_ROOM_ID, EXECUTE_DEPARTMENT_ID, EXECUTE_LOGINNAME, EXECUTE_USERNAME
    |
    v
[5] Xu ly HIS_DISEASE_DETAIL_RESULT
    - Xoa toan bo ban ghi cu theo KSK_GENERAL_ID (truncate-before-insert pattern, 
      tham khao cach xu ly HIS_PERIOD_DRIVER_DITY trong KskExecuteV2)
    - Voi moi phan tu trong DiseaseDetailResults:
        + Gan KSK_GENERAL_ID = ID cua KSK_GENERAL vua luu
        + Validate: DISEASE_DETAIL_ID phai ton tai trong HIS_DISEASE_DETAIL
        + Luu tung dong vao DB (HisDiseaseDetailResultCreate)
    |
    v
[6] Cap nhat HIS_SERVICE_REQ (neu can)
    - Cap nhat cac truong ket luan
    |
    v
[7] Finish (neu isFinish = true)
    - Goi HisServiceReqFinish de hoan thanh yeu cau
    |
    v
[8] Tra ket qua KskOfficialsResultSDO
    - Bao gom: KskGeneral, DiseaseDetailResults, Dhst, ServiceReq da refresh
```

### Rollback
- Neu bat ky buoc nao loi -> rollback toan bo cac thao tac Create/Update da thuc hien
- Thu tu rollback nguoc lai: DiseaseDetailResult -> DHST -> KskGeneral -> ServiceReq

---

## 5. Danh sach file can tao/sua

### Files can TAO MOI

| # | File | Mo ta |
|---|---|---|
| 1 | `MOS.SDO/HisServiceReqKskOfficialsSDO.cs` | Input SDO |
| 2 | `MOS.SDO/KskOfficialsResultSDO.cs` | Output SDO |
| 3 | `MOS.MANAGER/HisServiceReq/Ksk/KskOfficials/HisServiceReqKskOfficials.cs` | Processor chinh - xu ly logic |
| 4 | `MOS.MANAGER/HisServiceReq/Ksk/KskOfficials/HisServiceReqKskOfficialsCheck.cs` | Validate input |
| 5 | `MOS.MANAGER/HisDiseaseDetailResult/HisDiseaseDetailResultCreate.cs` | Tao ban ghi DISEASE_DETAIL_RESULT |
| 6 | `MOS.MANAGER/HisDiseaseDetailResult/HisDiseaseDetailResultDelete.cs` | Xoa ban ghi theo KSK_GENERAL_ID |
| 7 | `MOS.MANAGER/HisDiseaseDetailResult/HisDiseaseDetailResultGet.cs` | Truy van ban ghi |
| 8 | `MOS.DAO/HisDiseaseDetailResult/HisDiseaseDetailResultCreate.cs` | DAO Create |
| 9 | `MOS.DAO/HisDiseaseDetailResult/HisDiseaseDetailResultDelete.cs` | DAO Delete |
| 10 | `MOS.DAO/HisDiseaseDetailResult/HisDiseaseDetailResultGet.cs` | DAO Get |

### Files can SUA

| # | File | Noi dung sua |
|---|---|---|
| 1 | `MOS.API/Controllers/HisServiceReqControllerKsk.cs` | Them action KskOfficials |
| 2 | `MOS.MANAGER/HisServiceReq/HisServiceReqManagerKsk.cs` | Them method KskOfficials goi processor |

---

## 6. Chi tiet trien khai

### Buoc 1: Tao SDO (Input/Output)

**File:** `MOS.SDO/HisServiceReqKskOfficialsSDO.cs`
- Class `HisServiceReqKskOfficialsSDO` chua: ServiceReqId, RequestRoomId, isFinish, KskGeneral, DiseaseDetailResults, Dhst
- Tham khao: `HisServiceReqKskExecuteSDO.cs` va `HisServiceReqKskExecuteV2SDO.cs`

**File:** `MOS.SDO/KskOfficialsResultSDO.cs`
- Class `KskOfficialsResultSDO` chua: KskGeneral, DiseaseDetailResults, Dhst, ServiceReq

### Buoc 2: Tao DAO cho HIS_DISEASE_DETAIL_RESULT

Tao thu muc `MOS.DAO/HisDiseaseDetailResult/` voi 3 file:
- **HisDiseaseDetailResultCreate.cs**: Su dung EF context de them ban ghi, tham khao DAO Create cua cac entity khac (VD: HisKskGeneralCreate)
- **HisDiseaseDetailResultDelete.cs**: Xoa theo KSK_GENERAL_ID (xoa toan bo ket qua cu truoc khi insert moi)
- **HisDiseaseDetailResultGet.cs**: Truy van theo KSK_GENERAL_ID

### Buoc 3: Tao Manager cho HIS_DISEASE_DETAIL_RESULT

Tao thu muc `MOS.MANAGER/HisDiseaseDetailResult/` voi cac file tuong ung:
- **HisDiseaseDetailResultCreate.cs**: Goi DAO Create, xu ly audit fields (CREATOR, CREATE_TIME, IS_ACTIVE)
- **HisDiseaseDetailResultDelete.cs**: Goi DAO Delete
- **HisDiseaseDetailResultGet.cs**: Goi DAO Get

### Buoc 4: Tao Processor KskOfficials

**Thu muc:** `MOS.MANAGER/HisServiceReq/Ksk/KskOfficials/`

**HisServiceReqKskOfficialsCheck.cs:**
- `VerifyRequireField(SDO)`: Kiem tra ServiceReqId khac null/0
- Tham khao: `HisServiceReqKskExecuteCheck.cs`

**HisServiceReqKskOfficials.cs:**
- Ke thua pattern tu `HisServiceReqKskExecute.cs`
- Method `Run(SDO)`: Luong xu ly chinh (xem muc 4)
- Method `ProcessKskGeneral()`: Tao/cap nhat HIS_KSK_GENERAL
- Method `ProcessDhst()`: Tao/cap nhat HIS_DHST
- Method `ProcessDiseaseDetailResults()`: Xoa cu + tao moi danh sach HIS_DISEASE_DETAIL_RESULT
- Method `ProcessServiceReq()`: Cap nhat ket luan vao HIS_SERVICE_REQ
- Method `Rollback()`: Hoan tac khi loi

### Buoc 5: Cap nhat Manager KSK

**File:** `MOS.MANAGER/HisServiceReq/HisServiceReqManagerKsk.cs`

Them method:
```csharp
[Logger]
public ApiResultObject<KskOfficialsResultSDO> KskOfficials(HisServiceReqKskOfficialsSDO data)
{
    ApiResultObject<KskOfficialsResultSDO> result = null;
    try
    {
        bool valid = true;
        valid = valid && IsNotNull(param);
        valid = valid && IsNotNull(data);
        KskOfficialsResultSDO resultData = null;
        if (valid)
        {
            var processor = new HisServiceReqKskOfficials(param);
            resultData = processor.Run(data);
        }
        result = this.PackResult(resultData);
    }
    catch (Exception ex)
    {
        LogSystem.Error(ex);
        param.HasException = true;
    }
    return result;
}
```

### Buoc 6: Them Controller Action

**File:** `MOS.API/Controllers/HisServiceReqControllerKsk.cs`

Them action:
```csharp
[HttpPost]
[ActionName("KskOfficials")]
public ApiResult KskOfficials(ApiParam<HisServiceReqKskOfficialsSDO> param)
{
    try
    {
        ApiResultObject<KskOfficialsResultSDO> result = 
            new ApiResultObject<KskOfficialsResultSDO>(null);
        if (param != null)
        {
            HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
            result = mng.KskOfficials(param.ApiData);
        }
        return new ApiResult(result, this.ActionContext);
    }
    catch (Exception ex)
    {
        Inventec.Common.Logging.LogSystem.Error(ex);
        return null;
    }
}
```

---

## 7. Thu tu trien khai

| Thu tu | Cong viec | Phu thuoc |
|---|---|---|
| 1 | Tao SDO (Input + Output) | Khong |
| 2 | Tao DAO HisDiseaseDetailResult (Create, Delete, Get) | Khong |
| 3 | Tao Manager HisDiseaseDetailResult (Create, Delete, Get) | Buoc 2 |
| 4 | Tao Processor Check (HisServiceReqKskOfficialsCheck) | Buoc 1 |
| 5 | Tao Processor chinh (HisServiceReqKskOfficials) | Buoc 1, 3, 4 |
| 6 | Cap nhat HisServiceReqManagerKsk - them method | Buoc 5 |
| 7 | Cap nhat HisServiceReqControllerKsk - them action | Buoc 6 |
| 8 | Test | Buoc 7 |

---

## 8. Luu y quan trong

1. **Truncate-before-insert cho DiseaseDetailResult**: Moi lan luu, xoa het ban ghi cu theo KSK_GENERAL_ID roi insert lai toan bo. Pattern nay da duoc su dung trong KskExecuteV2 voi HIS_PERIOD_DRIVER_DITY.

2. **KSK_GENERAL_ID phai co truoc**: DiseaseDetailResult can KSK_GENERAL_ID, nen phai tao/cap nhat KSK_GENERAL truoc, lay ID roi moi gan cho tung dong DiseaseDetailResult.

3. **DHST create/update logic**: Kiem tra DHST_ID trong KskGeneral. Neu co -> update, neu khong -> create moi va gan lai DHST_ID.

4. **Audit fields**: Dam bao set CREATOR, CREATE_TIME, MODIFIER, MODIFY_TIME, IS_ACTIVE, APP_CREATOR, APP_MODIFIER theo chuan cua he thong.

5. **Rollback**: Khi loi, rollback theo thu tu nguoc: DiseaseDetailResult -> DHST -> KskGeneral -> ServiceReq.

---

## 9. Test plan

- [ ] Goi API voi du lieu hop le -> tao moi KSK_GENERAL, DHST, DiseaseDetailResult thanh cong
- [ ] Goi API lan 2 voi cung ServiceReqId -> update KSK_GENERAL, DHST; xoa va tao lai DiseaseDetailResult
- [ ] Goi API voi isFinish = true -> SERVICE_REQ chuyen trang thai HT (hoan thanh)
- [ ] Goi API voi ServiceReqId khong ton tai -> tra loi bao loi
- [ ] Goi API voi DISEASE_DETAIL_ID khong hop le -> tra loi bao loi
- [ ] Goi API voi DiseaseDetailResults rong -> KSK_GENERAL van duoc luu, khong co dong DiseaseDetailResult nao
- [ ] Kiem tra rollback khi loi giua chung -> khong con du lieu rac
- [ ] Goi API voi SERVICE_REQ da huy (CXL) -> tu dong restart truoc khi xu ly
