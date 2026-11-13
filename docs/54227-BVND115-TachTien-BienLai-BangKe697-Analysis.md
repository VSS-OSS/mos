# Việc 54227 – BVND 115: Option tách tiền vào hóa đơn / biên lai (đáp ứng bảng kê 697)

Tài liệu gồm 2 phần:
- **Phần A** – Phân tích luồng thanh toán hai sổ (BillTwoBook) hiện tại trong MOS.
- **Phần B** – Phân tích nghiệp vụ mong muốn của Phòng TCKT BVND 115, đối chiếu hiện trạng, chỉ ra khoảng trống (gap) và đề xuất thiết kế.

---

# PHẦN A – LUỒNG THANH TOÁN HAI SỔ HIỆN TẠI

## A.1. Điểm vào (entry point)

| API | Controller | Manager | Xử lý |
|---|---|---|---|
| `POST api/HisTransaction/CheckBillTwoBook` | `MOS.API/Controllers/HisTransactionControllerCheck.cs:100` | `HisTransactionManager.CheckBillTwoBook` (`HisTransactionManagerCheck.cs:132`) | Chỉ chạy `HisTransactionBillTwoBookCheck.Run(..., isGenNumOrder = **false**)` |
| `POST api/HisTransaction/CreateBillTwoBook` | `MOS.API/Controllers/HisTransactionController.cs:335` | `HisTransactionManager.CreateBillTwoBook` (`HisTransactionManager.cs:550`) | `HisTransactionBillTwoBookCreate.Run(...)`, bên trong gọi lại checker với `isGenNumOrder = **true**` |

Ý nghĩa `isGenNumOrder`: với sổ cấu hình `IS_NOT_GEN_TRANSACTION_ORDER = 1` + tích hợp PMS, số hóa đơn được **xin từ hệ thống cũ** (`OldSystem.HMS.InvoiceConsumer`). API Check phải **bỏ qua** bước xin số để không mất số hóa đơn (nếu không sẽ cấp 2 lần: 1 lần ở Check, 1 lần ở Create).

## A.2. Dữ liệu đầu vào – `HisTransactionBillTwoBookSDO`

```
RecieptTransaction        HIS_TRANSACTION   – giao dịch sổ BIÊN LAI (PTBL)
InvoiceTransaction        HIS_TRANSACTION   – giao dịch sổ HÓA ĐƠN  (PTHĐ)
RecieptSereServBills      List<HIS_SERE_SERV_BILL> – chi tiết dịch vụ thu trên sổ biên lai
InvoiceSereServBills      List<HIS_SERE_SERV_BILL> – chi tiết dịch vụ thu trên sổ hóa đơn
RecieptPayAmount          decimal  – tiền thực thu sổ biên lai (sau kết chuyển tạm ứng)
InvoicePayAmount          decimal  – tiền thực thu sổ hóa đơn
RequestRoomId / TreatmentId
IsAutoRepay / RepayAccountBookId / RepayNumOrder – hoàn ứng tự động
Reciept|InvoiceHisTransactionDiscounts – miễn giảm chi tiết
PayformDetails            – nhiều hình thức thanh toán (khi bật MULTI_PAYFORM)
```

Một lần gọi có thể chỉ có **1 trong 2** giao dịch (chỉ biên lai, hoặc chỉ hóa đơn), hoặc **cả 2**.

## A.3. Tầng kiểm tra – `HisTransactionBillTwoBookCheck.Run`

Thứ tự kiểm tra (fail‑fast bằng `valid = valid && ...`):

1. Phải có ít nhất 1 trong `RecieptTransaction` / `InvoiceTransaction`.
2. `HasWorkPlaceInfo(RequestRoomId)` + `IsCashierRoom(workPlace)` – phải là phòng thu ngân.
3. `VerifyId(TreatmentId)` + `IsNotCreatingTransaction(treatment)` – chống thanh toán đồng thời (cờ `HIS_TREATMENT.IS_CREATING_TRANSACTION`).
4. **Cho từng sổ** (biên lai, rồi hóa đơn):
   - Bắt buộc có danh sách `SereServBills`.
   - `IsValidAmount`: `TRANSFER_AMOUNT ≤ AMOUNT`; `SWIPE_AMOUNT ≤ AMOUNT`; `EXEMPTION + Σ quỹ chi trả ≤ AMOUNT`; **`Σ SereServBill.PRICE == Transaction.AMOUNT`**.
   - `IsUnlockAccountBook(ACCOUNT_BOOK_ID)` – sổ chưa khóa.
   - `HasNotFinancePeriod` – chưa chốt kỳ tài chính.
   - `IsValidSereServ` – mọi `SERE_SERV_ID` gửi lên phải thuộc đúng hồ sơ điều trị.
   - `IsValidOutTime` – nếu `HIS_TREATMENT_TYPE.TRANS_TIME_OUT_TIME_OPTION = 2` thì `TRANSACTION_TIME ≥ OUT_TIME`.
   - `IsGetNumOrderFromOldSystem` + `IsValidNumberOrder` – cấp/kiểm tra số biên lai, số hóa đơn.
   - `VerifyTransactionReason` – lý do giao dịch (nếu gửi) phải tồn tại và đang hoạt động.
