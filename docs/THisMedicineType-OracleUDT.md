# THisMedicineType — Oracle UDT (MOS.OracleUDT)

## 1. Tổng quan

`THisMedicineType` là Oracle User-Defined Type (UDT) dùng để truyền dữ liệu **loại thuốc** giữa ứng dụng .NET và Oracle Database thông qua ODP.NET (Oracle Data Provider for .NET).

| Thuộc tính | Giá trị |
|---|---|
| **Namespace** | `MOS.OracleUDT` |
| **Kiểu Oracle DB** | `HIS_RS.T_HIS_MEDICINE_TYPE` |
| **Interfaces** | `INullable`, `IOracleCustomType` |
| **Attribute** | `[OracleCustomTypeMappingAttribute("HIS_RS.T_HIS_MEDICINE_TYPE")]` |
| **File nguồn** | `MOS.OracleUdt/THisMedicineType.cs` |

---

## 2. Các class liên quan

Cơ chế UDT của ODP.NET yêu cầu 4 class phối hợp với nhau:

| Class | File | Interface | Mục đích |
|---|---|---|---|
| `THisMedicineType` | `THisMedicineType.cs` | `IOracleCustomType` | Đại diện một bản ghi loại thuốc |
| `THisMedicineTypeFactory` | `THisMedicineTypeFactory.cs` | `IOracleCustomTypeFactory` | Tạo instance `THisMedicineType` |
| `TMedicineType` | `TMedicineType.cs` | `IOracleCustomType` | Wrapper chứa mảng `THisMedicineType[]` |
| `TMedicineTypeFactory` | `TMedicineTypeFactory.cs` | `IOracleCustomTypeFactory`, `IOracleArrayTypeFactory` | Tạo mảng `THisMedicineType` cho Oracle |

---

## 3. Danh sách Properties

### 3.1. Thông tin hệ thống / Audit

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `ID` | `long` | Khóa chính |
| `CREATE_TIME` | `long?` | Thời điểm tạo (Unix timestamp) |
| `MODIFY_TIME` | `long?` | Thời điểm sửa (Unix timestamp) |
| `CREATOR` | `string` | Login người tạo |
| `MODIFIER` | `string` | Login người sửa |
| `APP_CREATOR` | `string` | Mã ứng dụng tạo |
| `APP_MODIFIER` | `string` | Mã ứng dụng sửa |
| `IS_ACTIVE` | `short?` | Trạng thái hoạt động (1: active, 0: inactive) |
| `IS_DELETE` | `short?` | Đã xóa mềm (1: đã xóa) |

### 3.2. Thông tin cơ bản thuốc

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `MEDICINE_TYPE_CODE` | `string` | Mã loại thuốc |
| `MEDICINE_TYPE_NAME` | `string` | Tên loại thuốc |
| `MEDICINE_TYPE_PROPRIETARY_NAME` | `string` | Tên biệt dược |
| `SCIENTIFIC_NAME` | `string` | Tên khoa học |
| `NATIONAL_NAME` | `string` | Tên thuốc quốc gia |
| `SERVICE_ID` | `long` | ID dịch vụ liên kết |
| `GROUP_CODE` | `string` | Mã nhóm |

### 3.3. Cấu trúc phân cấp

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `PARENT_ID` | `long?` | ID loại thuốc cha |
| `IS_LEAF` | `short?` | Là node lá (không có con) |
| `NUM_ORDER` | `long?` | Thứ tự hiển thị |

### 3.4. Thành phần / Dược học

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `CONCENTRA` | `string` | Nồng độ / hàm lượng |
| `ACTIVE_INGR_BHYT_CODE` | `string` | Mã hoạt chất BHYT |
| `ACTIVE_INGR_BHYT_NAME` | `string` | Tên hoạt chất BHYT |
| `DOSAGE_FORM` | `string` | Dạng bào chế |
| `USED_PART` | `string` | Bộ phận dùng (thuốc YHCT) |
| `PREPROCESSING` | `string` | Phương pháp chế biến |
| `PROCESSING` | `string` | Phương pháp bào chế |
| `QUALITY_STANDARDS` | `string` | Tiêu chuẩn chất lượng |

### 3.5. Phân loại

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `MEDICINE_USE_FORM_ID` | `long?` | ID hình thức dùng thuốc |
| `MEDICINE_LINE_ID` | `long?` | ID đường dùng thuốc |
| `MEDICINE_GROUP_ID` | `long?` | ID nhóm thuốc |
| `MEMA_GROUP_ID` | `long?` | ID nhóm MEMA |
| `MEDICINE_NATIONAL_CODE` | `string` | Mã thuốc quốc gia |
| `RANK` | `long?` | Hạng thuốc |

