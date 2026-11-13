# Kế hoạch triển khai API GetCounterLView3

## 1. Tổng quan

Bổ sung endpoint `api/HisRoom/GetCounterLView3` trả về `List<L_HIS_ROOM_COUNTER_3>`, với bộ filter tương tự `GetCounterLView`.

### Hiện trạng
| API | Entity | Filter | Trạng thái |
|---|---|---|---|
| GetCounterLView | `L_HIS_ROOM_COUNTER` | `HisRoomCounterLViewFilterQuery` | Đã có |
| GetCounterLView1 | `L_HIS_ROOM_COUNTER_1` | `HisRoomCounterLView1FilterQuery` | Đã có |
| GetCounterLView2 | `L_HIS_ROOM_COUNTER_2` | `HisRoomCounterLView2FilterQuery` | Đã có |
| **GetCounterLView3** | `L_HIS_ROOM_COUNTER_3` | `HisRoomCounterLView3FilterQuery` | **CHƯA CÓ** |

### Entity L_HIS_ROOM_COUNTER_3 - ĐÃ TỒN TẠI
- File: `MOS.EFMODEL/DataModels/L_HIS_ROOM_COUNTER_3.cs`
- DbSet: đã đăng ký trong `DataModelView.Context.cs`

### So sánh entity _2 vs _3

| Trường | _2 | _3 |
|---|---|---|
| ID, ROOM_ID, EXECUTE_ROOM_CODE/NAME | Co | Co |
| MAX_REQ_BHYT_BY_DAY, MAX_REQUEST_BY_DAY, NUM_ORDER | Co | Co |
| IS_EXAM, IS_ACTIVE, IS_PAUSE_ENCLITIC | Co | Co |
| ALLOW_NOT_CHOOSE_SERVICE | Co | Co |
| BRANCH_ID, DEPARTMENT_NAME, DEPARTMENT_ID | Co | Co |
| ROOM_TYPE_ID, AREA_ID | Co | Co |
| RESPONSIBLE_USERNAME/LOGINNAME/TIME | Co | Co |
| WORKING_USERNAME/LOGINNAME | Co | Co |
| IS_BLOCK_NUM_ORDER, DEFAULT_SERVICE_ID | Co | Co |
| **IS_USE_KIOSK** | Khong | **Co** |
| TOTAL_NEW_SERVICE_REQ | Co | Co |
| TOTAL_TODAY_SERVICE_REQ | Co | Co |
| TOTAL_WAIT_TODAY_SERVICE_REQ | Co | Co |
| TOTAL_END_SERVICE_REQ | Co | Co |
| **MAX_NUM_ORDER** | Khong | **Co** |
| **CURRENT_CALL_NUMBER** | Khong | **Co** |
| **NEXT_CALL_NUMBER** | Khong | **Co** |
| **TOTAL_PROC_SERVICE_REQ** | Khong | **Co** |
| TOTAL_MORNING_KNVP_SERE | Co | Khong |
| TOTAL_AFTERNOON_KNVP_SERE | Co | Khong |
| TOTAL_MORNING_SERE | Co | Khong |
| TOTAL_AFTERNOON_SERE | Co | Khong |
| TOTAL_TODAY_KNVP_SERE | Co | Khong |

> **_3 thêm**: IS_USE_KIOSK, MAX_NUM_ORDER, CURRENT_CALL_NUMBER, NEXT_CALL_NUMBER, TOTAL_PROC_SERVICE_REQ
> **_3 bỏ**: các trường TOTAL_*_KNVP_SERE, TOTAL_*_SERE

---

## 2. Thiết kế API

### Endpoint

| Thuộc tính | Giá trị |
|---|---|
| **Route** | `api/HisRoom/GetCounterLView3` |
| **HTTP Method** | GET |
| **ActionName** | `GetCounterLView3` |
| **Input** | `ApiParam<HisRoomCounterLView3FilterQuery>` |
| **Output** | `ApiResultObject<List<L_HIS_ROOM_COUNTER_3>>` |

### Filter - Các trường filter (tương tự GetCounterLView)