5. `CheckMustFinishTreatmentForBill` – theo cấu hình bắt buộc kết thúc điều trị trước khi thanh toán (BHYT / tất cả).
6. `IsValidSereServBill` (gộp cả 2 sổ):
   - Chặn dịch vụ **đã chốt nợ** (`HIS_SERE_SERV_DEBT` chưa hủy).
   - So tổng chứng từ (chứng từ cũ chưa hủy + chứng từ mới) với `VIR_TOTAL_PATIENT_PRICE`:
     - **Vượt quá** ⇒ luôn chặn.
     - **Còn thiếu** ⇒ chặn nếu tắt `ALLOW_COLLECT_SHORTFALL`; cho qua nếu bật (nghiệp vụ thu bổ sung nhiều lần trên 1 sổ).
7. Vật tư phải có thông tin hóa đơn nhập (`IsHasDocumentInfo`).

Bổ sung tại `Create.Run` (ngoài checker): `IsValidCardTransaction` (bắt buộc `TIG_TRANSACTION_CODE` khi hình thức = Thẻ), `IsValidCarerCardBorrow`, `IsValidTransactionDiscountAmount` (Σ`DISCOUNT` ≤ `EXEMPTION`, áp dụng riêng từng sổ), `IsValidPayformDetails` (Σ`TotalAmount` ≥ tiền phải thu; mọi `PayFormId` hợp lệ).

## A.4. Tầng thực thi – `HisTransactionBillTwoBookCreate.Run`

```
1.  SetServerTime / SetSessionCode          (1 SESSION_CODE cho cả 2 giao dịch → cặp chứng từ)
2.  Check (A.3) + các check bổ sung
3.  Nếu bật MULTI_PAYFORM: PAY_FORM_ID chính = hình thức đầu tiên trong PayformDetails
4.  ProcessTreatment(isCreate = true)       → IS_CREATING_TRANSACTION = 1  (khóa hồ sơ)
5.  ProcessTransaction                      → gán TRANSACTION_TYPE_ID = TT, BILL_TYPE_ID theo sổ,
                                              TDL_BILL_FUND_AMOUNT, SERE_SERV_AMOUNT, SALE_TYPE_ID = null
    5.1 CalcTransferAmount                  → tính KC_AMOUNT (kết chuyển tạm ứng) + đối chiếu tiền thu
    5.2 ProcessCalcPriceByAccountBook       → TÁCH TIỀN 2 SỔ + đối chiếu AMOUNT client/server
    5.3 ProcessTransactionInfo              → JSON TRANSACTION_INFO (dùng để in chứng từ)
    5.4 Sinh INVOICE_LOOKUP_CODE nếu sổ biên lai dùng HĐĐT Mobifone (EINVOICE_TYPE_ID = 5)
    5.5 hisTransactionCreate.CreateList     → INSERT HIS_TRANSACTION (cả 2 sổ trong 1 lần)
6.  ProcessPayformDetails                   → HIS_TRANSACTION_PAYFORM (gắn giao dịch chính: ưu tiên biên lai)
7.  ProcessTransactionDiscounts             → HIS_TRANSACTION_DISCOUNT (ID > 0 → update, ID ≤ 0 → create)
8.  ProcessSereServBill                     → gán BILL_ID / TDL_BILL_TYPE_ID / TDL_* rồi INSERT
9.  ProcessPatient                          → cập nhật MST / số TK / tổ chức của bệnh nhân
10. ProcessTreatment(isCreate = false)      → IS_CREATING_TRANSACTION = NULL (mở khóa)
11. ProcessAuto                             → hoàn ứng tự động + tự động duyệt khóa viện phí
12. PassResult + HisTransactionLog          → trả V_HIS_TRANSACTION + ghi event log
```

Lỗi bất kỳ ⇒ `catch` ⇒ `Rollback()`: truncate theo thứ tự nghịch (hoàn ứng → sere_serv_bill → transaction → discount → payform) + `RollbackTreatment()` xóa cờ `IS_CREATING_TRANSACTION`. **Không có transaction DB thật** – rollback là xóa tay, nên thứ tự và tính đầy đủ của `Rollback()` là điểm nhạy cảm khi bổ sung bước mới.

## A.5. Kết chuyển tạm ứng – `CalcTransferAmount`

