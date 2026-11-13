# Plan: Tự động kê tiêu hao khi PACS trả kết quả

## 1. Tổng quan

### Mục tiêu
Khi hệ thống PACS trả kết quả và y lệnh được auto-finish, hệ thống tự động kê tiêu hao (vật tư/thuốc) theo cấu hình của phòng thực hiện, giảm thao tác thủ công cho KTV.

### Phạm vi
- **Scope**: Chỉ thêm logic auto-consumption vào flow `PacsServiceReqUpdateResult` (nhánh auto-finish).
- **Không thay đổi**: Luồng PACS hiện có (validate, update result, finish service request). Consumption là bước bổ sung, chạy sau khi PACS result đã lưu thành công.
- **Reuse**: `ExpendPresCreateByConfig` đã có sẵn — không viết logic kê tiêu hao mới.

### Nguyên tắc thiết kế

| Nguyên tắc | Lý do |
|---|---|
| Consumption wrap trong try-catch riêng | Lỗi kê tiêu hao **KHÔNG** rollback PACS result. PACS là nghiệp vụ chính, consumption là bước phụ. |
| Dùng `CommonParam` riêng (`expendParam`) | Tránh lẫn message/bug code của consumption vào response PACS. |
| Reuse `ExpendPresCreateByConfig` | Không duplicate logic. Mọi business rule của consumption (cấu hình HIS_SERVICE_METY/MATY, sinh HIS_EXP_MEST...) đều đi qua class này. |
| Backward compatible | Phòng không cấu hình `DEFAULT_EXPEND_MEDI_STOCK_ID` → skip, luồng cũ không thay đổi. |

---

## 2. Hiện trạng — Luồng PACS trả kết quả

### File liên quan
- **File chính**: [PacsServiceReqUpdateResult.cs](../MOS.MANAGER/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs)
- **Block auto-finish**: dòng **224-281** — khi toàn bộ `HIS_SERE_SERV` của service request đều có `HIS_SERE_SERV_EXT` tương ứng (đã có kết quả), tự động chuyển service request về trạng thái hoàn thành (`HT`).
- **Call `FinishWithTime`**: dòng **276-280** — bước cuối cùng của block auto-finish.

### Luồng cũ (summary)
```
PACS trả KQ
  ├─ Validate request
  ├─ Update HIS_SERE_SERV_EXT (kết quả)
  ├─ Nếu tất cả HIS_SERE_SERV đều có ext → auto-finish
  │    ├─ Update SERVICE_REQ_STT_ID = HT
  │    ├─ Gán MACHINE_ID (nếu có)
  │    └─ FinishWithTime(serviceReq) ← (sau line 280)
  │                                       ↑ HIỆN TẠI DỪNG TẠI ĐÂY
  └─ Response
```

### Vấn đề hiện tại
- KTV phải vào màn hình khác để kê tiêu hao thủ công, chọn kho → tốn thao tác.
- Cấu hình kho mặc định của phòng (`V_HIS_EXECUTE_ROOM.DEFAULT_EXPEND_MEDI_STOCK_ID`) đã có nhưng **chưa được tận dụng** ở flow PACS.

---

## 3. Luồng mới — Sau khi áp dụng

```
PACS trả KQ
  ├─ Validate request
  ├─ Update HIS_SERE_SERV_EXT
  ├─ Nếu tất cả HIS_SERE_SERV đều có ext → auto-finish
  │    ├─ Update SERVICE_REQ_STT_ID = HT
  │    ├─ Gán MACHINE_ID (nếu có)
  │    ├─ FinishWithTime(serviceReq)
  │    └─ ★ ProcessAutoExpendPres(serviceReq) ← MỚI THÊM
  │         ├─ Lookup executeRoom từ HisExecuteRoomCFG.DATA
  │         ├─ Nếu không có DEFAULT_EXPEND_MEDI_STOCK_ID → return (bỏ qua)
  │         └─ Gọi ExpendPresCreateByConfig.Run()
  │              ├─ Thành công → log Info
  │              └─ Thất bại → log Warn (KHÔNG throw, KHÔNG rollback)
  └─ Response (PACS result luôn được lưu)
```

### So sánh

