# Ke hoach trien khai Validation thoi gian VTYT - PT (8.2 - 8.3)

## 1. Tong quan

Bo sung validation thoi gian cross-reference giua y lenh VTYT con (don dieu tri/don tu truc) va y lenh PT cha (phau thuat/thu thuat). Dam bao chuoi thoi gian:

```
PT.INTRUCTION < VTYT.INTRUCTION < PT.START < VTYT.START < VTYT.FINISH < PT.FINISH
```

### Nguyen tac early exit (multi-site safety)

Tai moi hook, kiem tra dieu kien kich hoat TRUOC khi query them. Neu y lenh khong thuoc scope → return true ngay, KHONG query them → zero overhead cho cac vien khong dung.

### Dieu kien kich hoat

| Dieu kien | Mo ta |
|---|---|
| PARENT_ID != null | VTYT phai co y lenh cha |
| SERVICE_REQ_TYPE_ID IN (ID__DONDT, ID__DONTT) | Chi validate don dieu tri / don tu truc |
| PT type IN (ID__PT, ID__TT) | Y lenh cha phai la phau thuat / thu thuat |
| IS_REQUIRE_TIME_VALIDATE = 1 | Vat tu phai cau hinh yeu cau validate thoi gian |

---

## 2. Validation class (8.2)

### 8.2.1 HisServiceReqVtytTimeCheck

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisServiceReq/Common/Validate/HisServiceReqVtytTimeCheck.cs` |
| **Namespace** | `MOS.MANAGER.HisServiceReq.Common.Validate` |
| **Ke thua** | `BusinessBase` |
| **Trang thai** | DA CO - khong can tao moi |

### Method signature

```csharp
internal bool Check(HIS_SERVICE_REQ vtytServiceReq, HIS_SERVICE_REQ ptServiceReq)
```

### Business logic (theo thu tu thuc hien)

```
1. vtytServiceReq == null || ptServiceReq == null       → return true (skip)
2. vtytServiceReq.PARENT_ID == null                     → return true (skip)
3. ptServiceReq.IS_DELETE == 1                          → return true (skip)
4. ptServiceReq.TYPE != ID__PT && != ID__TT             → return true (skip)
5. vtytServiceReq.TYPE != ID__DONDT && != ID__DONTT     → return true (skip)
6. Lay HIS_SERVICE_REQ_MATY cua VTYT
   → Lay HIS_MATERIAL_TYPE → kiem tra IS_REQUIRE_TIME_VALIDATE = 1
   → Neu khong co material nao can validate              → return true (skip)