```
recieptMustPaid = Reciept.AMOUNT - (TDL_BILL_FUND_AMOUNT + EXEMPTION)
invoiceMustPaid = Invoice.AMOUNT - (TDL_BILL_FUND_AMOUNT + EXEMPTION)
mustPaid        = recieptMustPaid + invoiceMustPaid
payAmount       = RecieptPayAmount + InvoicePayAmount     (client gửi lên)

Nếu payAmount != mustPaid  ⇒ có kết chuyển:
    availableAmount = Hiện dư (GetAvailableAmount từ V_HIS_TREATMENT_FEE_1)
    ≤ 0          → KC = 0,               cần thu = mustPaid
    ≥ mustPaid   → KC = mustPaid,        cần thu = 0
    ngược lại    → KC = availableAmount, cần thu = mustPaid - availableAmount
    |cần thu(server) - payAmount(client)| > Constant.PRICE_DIFFERENCE ⇒ THROW
    Phân bổ KC_AMOUNT: ưu tiên hết sổ BIÊN LAI, dư mới sang sổ HÓA ĐƠN
```

## A.6. Quy tắc tách tiền 2 sổ – `ProcessCalcPriceByAccountBook`

Chạy **từng `HIS_SERE_SERV`**:

1. Chọn bộ tính theo cấu hình `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION` (config 509) qua `BillCalculatorFactory.Create`:

   | OPTION | Enum | Calculator | Hàm lõi |
   |---|---|---|---|
   | 1 | `CTO_TW` | `CtoTWCalculator` | `BillTwoBookPriceProcessor.CtoTWCalcualator` |
   | 2 | `HCM_115` | `Hcm115Calculator` | `BillTwoBookPriceProcessor.Hcm115Calculator` |
   | 3 | `QBH_CUBA` | `QbhCubaCalculator` | `BillTwoBookPriceProcessor.QbhCubaCalcualator` |
   | 4 | `NTP` | `NtpCalculator` | tính trực tiếp trong calculator |

   Ngoài 4 giá trị này ⇒ throw `"Khong lay duoc cau hinh thanh toan hai so"`.

2. Trừ phần **đã thu trên từng sổ** (`existsSereServBill` lọc theo `TDL_BILL_TYPE_ID`):
   - Bật `ALLOW_COLLECT_SHORTFALL`: `cầnThu = tiềnCủaSổ - đãThuTrênSổ` (âm → 0).
   - Tắt: đã có chứng từ trên sổ nào thì bỏ qua **toàn bộ** tiền của sổ đó.
3. Nếu bật `COPAY_AFTER_TREATMENT_FINISH` và hồ sơ **chưa** kết thúc: trừ phần **đồng chi trả BHYT** (`GetCopayAmount`) ra khỏi số cần thu – ưu tiên trừ ở sổ biên lai, còn lại trừ sang sổ hóa đơn.
4. Đối chiếu tổng từng sổ với `AMOUNT` client gửi lên, lệch > `Constant.PRICE_DIFFERENCE` ⇒ throw (`"So tien Thanh toan bien lai cua HIS ... khong giong voi MOS"`).
5. Gom `dicPriceByType[TDL_SERVICE_TYPE_ID] = {BH, VP, DV}` → `ProcessTransactionInfo` đẩy vào `TRANSACTION_INFO` dạng `AMOUNT_<SERVICE_TYPE_CODE>_BH / _VP / _DV`, kèm `TOTAL_DEPOSIT_AMOUNT`, `MUST_PAY_AMOUNT`, `RECIEPT_AMOUNT`, `INVOICE_AMOUNT`, khoa (`DEPARTMENT_CODE/NAME`).

### Công thức OPTION = 2 (HCM_115) đang chạy tại BVND 115

Ký hiệu: `BN = VIR_TOTAL_PATIENT_PRICE` (tiền BN phải trả), `DCT = VIR_TOTAL_PATIENT_PRICE_BHYT` (đồng chi trả trong phạm vi BHYT), `GiáChính = AMOUNT × LIMIT_PRICE × (1 + VAT_RATIO)` (thành tiền theo **giá của đối tượng thanh toán chính** – khi có đối tượng phụ thu thì `LIMIT_PRICE` = giá đối tượng chính, xem `HisSereServSetPrice.cs:274-288`), `DTPT = PRIMARY_PATIENT_TYPE_ID` (đối tượng phụ thu), `KhôngXuấtHĐDV` = các `HIS_PATIENT_TYPE` có `IS_NOT_SERVICE_BILL = 1`.

| Trường hợp | Biên lai (PTBL) | Hóa đơn (PTHĐ) |
|---|---|---|
| ĐTTT ∈ {BHYT, Thu phí} **và không có** DTPT | `BN` | 0 |
| ĐTTT ∈ KhôngXuấtHĐDV **và không có** DTPT | `BN` | 0 |
| ĐTTT ∉ {BHYT, Thu phí, KhôngXuấtHĐDV} (dịch vụ / VIP / yêu cầu) | 0 | `BN` |
| ĐTTT = Thu phí (hoặc KhôngXuấtHĐDV) **và có** DTPT | `min(BN, GiáChính)` | `max(0, BN − GiáChính)` |
| ĐTTT = BHYT **và có** DTPT | `min(BN, DCT)` | `max(0, BN − DCT)` |