| Khía cạnh | Luồng PACS cũ | Luồng PACS mới |
|---|---|---|
| PACS trả KQ | Auto-finish → XONG | Auto-finish → Kiểm tra cấu hình → Kê tiêu hao (nếu có) |
| Kho tiêu hao | KTV chọn thủ công | Lấy từ `DEFAULT_EXPEND_MEDI_STOCK_ID` của phòng |
| Khi thất bại | N/A | Log warning, PACS result vẫn lưu |
| Backward compatible | — | Phòng không cấu hình kho → luồng cũ không đổi |

---

## 4. Chi tiết thay đổi code

### 4.1. Thêm using statements
File: [PacsServiceReqUpdateResult.cs](../MOS.MANAGER/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs) (đầu file)

```csharp
using MOS.MANAGER.HisServiceReq.Prescription.Subclinical.CreateByConfig;
using MOS.SDO;
```

> Ghi chú: `MOS.MANAGER.Config` đã có sẵn → `HisExecuteRoomCFG` dùng được luôn. `Inventec.Core` đã có sẵn → `CommonParam` dùng được luôn.

### 4.2. Thêm call ProcessAutoExpendPres sau FinishWithTime
Vị trí chèn: **ngay sau** đóng ngoặc `}` của block `if (!hisServiceReqUpdateFinish.FinishWithTime(...))` (line 280), nhưng vẫn nằm **bên trong** block `if (IsNotNullOrEmpty(allSS) && ...)` (line 224).

```csharp
// ========== TỰ ĐỘNG KÊ TIÊU HAO KHI PACS TRẢ KẾT QUẢ ==========
// Sau khi auto-finish thành công, kiểm tra và kê tiêu hao nếu có cấu hình
// Consumption failure KHÔNG rollback PACS result
try
{
    this.ProcessAutoExpendPres(serviceReq);
}
catch (Exception exExpend)
{
    Inventec.Common.Logging.LogSystem.Error(
        "Auto expend pres failed but PACS result saved. ServiceReqId: " + serviceReq.ID);
    Inventec.Common.Logging.LogSystem.Error(exExpend);
}
// ========== KẾT THÚC TỰ ĐỘNG KÊ TIÊU HAO ==========
```

### 4.3. Thêm method private `ProcessAutoExpendPres`
Đặt trong class `PacsServiceReqUpdateResult` (cùng file).

```csharp
/// <summary>
/// Tự động kê tiêu hao sau khi PACS auto-finish.
/// Chỉ kê khi phòng có cấu hình kho tiêu hao mặc định (DEFAULT_EXPEND_MEDI_STOCK_ID)
/// và dịch vụ có cấu hình tiêu hao (HIS_SERVICE_METY / HIS_SERVICE_MATY).
/// Thất bại chỉ log warning, không ảnh hưởng kết quả PACS.
/// </summary>
private void ProcessAutoExpendPres(HIS_SERVICE_REQ serviceReq)
{
    try
    {
        // 1. Lookup execute room config từ cache
        // SERVICE_REQ.EXECUTE_ROOM_ID chính là HIS_ROOM.ID
        var executeRoom = HisExecuteRoomCFG.DATA != null
            ? HisExecuteRoomCFG.DATA.FirstOrDefault(
                o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID)
            : null;

        // 2. Kiểm tra phòng có cấu hình kho tiêu hao mặc định không
        if (executeRoom == null || !executeRoom.DEFAULT_EXPEND_MEDI_STOCK_ID.HasValue)
        {
            return; // Không cấu hình → bỏ qua, không log (đây là trường hợp bình thường)
        }

        long mediStockId = executeRoom.DEFAULT_EXPEND_MEDI_STOCK_ID.Value;
        long requestRoomId = serviceReq.EXECUTE_ROOM_ID;

        // 3. Tạo SDO và gọi logic kê tiêu hao
        ExpendPresSDO expendData = new ExpendPresSDO();
        expendData.RequestRoomId = requestRoomId;
        expendData.MediStockId = mediStockId;
        expendData.ServiceReqId = serviceReq.ID;
        // SereServId = null → kê cho tất cả dịch vụ trong y lệnh

        SubclinicalPresResultSDO resultData = null;
        CommonParam expendParam = new CommonParam();
        bool success = new ExpendPresCreateByConfig(expendParam).Run(
            expendData, ref resultData);

        if (!success)
        {
            Inventec.Common.Logging.LogSystem.Warn(
                "Auto expend pres returned false. ServiceReqId: " + serviceReq.ID
                + ". Messages: " + expendParam.GetMessage());
        }
        else
        {
            Inventec.Common.Logging.LogSystem.Info(
                "Auto expend pres succeeded. ServiceReqId: " + serviceReq.ID);
        }
    }
    catch (Exception ex)
    {
        Inventec.Common.Logging.LogSystem.Error(ex);
    }
}
```