### 3.6. Đăng ký / Pháp lý

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `REGISTER_NUMBER` | `string` | Số đăng ký lưu hành |
| `ATC_CODES` | `string` | Mã ATC (phân loại dược lý quốc tế) |
| `ATC_GROUP_CODES` | `string` | Mã nhóm ATC |
| `NUM_ORDER_CIRCULARS20` | `string` | Số thứ tự theo Thông tư 20 |
| `BYT_NUM_ORDER` | `string` | Số thứ tự Bộ Y tế |
| `TCY_NUM_ORDER` | `string` | Số thứ tự TCY |
| `PREPROCESSING_CODE` | `string` | Mã phương pháp chế biến |
| `PROCESSING_CODE` | `string` | Mã phương pháp bào chế |
| `RECORDING_TRANSACTION` | `string` | Ghi chú giao dịch |

### 3.7. Sản xuất / Cung ứng

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `MANUFACTURER_ID` | `long?` | ID nhà sản xuất |
| `SUPPLIER_IDS` | `string` | Danh sách ID nhà cung cấp (dạng chuỗi) |
| `SOURCE_MEDICINE` | `short?` | Nguồn gốc thuốc |
| `PACKING_TYPE_NAME` | `string` | Tên quy cách đóng gói |
| `PACKING_TYPE_ID__DELETE` | `long?` | ID quy cách đóng gói (đã deprecated) |
| `TT_THAU` | `string` | Thông tin thầu |

### 3.8. Giá

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `IMP_PRICE` | `decimal?` | Giá nhập |
| `IMP_VAT_RATIO` | `decimal?` | Tỷ lệ VAT nhập |
| `INTERNAL_PRICE` | `decimal?` | Giá nội bộ |
| `LAST_IMP_PRICE` | `decimal?` | Giá nhập lần cuối |
| `LAST_IMP_VAT_RATIO` | `decimal?` | VAT nhập lần cuối |
| `LAST_EXP_PRICE` | `decimal?` | Giá xuất lần cuối |
| `LAST_EXP_VAT_RATIO` | `decimal?` | VAT xuất lần cuối |
| `IMP_UNIT_ID` | `long?` | ID đơn vị nhập |
| `IMP_UNIT_CONVERT_RATIO` | `decimal?` | Tỷ lệ quy đổi đơn vị nhập |

### 3.9. Cảnh báo / Giới hạn sử dụng

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `ALERT_MAX_IN_TREATMENT` | `decimal?` | Cảnh báo số lượng tối đa trong đợt điều trị |
| `ALERT_MAX_IN_PRESCRIPTION` | `decimal?` | Cảnh báo số lượng tối đa trong đơn thuốc |
| `ALERT_MAX_IN_DAY` | `decimal?` | Cảnh báo số lượng tối đa trong ngày |
| `ALERT_MIN_IN_STOCK` | `decimal?` | Cảnh báo tồn kho tối thiểu |
| `ALERT_EXPIRED_DATE` | `long?` | Cảnh báo sắp hết hạn (số ngày trước) |
| `IS_BLOCK_MAX_IN_TREATMENT` | `short?` | Chặn khi vượt giới hạn đợt điều trị |
| `IS_BLOCK_MAX_IN_PRESCRIPTION` | `short?` | Chặn khi vượt giới hạn đơn thuốc |
| `IS_BLOCK_MAX_IN_DAY` | `short?` | Chặn khi vượt giới hạn ngày |

### 3.10. Điều trị

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `IS_TREATMENT_DAY_COUNT` | `short?` | Có tính ngày điều trị |
| `IS_NOT_TREATMENT_DAY_COUNT` | `short?` | Không tính ngày điều trị |
| `USE_ON_DAY` | `decimal?` | Số ngày dùng thuốc |
| `LAST_EXPIRED_DATE` | `long?` | Ngày hết hạn gần nhất |
| `HTU_ID` | `long?` | ID hướng dẫn sử dụng |

### 3.11. Đơn vị / Giới tính

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `TDL_SERVICE_UNIT_ID` | `long` | ID đơn vị dịch vụ |
| `TDL_GENDER_ID` | `long?` | ID giới tính áp dụng |

### 3.12. Vaccine / TCMR

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `VACCINE_TYPE_ID` | `long?` | ID loại vaccine |
| `IS_TCMR` | `short?` | Thuộc chương trình TCMR (tiêm chủng mở rộng) |