Lưu ý: `Hcm115Calculator` **không** dùng `RecieptSSBill` – tại `HisTransactionBillTwoBookCreate.cs:385-389` luồng chủ động truyền `RecieptSSBill = null` cho HCM_115 và QBH_CUBA, nên **`HIS_SERE_SERV_BILL.PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE` không được ghi** (chỉ CTO_TW và NTP ghi 2 cột này). `HisSereServBillUtil.SetTdl` cũng không set 2 cột này.

## A.7. Nghiệp vụ tự động – `ProcessAuto`

- **Hoàn ứng tự động**: khi `IsAutoRepay` + hồ sơ `IS_PAUSE = 1` + `GetUnpaid(...) < 0` ⇒ tạo giao dịch `HU` với `AMOUNT = |unpaid|` trên `RepayAccountBookId` (kế thừa thu ngân / giờ / hình thức từ giao dịch vừa tạo).
- **Tự động duyệt khóa viện phí**: khi `AUTO_LOCK_AFTER_BILL` + hồ sơ đã kết thúc + chưa duyệt khóa + (`unpaid ≤ PRICE_DIFFERENCE` hoặc vừa hoàn ứng) ⇒ `HisTreatmentLock.Run` (giờ khóa lấy `OUT_TIME` nếu bật `IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO`).

## A.8. Cấu hình liên quan