---

## 5. Matrix verification (các thành phần đã có sẵn)

| Thành phần | File | Trạng thái |
|---|---|---|
| `PacsServiceReqUpdateResult` | [MOS.MANAGER/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs](../MOS.MANAGER/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs) | Block auto-finish: line 224-281; FinishWithTime: line 276-280 |
| `ExpendPresCreateByConfig` | MOS.MANAGER/HisServiceReq/Prescription/Subclinical/CreateByConfig/ExpendPresCreateByConfig.cs | Ctor `(CommonParam)`, method `Run(ExpendPresSDO, ref SubclinicalPresResultSDO)` |
| `ExpendPresSDO` | MOS.SDO/ExpendPresSDO.cs | Có `RequestRoomId`, `MediStockId`, `ServiceReqId`, `SereServId` |
| `SubclinicalPresResultSDO` | MOS.SDO/SubclinicalPresResultSDO.cs | Dùng làm output (không đọc trong plan này) |
| `HisExecuteRoomCFG.DATA` | MOS.MANAGER/Config/CFG/HisExecuteRoomCFG.cs | `List<V_HIS_EXECUTE_ROOM>` có `ROOM_ID`, `DEFAULT_EXPEND_MEDI_STOCK_ID` |
| `HIS_SERVICE_REQ.EXECUTE_ROOM_ID` | MOS.EFMODEL/DataModels/HIS_SERVICE_REQ.cs | `public long EXECUTE_ROOM_ID` (line 64) |
| `CommonParam.GetMessage()` | Inventec.Core/CommonParam.cs | Có (line 55-84) |
| `LogSystem.Info/Warn/Error` | Inventec.Common.Logging | Có đầy đủ |

---

## 6. Điều kiện kích hoạt (khi nào code mới chạy)

Code mới **chỉ chạy** khi tất cả điều kiện sau đồng thời thỏa mãn:

1. PACS trả kết quả qua endpoint `PacsUpdateResult`.
2. Branch auto-finish được kích hoạt: `allSS.All(ss => extSereServIds.Contains(ss.ID))` (tất cả HIS_SERE_SERV đều đã có ext).
3. `FinishWithTime` đã được gọi (không phụ thuộc thành công hay thất bại của FinishWithTime — code mới đứng sau nhánh này).
4. Phòng thực hiện (`EXECUTE_ROOM_ID`) có cấu hình `DEFAULT_EXPEND_MEDI_STOCK_ID`.
5. Dịch vụ có cấu hình tiêu hao (HIS_SERVICE_METY / HIS_SERVICE_MATY) — được kiểm tra bên trong `ExpendPresCreateByConfig`.

Nếu (4) hoặc (5) không thỏa → method return êm, không log lỗi.

---

## 7. Kế hoạch test

### 7.1. Unit/Integration test matrix

| # | Kịch bản | Kỳ vọng |
|---|---|---|
| 1 | PACS trả KQ, phòng **CÓ** `DEFAULT_EXPEND_MEDI_STOCK_ID`, DV có cấu hình tiêu hao | PACS finish + HIS_EXP_MEST được tạo + log Info |
| 2 | PACS trả KQ, phòng **KHÔNG** có `DEFAULT_EXPEND_MEDI_STOCK_ID` | PACS finish + KHÔNG tạo HIS_EXP_MEST + không log warn |
| 3 | PACS trả KQ, phòng có kho nhưng DV **KHÔNG** có cấu hình tiêu hao | PACS finish + KHÔNG tạo HIS_EXP_MEST + log Warn (từ `ExpendPresCreateByConfig`) |
| 4 | PACS trả KQ, phòng có kho, nhưng kho hết hàng / thiếu thuốc | PACS finish + log Warn + **PACS result vẫn được lưu** |
| 5 | PACS trả KQ, `ExpendPresCreateByConfig` throw Exception | PACS finish + log Error + **PACS result vẫn được lưu** |
| 6 | PACS trả KQ nhưng không vào branch auto-finish (còn SS chưa có ext) | Không gọi `ProcessAutoExpendPres` (luồng cũ hoàn toàn không đổi) |
| 7 | `HisExecuteRoomCFG.DATA == null` | Không throw NullReferenceException, method return êm |
| 8 | `EXECUTE_ROOM_ID` không có trong cache | Không throw, return êm |