### 3.13. Kho / Bảo quản

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `STORAGE_CONDITION_ID` | `long?` | ID điều kiện bảo quản |
| `VOLUME` | `decimal?` | Thể tích |
| `LOCKING_REASON` | `string` | Lý do khóa/tạm dừng |
| `DISTRIBUTED_AMOUNT` | `string` | Số lượng phân phối |

### 3.14. Cờ trạng thái (Boolean flags)

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `IS_STOP_IMP` | `short?` | Dừng nhập |
| `IS_STAR_MARK` | `short?` | Đánh dấu sao |
| `IS_ALLOW_ODD` | `short?` | Cho phép bán lẻ |
| `IS_ALLOW_EXPORT_ODD` | `short?` | Cho phép xuất lẻ |
| `IS_FUNCTIONAL_FOOD` | `short?` | Thực phẩm chức năng |
| `IS_REQUIRE_HSD` | `short?` | Bắt buộc nhập hạn sử dụng |
| `IS_SALE_EQUAL_IMP_PRICE` | `short?` | Giá bán bằng giá nhập |
| `IS_BUSINESS` | `short?` | Thuốc kinh doanh |
| `IS_RAW_MEDICINE` | `short?` | Dược liệu thô |
| `IS_AUTO_EXPEND` | `short?` | Tự động xuất |
| `IS_VITAMIN_A` | `short?` | Vitamin A |
| `IS_VACCINE` | `short?` | Là vaccine |
| `IS_MUST_PREPARE` | `short?` | Bắt buộc pha chế |
| `IS_KIDNEY` | `short?` | Thuốc thận |
| `IS_CHEMICAL_SUBSTANCE` | `short?` | Hoá chất |
| `IS_OXYGEN` | `short?` | Oxy |
| `IS_SPLIT_COMPENSATION` | `short?` | Tách bồi thường |
| `IS_OUT_HOSPITAL` | `short?` | Thuốc ngoài bệnh viện |
| `IS_DRUG_STORE` | `short?` | Nhà thuốc bệnh viện |
| `IS_BIOLOGIC` | `short?` | Thuốc sinh học |
| `IS_GENERIC` | `short?` | Thuốc generic |
| `IS_ORIGINAL_BRAND_NAME` | `short?` | Thuốc brand name gốc |
| `IS_ANAESTHESIA` | `short?` | Thuốc gây mê |
| `ALLOW_MISSING_PKG_INFO` | `short?` | Cho phép thiếu thông tin đóng gói |
| `IS_NUTRITION_FOOD` | `short?` | Thực phẩm dinh dưỡng |

### 3.15. Mô tả / Metadata

| Property | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `DESCRIPTION` | `string` | Mô tả |
| `TUTORIAL` | `string` | Hướng dẫn sử dụng |
| `CONTRAINDICATION` | `string` | Chống chỉ định |
| `CONTRAINDICATION_IDS` | `string` | Danh sách ID chống chỉ định |
| `ODD_WARNING_CONTENT` | `string` | Nội dung cảnh báo bán lẻ |
| `NO_EXP_MEST_TYPE_IDS` | `string` | Danh sách ID loại phiếu không xuất |

---

## 4. Các phương thức chính

### `static THisMedicineType Null`
Trả về một instance đại diện cho giá trị null của Oracle UDT. Dùng khi cần truyền null vào Oracle.

```csharp
THisMedicineType nullValue = THisMedicineType.Null;
```

### `bool IsNull`
Kiểm tra xem instance hiện tại có phải là null Oracle UDT hay không.

```csharp
if (!medicineType.IsNull)
{
    // Xử lý dữ liệu hợp lệ
}
```

### `void FromCustomObject(OracleConnection con, IntPtr pUdt)`
**Ghi dữ liệu** từ C# object sang Oracle UDT pointer. Được Oracle driver gọi tự động khi truyền object vào stored procedure.

- Dùng `OracleUdt.SetValue()` để gán từng property vào Oracle UDT
- Thứ tự khai báo phải khớp với định nghĩa type trong Oracle DB

### `void ToCustomObject(OracleConnection con, IntPtr pUdt)`
**Đọc dữ liệu** từ Oracle UDT pointer vào C# object. Được Oracle driver gọi tự động khi nhận kết quả từ stored procedure.

- Dùng `OracleUdt.GetValue()` để đọc từng field từ Oracle UDT

---

## 5. Luồng sử dụng (Data Flow)