| Cấu hình | Ý nghĩa |
|---|---|
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION` (**509**) | Chọn quy tắc tách tiền theo mô hình bệnh viện (1..4) |
| `HIS.Desktop.TransactionBillSelect` = 2 | Bệnh viện đang ở chế độ thanh toán hai sổ |
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.COPAY_AFTER_TREATMENT_FINISH` | Chỉ thu đồng chi trả BHYT khi hồ sơ đã kết thúc |
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.ALLOW_COLLECT_SHORTFALL` | Cho thu bổ sung phần còn thiếu (nhiều lần trên 1 sổ) |
| `MOS.HIS_TRANSACTION.MULTI_PAYFORM` | Cho nhiều hình thức thanh toán trên 1 giao dịch |
| `MOS.HIS_BILL.BHYT.MUST_FINISH_TREATMENT_BEFORE_BILLING` | Bắt buộc kết thúc điều trị trước khi thanh toán |

**Ràng buộc cứng:** giá trị các cấu hình tách tiền phải **giống hệt** phía frontend, vì màn thanh toán tự tính `AMOUNT` từng sổ và server đối chiếu lại; lệch cấu hình ⇒ giao dịch bị từ chối ở bước A.6.4.

---

# PHẦN B – PHÂN TÍCH NGHIỆP VỤ MONG MUỐN (VIỆC 54227)

## B.1. Diễn giải yêu cầu sang mô hình dữ liệu HIS

| Từ ngữ trong đề xuất TCKT | Ánh xạ trong HIS |
|---|---|
| PTBL – phiếu thu biên lai (2K26TBL) | Sổ `HIS_ACCOUNT_BOOK` có `BILL_TYPE_ID ≠ INVOICE` → `RecieptTransaction` |
| PTHĐ – phiếu thu hóa đơn (2K26TDV) | Sổ có `BILL_TYPE_ID = HisAccountBookCFG.BILL_TYPE_ID__INVOICE` → `InvoiceTransaction` |
| PTT – phiếu thu tiền (2K26TNT), nhà thuốc | **Sổ thứ 3** – hiện do luồng bán thuốc (`BillSaleExpMest`) dùng sổ riêng, **không** thuộc màn thanh toán 2 sổ |
| Giá BHYT / giá NQ 399, NQ 11 | Giá của đối tượng thanh toán BHYT / Thu phí trong `HIS_SERVICE_PATY`; khi có phụ thu thì lưu ở `HIS_SERE_SERV.LIMIT_PRICE` (+ `ORIGINAL_PRICE`) |
| Giá dịch vụ / VIP / yêu cầu (cao hơn giá NQ) | Giá của **đối tượng phụ thu** `PRIMARY_PATIENT_TYPE_ID`, lưu ở `PRICE` / `PRIMARY_PRICE` |
| Phần đồng chi trả theo giá BHYT | `VIR_TOTAL_PATIENT_PRICE_BHYT` (đã bao gồm phần vượt trần BHYT – xem `HisTransactionUtil.cs:341-403`) |
| Phần chênh lệch (giá DV − giá BHYT/thu phí) | `VIR_TOTAL_PATIENT_PRICE − VIR_TOTAL_PATIENT_PRICE_BHYT` hoặc `− LIMIT_PRICE × AMOUNT × (1+VAT)` |
| "Trường hợp không thu chênh lệch" | Cờ **`HIS_SERE_SERV.IS_NO_HEIN_DIFFERENCE`** – khi bật, lúc chỉ định đã set `PRICE = HEIN_LIMIT_PRICE` (`HisSereServPriceUtil.cs:100-104`) ⇒ **không phát sinh chênh lệch** |
| "Check vào mục hóa đơn thường" | **`HIS_SERVICE.BILL_OPTION`** – đã có 3 giá trị: `1` = *Hóa đơn thường*, `2` = *Tách chênh lệch vào hóa đơn dịch vụ*, `null/khác` = *Hóa đơn dịch vụ* (xem `HisServiceLog.cs:138-141`), denormalize sang `HIS_SERE_SERV.TDL_BILL_OPTION` (`HisSereServUtil.cs:200`) |
| Quản lý giá theo ngày hiệu lực | Đã có: `HIS_SERVICE_PATY` lấy theo `instructionTime` (`GetServicePaty`) |

**Phát hiện quan trọng:** cơ chế phân loại "vào biên lai / vào hóa đơn / tách chênh lệch" theo **từng dịch vụ** đã tồn tại sẵn ở `HIS_SERVICE.BILL_OPTION` + `HIS_SERE_SERV.TDL_BILL_OPTION`, nhưng **chưa có calculator nào đọc trường này** (grep toàn bộ `MOS.LibraryBillTwoBook` và `MOS.MANAGER`: chỉ event log và util copy giá trị). Đây chính là mảnh ghép còn thiếu để đáp ứng yêu cầu 54227.

## B.2. Đối chiếu từng mục yêu cầu với hiện trạng (OPTION = 2)

| Mục | Yêu cầu | Hiện trạng HCM_115 | Kết luận |
|---|---|---|---|
| II.1 | Giá thu = giá NQ ⇒ PTBL toàn bộ (BHYT & thu phí) | Không có DTPT ⇒ toàn bộ vào biên lai | **ĐÁP ỨNG** |
| II.2 – có thu chênh, **BHYT** | PTBL = đồng chi trả; PTHĐ = giá DV − giá BHYT | ĐTTT BHYT + có DTPT ⇒ PTBL = `DCT`, PTHĐ = `BN − DCT` | **ĐÁP ỨNG** |
| II.2 – có thu chênh, **thu phí** | **PTHĐ toàn bộ** theo giá thu dịch vụ | ĐTTT thu phí + có DTPT ⇒ **tách** PTBL = giá thu phí, PTHĐ = chênh | **GAP 1** – sai bản chất |
| II.2 – không thu chênh | BHYT: PTBL đồng chi trả; thu phí: PTBL giá thu phí | `IS_NO_HEIN_DIFFERENCE` ⇒ không có chênh ⇒ toàn bộ PTBL | **ĐÁP ỨNG** (không cần sửa calculator) |
| II.3 | Phẫu thuật yêu cầu: BHYT ⇒ PTBL đồng chi trả + PTHĐ chênh; **thu phí ⇒ PTBL giá thu phí + PTHĐ chênh** | Đúng như hiện trạng | **ĐÁP ỨNG** – nhưng **xung đột với II.2** nếu không có cờ phân biệt theo dịch vụ ⇒ **GAP 1** |
| II.4 | DSA/kỹ thuật cao: PTBL = giá BHYT + gói VTTH + chênh vượt 45 tháng lương; PTHĐ = giá DV − giá thu phí | `DCT` đã gồm phần vượt trần; phần VTTH là sere_serv riêng ⇒ về công thức giống II.3 | **CẦN XÁC NHẬN** (GAP 4) |
| II.5 | Giường dịch vụ: BHYT ⇒ tách; **thu phí ⇒ PTHĐ toàn bộ** | Giống II.2 ⇒ đang tách cho cả thu phí | **GAP 1** |
| II.6 | Khu VIP: DVKT ⇒ PTHĐ theo giá VIP; thuốc/VTYT/DVKT khác ⇒ **PTBL** | ĐTTT = VIP (không thuộc BHYT/thu phí) ⇒ **mọi thứ vào PTHĐ**, kể cả thuốc/VTYT | **GAP 2** |
| II.7 | Khu yêu cầu: tương tự II.6 | Tương tự | **GAP 2** |
| II.6/7 – ghi chú | Cảnh báo khi DVKT không có giá VIP / giá yêu cầu | Thuộc màn **chỉ định** (`GetServicePaty` throw khi thiếu chính sách giá) | Ngoài phạm vi thanh toán |
| II.8 | Dinh dưỡng ⇒ PTHĐ theo giá dịch vụ | Chỉ đúng nếu ĐTTT là đối tượng dịch vụ; nếu BN thu phí/BHYT ⇒ hiện đang vào PTBL | **GAP 3** – cần cờ theo dịch vụ (`BILL_OPTION = 0`) |
| II.9 | Vận chuyển ⇒ PTBL | Nếu ĐTTT thu phí/BHYT ⇒ đúng | **ĐÁP ỨNG** (đặt `BILL_OPTION = 1` để chắc chắn) |
| II.10 | Nhà thuốc ⇒ **PTT** | Luồng bán thuốc riêng, sổ do thu ngân chọn | **ĐÃ CHỐT (bản 12/08/2026)**: PTT dùng **cùng sổ hóa đơn dịch vụ** ⇒ chỉ cần 2 sổ, GAP 5 đóng. Thuốc/VTYT kinh doanh nếu xuất hiện trên màn 2 sổ thì cấu hình `BILL_OPTION = 0` |
| II.11 | Thuốc/VTYT/máu không kinh doanh ⇒ PTBL; trường hợp giá thu phí > giá BHYT mà BV muốn xuất PTBL ⇒ tích "hóa đơn thường" | `BILL_OPTION = 1` đã có trong danh mục nhưng **calculator không đọc** | **GAP 2 + GAP 3** |
| II.12 | Quản lý giá theo ngày hiệu lực | `HIS_SERVICE_PATY` theo `instructionTime` | **ĐÁP ỨNG** |
| Bảng kê **697** | Cần tách rõ trên từng dòng: phần đồng chi trả BHYT vs phần tự trả/chênh lệch | HCM_115 truyền `RecieptSSBill = null` ⇒ **không ghi** `PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE` | **GAP 6** |

### Tổng hợp 6 khoảng trống

| # | Gap | Bản chất |
|---|---|---|
| 1 | Với **đối tượng thu phí có phụ thu**, yêu cầu lúc thì "PTHĐ toàn bộ" (II.2, II.5), lúc thì "tách PTBL + PTHĐ" (II.3, II.4) ⇒ phải quyết định **theo từng dịch vụ**, không thể theo đối tượng | Thiếu đầu vào `TDL_BILL_OPTION` trong công thức |
| 2 | Bệnh nhân thuộc đối tượng dịch vụ/VIP/yêu cầu: thuốc, VTYT, máu, DVKT thường phải ra **PTBL** | Thiếu cờ "hóa đơn thường" (`BILL_OPTION = 1`) và/hoặc quy tắc riêng cho thuốc/VTYT/máu |
| 3 | Dịch vụ luôn phải ra **PTHĐ** dù bệnh nhân là BHYT/thu phí (dinh dưỡng…) | Thiếu cờ `BILL_OPTION = 0` ("hóa đơn dịch vụ") |
| 4 | DSA / kỹ thuật cao vượt trần 45 tháng lương – công thức chính xác | Cần xác nhận `DCT` đã gồm vượt trần và cách xử lý gói VTTH |
| 5 | ~~PTT (nhà thuốc) là **sổ thứ 3**~~ | **ĐÃ ĐÓNG** – bản yêu cầu 12/08/2026: PTT dùng cùng sổ hóa đơn dịch vụ, hệ thống chỉ cần 2 sổ |
| 6 | Bảng kê 697 cần chi tiết đồng chi trả / tự trả trên từng dòng chứng từ | HCM_115 không ghi `PATIENT_BHYT_PRICE`, `PATIENT_PAY_PRICE` |

## B.3. Đề xuất thiết kế

### B.3.1. Thêm OPTION mới cho config 509

```
ENUM_BILL_OPTION { CTO_TW = 1, HCM_115 = 2, QBH_CUBA = 3, NTP = 4,
                   HCM_115_NQ399 = 5 }   // BVND 115 – tách tiền theo BILL_OPTION của dịch vụ, đáp ứng bảng kê 697