7. Validate chuoi thoi gian (10 rules)
```

### Bang validate chi tiet

| # | Rule | Dieu kien | Error message |
|---|---|---|---|
| R1 | VTYT.INTRUCTION_TIME > 0 | Required | Thoi gian y lenh VTYT khong duoc de trong khi vat tu yeu cau validate thoi gian |
| R2 | VTYT.START_TIME > 0 | Required | Thoi gian bat dau thuc hien VTYT khong duoc de trong khi vat tu yeu cau validate thoi gian |
| R3 | VTYT.FINISH_TIME > 0 | Required | Thoi gian ket thuc VTYT khong duoc de trong khi vat tu yeu cau validate thoi gian |
| R4 | PT.START_TIME > 0 | Required | Thoi gian bat dau Phau thuat khong duoc de trong |
| R5 | PT.FINISH_TIME > 0 | Required | Thoi gian ket thuc Phau thuat khong duoc de trong |
| R6 | PT.INTRUCTION < VTYT.INTRUCTION | Strictly < | Thoi gian y lenh VTYT ({vtytTime}) phai sau thoi gian y lenh PT ({ptTime}) |
| R7 | VTYT.INTRUCTION < PT.START | Strictly < | Thoi gian y lenh VTYT ({vtytTime}) phai truoc thoi gian bat dau PT ({ptStart}) |
| R8 | PT.START < VTYT.START | Strictly < | Thoi gian bat dau VTYT ({vtytStart}) phai sau thoi gian bat dau PT ({ptStart}) |
| R9 | VTYT.START < VTYT.FINISH | Strictly < | Thoi gian ket thuc VTYT ({vtytFinish}) phai sau thoi gian bat dau VTYT ({vtytStart}) |
| R10 | VTYT.FINISH < PT.FINISH | Strictly < | Thoi gian ket thuc VTYT ({vtytFinish}) phai truoc thoi gian ket thuc PT ({ptFinish}) |

### Message enum (da dang ky)

File: `MOS.LibraryMessage/MessagePartialEnum.cs` (line 1466-1475)

```
HisServiceReq_VtytTimeCheck_VtytIntructionTimeRequired
HisServiceReq_VtytTimeCheck_VtytStartTimeRequired
HisServiceReq_VtytTimeCheck_VtytFinishTimeRequired
HisServiceReq_VtytTimeCheck_PtStartTimeRequired
HisServiceReq_VtytTimeCheck_PtFinishTimeRequired
HisServiceReq_VtytTimeCheck_VtytIntructionMustAfterPtIntruction
HisServiceReq_VtytTimeCheck_VtytIntructionMustBeforePtStart
HisServiceReq_VtytTimeCheck_VtytStartMustAfterPtStart
HisServiceReq_VtytTimeCheck_VtytFinishMustAfterVtytStart
HisServiceReq_VtytTimeCheck_VtytFinishMustBeforePtFinish
```

---

## 3. Hook validation vao cac flow hien co (8.3)

### Tong hop cac file da sua

| # | File | Thay doi |
|---|---|---|
| 1 | `MOS.MANAGER/HisServiceReq/Common/Create/HisServiceReqCreate.cs` | Hook Create() + CreateList() |
| 2 | `MOS.MANAGER/HisServiceReq/Common/Update/HisServiceReqUpdate.cs` | Hook Update() (verifyTreatment) |
| 3 | `MOS.MANAGER/HisExpMest/InPres/Approve/ServiceReqProcessor.cs` | Validate truoc khi set START_TIME |
| 4 | `MOS.MANAGER/HisExpMest/InPres/Export/ServiceReqProcessor.cs` | Validate truoc khi set FINISH_TIME |
| 5 | `MOS.MANAGER/HisExpMest/Common/Export/HisExpMestExport.cs` | Validate truoc khi set FINISH_TIME |
| 6 | `MOS.MANAGER/HisServiceReq/Common/Update/UpdateCommonInfo/HisServiceReqUpdateCommonInfo.cs` | Validate hai chieu khi time thay doi |

---

### 8.3 Hook vao Create / Update co ban

#### 8.3-A. HisServiceReqCreate.Create()

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisServiceReq/Common/Create/HisServiceReqCreate.cs` |
| **Hook point** | Sau `IsValidInstructionTime`, truoc treatment checks |
| **Huong validate** | Len PT cha (qua PARENT_ID) |

**Code da them:**

```csharp
// Validate thoi gian VTYT - PT (early exit neu khong thuoc scope)
if (valid && data.PARENT_ID.HasValue
    && (data.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
        || data.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT))
{
    HIS_SERVICE_REQ parentServiceReq = new HisServiceReqGet().GetById(data.PARENT_ID.Value);
    valid = valid && new HisServiceReqVtytTimeCheck(param).Check(data, parentServiceReq);
}
```

**Using da them:** `using MOS.MANAGER.HisServiceReq.Common.Validate;`

#### 8.3-B. HisServiceReqCreate.CreateList() (co rawTreatment)

| Thuoc tinh | Gia tri |
|---|---|
| **File** | Cung file HisServiceReqCreate.cs |
| **Hook point** | Sau `IsAllowAssignService`, truoc treatment checks (trong foreach loop) |
| **Huong validate** | Len PT cha |

**Code:** Tuong tu 8.3-A, dat trong foreach loop.

#### 8.3-C. HisServiceReqUpdate.Update()

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisServiceReq/Common/Update/HisServiceReqUpdate.cs` |
| **Hook point** | Trong block `if (verifyTreatment)`, sau `VerifyRequireField` |
| **Huong validate** | Len PT cha |

**Code:** Tuong tu 8.3-A.

**Using da them:** `using MOS.MANAGER.HisServiceReq.Common.Validate;`

**Luu y:** Update() goi voi `verifyTreatment=false` (tu UpdateCommonInfo, Export...) se KHONG chay hook nay. Cac flow do co hook rieng.

---

### 8.3.1 HisExpMest InPresApprove — Duyet phieu xuat noi tru (set START_TIME)

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisExpMest/InPres/Approve/ServiceReqProcessor.cs` |
| **Method** | `Run(HIS_EXP_MEST expMest, string loginName, string userName, long time, ref List<string> sqls)` |
| **Trigger** | Duyet phieu xuat → set VTYT.START_TIME |
| **Pattern** | SQL string format |
| **Error handling** | `return false` |

**Flow:**