```
HIS_MEDICINE_TYPE (EF Model)
        │
        │ AutoMapper.CreateMap<HIS_MEDICINE_TYPE, THisMedicineType>()
        ▼
List<THisMedicineType>
        │
        │ Tạo array, gán CREATOR/MODIFIER/APP_CREATOR/APP_MODIFIER
        ▼
THisMedicineType[]
        │
        │ Đóng gói vào TMedicineType wrapper
        ▼
TMedicineType { MedicineTypeArray = ... }
        │
        │ SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TMedicineType>(...)
        ▼
Oracle Stored Procedure: PKG_INSERT_MEDICINE_TYPE.PRO_EXECUTE
        │
        │ Oracle ODP.NET tự động gọi FromCustomObject() khi gửi
        │ Oracle ODP.NET tự động gọi ToCustomObject() khi nhận
        ▼
TMedicineType (output parameter)
        │
        │ (TMedicineType)parameters[0].Value
        ▼
THisMedicineType[] (rs.Data)
        │
        │ AutoMapper.CreateMap<THisMedicineType, HIS_MEDICINE_TYPE>()
        ▼
List<HIS_MEDICINE_TYPE> (kết quả cuối cùng)
```

---

## 6. Ví dụ sử dụng

Trích từ [MOS.MANAGER/HisMedicineType/HisMedicineTypeCreateSql.cs](../MOS.MANAGER/HisMedicineType/HisMedicineTypeCreateSql.cs):

```csharp
// Bước 1: Map từ EF Model sang Oracle UDT
Mapper.CreateMap<HIS_MEDICINE_TYPE, THisMedicineType>();
List<THisMedicineType> input = Mapper.Map<List<THisMedicineType>>(listData);

// Bước 2: Gán audit fields và tạo array
THisMedicineType[] medicineTypeArray = new THisMedicineType[input.Count];
for (int i = 0; i < input.Count; i++)
{
    medicineTypeArray[i] = input[i];
    medicineTypeArray[i].CREATOR   = ResourceTokenManager.GetLoginName();
    medicineTypeArray[i].MODIFIER  = ResourceTokenManager.GetLoginName();
    medicineTypeArray[i].APP_CREATOR  = Constant.APPLICATION_CODE;
    medicineTypeArray[i].APP_MODIFIER = Constant.APPLICATION_CODE;
}

// Bước 3: Đóng gói vào wrapper TMedicineType
TMedicineType tMedicineType = new TMedicineType();
tMedicineType.MedicineTypeArray = medicineTypeArray;

// Bước 4: Tạo Oracle parameter và gọi stored procedure
OracleParameter param1 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TMedicineType>(
    "P_MEDICINE_TYPE",
    "HIS_RS.T_MEDICINE_TYPE",
    tMedicineType,
    ParameterDirection.InputOutput);

DAOWorker.SqlDAO.ExecuteStoredUnmanaged(
    OutputHandler, ref resultHolder,
    "PKG_INSERT_MEDICINE_TYPE.PRO_EXECUTE",
    param1, param2, param3);

// Bước 5: Lấy kết quả và map ngược về EF Model
Mapper.CreateMap<THisMedicineType, HIS_MEDICINE_TYPE>();
MedicineTypeResultHolder rs = (MedicineTypeResultHolder)resultHolder;
listData = rs.Data != null
    ? Mapper.Map<List<HIS_MEDICINE_TYPE>>(rs.Data.ToList())
    : null;
```

---

## 7. Lưu ý kỹ thuật

### ODP.NET Unmanaged
Class này dùng `Oracle.DataAccess` (ODP.NET **Unmanaged**), **không phải** `Oracle.ManagedDataAccess`. Hai thư viện này không hoán đổi được cho nhau.

### Thứ tự attribute
Mỗi property phải có `[OracleObjectMappingAttribute("TEN_COLUMN")]` với tên column chính xác khớp với định nghĩa type trong Oracle. Sai tên sẽ gây lỗi runtime khi gọi stored procedure.

### Factory class bắt buộc
Oracle driver cần `THisMedicineTypeFactory` (implement `IOracleCustomTypeFactory`) để biết cách tạo instance khi nhận dữ liệu từ DB. Nếu thiếu factory, Oracle sẽ throw exception khi deserialize.

### Null handling
Oracle UDT dùng mô hình null riêng (khác `null` của C#). Luôn dùng `THisMedicineType.Null` thay vì `null` khi cần truyền giá trị null vào Oracle.

### Kiểu `short?` cho boolean
Oracle không có kiểu `boolean`. Các cờ trạng thái (`IS_*`) dùng `NUMBER(1)` trong Oracle, ánh xạ thành `Nullable<short>` trong C#. Quy ước: `1` = true, `0` = false.