| Trường | Kiểu | Mô tả |
|---|---|---|
| ID | long? | Lọc theo ID |
| IDs | List\<long\> | Lọc theo danh sách ID |
| IS_ACTIVE | short? | Trạng thái hoạt động |
| BRANCH_ID | long? | Chi nhánh |
| IS_EXAM | bool? | Phòng khám |
| DEPARTMENT_ID | long? | Khoa |
| DEPARTMENT_IDs | List\<long\> | Danh sách khoa |
| AREA_ID | long? | Khu vực (null = dùng chung) |
| IS_PAUSE_ENCLITIC | bool? | Tạm ngưng |
| ID__NOT_EQUAL | long? | Loại trừ ID |
| ROOM_IDs | List\<long\> | Danh sách phòng |
| SERVICE_IDs | List\<long\> | Phòng xử lý được toàn bộ các DV này |
| IS_USE_KIOSK | bool? | Sử dụng Kiosk |
| ORDER_FIELD | string | Trường sắp xếp |
| ORDER_DIRECTION | string | Hướng sắp xếp |

---

## 3. Danh sách file cần tạo/sửa

### 3.1. File TẠO MỚI

| # | File | Mô tả |
|---|---|---|
| 1 | `MOS.Filter/HisRoomCounterLView3Filter.cs` | Filter base class |
| 2 | `MOS.MANAGER/HisRoom/HisRoomCounterLView3FilterQuery.cs` | Filter query với Expression builder |

### 3.2. File SỬA

| # | File | Thay đổi |
|---|---|---|
| 1 | `MOS.DAO/StagingObject/HisRoomSO_FullPlus.cs` | Thêm `listLHisRoomCounter3Expression` |
| 2 | `MOS.DAO/HisRoom/HisRoomGetViewPlus.cs` | Thêm method `GetCounterLView3()` |
| 3 | `MOS.DAO/HisRoom/HisRoomDAOPlus_FullPlus.cs` | Thêm method `GetCounterLView3()` |
| 4 | `MOS.MANAGER/HisRoom/HisRoomGet.cs` | Thêm method `GetCounterLView3()` |
| 5 | `MOS.MANAGER/HisRoom/HisRoomManager.cs` | Thêm method `GetCounterLView3()` |
| 6 | `MOS.API/Controllers/HisRoomController.cs` | Thêm endpoint `GetCounterLView3` |

### 3.3. File có thể cần sửa (nếu .csproj cần include thủ công)

| # | File | Thay đổi |
|---|---|---|
| 1 | `MOS.Filter/MOS.Filter.csproj` | Include `HisRoomCounterLView3Filter.cs` |
| 2 | `MOS.MANAGER/MOS.MANAGER.csproj` | Include `HisRoomCounterLView3FilterQuery.cs` |

---

## 4. Chi tiết triển khai

### 4.1. Filter - `HisRoomCounterLView3Filter.cs` (TẠO MỚI)

```csharp
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisRoomCounterLView3Filter
    {
        protected static readonly long NEGATIVE_ID = -1;

        public List<long> IDs { get; set; }
        public List<long> SERVICE_IDs { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }
        public List<long> ROOM_IDs { get; set; }

        public long? ID { get; set; }
        public long? DEPARTMENT_ID { get; set; }
        public long? AREA_ID { get; set; }
        public long? BRANCH_ID { get; set; }
        public bool? IS_EXAM { get; set; }
        public short? IS_ACTIVE { get; set; }
        public bool? IS_PAUSE_ENCLITIC { get; set; }
        public long? ID__NOT_EQUAL { get; set; }
        public bool? IS_USE_KIOSK { get; set; }

        public string ORDER_FIELD { get; set; }
        public string ORDER_DIRECTION { get; set; }

        public HisRoomCounterLView3Filter()
            : base()
        {
        }
    }
}
```

### 4.2. FilterQuery - `HisRoomCounterLView3FilterQuery.cs` (TẠO MỚI)

```csharp
// Kế thừa HisRoomCounterLView3Filter
// Build expression list cho L_HIS_ROOM_COUNTER_3
// Các filter: ID, IDs, IS_ACTIVE, BRANCH_ID, IS_EXAM, DEPARTMENT_ID,
//   DEPARTMENT_IDs, AREA_ID, IS_PAUSE_ENCLITIC, ID__NOT_EQUAL, ROOM_IDs, IS_USE_KIOSK
// Trả về HisRoomSO với listLHisRoomCounter3Expression
```

### 4.3. StagingObject - `HisRoomSO_FullPlus.cs` (SỬA)

Thêm dòng:
```csharp
public List<Expression<Func<L_HIS_ROOM_COUNTER_3, bool>>> listLHisRoomCounter3Expression
    = new List<Expression<Func<L_HIS_ROOM_COUNTER_3, bool>>>();
```