```
expMest.SERVICE_REQ_ID.HasValue?
  │
  ├─ Fetch vtytServiceReq qua SERVICE_REQ_ID (1 query)
  │
  ├─ Early exit: PARENT_ID == null?       → skip
  ├─ Early exit: TYPE != DONDT/DONTT?     → skip
  │
  ├─ Gan vtytServiceReq.START_TIME = time (gia tri moi sap set)
  ├─ Fetch ptServiceReq qua PARENT_ID (1 query)
  ├─ Check(vtytServiceReq, ptServiceReq)
  │     → Check() noi bo: PT deleted? PT type? Material config?
  │
  ├─ Fail → return false (chan approve)
  └─ Pass → tiep tuc build SQL update
```

**Validate tai buoc nay:**
- R6: PT.INTRUCTION < VTYT.INTRUCTION (da co)
- R8: PT.START < VTYT.START (moi set) — neu PT.START da co
- R7: VTYT.INTRUCTION < PT.START — neu PT.START da co

**Using da them:**
```
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common.Validate;
```

---

### 8.3.2 HisExpMest InPresExport / Common Export — Thuc xuat (set FINISH_TIME)

#### Hook 1: InPres/Export/ServiceReqProcessor.cs

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisExpMest/InPres/Export/ServiceReqProcessor.cs` |
| **Method** | `Run(HIS_EXP_MEST expMest, string loginname, string username, long finishTime, ref List<string> sqls)` |
| **Trigger** | Thuc xuat phieu → set VTYT.FINISH_TIME |
| **Pattern** | SQL string format |
| **Error handling** | `return false` |

**Flow:** Tuong tu 8.3.1 nhung gan `vtytServiceReq.FINISH_TIME = finishTime`.

**Using da them:**
```
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common.Validate;
```

#### Hook 2: Common/Export/HisExpMestExport.cs

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisExpMest/Common/Export/HisExpMestExport.cs` |
| **Method** | `ProcessServiceReq(HIS_EXP_MEST raw)` (private void) |
| **Trigger** | Thuc xuat chung → set VTYT.FINISH_TIME |
| **Pattern** | Object property + HisServiceReqUpdate |
| **Error handling** | `throw new Exception(...)` → caller Rollback() |

**Flow:**

```
serviceReq da duoc fetch san (line 180)
serviceReq.FINISH_TIME da duoc gan (line 196)
  │
  ├─ Early exit: PARENT_ID == null?       → skip (zero extra query)
  ├─ Early exit: TYPE != DONDT/DONTT?     → skip
  │
  ├─ Fetch ptServiceReq qua PARENT_ID (1 query)
  ├─ Check(serviceReq, ptServiceReq)
  │
  ├─ Fail → throw Exception → Rollback
  └─ Pass → tiep tuc Update()
```

**Diem dac biet:** serviceReq da co san (khong can fetch them cho early exit), FINISH_TIME da gan tren object. Update() goi voi `verifyTreatment=false` nen hook trong Update() KHONG fire — validation chi thuc hien tai day.

**Using da them:** `using MOS.MANAGER.HisServiceReq.Common.Validate;`

---

### 8.3.4 HisServiceReqUpdateCommonInfo — Sua thong tin chung y lenh (hai chieu)

| Thuoc tinh | Gia tri |
|---|---|
| **File** | `MOS.MANAGER/HisServiceReq/Common/Update/UpdateCommonInfo/HisServiceReqUpdateCommonInfo.cs` |
| **Method** | `UpdateCommonInfo(HIS_SERVICE_REQ data)` |
| **Trigger** | Sua INTRUCTION_TIME / START_TIME / FINISH_TIME |
| **Huong validate** | HAI CHIEU tuy loai y lenh |

**Dieu kien tien quyet:** Thoi gian phai thuc su thay doi (so sanh `raw` vs `data`):

```csharp
raw.INTRUCTION_TIME != data.INTRUCTION_TIME
|| raw.START_TIME != data.START_TIME
|| raw.FINISH_TIME != data.FINISH_TIME
```

Neu khong thay doi → skip hoan toan (zero query).

#### Chieu len: VTYT → PT cha

| Dieu kien | Hanh dong |
|---|---|
| `raw.SERVICE_REQ_TYPE_ID` IN (ID__DONDT, ID__DONTT) | Y lenh hien tai la VTYT |
| `raw.PARENT_ID` != null | Co y lenh cha |