### 7.2. Test thủ công trên môi trường UAT
- Chuẩn bị 1 phòng PACS có `DEFAULT_EXPEND_MEDI_STOCK_ID` đã set.
- Chuẩn bị 1 dịch vụ có cấu hình `HIS_SERVICE_METY` / `HIS_SERVICE_MATY`.
- Tạo y lệnh → gửi PACS → PACS trả kết quả.
- **Verify**: Bảng `HIS_EXP_MEST`, `HIS_EXP_MEST_MEDICINE`, `HIS_EXP_MEST_MATERIAL` có record mới.
- **Verify**: SERVICE_REQ status = HT.
- **Verify**: Log file có dòng `Auto expend pres succeeded. ServiceReqId: <id>`.

### 7.3. Regression
- Test 1 phòng **KHÔNG** set `DEFAULT_EXPEND_MEDI_STOCK_ID` → toàn bộ luồng PACS cũ phải giống hệt (không có record tiêu hao mới, không log bất thường).

---

## 8. Rủi ro & biện pháp

| Rủi ro | Mức độ | Biện pháp |
|---|---|---|
| `ExpendPresCreateByConfig.Run` throw exception không kiểm soát | Thấp | Wrap double try-catch (một ở caller, một trong `ProcessAutoExpendPres`) — PACS result không bị rollback |
| Cache `HisExecuteRoomCFG.DATA` bị null khi app vừa khởi động | Thấp | Check `DATA != null` trước khi gọi `FirstOrDefault` |
| Kho hết vật tư → `ExpendPresCreateByConfig` trả `false` | Trung bình | Log Warn kèm `GetMessage()` để truy vết. Không rollback PACS. Vận hành sẽ kê bù thủ công. |
| Performance: lookup cache thêm mỗi lần PACS trả KQ | Rất thấp | `HisExecuteRoomCFG.DATA` là in-memory cache — lookup O(n) với n là số phòng, không ảnh hưởng đáng kể |
| Lẫn message giữa PACS và consumption | Đã xử lý | Dùng `expendParam = new CommonParam()` riêng, không truyền `this.param` vào |
| Consumption thành công nhưng PACS result fail sau đó | Không áp dụng | Code mới đứng **SAU** `FinishWithTime` → PACS đã commit trước |

---

## 9. Checklist triển khai

- [ ] Thêm 2 `using` vào [PacsServiceReqUpdateResult.cs](../MOS.MANAGER/HisServiceReq/Pacs/PacsUpdateResult/PacsServiceReqUpdateResult.cs)
- [ ] Thêm block `try { ProcessAutoExpendPres(serviceReq); } catch { ... }` sau line 280 (trước dấu `}` đóng block auto-finish)
- [ ] Thêm private method `ProcessAutoExpendPres` vào class
- [ ] Build `MOS.MANAGER` không lỗi
- [ ] Chạy 8 kịch bản trong matrix (mục 7.1)
- [ ] Test thủ công UAT (mục 7.2)
- [ ] Test regression phòng không cấu hình kho (mục 7.3)
- [ ] Review log message: kiểm tra format đúng, có `ServiceReqId` để truy vết
- [ ] Cập nhật tài liệu vận hành: hướng dẫn admin cấu hình `DEFAULT_EXPEND_MEDI_STOCK_ID` cho phòng PACS

---

## 10. Backward compatibility

- **Phòng đã có `DEFAULT_EXPEND_MEDI_STOCK_ID`**: Hành vi mới — tự động kê tiêu hao.
- **Phòng chưa cấu hình**: Hành vi cũ giữ nguyên — không kê tự động, KTV vẫn kê thủ công như trước.
- **Rollout**: Deploy code trước, sau đó admin dần cấu hình kho cho từng phòng PACS. Không cần feature flag.