### 4.4. DAO GetViewPlus - `HisRoomGetViewPlus.cs` (SỬA)

Thêm method:
```csharp
public List<L_HIS_ROOM_COUNTER_3> GetCounterLView3(HisRoomSO search, CommonParam param)
{
    // Query ctx.L_HIS_ROOM_COUNTER_3
    // Apply search.listLHisRoomCounter3Expression
    // Apply ordering và paging
}
```

### 4.5. DAO - `HisRoomDAOPlus_FullPlus.cs` (SỬA)

Thêm method wrapper:
```csharp
public List<L_HIS_ROOM_COUNTER_3> GetCounterLView3(HisRoomSO search, CommonParam param)
{
    // Gọi GetWorker.GetCounterLView3(search, param)
}
```

### 4.6. Manager Get - `HisRoomGet.cs` (SỬA)

Thêm method:
```csharp
internal List<L_HIS_ROOM_COUNTER_3> GetCounterLView3(HisRoomCounterLView3FilterQuery filter)
{
    // Xử lý SERVICE_IDs (lọc phòng xử lý được tất cả DV)
    // Gọi DAOWorker.HisRoomDAO.GetCounterLView3(filter.Query(), param)
}
```

### 4.7. Manager - `HisRoomManager.cs` (SỬA)

Thêm method:
```csharp
[Logger]
public ApiResultObject<List<L_HIS_ROOM_COUNTER_3>> GetCounterLView3(HisRoomCounterLView3FilterQuery filter)
{
    // Validate param, filter
    // Gọi HisRoomGet.GetCounterLView3(filter)
    // Return PackSuccess(resultData)
}
```

### 4.8. Controller - `HisRoomController.cs` (SỬA)

Thêm endpoint:
```csharp
[HttpGet]
[ApiParamFilter(typeof(ApiParam<HisRoomCounterLView3FilterQuery>), "param")]
[ActionName("GetCounterLView3")]
public ApiResult GetCounterLView3(ApiParam<HisRoomCounterLView3FilterQuery> param)
{
    // Gọi HisRoomManager.GetCounterLView3(param.ApiData)
}
```

---

## 5. Thứ tự triển khai

1. Tạo `HisRoomCounterLView3Filter.cs` (MOS.Filter)
2. Thêm `listLHisRoomCounter3Expression` vào `HisRoomSO_FullPlus.cs` (MOS.DAO)
3. Tạo `HisRoomCounterLView3FilterQuery.cs` (MOS.MANAGER)
4. Thêm `GetCounterLView3` vào `HisRoomGetViewPlus.cs` (MOS.DAO)
5. Thêm `GetCounterLView3` vào `HisRoomDAOPlus_FullPlus.cs` (MOS.DAO)
6. Thêm `GetCounterLView3` vào `HisRoomGet.cs` (MOS.MANAGER)
7. Thêm `GetCounterLView3` vào `HisRoomManager.cs` (MOS.MANAGER)
8. Thêm endpoint `GetCounterLView3` vào `HisRoomController.cs` (MOS.API)
9. Include file mới vào `.csproj` (nếu cần)
10. Build và kiểm tra lỗi

---

## 6. Test plan

### Test cases:
1. **Gọi không filter**: Lấy toàn bộ danh sách -> Trả về `List<L_HIS_ROOM_COUNTER_3>`
2. **Filter theo BRANCH_ID**: Chỉ lấy phòng thuộc chi nhánh
3. **Filter theo IS_ACTIVE = 1**: Chỉ lấy phòng đang hoạt động
4. **Filter theo IS_EXAM = true**: Chỉ lấy phòng khám
5. **Filter theo DEPARTMENT_IDs**: Lấy phòng thuộc danh sách khoa
6. **Filter theo AREA_ID**: Lấy phòng thuộc khu vực (+ phòng không khai báo khu vực)
7. **Filter theo SERVICE_IDs**: Lấy phòng xử lý được toàn bộ dịch vụ
8. **Filter theo IS_USE_KIOSK**: Lấy phòng sử dụng Kiosk
9. **Paging**: Test Start + Limit với ORDER_FIELD/ORDER_DIRECTION
10. **So sánh kết quả**: Đảm bảo các trường mới (`MAX_NUM_ORDER`, `CURRENT_CALL_NUMBER`, `NEXT_CALL_NUMBER`, `TOTAL_PROC_SERVICE_REQ`) trả về đúng giá trị