```

Lý do thêm option mới thay vì sửa `Hcm115Calculator`: BVND 115 đang chạy production với công thức cũ; sửa trực tiếp sẽ thay đổi số tiền của mọi giao dịch đang chạy và không có đường lùi. Option mới cho phép bật/tắt bằng cấu hình.

### B.3.2. Ma trận quy tắc đề xuất cho OPTION = 5

Đầu vào bổ sung: `billOption = HIS_SERE_SERV.TDL_BILL_OPTION` (1 = hóa đơn thường, 2 = tách chênh lệch, 0/null = hóa đơn dịch vụ); `isGoods` = dòng thuốc/VTYT/máu (`MEDICINE_ID` / `MATERIAL_ID` / `BLOOD_ID` có giá trị).

| # | Điều kiện | PTBL (biên lai) | PTHĐ (hóa đơn) | Đáp ứng mục |
|---|---|---|---|---|
| 1 | `billOption = 1` (hóa đơn thường) – ưu tiên cao nhất | `BN` | 0 | II.11, II.9, II.6/7 (thuốc, VTYT) |
| 2 | Không có DTPT **và** `billOption ≠ 0/null` **và** ĐTTT ∈ {BHYT, Thu phí, KhôngXuấtHĐDV} | `BN` | 0 | II.1 |
| 3 | Không có DTPT **và** `billOption = 0/null` **và** ĐTTT ∈ {BHYT, Thu phí} | 0 | `BN` | II.8 (dinh dưỡng) |
| 4 | ĐTTT = BHYT **và** có DTPT (mọi `billOption ≠ 1`) | `min(BN, DCT)` | `max(0, BN − DCT)` | II.2, II.3, II.4, II.5 (BHYT) |
| 5 | ĐTTT ∈ {Thu phí, KhôngXuấtHĐDV} **và** có DTPT **và** `billOption = 2` | `min(BN, GiáChính)` | `max(0, BN − GiáChính)` | II.3, II.4 (thu phí) |
| 6 | ĐTTT ∈ {Thu phí, KhôngXuấtHĐDV} **và** có DTPT **và** `billOption ≠ 2` | 0 | `BN` | II.2, II.5 (thu phí) |
| 7 | ĐTTT ∉ {BHYT, Thu phí, KhôngXuấtHĐDV} (dịch vụ / VIP / yêu cầu) **và** `isGoods` | `BN` | 0 | II.6, II.7 (thuốc/VTYT tại khu VIP/yêu cầu) |
| 8 | ĐTTT ∉ {BHYT, Thu phí, KhôngXuấtHĐDV}, còn lại | 0 | `BN` | II.6, II.7 (DVKT theo giá VIP/yêu cầu) |

Khác biệt so với HCM_115 hiện tại: **dòng 1, 3, 6, 7** là hành vi mới; dòng 2, 4, 5, 8 giữ nguyên công thức cũ.

Hệ quả cấu hình danh mục dịch vụ (phía nghiệp vụ, không phải code):
- Phẫu thuật yêu cầu, DSA/kỹ thuật cao ⇒ `BILL_OPTION = 2`.
- Dinh dưỡng ⇒ `BILL_OPTION = 0` (hóa đơn dịch vụ).
- Vận chuyển, thuốc/VTYT/máu không kinh doanh ⇒ `BILL_OPTION = 1` (hóa đơn thường).
- Dịch vụ thường, giường dịch vụ ⇒ để trống (mặc định theo dòng 2/4/6).

### B.3.3. Đáp ứng bảng kê 697

Trong `ProcessCalcPriceByAccountBook`, bỏ OPTION = 5 khỏi điều kiện loại trừ tại `HisTransactionBillTwoBookCreate.cs:385-389` để calculator nhận được `RecieptSSBill`, và ghi:

```
PATIENT_BHYT_PRICE = phần đồng chi trả BHYT tính vào sổ biên lai
PATIENT_PAY_PRICE  = phần tự trả / chênh lệch tính vào sổ biên lai
```

(cách làm như `NtpCalculator.cs:40, 51-62` và `BillTwoBookPriceProcessor.CtoTWCalcualator`). Đây là điều kiện cần để bảng kê 697 in đúng cột "BHYT chi trả – BN đồng chi trả – BN tự trả" theo từng dòng chi phí, thay vì chỉ có tổng trên `TRANSACTION_INFO`.

### B.3.4. Danh sách file dự kiến sửa

| File | Nội dung |
|---|---|
| `MOS.MANAGER/Config/CFG/HisTransactionCFG.cs` | Thêm `ENUM_BILL_OPTION.HCM_115_NQ399 = 5` |
| `MOS.LibraryBillTwoBook/Calculator/BillCalculatorFactory.cs` | `case 5: return new Hcm115Nq399Calculator();` |
| `MOS.LibraryBillTwoBook/Calculator/Hcm115Nq399Calculator.cs` | **Mới** – ma trận B.3.2, ghi `RecieptSSBill.PATIENT_BHYT_PRICE/PATIENT_PAY_PRICE` |
| `MOS.LibraryBillTwoBook/Calculator/BillCalcInput.cs` | Bổ sung đầu vào nếu cần (`BillOption`, cờ `IsGoods` – hoặc đọc trực tiếp từ `SereServ`) |
| `MOS.MANAGER/HisTransaction/Bill/BillTwoBook/HisTransactionBillTwoBookCreate.cs` | Cho OPTION 5 vào whitelist ở `ProcessCalcPriceByAccountBook` (dòng 341-348) và cho phép truyền `RecieptSSBill` (dòng 385-389) |
| Frontend màn thanh toán hai sổ | **Bắt buộc** cài đúng công thức tương ứng – server đối chiếu `AMOUNT` từng sổ, lệch là chặn giao dịch |

Lưu ý: `V_HIS_SERE_SERV_5` dùng ở nhánh `SereServ5` (màn hình/preview) phải có `TDL_BILL_OPTION`, `MEDICINE_ID`, `MATERIAL_ID`, `BLOOD_ID` để cùng một công thức chạy đúng ở cả 2 nhánh.

### B.3.5. Ca kiểm thử tối thiểu

1. BHYT, giá thu = giá NQ ⇒ toàn bộ PTBL, PTHĐ = 0.
2. BHYT + phụ thu dịch vụ ⇒ PTBL = đồng chi trả, PTHĐ = chênh; `PATIENT_BHYT_PRICE/PATIENT_PAY_PRICE` đúng.
3. Thu phí + phụ thu, dịch vụ `BILL_OPTION` trống ⇒ **toàn bộ PTHĐ** (khác hành vi cũ).
4. Thu phí + phụ thu, dịch vụ `BILL_OPTION = 2` (PT yêu cầu) ⇒ PTBL = giá thu phí, PTHĐ = chênh.
5. BN khu VIP: DVKT ⇒ PTHĐ; thuốc/VTYT cùng hồ sơ ⇒ PTBL.
6. Dịch vụ dinh dưỡng cho BN thu phí không phụ thu, `BILL_OPTION = 0` ⇒ PTHĐ.
7. Dịch vụ `IS_NO_HEIN_DIFFERENCE = 1` ⇒ không phát sinh chênh, toàn bộ PTBL.
8. DSA vượt trần 45 tháng lương ⇒ phần vượt trần nằm ở PTBL.
9. Thu bổ sung lần 2 (bật `ALLOW_COLLECT_SHORTFALL`) trên cùng sổ.
10. Thanh toán có kết chuyển tạm ứng: `KC_AMOUNT` ưu tiên hết sổ biên lai.
11. Đối chiếu tổng: cố tình gửi lệch `AMOUNT` ⇒ phải bị chặn với message so sánh HIS/MOS.

## B.4. Câu hỏi cần chốt với nghiệp vụ trước khi code

1. **Cơ chế phân biệt II.2 vs II.3** (mấu chốt): xác nhận dùng `HIS_SERVICE.BILL_OPTION` trên danh mục dịch vụ (BV tự cấu hình dịch vụ nào "tách chênh lệch") — hay muốn phân biệt tự động theo nhóm/loại dịch vụ (ví dụ loại dịch vụ Phẫu thuật – Thủ thuật)? Nếu theo nhóm thì cần danh sách `SERVICE_TYPE`/nhóm cụ thể.
2. **Mục II.4 (DSA)**: "PTBL = giá BHYT + gói VTTH + phần chênh lệch so với 45 tháng lương tối thiểu" – phần vượt trần 45 tháng lương hiện đã nằm trong `VIR_TOTAL_PATIENT_PRICE_BHYT`, xác nhận đúng ý nghiệp vụ? "Gói VTTH" là các dòng sere_serv riêng hay cấu phần của dịch vụ DSA?
3. **Mục II.6/II.7**: danh mục "thuốc, VTYT và các DVKT (nếu có) theo yêu cầu của bệnh viện" ra PTBL – xác định bằng bản chất dòng chi phí (thuốc/VTYT/máu) hay bằng cờ `BILL_OPTION = 1` trên từng dịch vụ? Đề xuất: thuốc/VTYT/máu tự động vào PTBL; DVKT thì theo cờ.
4. **Mục II.10 (PTT nhà thuốc)**: giữ nguyên luồng bán thuốc với sổ riêng (không thuộc việc này), hay yêu cầu màn thanh toán hỗ trợ **3 sổ**? Nếu 3 sổ thì phạm vi công việc lớn hơn nhiều (SDO, check, create, rollback, frontend).
5. **Phạm vi áp dụng**: OPTION 5 áp cho toàn bộ hồ sơ từ ngày bật, hay chỉ hồ sơ có ngày y lệnh ≥ ngày hiệu lực NQ 399/NQ 11? (liên quan đến hồ sơ dở dang và thu bổ sung cho chứng từ đã phát hành).
6. **Mục II.12**: quản lý giá theo ngày hiệu lực đã có ở `HIS_SERVICE_PATY`; xác nhận yêu cầu chỉ là **báo cáo/tra cứu lịch sử giá**, hay cần thêm chức năng mới?
7. **Bảng kê 697**: cần mẫu bảng kê để chốt các cột tiền cần lưu trên `HIS_SERE_SERV_BILL` (hiện có `PATIENT_BHYT_PRICE`, `PATIENT_PAY_PRICE`, `TDL_TOTAL_HEIN_PRICE`, `TDL_TOTAL_PATIENT_PRICE_BHYT`) – nếu thiếu cột thì phát sinh việc đổi DB.