```csharp
HIS_SERVICE_REQ parentServiceReq = new HisServiceReqGet().GetById(raw.PARENT_ID.Value);
valid = valid && new HisServiceReqVtytTimeCheck(param).Check(data, parentServiceReq);
//                                                         ^^^^  ^^^^^^^^^^^^^^^^
//                                                    VTYT(moi)    PT(tu DB)
```

#### Chieu xuong: PT → tat ca VTYT con

| Dieu kien | Hanh dong |
|---|---|
| `raw.SERVICE_REQ_TYPE_ID` IN (ID__PT, ID__TT) | Y lenh hien tai la PT |

```csharp
List<HIS_SERVICE_REQ> childReqs = new HisServiceReqGet().GetByParentId(raw.ID);
foreach (var childReq in childReqs)
{
    // Bo qua: da xoa, khong phai DONDT/DONTT
    if (childReq.IS_DELETE == 1 || TYPE != DONDT/DONTT) continue;

    if (!new HisServiceReqVtytTimeCheck(param).Check(childReq, data))
    //                                              ^^^^^^^^  ^^^^
    //                                           VTYT(tu DB)  PT(moi)
    {
        valid = false;
        break;  // Dung lai ngay khi gap loi dau tien
    }
}
```

**Luu y:** Hook cu (tu buoc 8.3) da duoc THAY THE hoan toan bang logic hai chieu nay. Khong con hook don chieu cu.

---

### 8.3.5 Cac API khac — Ket qua kiem tra

| API | Co set START/FINISH_TIME? | Can hook? |
|---|---|---|
| HisExpMest/Approve (Common) | Khong (chi doi status) | **Khong** |
| HisExpMest/AggrApprove | Khong co ServiceReqProcessor | **Khong** |
| HisExpMest/AggrExport | Khong co ServiceReqProcessor | **Khong** |
| HisExpMest/AggrExamApprove | Khong co ServiceReqProcessor | **Khong** |
| HisExpMest/BaseApprove | Khong thao tac time tren SERVICE_REQ | **Khong** |
| HisExpMest/BaseExport | Khong thao tac time tren SERVICE_REQ | **Khong** |
| InPres/Unapprove | Clear START_TIME = NULL | **Khong** (xoa gia tri) |
| Aggr/Unapprove | Clear START_TIME = NULL (batch) | **Khong** |
| AggrExam/Unapprove | Clear START_TIME = NULL (batch) | **Khong** |

**Ket luan:** Tat ca cac flow thuc su set START_TIME hoac FINISH_TIME da duoc hook day du. Cac flow con lai khong thao tac time hoac chi clear time (set NULL) nen khong can validate.

---

## 4. Tong hop trigger & huong validate

| Trigger | Huong validate | Dieu kien early exit |
|---|---|---|
| Tao y lenh (Create/CreateList) | Len PT cha (qua PARENT_ID) | PARENT_ID != null + TYPE IN (DONDT, DONTT) |
| Cap nhat y lenh (Update verifyTreatment) | Len PT cha | PARENT_ID != null + TYPE IN (DONDT, DONTT) |
| Duyet phieu xuat VTYT (InPres Approve) | Len PT cha | PARENT_ID != null + TYPE IN (DONDT, DONTT) + material IS_REQUIRE_TIME_VALIDATE=1 |
| Thuc xuat VTYT (InPres/Common Export) | Len PT cha | PARENT_ID != null + TYPE IN (DONDT, DONTT) + material IS_REQUIRE_TIME_VALIDATE=1 |
| Sua thong tin chung (UpdateCommonInfo) | Hai chieu tuy loai y lenh | Thay doi INTRUCTION/START/FINISH_TIME + thuoc scope |

---

## 5. Danh sach using da them vao tung file

| File | Using da them |
|---|---|
| HisServiceReqCreate.cs | `MOS.MANAGER.HisServiceReq.Common.Validate` |
| HisServiceReqUpdate.cs | `MOS.MANAGER.HisServiceReq.Common.Validate` |
| InPres/Approve/ServiceReqProcessor.cs | `MOS.MANAGER.HisServiceReq` + `MOS.MANAGER.HisServiceReq.Common.Validate` |
| InPres/Export/ServiceReqProcessor.cs | `MOS.MANAGER.HisServiceReq` + `MOS.MANAGER.HisServiceReq.Common.Validate` |
| Common/Export/HisExpMestExport.cs | `MOS.MANAGER.HisServiceReq.Common.Validate` |
| HisServiceReqUpdateCommonInfo.cs | `MOS.MANAGER.HisServiceReq.Common.Validate` |
