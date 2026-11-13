# TÀI LIỆU THIẾT KẾ KỸ THUẬT
## Việc 54227 – BVND 115: Option thanh toán hai sổ mới (tham chiếu cách tính 115 cũ), đáp ứng bảng kê 697

| Thông tin | Nội dung |
|---|---|
| Việc | 54227 – BVND 115 – [TCKT] Thêm option tách tiền vào hóa đơn / biên lai, đáp ứng bảng kê 697 |
| Cấu hình | `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION` (cấu hình hệ thống **509**) – thêm giá trị **5** |
| Nền tảng | Kế thừa toàn bộ khung thanh toán hai sổ hiện có; chỉ thay quy tắc **tách tiền giữa 2 sổ** |
| Tài liệu nghiệp vụ | 54227_A_NghiepVu_ThanhToanHaiSo_Option5 |
| Phân tích hiện trạng | 54227-BVND115-TachTien-BienLai-BangKe697-Analysis.md |
| Phạm vi code | **Chỉ backend** (thư viện `MOS.LibraryBillTwoBook` + `MOS.MANAGER`); frontend chỉ nhận DLL mới |

---

## 1. Mục tiêu

Tạo một cách tính tách tiền hai sổ mới cho BVND 115, **dựa trên cách tính 115 hiện có (OPTION 2)**, bổ sung khả năng quyết định theo **từng dịch vụ** (dịch vụ nào vào sổ hóa đơn viện phí, dịch vụ nào vào sổ hóa đơn dịch vụ, dịch vụ nào bóc tách), và lưu chi tiết *đồng chi trả BHYT / phần tự trả* trên từng dòng chứng từ để in bảng kê 697.

**Nguyên tắc thiết kế:** không sửa `Hcm115Calculator` đang chạy production. Thêm option mới ⇒ bật/tắt bằng cấu hình, có đường lùi tức thời.

**Ngoài phạm vi:** mẫu in bảng kê 697 ở MPS (§8.4); luồng bán thuốc nhà thuốc giữ nguyên (PTT dùng **cùng** sổ hóa đơn dịch vụ nên hệ thống chỉ cần 2 sổ); chức năng quản lý lịch sử giá theo ngày hiệu lực (đã có sẵn ở `HIS_SERVICE_PATY`).

---

## 2. 115 cũ – OPTION 2 (điểm khởi đầu)

### 2.1. Nơi thực thi

| Thành phần | Vị trí |
|---|---|
| Chọn cách tính theo cấu hình | `HisTransactionBillTwoBookCreate.ProcessCalcPriceByAccountBook:341-353` |
| Factory | `MOS.LibraryBillTwoBook/Calculator/BillCalculatorFactory.cs` |
| Calculator | `Calculator/Hcm115Calculator.cs` → `BillTwoBookPriceProcessor.Hcm115Calculator:33-93` |
| Frontend (dùng chung thư viện) | `HIS.Desktop.Plugins.TransactionBillTwoInOne/frmTransactionBillTwoInOne.cs:1242` |

### 2.2. Công thức 115 cũ

Ký hiệu dùng chung cho cả tài liệu:

| Ký hiệu | Nguồn dữ liệu | Ý nghĩa |
|---|---|---|
| `BN` | `VIR_TOTAL_PATIENT_PRICE` | Tiền bệnh nhân phải trả của dòng chi phí |
| `DCT` | `VIR_TOTAL_PATIENT_PRICE_BHYT` | Phần bệnh nhân trả trong phạm vi BHYT (đồng chi trả, **đã gồm phần vượt trần**) |
| `GiáChính` | `AMOUNT × (LIMIT_PRICE ?? 0) × (1 + VAT_RATIO)` | Thành tiền theo giá **đối tượng thanh toán chính** (giá NQ / giá thu phí). Khi có phụ thu, `LIMIT_PRICE` = giá đối tượng chính (`HisSereServSetPrice.cs:274-288`) |
| `DTPT` | `PRIMARY_PATIENT_TYPE_ID` | Đối tượng phụ thu (có ⇒ nghiệp vụ coi là "có thu chênh lệch") |
| `ĐTBiênLai` | `PATIENT_TYPE_ID` ∈ {BHYT, Thu phí} ∪ {đối tượng có `IS_NOT_SERVICE_BILL = 1`} | Nhóm đối tượng xuất sổ hóa đơn viện phí |

| Trường hợp | PTBL – sổ hóa đơn viện phí | PTHĐ – sổ hóa đơn dịch vụ |
|---|---|---|
| `ĐTBiênLai`, **không** có `DTPT` | `BN` | 0 |
| **không** `ĐTBiênLai` (dịch vụ / VIP / yêu cầu) | 0 | `BN` |
| ĐTTT = Thu phí (hoặc `IS_NOT_SERVICE_BILL`), **có** `DTPT` | `min(BN, GiáChính)` | `max(0, BN − GiáChính)` |
| ĐTTT = BHYT, **có** `DTPT` | `min(BN, DCT)` | `max(0, BN − DCT)` |

### 2.3. Những gì 115 cũ không diễn đạt được

| Yêu cầu | Vướng ở đâu |
|---|---|
| Cùng là *thu phí + có phụ thu*: **phẫu thuật yêu cầu** phải bóc tách, **giường dịch vụ** phải 100% vào sổ dịch vụ | Không có dữ liệu nào của bệnh nhân/đối tượng phân biệt được hai ca này ⇒ **buộc phải có cờ theo từng dịch vụ** |
| Bệnh nhân khu VIP / Yêu cầu: thuốc, VTYT, máu và DVKT thông thường phải ra sổ viện phí | 115 cũ đẩy **toàn bộ** chi phí của đối tượng này sang sổ dịch vụ |
| Suất ăn dinh dưỡng, thuốc/VTYT kinh doanh phải ra sổ dịch vụ dù bệnh nhân là BHYT/thu phí | 115 cũ đẩy về sổ viện phí vì không có phụ thu |
| Bảng kê 697 cần tách *đồng chi trả* / *tự trả* trên từng dòng chứng từ | `Hcm115Calculator` không ghi `PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE`; luồng chủ động truyền `RecieptSSBill = null` (`Create.cs:385-389`) |

### 2.4. Dữ liệu bổ sung được dùng trong option mới

| Dữ liệu | Nguồn | 115 cũ | 115 mới |
|---|---|---|---|
| `TDL_BILL_OPTION` | Snapshot của `HIS_SERVICE.BILL_OPTION` tại thời điểm chỉ định (`HisSereServUtil.cs:200`) | Không dùng | **Cờ quyết định chính** |
| `isGoods` | `MEDICINE_ID` / `MATERIAL_ID` / `BLOOD_ID` có giá trị | Không dùng | Thuốc, VTYT, máu, chế phẩm máu |
| `IS_BUSINESS` | `HIS_MEDICINE_TYPE` / `HIS_MATERIAL_TYPE` | Không dùng | Đồng bộ sang `BILL_OPTION = 0` bằng SQL (§7.3) |
| `RecieptSSBill` | Dòng `HIS_SERE_SERV_BILL` của sổ viện phí | Bị truyền null | Nhận để ghi chi tiết 697 |

Ngữ nghĩa `BILL_OPTION` (danh mục dịch vụ đã có sẵn 3 lựa chọn – `HisServiceLog.cs:138-141`):

| Giá trị | Tên trên danh mục | Hành vi trong OPTION 5 |
|---|---|---|
| `null` | (chưa chọn) | Mặc định theo đối tượng – giữ tinh thần 115 cũ |
| `0` | Hóa đơn dịch vụ | **Luôn** vào sổ dịch vụ (suất ăn, thuốc/VTYT kinh doanh) |
| `1` | Hóa đơn thường | **Luôn** vào sổ viện phí (vận chuyển, kỹ thuật cao DSA, ngoại lệ BV chỉ định). Thuốc/VTYT nội viện **không cần** cờ này – đã có quy tắc riêng ở dòng 3 |
| `2` | Tách chênh lệch vào hóa đơn dịch vụ | Bóc tách theo giá đối tượng chính (PT yêu cầu) |

> **Việc kiểm tra tiên quyết:** `SELECT BILL_OPTION, COUNT(*) FROM HIS_SERVICE GROUP BY BILL_OPTION;` để xác nhận danh mục lưu "Hóa đơn dịch vụ" là `0` hay `null`. Nếu là `null` thì phải thêm giá trị mới (`3`) và cập nhật UI danh mục + `HisServiceLog.cs`.

---

## 3. 115 mới – OPTION 5: ma trận quyết định

Bốn nguyên tắc bất biến quyết định thứ tự ưu tiên: **(a)** BV có quyền ép về sổ viện phí; **(b)** dịch vụ đánh dấu "hóa đơn dịch vụ" luôn ra sổ dịch vụ; **(c)** **thuốc – vật tư – máu không kinh doanh luôn ở sổ viện phí, với mọi đối tượng**; **(d)** chỉ tách đồng chi trả BHYT khi **thực sự có thu chênh lệch**.

Xét lần lượt, dừng ở dòng khớp đầu tiên:

| # | Điều kiện | PTBL – sổ viện phí | PTHĐ – sổ dịch vụ | So với 115 cũ |
|---|---|---|---|---|
| 1 | `billOption = 1` | `BN` | 0 | **MỚI** |
| 2 | `billOption = 0` | 0 | `BN` | **MỚI** |
| 3 | `isGoods` – thuốc, VTYT, máu, chế phẩm máu (**mọi đối tượng**) | `BN` | 0 | **MỚI** |
| 4 | `PATIENT_TYPE_ID = BHYT` **và** `DCT > 0` **và** (có `DTPT` **hoặc** `billOption = 2`) | `min(BN, DCT)` | `max(0, BN − DCT)` | giữ nguyên |
| 5 | **không** `ĐTBiênLai` | 0 | `BN` | giữ nguyên |
| 6 | `billOption = 2` **và** có `DTPT` | `min(BN, GiáChính)` | `max(0, BN − GiáChính)` | giữ nguyên (nay cần cờ) |
| 7 | có `DTPT` | 0 | `BN` | **MỚI** |
| 8 | còn lại | `BN` | 0 | giữ nguyên |

Hai điều kiện được siết ngày 15/08/2026 sau khi đối chiếu màn hình thanh toán thực tế:

- **Dòng 3** tách khỏi dòng "đối tượng dịch vụ/VIP" cũ và **đưa lên trước** nhánh BHYT, áp dụng cho mọi đối tượng. Trước đó, vật tư của bệnh nhân BHYT (ví dụ stent của DSA) bị nhánh BHYT tách phần vượt trần sang sổ dịch vụ, trái yêu cầu mục 11 và mục 1.4.
- **Dòng 4** thêm điều kiện *có thu chênh lệch*. Trước đó chỉ xét `DCT > 0` nên phần bệnh nhân tự trả ngoài phạm vi BHYT / vượt trần của dịch vụ **không có phụ thu** bị đẩy sang sổ dịch vụ.

### 3.1. Đối chiếu 2 hướng đích của nghiệp vụ

**Hướng 1 – vào sổ hóa đơn viện phí**

| Điều kiện nghiệp vụ | Dòng | Cần cấu hình danh mục |
|---|---|---|
| Dịch vụ không chênh lệch (BHYT / thu phí, giá thu = giá quy định) | 8 | – |
| Phần đồng chi trả BHYT của dịch vụ **có thu chênh lệch** | 4 | – |
| Phần "trong trần" của PT yêu cầu, giường dịch vụ (**BN BHYT**) | 4 | – |
| Phần "trong trần" của PT yêu cầu (**BN thu phí**) | 6 | `BILL_OPTION = 2` |
| DSA: **toàn bộ** – giá BHYT + gói VTTH + chênh so với 45 tháng lương cơ sở + chênh giá dịch vụ | 1 | `BILL_OPTION = 1` (đổi ngày 14/08/2026, trước đây là `2`) |
| Vận chuyển người bệnh | 1 hoặc 8 | `BILL_OPTION = 1` |
| Thuốc / VTYT không kinh doanh, máu, chế phẩm máu nội viện (**mọi đối tượng**, gồm gói VTTH và stent của DSA) | 3 | – |
| Khu VIP / Yêu cầu: thuốc, VTYT | 3 | – |
| Khu VIP / Yêu cầu: **DVKT thông thường** | 1 | `BILL_OPTION = 1` (§10 – phương án A) |
| Ngoại lệ BV chỉ định xuất sổ viện phí | 1 | `BILL_OPTION = 1` |
| Phần BN tự trả ngoài phạm vi BHYT / vượt trần của dịch vụ **không có phụ thu** | 8 | – |

**Hướng 2 – vào sổ hóa đơn dịch vụ**

| Điều kiện nghiệp vụ | Dòng | Cần cấu hình danh mục |
|---|---|---|
| Tiền khám VIP / khám Yêu cầu | 5 | – |
| Suất ăn dinh dưỡng | 2 | `BILL_OPTION = 0` |
| Thuốc / VTYT "kinh doanh trong loại" (nhà thuốc, PTT) | 2 | `BILL_OPTION = 0` (SQL §7.3) |
| Phần chênh lệch (> 0) của PT yêu cầu, giường dịch vụ | 4 (BHYT) / 6 (thu phí) | `BILL_OPTION = 2` cho ca thu phí |
| ĐT thu phí nằm giường dịch vụ – 100% không bóc tách | 7 | – (để trống) |

### 3.2. "Có / không thu chênh lệch"

Hệ thống hiểu **"có thu chênh lệch" = có gán đối tượng phụ thu** (`PRIMARY_PATIENT_TYPE_ID`), hoặc dịch vụ được đánh dấu `BILL_OPTION = 2`.
- Đối tượng **thu phí**, không thu chênh lệch ⇒ không gán phụ thu (giá thu phí = giá BHYT) ⇒ dòng 8 ⇒ sổ viện phí.
- Đối tượng **BHYT**, không thu chênh lệch ⇒ cờ `IS_NO_HEIN_DIFFERENCE = 1` đã ép `PRICE = HEIN_LIMIT_PRICE` từ bước chỉ định (`HisSereServPriceUtil.cs:100-104`) ⇒ `BN = DCT` ⇒ rơi vào dòng 8 (nếu không phụ thu) hoặc dòng 4 (nếu có phụ thu, khi đó PTHĐ = 0 vì `BN = DCT`).

Không cần quy tắc riêng cho trường hợp này.

### 3.3. Đối chiếu số liệu OPTION 2 và OPTION 5

Bảng dưới đây **đo thực tế**: nạp `MOS.LibraryBillTwoBook.dll` đã build, gọi `BillCalculatorFactory.Create(2)` và `Create(5)` trên **cùng một** `HIS_SERE_SERV` rồi so kết quả. Giả thiết chung: giá NQ (BHYT) = 500.000; giá dịch vụ (đối tượng phụ thu) = 1.200.000; BHYT chi trả 400.000 ⇒ `DCT` = 100.000. VP = sổ hóa đơn viện phí, DV = sổ hóa đơn dịch vụ.

| Tình huống | OPTION 2 (VP / DV) | OPTION 5 (VP / DV) | |
|---|---|---|---|
| BHYT + phụ thu (`BN` 800.000, `DCT` 100.000) | 100.000 / 700.000 | 100.000 / 700.000 | giống |
| BHYT không phụ thu, `BN` > `DCT` (300.000 / 100.000) | 300.000 / 0 | 300.000 / 0 | giống |
| Thu phí + phụ thu, `BILL_OPTION` trống (giường dịch vụ) | 500.000 / 700.000 | **0 / 1.200.000** | khác |
| Thu phí + phụ thu, `BILL_OPTION = 2` (PT yêu cầu) | 500.000 / 700.000 | 500.000 / 700.000 | giống |
| BN khu VIP: tiền khám VIP | 0 / 300.000 | 0 / 300.000 | giống |
| BN khu VIP: thuốc nội viện | 0 / 200.000 | **200.000 / 0** | khác |
| Thu phí: suất ăn (`BILL_OPTION = 0`) | 60.000 / 0 | **0 / 60.000** | khác |
| Thu phí: thuốc kinh doanh (`BILL_OPTION = 0`) | 100.000 / 0 | **0 / 100.000** | khác |
| BHYT + phụ thu, `BILL_OPTION = 1` (hóa đơn thường) | 100.000 / 700.000 | **800.000 / 0** | khác |
| Thu phí, giá = giá NQ, không phụ thu | 500.000 / 0 | 500.000 / 0 | giống |
| BHYT + phụ thu, miễn đồng chi trả (`DCT` = 0) | 0 / 700.000 | 0 / 700.000 | giống |
| **Stent VTTH của BN BHYT** (BN trả 15.150.000, đồng chi trả 7.200.000) | 15.150.000 / 0 | 15.150.000 / 0 | giống |
| **DSA đánh dấu "Hóa đơn thường"** (BN trả 2.000.000, đồng chi trả 800.000) | 800.000 / 1.200.000 | **2.000.000 / 0** | khác |

### 3.4. Khác biệt về bản chất giữa hai cách tính

| Tiêu chí | OPTION 2 (Hcm115) | OPTION 5 (Hcm115Nq399) |
|---|---|---|
| Dữ liệu đầu vào | Đối tượng thanh toán, đối tượng phụ thu, giá trần, tiền BN trả, đồng chi trả | Thêm **`TDL_BILL_OPTION`** (cấu hình hóa đơn của dịch vụ) và **bản chất dòng chi phí** (thuốc / VTYT / máu) |
| Ai quyết định | Phần mềm quyết theo đối tượng thanh toán | **Bệnh viện quyết theo từng dịch vụ**, phần mềm xử lý phần còn lại |
| Thu phí có phụ thu | Luôn bóc tách theo giá trần | Chỉ bóc tách khi dịch vụ đánh dấu "Tách chênh lệch"; còn lại toàn bộ sổ dịch vụ |
| BN đối tượng dịch vụ / VIP / yêu cầu | Toàn bộ sang sổ dịch vụ | Thuốc, VTYT, máu về **sổ viện phí**; dịch vụ còn lại sang sổ dịch vụ |
| Dịch vụ kinh doanh (suất ăn, thuốc nhà thuốc) của BN BHYT / thu phí | Về sổ viện phí (không có cách tách riêng) | Sang **sổ dịch vụ** nhờ `BILL_OPTION = 0` |
| Ép về sổ viện phí theo yêu cầu bệnh viện | Không có | `BILL_OPTION = 1` – ưu tiên cao nhất |
| Chi tiết bảng kê 697 trên dòng chứng từ | Không ghi (luồng truyền `RecieptSSBill = null`) | Ghi `PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE` |

### 3.5. Hai điểm đã siết lại ngày 15/08/2026

Đối chiếu màn hình thanh toán thực tế của một ca DSA (bệnh nhân BHYT trái tuyến 80%, đặt stent) phát hiện hai chỗ chưa khớp yêu cầu; cả hai đã sửa trong ma trận §3.3.

**(1) Vật tư của bệnh nhân BHYT bị tách sai.** Dòng stent phủ thuốc Sirolimus: BHYT chi trả 28.800.000, bệnh nhân trả 15.150.000 = 7.200.000 đồng chi trả + 7.950.000 vượt trần. Nhánh BHYT cũ đưa 7.200.000 vào sổ viện phí và **7.950.000 sang sổ dịch vụ**, trong khi mục 11 yêu cầu *mọi* thuốc – vật tư – máu không kinh doanh đều xuất sổ viện phí, và mục 1.4 yêu cầu gói VTTH của DSA nằm ở sổ viện phí. Nguyên nhân: nhánh `isGoods` cũ chỉ áp dụng cho bệnh nhân đối tượng dịch vụ/VIP và lại đứng **sau** nhánh BHYT. Đã đưa lên dòng 3, áp dụng cho mọi đối tượng.

**(2) Phần tự trả ngoài phạm vi BHYT của dịch vụ không phụ thu.** Nhánh BHYT cũ chỉ xét `DCT > 0` nên phần `BN − DCT` (ngoài danh mục, vượt trần) bị đẩy sang sổ dịch vụ dù không hề có chênh lệch giá dịch vụ. Đã thêm điều kiện *có phụ thu hoặc dịch vụ đánh dấu tách* vào dòng 4.

**Đính chính một giả định của bản thiết kế trước:** tài liệu từng ghi "đồng chi trả `VIR_TOTAL_PATIENT_PRICE_BHYT` đã bao gồm phần vượt trần". Thực tế **không bao gồm** – trên màn hình, cột *Patient Price Bhyt Display* chỉ là đồng chi trả (7.200.000), còn phần vượt trần (7.950.000) nằm ở cột *Tiền CL* và thuộc `BN − DCT`. Vì vậy yêu cầu "phần chênh lệch so với 45 tháng lương cơ sở ra sổ viện phí" (mục 1.4) chỉ được đáp ứng nhờ hai sửa đổi trên và cấu hình `BILL_OPTION = 1` cho DSA.

---

## 4. Kiến trúc: vì sao chỉ sửa backend

Frontend `TransactionBillTwoInOne` **tham chiếu chính** thư viện `MOS.LibraryBillTwoBook` và gọi qua factory (`frmTransactionBillTwoInOne.cs:1242`):

```csharp
IBillTwoBookCalculator calculator = BillCalculatorFactory.Create(HisConfig.BILL_TWO_BOOK__OPTION);
BillCalcResult result = calculator.Calculate(new BillCalcInput { ... });
```

⇒ Thêm calculator trong thư viện là đủ cho **cả hai phía**; frontend chỉ cần nhận DLL mới.

**Đã kiểm chứng khả năng dùng chung:** frontend truyền `SereServ5 = null` rồi tự map `V_HIS_SERE_SERV_5 → HIS_SERE_SERV` bằng `DataObjectMapper` (`frmTransactionBillTwoInOne.cs:1298-1308`). Đọc mã nguồn `Common/Inventec.Common/Inventec.Common.Mapper/DataObjectMapper.cs`: mapper duyệt **toàn bộ** property theo **tên**, không lọc cột tính toán. Kiểm chứng thêm bằng cách nạp trực tiếp `Inventec.Common.Mapper.dll` + `MOS.EFMODEL.dll` và map thử 13 cột (`TDL_BILL_OPTION`, `LIMIT_PRICE`, `VAT_RATIO`, `AMOUNT`, `MEDICINE_ID`, `MATERIAL_ID`, `BLOOD_ID` và 3 cột `VIR_*`): **đủ 13/13**.

Hai lưu ý kỹ thuật rút ra từ lịch sử lỗi phía frontend (changelog 30/05/2026):
- Nhánh `SereServ5` của các calculator cũ dùng `AutoMapper.Mapper.Map` (static API) – không cấu hình trong app desktop ⇒ trả `null` ⇒ `NullReferenceException`. **Calculator mới không dùng AutoMapper**, map tường minh trong thư viện (§5.1).
- Điều kiện rẽ nhánh chỉ dùng `DCT` (`VIR_TOTAL_PATIENT_PRICE_BHYT`) chứ không dùng `VIR_TOTAL_HEIN_PRICE`: chỉ cần đọc 1 cột, kết quả tương đương ở mọi tình huống (dịch vụ ngoài phạm vi BHYT ⇒ `DCT = 0`; BN được miễn đồng chi trả ⇒ `DCT = 0`, rơi xuống dòng 7/8 và cho ra đúng kết quả).

---

## 5. Thiết kế code – `MOS.LibraryBillTwoBook`

### 5.1. File mới `Calculator/BillCalcFields.cs`

```csharp
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.LibraryBillTwoBook.Calculator
{
    /// <summary>
    /// Cac truong duy nhat ma quy tac tach tien can doc, chuan hoa tu HIS_SERE_SERV
    /// hoac V_HIS_SERE_SERV_5.
    ///
    /// KHONG dung AutoMapper: API static Mapper.Map khong duoc cau hinh trong app desktop
    /// nen tra null -> NullReferenceException (lich su loi option 4/NTP, 30/05/2026).
    /// Map tuong minh de backend va frontend cho ra cung mot ket qua.
    /// </summary>
    internal class BillCalcFields
    {
        internal long PatientTypeId;
        internal long? PrimaryPatientTypeId;
        internal short? BillOption;
        internal bool IsGoods;
        internal decimal Amount;
        internal decimal VatRatio;
        internal decimal? LimitPrice;
        internal decimal PatientTotal;   //VIR_TOTAL_PATIENT_PRICE
        internal decimal CopayTotal;     //VIR_TOTAL_PATIENT_PRICE_BHYT

        /// <summary>
        /// Thanh tien theo gia doi tuong thanh toan chinh (gia NQ / gia thu phi).
        /// Khong co LIMIT_PRICE ==> coi nhu khong co chenh lech (tra ve PatientTotal),
        /// de khong bao gio bóc tách sai khi thieu du lieu gia.
        /// </summary>
        internal decimal MainPriceTotal
        {
            get
            {
                if (!this.LimitPrice.HasValue) return this.PatientTotal;
                return this.Amount * this.LimitPrice.Value * (1 + this.VatRatio);
            }
        }

        internal static BillCalcFields From(BillCalcInput input)
        {
            if (input == null) return null;

            if (input.SereServ5 != null)
            {
                V_HIS_SERE_SERV_5 s = input.SereServ5;
                return new BillCalcFields
                {
                    PatientTypeId = s.PATIENT_TYPE_ID,
                    PrimaryPatientTypeId = s.PRIMARY_PATIENT_TYPE_ID,
                    BillOption = s.TDL_BILL_OPTION,
                    IsGoods = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue || s.BLOOD_ID.HasValue,
                    Amount = s.AMOUNT,
                    VatRatio = s.VAT_RATIO,
                    LimitPrice = s.LIMIT_PRICE,
                    PatientTotal = s.VIR_TOTAL_PATIENT_PRICE ?? 0,
                    CopayTotal = s.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0,
                };
            }

            if (input.SereServ != null)
            {
                HIS_SERE_SERV s = input.SereServ;
                return new BillCalcFields
                {
                    PatientTypeId = s.PATIENT_TYPE_ID,
                    PrimaryPatientTypeId = s.PRIMARY_PATIENT_TYPE_ID,
                    BillOption = s.TDL_BILL_OPTION,
                    IsGoods = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue || s.BLOOD_ID.HasValue,
                    Amount = s.AMOUNT,
                    VatRatio = s.VAT_RATIO,
                    LimitPrice = s.LIMIT_PRICE,
                    PatientTotal = s.VIR_TOTAL_PATIENT_PRICE ?? 0,
                    CopayTotal = s.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0,
                };
            }

            return null;
        }

        /// <summary>Doi tuong thanh toan thuoc nhom xuat SO HOA DON VIEN PHI:
        /// BHYT, thu phi, hoac doi tuong cau hinh IS_NOT_SERVICE_BILL = 1.</summary>
        internal bool IsRecieptPatientType(BillCalcInput input, List<long> notServiceBillPatientTypes)
        {
            if (this.PatientTypeId == input.PatientTypeIdBhyt) return true;
            if (this.PatientTypeId == input.PatientTypeIdFee) return true;
            return notServiceBillPatientTypes != null && notServiceBillPatientTypes.Contains(this.PatientTypeId);
        }
    }
}
```

### 5.2. File mới `Calculator/Hcm115Nq399Calculator.cs`

```csharp
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.LibraryBillTwoBook.Calculator
{
    /// <summary>
    /// BVND 115 - tach tien hai so theo cau hinh tung dich vu (HIS_SERVICE.BILL_OPTION,
    /// snapshot o HIS_SERE_SERV.TDL_BILL_OPTION), dap ung NQ 399 / NQ 11 va bang ke 697.
    /// Viec 54227.
    ///
    /// Ke thua cach tinh HCM_115 (OPTION 2), bo sung 4 hanh vi:
    /// - Dich vu danh dau "Hoa don thuong"  -> LUON so hoa don vien phi
    /// - Dich vu danh dau "Hoa don dich vu" -> LUON so hoa don dich vu
    ///   (suat an dinh duong, thuoc/vat tu kinh doanh tai nha thuoc)
    /// - Thuoc / vat tu / mau KHONG kinh doanh -> LUON so hoa don vien phi (moi doi tuong)
    /// - Thu phi co phu thu ma dich vu khong danh dau tach -> toan bo so hoa don dich vu
    ///
    /// Chi tach dong chi tra BHYT khi THUC SU co thu chenh lech (co doi tuong phu thu
    /// hoac dich vu danh dau tach). Phan BN tu tra ngoai pham vi BHYT / vuot tran cua
    /// dich vu khong phu thu van thuoc so hoa don vien phi.
    ///
    /// Thu tu uu tien phan anh 3 nguyen tac bat bien cua nghiep vu:
    /// (a) benh vien co quyen ep ve so vien phi;
    /// (b) dong chi tra BHYT LUON o so vien phi;
    /// (c) dich vu danh dau "hoa don dich vu" luon ra so dich vu.
    /// </summary>
    internal class Hcm115Nq399Calculator : IBillTwoBookCalculator
    {
        //Y nghia HIS_SERVICE.BILL_OPTION (theo danh muc dich vu):
        //null = chua chon -> mac dinh theo doi tuong thanh toan
        private const short BILL_OPTION__SERVICE_BILL = 0;   //Hoa don dich vu
        private const short BILL_OPTION__NORMAL_BILL = 1;    //Hoa don thuong
        private const short BILL_OPTION__SPLIT_DIFF = 2;     //Tach chenh lech vao hoa don dich vu

        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            if (input.PatientTypeIdBhyt <= 0 || input.PatientTypeIdFee <= 0 || input.PatientTypeIdService <= 0)
                throw new Exception("PatientTypeIdBhyt || PatientTypeIdFee || PatientTypeIdService <= 0");

            BillCalcFields f = BillCalcFields.From(input);
            if (f == null) return null;

            List<long> notServiceBillPatientTypes = input.LstPatientType != null
                ? input.LstPatientType.Where(o => o.IS_NOT_SERVICE_BILL == (short)1).Select(s => s.ID).ToList()
                : new List<long>();

            decimal reciept = 0;
            decimal invoice = 0;

            if (f.BillOption == BILL_OPTION__NORMAL_BILL)
            {
                //(1) Dich vu danh dau "Hoa don thuong": benh vien chu dong ep ve so vien phi
                //(van chuyen nguoi benh, ky thuat cao DSA, cac dich vu chi dinh ngoai le)
                reciept = f.PatientTotal;
            }
            else if (f.BillOption == BILL_OPTION__SERVICE_BILL)
            {
                //(2) Dich vu danh dau "Hoa don dich vu": suat an dinh duong,
                //thuoc/vat tu KINH DOANH tai nha thuoc
                invoice = f.PatientTotal;
            }
            else if (f.IsGoods)
            {
                //(3) Thuoc, vat tu y te, mau - che pham mau KHONG kinh doanh: LUON ve so vien phi,
                //ap dung cho MOI doi tuong thanh toan (yeu cau nghiep vu muc 11).
                //Ke ca benh nhan BHYT co dong chi tra va co phan vuot tran - vi du goi vat tu
                //tieu hao/stent cua ky thuat cao DSA: toan bo nam o so vien phi (muc 1.4).
                reciept = f.PatientTotal;
            }
            else if (f.PatientTypeId == input.PatientTypeIdBhyt && f.CopayTotal > 0
                && (f.PrimaryPatientTypeId.HasValue || f.BillOption == BILL_OPTION__SPLIT_DIFF))
            {
                //(4) BHYT CO THU CHENH LECH (co doi tuong phu thu, hoac dich vu danh dau tach):
                //dong chi tra o so vien phi, phan chenh lech gia dich vu sang so dich vu.
                //Khong co phu thu => phan BN tu tra (ngoai pham vi BHYT, vuot tran) KHONG phai
                //chenh lech gia dich vu nen giu nguyen o so vien phi - roi xuong nhanh (8).
                reciept = Math.Min(f.PatientTotal, f.CopayTotal);
                invoice = f.PatientTotal - reciept;
            }
            else if (!f.IsRecieptPatientType(input, notServiceBillPatientTypes))
            {
                //(5) BN doi tuong dich vu / VIP / yeu cau: tien kham theo gia VIP - yeu cau
                //va cac dich vu con lai (thuoc/vat tu da xu ly o nhanh (3))
                invoice = f.PatientTotal;
            }
            else if (f.BillOption == BILL_OPTION__SPLIT_DIFF && f.PrimaryPatientTypeId.HasValue)
            {
                //(6) Tach chenh lech: so vien phi thu theo gia doi tuong chinh,
                //phan vuot sang so dich vu (phau thuat yeu cau, ky thuat cao DSA)
                reciept = Math.Min(f.PatientTotal, f.MainPriceTotal);
                invoice = f.PatientTotal - reciept;
            }
            else if (f.PrimaryPatientTypeId.HasValue)
            {
                //(7) Co phu thu ma khong danh dau tach: toan bo sang so dich vu
                //(giuong dich vu cua doi tuong thu phi)
                invoice = f.PatientTotal;
            }
            else
            {
                //(8) Gia thu = gia theo nghi quyet
                reciept = f.PatientTotal;
            }

            if (reciept < 0) reciept = 0;
            if (invoice < 0) invoice = 0;

            this.SetRecieptBillDetail(input, f, reciept);

            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = invoice };
        }

        /// <summary>
        /// Chi tiet phuc vu bang ke 697 tren dong chung tu so VIEN PHI: tach phan dong chi tra BHYT
        /// va phan tu tra trong so tien thu tren so nay.
        ///
        /// Luu y: gia tri nay dung cho hien thi / preview. So lieu luu DB duoc MANAGER chot lai
        /// (HisTransactionBillTwoBookCreate.SetBangKe697Detail) vi con phai tru phan dong chi tra
        /// da ghi nhan o cac chung tu truoc do khi thu nhieu lan.
        /// </summary>
        private void SetRecieptBillDetail(BillCalcInput input, BillCalcFields f, decimal reciept)
        {
            if (input.RecieptSSBill == null || reciept <= 0) return;

            decimal copay = Math.Min(reciept, f.CopayTotal);
            if (copay < 0) copay = 0;
            input.RecieptSSBill.PATIENT_BHYT_PRICE = copay;
            input.RecieptSSBill.PATIENT_PAY_PRICE = reciept - copay;
        }
    }
}
```

### 5.3. Sửa `Calculator/BillCalculatorFactory.cs`

```csharp
case 4: //NTP
    return new NtpCalculator();
case 5: //HCM_115_NQ399 - BVND 115, tach tien theo BILL_OPTION cua dich vu (viec 54227)
    return new Hcm115Nq399Calculator();
default:
    throw new Exception("Khong lay duoc cau hinh thanh toan hai so");
```

`BillCalcInput`, `BillCalcResult`, `IBillTwoBookCalculator`: **không đổi**.

---

## 6. Thiết kế code – `MOS.MANAGER`

### 6.1. `Config/CFG/HisTransactionCFG.cs`

```csharp
internal enum ENUM_BILL_OPTION
{
    CTO_TW = 1,
    HCM_115 = 2,
    QBH_CUBA = 3,
    NTP = 4,
    //BVND 115: tach tien theo cau hinh tung dich vu (HIS_SERVICE.BILL_OPTION), dap ung bang ke 697
    HCM_115_NQ399 = 5,
}
```

### 6.2. `HisTransactionBillTwoBookCreate.ProcessCalcPriceByAccountBook`

**(a) Whitelist cấu hình** – thay 4 điều kiện `||` hiện tại (dòng 341-348) bằng kiểm tra theo enum, để lần sau thêm option không phải sửa chỗ này:

```csharp
if (!Enum.IsDefined(typeof(HisTransactionCFG.ENUM_BILL_OPTION), HisTransactionCFG.BILL_TWO_BOOK_OPTION))
{
    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
    throw new Exception("Khong lay duoc cau hinh thanh toan hai so");
}
```

**(b) Truyền `RecieptSSBill`** – dòng 385-389 loại trừ HCM_115 và QBH_CUBA; **không thêm OPTION 5 vào danh sách loại trừ** để calculator nhận được dòng chứng từ:

```csharp
dataInput.SereServ = item;
dataInput.RecieptSSBill = null;
if (HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.HCM_115
    && HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.QBH_CUBA)
{
    dataInput.RecieptSSBill = data.RecieptSereServBills != null
        ? data.RecieptSereServBills.FirstOrDefault(o => o.SERE_SERV_ID == item.ID)
        : null;
}
```

**(c) Dọn dead code** – biến `priceProcessor` (dòng 361) được khởi tạo nhưng không dùng ⇒ xóa.

**(d) Không đổi** toàn bộ phần khung: trừ phần đã thu theo từng sổ, `ALLOW_COLLECT_SHORTFALL`, `COPAY_AFTER_TREATMENT_FINISH`, đối chiếu tổng client/server, `dicPriceByType` (`_VP` = tiền sổ viện phí, `_DV` = tiền sổ dịch vụ) → `TRANSACTION_INFO`.

### 6.3. Chi tiết bảng kê 697 khi thu nhiều lần

Khi bật `ALLOW_COLLECT_SHORTFALL` hoặc `COPAY_AFTER_TREATMENT_FINISH`, một dịch vụ có thể thu **nhiều lần** trên cùng sổ ⇒ `PRICE` của dòng chứng từ nhỏ hơn tổng tiền của sổ, nên 2 cột chi tiết phải tính theo phần thực thu và phần đồng chi trả **còn lại**. Bổ sung vào `ProcessSereServBill`, gọi **sau** `HisSereServBillUtil.SetTdl`:

```csharp
/// <summary>
/// Bang ke 697: tren tung dong chung tu, tach phan dong chi tra BHYT va phan tu tra.
/// Phan dong chi tra con lai = dong chi tra cua dich vu - da ghi nhan o cac chung tu
/// so vien phi truoc do (chua huy), de thu nhieu lan khong bi cong doi.
/// </summary>
private void SetBangKe697Detail(HIS_SERE_SERV_BILL ssBill, HIS_SERE_SERV sereServ,
    List<HIS_SERE_SERV_BILL> existsBills, bool isInvoiceBook)
{
    if (ssBill == null || sereServ == null) return;
    if (HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.HCM_115_NQ399) return;

    if (isInvoiceBook)
    {
        //So hoa don dich vu: toan bo la phan tu tra / chenh lech
        ssBill.PATIENT_BHYT_PRICE = 0;
        ssBill.PATIENT_PAY_PRICE = ssBill.PRICE;
        return;
    }

    decimal copayTotal = GetCopayAmount(sereServ);
    decimal copayPaid = existsBills != null
        ? existsBills.Where(o => o.SERE_SERV_ID == sereServ.ID
                && (!o.TDL_BILL_TYPE_ID.HasValue || o.TDL_BILL_TYPE_ID != HisAccountBookCFG.BILL_TYPE_ID__INVOICE))
            .Sum(o => o.PATIENT_BHYT_PRICE ?? 0)
        : 0;

    decimal copayRemain = copayTotal - copayPaid;
    if (copayRemain < 0) copayRemain = 0;

    decimal copay = Math.Min(ssBill.PRICE, copayRemain);
    ssBill.PATIENT_BHYT_PRICE = copay;
    ssBill.PATIENT_PAY_PRICE = ssBill.PRICE - copay;
}
```

`existsSereServBill` đã có trong luồng (checker trả ra) – cần truyền thêm vào `ProcessSereServBill` (hiện chỉ nhận `data`, `sereServs`). Hàm `GetCopayAmount` đã tồn tại trong lớp (dòng 463).

### 6.4. Rollback

Không phát sinh bảng mới, không thêm bước ghi DB ⇒ `Rollback()` hiện tại đã đủ. (Lưu ý: luồng này **không có transaction DB**, rollback là xóa tay; mọi bước ghi mới trong tương lai phải cập nhật `Rollback()`.)

---

## 7. Cấu hình & dữ liệu

### 7.1. Cấu hình hệ thống

| Key | Giá trị | Ghi chú |
|---|---|---|
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION` (509) | `5` | Bật cách tính mới. Backend và frontend đọc cùng key |
| `HIS.Desktop.TransactionBillSelect` | `2` | Giữ nguyên – nếu khác 2 thì `COPAY_AFTER_TREATMENT_FINISH` và `ALLOW_COLLECT_SHORTFALL` tự tắt |
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.COPAY_AFTER_TREATMENT_FINISH` | theo BV | Độc lập với OPTION 5 |
| `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.ALLOW_COLLECT_SHORTFALL` | theo BV | Độc lập với OPTION 5 |

### 7.2. Cấu hình danh mục dịch vụ

| Nhóm dịch vụ | `BILL_OPTION` |
|---|---|
| Phẫu thuật yêu cầu | `2` – Tách chênh lệch |
| Kỹ thuật cao / DSA | `1` – Hóa đơn thường (toàn bộ vào sổ viện phí) |
| Suất ăn dinh dưỡng | `0` – Hóa đơn dịch vụ |
| Thuốc / VTYT kinh doanh (nhà thuốc) | `0` – Hóa đơn dịch vụ (SQL §7.3) |
| Vận chuyển người bệnh | `1` – Hóa đơn thường |
| DVKT thông thường tại khu VIP / Yêu cầu cần ra sổ viện phí | `1` – Hóa đơn thường |
| Thuốc / VTYT / máu **không kinh doanh** | để trống – quy tắc dòng 3 đã phủ, không cần cấu hình |
| Dịch vụ BV chỉ định ngoại lệ xuất sổ viện phí | `1` – Hóa đơn thường |
| Dịch vụ thường, giường dịch vụ | để trống |

### 7.3. Script dữ liệu

```sql
-- Viec 54227 - BVND 115: cap nhat mo ta cau hinh he thong 509
-- Key: MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION
-- Noi dung cu (gia tri 1..4) duoc fix cung nguyen van, bo sung gia tri 5.
-- Cap nhat 15/08/2026: thuoc/vat tu/mau khong kinh doanh luon vao bien lai (moi doi tuong);
--   chi tach dong chi tra BHYT khi thuc su co thu chenh lech; DSA dung nhom 'Hoa don thuong'.
-- DESCRIPTION la CLOB. Literal dau tien boc TO_CLOB() vi phep noi cac chuoi literal
-- tinh trong mien VARCHAR2 (toi da 4000 byte) => khong boc se gap ORA-01489.
-- Do dai ket qua: 3445 ky tu / 4436 byte UTF-8.

UPDATE HIS_CONFIG SET
description =
  TO_CLOB('Cấu hình phương án tách tiền vào hóa đơn/biên lai khi thanh toán theo mô hình từng bệnh viện.')
  || CHR(13) || CHR(10) || '1: CtoTW — Tính theo mô hình Bệnh viện Cần Thơ.'
  || CHR(13) || CHR(10) || '- BN dịch vụ, bao gồm cả trường hợp đối tượng phụ thu là dịch vụ: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại khám, BN BHYT, giá BN vượt giá BHYT: phần BHYT vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại giường, BN BHYT, giá BN vượt giá BHYT: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại: toàn bộ vào biên lai; nếu giá BN vượt giá BHYT thì tách phần BHYT chi trả và phần BN tự trả.'
  || CHR(13) || CHR(10) || '2: Hcm115 — Tính theo mô hình Bệnh viện 115 HCM.'
  || CHR(13) || CHR(10) || '- BN BHYT hoặc viện phí, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN thuộc nhóm không phải hóa đơn dịch vụ, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN không thuộc các nhóm trên: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu: so sánh giá BN với giá trần; nếu vượt giá trần thì phần trong trần vào biên lai, phần vượt vào hóa đơn; nếu không vượt thì toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '3: QbhCuba — Tính theo mô hình Bệnh viện Cuba Quảng Bình.'
  || CHR(13) || CHR(10) || '- BN không phải BHYT và không phải viện phí: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN viện phí, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN viện phí, có đối tượng phụ thu: so sánh giá BN với giá trần; nếu vượt giá trần thì phần trong trần vào biên lai, phần vượt vào hóa đơn; nếu không vượt thì toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN BHYT, có đối tượng phụ thu hoặc dịch vụ loại giường/khám: so sánh giá BN với giá BHYT, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN BHYT còn lại: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '4: NTP — Tính theo mô hình Bệnh viện Nguyễn Tri Phương.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu hoặc loại BN là dịch vụ: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại khám, BN BHYT, giá BN vượt giá BHYT: phần BHYT chi trả vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại giường, BN BHYT, giá BN vượt giá BHYT: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại: toàn bộ vào biên lai; nếu giá BN vượt giá BHYT thì tách phần BHYT chi trả và phần BN tự trả.'
  || CHR(13) || CHR(10) || '5: Hcm115Nq399 — Tính theo mô hình Bệnh viện 115 HCM theo NQ 399/NQ 11, đáp ứng bảng kê 697. Quyết định dựa trên cấu hình hóa đơn của từng dịch vụ trong danh mục (Hóa đơn thường/Hóa đơn dịch vụ/Tách chênh lệch vào hóa đơn dịch vụ), xét lần lượt:'
  || CHR(13) || CHR(10) || '- Dịch vụ đánh dấu Hóa đơn thường (vận chuyển người bệnh, kỹ thuật cao DSA, dịch vụ bệnh viện chỉ định ngoại lệ): toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- Dịch vụ đánh dấu Hóa đơn dịch vụ (suất ăn dinh dưỡng, thuốc - vật tư kinh doanh tại nhà thuốc): toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Thuốc, vật tư y tế, máu và chế phẩm máu không kinh doanh: toàn bộ vào biên lai, áp dụng cho mọi đối tượng thanh toán, kể cả phần vượt trần (gói vật tư tiêu hao, stent của kỹ thuật cao).'
  || CHR(13) || CHR(10) || '- BN BHYT có thu chênh lệch (có đối tượng phụ thu hoặc dịch vụ đánh dấu tách): phần đồng chi trả theo giá BHYT vào biên lai, phần chênh lệch vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN không thuộc nhóm BHYT, viện phí và nhóm không phải hóa đơn dịch vụ (BN dịch vụ, VIP, yêu cầu): tiền khám và các dịch vụ còn lại vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu và dịch vụ đánh dấu Tách chênh lệch vào hóa đơn dịch vụ (phẫu thuật yêu cầu): so sánh giá BN với giá trần; phần trong trần vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu nhưng dịch vụ không đánh dấu tách (giường dịch vụ): toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại, gồm cả phần BN tự trả ngoài phạm vi BHYT của dịch vụ không phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- Ngoài ra ghi tách phần đồng chi trả BHYT và phần BN tự trả trên từng dòng chứng từ để in bảng kê 697.'
WHERE key = 'MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION';
COMMIT;

-- Kiem tra sau khi chay
SELECT LENGTH(description) so_ky_tu, LENGTHB(description) so_byte,
       CASE WHEN INSTR(description, 'Hcm115Nq399') > 0 THEN 'CO' ELSE 'CHUA' END da_co_gia_tri_5
  FROM HIS_CONFIG WHERE key = 'MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION';
```

Chạy (2) **ngay trước** khi bật cấu hình 509; ở môi trường test nên thu hẹp theo `TDL_TREATMENT_ID`.

### 7.4. Frontend

| Việc | Bắt buộc |
|---|---|
| Cập nhật DLL `MOS.LibraryBillTwoBook` (bản có `Hcm115Nq399Calculator`) | **Có** |
| **Công thức** tách tiền phía frontend | **Không sửa** – dùng chung thư viện (§4) |
| **Chọn mẫu in** biên lai / hóa đơn theo cấu hình 509 | **Có – bắt buộc** (§7.5) |
| Logic đánh dấu "đã thu trên từng sổ" (`dicSereServBill`) | **Không cần** – đã rà: là code chung theo `TDL_BILL_TYPE_ID`, không còn nhánh riêng theo option |

### 7.5. Frontend: chọn mẫu in theo cấu hình 509 (bắt buộc)

Ba plugin đang chọn mẫu in theo cấu hình 509 với điều kiện `== HCM_115 || == QBH_CUBA`:

| Plugin | Vị trí | Hành vi |
|---|---|---|
| `HIS.Desktop.Plugins.TransactionBillTwoInOne` | `frmTransactionBillTwoInOne__Plus__Button.cs:1455` (biên lai), `:1479` (hóa đơn) | Đúng điều kiện ⇒ in **Mps000317 / Mps000318**; sai ⇒ in Mps000148 / Mps000147 |
| `HIS.Desktop.Plugins.TransactionList` | `frmTransactionList__Plus__Print.cs:1038` | như trên |
| `HIS.Desktop.Plugins.ExpMestSaleTransactionList` | `frmExpMestSaleTransactionList__Plus_Print.cs:360` | như trên |

BVND 115 đang chạy OPTION 2 nên đang in **Mps000317 / Mps000318**. Nếu bật OPTION 5 mà **không** bổ sung điều kiện, cả 3 plugin rơi vào nhánh `else` ⇒ thu ngân **in sai mẫu** (Mps000148 / Mps000147). Vì vậy phải thêm `HCM_115_NQ399` vào 4 điều kiện trên và thêm giá trị vào `enum BILL_OPTION` của 3 plugin (mỗi plugin giữ một bản enum riêng, hiện chỉ có 1..3 – thiếu cả `NTP = 4`).

---

## 8. Ảnh hưởng các luồng

### 8.1. Ai đọc cấu hình 509

Rà toàn bộ mã nguồn: **chỉ 3 nơi** – `HisTransactionCFG` (cache), `HisTransactionBillTwoBookCreate:353` (điểm duy nhất chọn calculator ở backend), `frmTransactionBillTwoInOne.cs:1242` (frontend).
`HisTransactionChangePayForm`, `HisTransactionRepayUnlock`, `HisTransactionManagerEpayment` chỉ có `using MOS.LibraryBillTwoBook` sót lại, không dùng. `HisTransReqManager.CreateBillTwoBook` đã comment toàn bộ ⇒ luồng chết.

### 8.2. Ảnh hưởng trực tiếp

| Luồng | Ảnh hưởng |
|---|---|
| `api/HisTransaction/CreateBillTwoBook` | Số tiền tách 2 sổ theo ma trận §3 |
| `api/HisTransaction/CheckBillTwoBook` | Dùng chung checker ⇒ tự động theo |
| Màn `TransactionBillTwoInOne` | Cột "Viện phí" / "Dịch vụ", "Cần thu" từng sổ |
| `HIS_SERE_SERV_BILL.PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE` | Trước để trống với 115 cũ, nay được ghi |
| `HIS_TRANSACTION.TRANSACTION_INFO` (`AMOUNT_<TYPE>_VP` / `_DV`) | Giá trị đổi; mẫu in biên lai/hóa đơn đọc key này |
| Chọn mẫu in ở 3 plugin frontend | Phải thêm option 5 vào điều kiện, nếu không sẽ in sai mẫu (§7.5) |

### 8.3. Ảnh hưởng gián tiếp (không sửa code, số liệu đổi)

| Luồng | Ghi chú |
|---|---|
| Hóa đơn điện tử (`HisInvoiceCreate`) | Gom dòng theo từng giao dịch/sổ ⇒ nội dung HĐĐT đổi. Cần nghiệm thu mẫu sau khi bật |
| Mã tra cứu HĐĐT Mobifone (`INVOICE_LOOKUP_CODE`) | Chỉ sinh khi sổ **viện phí** có `EINVOICE_TYPE_ID = 5`; nếu dồn hết sang sổ dịch vụ thì không phát sinh giao dịch viện phí |
| Cấp số hóa đơn PMS | Nhịp tiêu thụ số của từng sổ đổi |
| Tạm ứng / hiện dư / còn phải thu, kết chuyển, hoàn ứng, tự động duyệt khóa | Tính trên **tổng** tiền BN phải trả ⇒ **không đổi** (chỉ tỉ lệ phân bổ `KC_AMOUNT` giữa 2 sổ đổi) |
| Hủy / bỏ hủy chứng từ | Hủy theo từng giao dịch, không gom theo `SESSION_CODE` (hành vi cũ); khi thu lại, "đã thu" tính theo `TDL_BILL_TYPE_ID` |
| Thu bổ sung, `HisSereServCheck.AllowUpdate` | Dựa trên tổng tiền, độc lập cách tách ⇒ **không đổi** |
| Hoãn thu đồng chi trả | OPTION 5 luôn đặt đồng chi trả ở sổ viện phí ⇒ khớp hơn 115 cũ |
| Bán thuốc nhà thuốc, đổi hình thức thanh toán, mở khóa hoàn ứng, thanh toán điện tử | **Không đổi** |
| Báo cáo doanh thu / Dashboard theo `BILL_TYPE_ID` | Cơ cấu doanh thu 2 sổ dịch chuyển ⇒ số liệu trước/sau ngày bật không so sánh trực tiếp được. **Cần thông báo phòng TCKT** |

### 8.4. Bảng kê 697 – hiện trạng (đã rà 13/08/2026)

**Bảng kê 697 đã tồn tại** trong module in bảng kê `HIS.Desktop.Plugins.Library.PrintBordereau` (`PrintTypeCodeWorker.cs:91-97`), làm theo PTTK 2689:

| Mẫu | Nội dung |
|---|---|
| `MPS000508` | Ngoại trú BHYT – 697/QĐ-BYT |
| `MPS000509` | Nội trú BHYT – 697/QĐ-BYT |
| `MPS000510` | Ngoại trú viện phí – 697/QĐ-BYT |
| `MPS000511` | Nội trú viện phí – 697/QĐ-BYT |

Bốn mẫu này lấy số liệu từ **`api/HisSereServ`** (theo dịch vụ), **không** đọc `PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE`. Hệ quả:

- Bảng kê 697 in ra **vẫn đúng khi bật OPTION 5**, vì số liệu theo dịch vụ không phụ thuộc việc tiền vào sổ nào ⇒ **không phát sinh việc ở MPS** nếu BV dùng 4 mẫu này.
- Hai cột `PATIENT_BHYT_PRICE` / `PATIENT_PAY_PRICE` mà việc này bổ sung là dữ liệu **ở mức từng dòng chứng từ**: dùng để đối chiếu biên lai/hóa đơn với bảng kê và tách đồng chi trả theo từng lần thu. Hiện **chưa có nơi nào đọc** (rà cả `MOS.*`, `HIS/Plugins`, `MPS`) – chỉ trở thành việc ở MPS nếu TCKT yêu cầu mẫu mới có 2 chỉ tiêu này.

Module `HIS.Desktop.Plugins.Bordereau` (form bảng kê chi tiết dịch vụ) **không cần sửa**: không đọc cấu hình 509, không dùng `MOS.LibraryBillTwoBook`, không phân biệt `TDL_BILL_TYPE_ID`; chỉ dùng `HIS_SERE_SERV_BILL` cho hàm `IsPay()` (xét *có tồn tại* chứng từ chưa hủy để khóa sửa) nên vẫn đúng khi tiền tách 2 sổ hoặc thu nhiều lần.

---

## 9. Kiểm thử

### 9.1. Tách tiền

| # | Tình huống | Kỳ vọng |
|---|---|---|
| 1 | BHYT, giá thu = giá NQ, không phụ thu | Toàn bộ sổ viện phí |
| 2 | BHYT + phụ thu | VP = đồng chi trả, DV = chênh |
| 3 | Thu phí + phụ thu, `BILL_OPTION` trống (giường dịch vụ) | **Toàn bộ sổ dịch vụ** (khác 115 cũ) |
| 4 | Thu phí + phụ thu, `BILL_OPTION = 2` (PT yêu cầu) | VP = giá thu phí, DV = chênh |
| 5 | BHYT + phụ thu, `BILL_OPTION = 1` | **Toàn bộ sổ viện phí** (kể cả chênh lệch) |
| 6 | BN khu VIP: tiền khám VIP | Sổ dịch vụ |
| 7 | BN khu VIP: thuốc / VTYT / máu nội viện | **Sổ viện phí** |
| 7b | **Stent / VTTH của BN BHYT có đồng chi trả và vượt trần** | **Toàn bộ sổ viện phí** |
| 7c | DVKT của BN BHYT **không phụ thu**, BN trả nhiều hơn đồng chi trả | **Toàn bộ sổ viện phí** |
| 8 | BN khu VIP: thuốc kinh doanh (`BILL_OPTION = 0`) | Sổ dịch vụ |
| 9 | BN thu phí, suất ăn (`BILL_OPTION = 0`), không phụ thu | Sổ dịch vụ |
| 10 | Dịch vụ `IS_NO_HEIN_DIFFERENCE = 1` | Không phát sinh chênh, toàn bộ sổ viện phí |
| 11 | DSA vượt trần 45 tháng lương, `BILL_OPTION = 1` | **Toàn bộ ở sổ viện phí** (đồng chi trả + vượt trần + chênh giá dịch vụ) |
| 12 | BHYT chi trả 100% (`BN = 0`) | Không sinh dòng chứng từ |
| 13 | BHYT được miễn đồng chi trả (`DCT = 0`), không phụ thu | Toàn bộ sổ viện phí |
| 14 | BHYT được miễn đồng chi trả, có phụ thu, `BILL_OPTION` trống | Toàn bộ sổ dịch vụ |
| 15 | So khớp **frontend ↔ backend** cho toàn bộ ca 1-14 | Số trên màn hình = số server tính, không có message lệch HIS/MOS |

### 9.2. Bảng kê 697

| # | Tình huống | Kỳ vọng |
|---|---|---|
| 16 | Ca #2 | Dòng VP: `PATIENT_BHYT_PRICE` = đồng chi trả, `PATIENT_PAY_PRICE` = 0; dòng DV: `PATIENT_PAY_PRICE` = chênh |
| 17 | Ca #4 | Dòng VP: `PATIENT_BHYT_PRICE` = 0, `PATIENT_PAY_PRICE` = giá thu phí |
| 18 | Thu 2 lần trên cùng sổ (`ALLOW_COLLECT_SHORTFALL`) | Tổng `PATIENT_BHYT_PRICE` các lần = đồng chi trả, **không cộng đôi** |
| 19 | `COPAY_AFTER_TREATMENT_FINISH`: thu khi chưa kết thúc rồi thu lại khi đã kết thúc | Lần 1 không có đồng chi trả; lần 2 thu đúng phần đồng chi trả |

### 9.3. Hồi quy

| # | Tình huống | Kỳ vọng |
|---|---|---|
| 20 | Đặt lại `OPTION = 2` | Số tiền tách y hệt trước khi triển khai |
| 21 | Kết chuyển tạm ứng | `KC_AMOUNT` ưu tiên hết sổ viện phí, dư mới sang sổ dịch vụ |
| 22 | Hoàn ứng tự động + tự động duyệt khóa | Như cũ |
| 23 | Gửi lệch `AMOUNT` từ client | Bị chặn, message so sánh HIS/MOS |
| 24 | Miễn giảm nhiều dòng + nhiều hình thức thanh toán | Như cũ |
| 25 | Hủy chứng từ đã thu theo quy tắc mới rồi thu lại | Tính lại đúng theo từng sổ |
| 26 | Hóa đơn điện tử phát hành sau khi bật | Nội dung khớp chứng từ |

---

## 10. Triển khai

1. Chạy SQL kiểm tra ngữ nghĩa `BILL_OPTION` (§2.4) → chốt `null` / `0`.
2. Code thư viện (§5) + MANAGER (§6) → build DLL.
3. Môi trường test: cấu hình danh mục (§7.2) + script (§7.3) → bật `OPTION = 5` → chạy bộ ca §9.
4. Nghiệm thu nghiệp vụ: đối chiếu bảng kê 697 + mẫu hóa đơn điện tử với chứng từ thủ công của phòng TCKT.
5. Go-live: triển khai DLL (backend + frontend) → cấu hình danh mục production → chạy script (2) → bật `OPTION = 5` **ngoài giờ thu ngân**, sau khi các giao dịch dở dang đã lưu xong.
6. **Đường lùi:** đặt lại `OPTION = 2`. Không có thay đổi cấu trúc dữ liệu; các chứng từ đã phát hành theo quy tắc mới giữ nguyên (không tính lại).

### 10.1. Rủi ro

| Rủi ro | Mức | Giảm thiểu |
|---|---|---|
| Lệch DLL/cấu hình client–server ⇒ không thu được tiền | Cao | Triển khai DLL trước, bật cấu hình sau; thử 1 ca thật trước khi mở toàn bộ quầy |
| `TDL_BILL_OPTION` hồ sơ dở dang chưa đồng bộ ⇒ tách sai | Cao | Script §7.3 (2) chạy ngay trước khi bật |
| Hiểu sai `null` vs `0` của `BILL_OPTION` ⇒ dịch vụ nhảy sai sổ | Cao | SQL §2.4 là tiên quyết; kiểm thử ca #1, #3, #9 đầu tiên |
| Mẫu bảng kê 697 yêu cầu chỉ tiêu ngoài 2 cột hiện có | Trung bình | Chốt mẫu trước bước 4 |
| Hồ sơ đã thu 1 sổ theo 115 cũ, thu tiếp theo quy tắc mới | Trung bình | Bật ngoài giờ; ưu tiên hoàn tất hồ sơ trong ngày |

---

## 11. Tình trạng triển khai

Đã lập trình theo thiết kế trên, ngày 12/08/2026.

| # | File | Thay đổi |
|---|---|---|
| 1 | `MOS.LibraryBillTwoBook/Calculator/BillCalcFields.cs` | **Mới** – chuẩn hóa dữ liệu đầu vào, map tường minh, không dùng AutoMapper |
| 2 | `MOS.LibraryBillTwoBook/Calculator/Hcm115Nq399Calculator.cs` | **Mới** – ma trận 8 bước + ghi chi tiết 697 cho preview |
| 3 | `MOS.LibraryBillTwoBook/Calculator/BillCalculatorFactory.cs` | Thêm `case 5` |
| 4 | `MOS.LibraryBillTwoBook/MOS.LibraryBillTwoBook.csproj` | Khai báo 2 file mới (project .NET Framework cần khai báo tường minh) |
| 5 | `MOS.MANAGER/Config/CFG/HisTransactionCFG.cs` | Thêm `ENUM_BILL_OPTION.HCM_115_NQ399 = 5` |
| 6 | `MOS.MANAGER/.../BillTwoBook/HisTransactionBillTwoBookCreate.cs` | Whitelist cấu hình đổi sang `Enum.IsDefined`; xóa dead code `priceProcessor`; `ProcessSereServBill` nhận thêm `existsSereServBill`; thêm `SetBangKe697Detail`; bỏ `using MOS.LibraryBillTwoBook` (đã hết chỗ dùng) |

Frontend (repo `hisnguonmo`) – chỉ phần **chọn mẫu in**, không đụng công thức:

| # | File | Thay đổi |
|---|---|---|
| 7 | `HIS.Desktop.Plugins.TransactionBillTwoInOne/Config/HisConfig.cs` | `enum BILL_OPTION`: thêm `NTP = 4`, `HCM_115_NQ399 = 5` |
| 8 | `HIS.Desktop.Plugins.TransactionBillTwoInOne/frmTransactionBillTwoInOne__Plus__Button.cs` | 2 điều kiện chọn mẫu in (biên lai, hóa đơn): thêm `HCM_115_NQ399` |
| 9 | `HIS.Desktop.Plugins.TransactionList/Config/HisConfigCFG.cs` | `enum BILL_OPTION`: thêm `NTP = 4`, `HCM_115_NQ399 = 5` |
| 10 | `HIS.Desktop.Plugins.TransactionList/frmTransactionList__Plus__Print.cs` | Điều kiện chọn mẫu in: thêm `HCM_115_NQ399` |
| 11 | `HIS.Desktop.Plugins.ExpMestSaleTransactionList/Config/HisConfigCFG.cs` | `enum BILL_OPTION`: thêm `NTP = 4`, `HCM_115_NQ399 = 5` |
| 12 | `HIS.Desktop.Plugins.ExpMestSaleTransactionList/frmExpMestSaleTransactionList__Plus_Print.cs` | Điều kiện chọn mẫu in: thêm `HCM_115_NQ399` |

### 11.1. Kết quả kiểm tra biên dịch

- `MOS.LibraryBillTwoBook`: **build thành công, 0 cảnh báo, 0 lỗi**.
- `MOS.MANAGER`: **0 lỗi và 0 cảnh báo tại các file thuộc việc này**. Tại thời điểm 12/08/2026 toàn project chưa build được do **3 lỗi có sẵn, không liên quan việc 54227** (đến 13/08/2026 đã được xử lý – xem §11.5 mục 1):

```
HisDispense\Handler\Confirm\ExpMestMedicineProcessor.cs(65,53): error CS1501
HisDispense\Handler\Confirm\ExpMestMaterialProcessor.cs(65,53):  error CS1501
HisDispense\Packing\Confirm\ExpMestMaterialProcessor.cs(65,53):  error CS1501
    No overload for method 'GenSql' takes 3 arguments
```

Nguyên nhân: `HisMedicineBeanExport.GenSql(List<long>, long)` và `HisMaterialBeanExport.GenSql(List<long>, long)` chỉ nhận **2** tham số, nhưng 3 nơi gọi truyền thêm `sqlParams` (3 tham số) – dấu hiệu của một thay đổi khác đang làm dở trong working copy. **Cần người phụ trách phần cấp phát/xuất kho xử lý**, không nằm trong phạm vi việc 54227.

- Frontend: **chưa build được trong checkout hiện tại**, cũng do lỗi có sẵn không liên quan việc này. Project phụ thuộc `HIS.Desktop.Utilities` không resolve được `Inventec.Common.FlexCelPrint` vì DLL này phụ thuộc gián tiếp `HIS.Desktop.Utility` đã build cho **.NET 4.5.2** trong khi project target **.NET 4.5** (`warning MSB3275` → `error CS0234` tại `FormBase.cs`). Các sửa đổi frontend của việc này đã được đối chiếu thủ công: mỗi `enum BILL_OPTION` khai báo `HCM_115_NQ399 = 5` nằm đúng lớp cấu hình mà điều kiện tương ứng tham chiếu (3/3 plugin).

### 11.2. Kết quả kiểm chứng công thức

Chạy trực tiếp calculator vừa build (giá NQ/BHYT 500.000; giá dịch vụ 1.200.000; BHYT chi trả 400.000; đồng chi trả 100.000) – **19/19 ca đúng** (bổ sung 2 ca DSA ngày 14/08 và 3 ca vật tư / vượt trần ngày 15/08/2026):

| # | Ca | Sổ viện phí | Sổ dịch vụ | Dòng ma trận |
|---|---|---|---|---|
| 1 | BHYT + phụ thu | 100.000 | 700.000 | 4 |
| 2 | Thu phí + phụ thu, không đánh dấu | 0 | 1.200.000 | 7 |
| 3 | Thu phí + phụ thu, `BILL_OPTION = 2` | 500.000 | 700.000 | 6 |
| 4 | Thuốc nội viện của BN VIP | 200.000 | 0 | 3 |
| 5 | Tiền khám VIP | 0 | 300.000 | 5 |
| 6 | Suất ăn, BN thu phí, `BILL_OPTION = 0` | 0 | 60.000 | 2 |
| 7 | Thuốc kinh doanh, `BILL_OPTION = 0` | 0 | 100.000 | 2 |
| 8 | Giá thu = giá NQ, thu phí | 500.000 | 0 | 8 |
| 9 | `BILL_OPTION = 1` ép về sổ viện phí | 800.000 | 0 | 1 |
| 10 | BHYT miễn đồng chi trả, không phụ thu | 300.000 | 0 | 8 |
| 11 | BHYT miễn đồng chi trả, có phụ thu | 0 | 700.000 | 7 |
| 12 | BHYT + phụ thu, đồng chi trả 800.000 / BN trả 2.000.000 (kiểm chứng dòng 4; riêng DSA nay dùng `BILL_OPTION = 1` nên đi theo dòng 1) | 800.000 | 1.200.000 | 4 |
| 13 | BHYT chi trả 100% | 0 | 0 | – |
| 14 | Thuốc BHYT, BN chỉ trả đồng chi trả | 50.000 | 0 | 3 |
| 15 | **DSA `BILL_OPTION = 1`**, BHYT + phụ thu (BN trả 2.000.000, đồng chi trả 800.000) | 2.000.000 | 0 | 1 |
| 16 | **DSA `BILL_OPTION = 1`**, thu phí + phụ thu (BN trả 1.500.000) | 1.500.000 | 0 | 1 |
| 17 | **Stent VTTH của BN BHYT** (BN trả 15.150.000, đồng chi trả 7.200.000) – đúng ca trên màn hình thực tế | 15.150.000 | 0 | 3 |
| 18 | Stent VTTH của BN BHYT **có cả phụ thu** | 15.150.000 | 0 | 3 |
| 19 | DVKT BHYT **không phụ thu**, BN trả 300.000 / đồng chi trả 100.000 | 300.000 | 0 | 8 |

Cột chi tiết bảng kê 697 trên dòng sổ viện phí cũng được kiểm tra: ca 1 cho `PATIENT_BHYT_PRICE` = 100.000 / `PATIENT_PAY_PRICE` = 0; ca 9 cho 100.000 / 700.000; ca 12 cho 800.000 / 0; **ca 17 cho 7.200.000 / 7.950.000** – dồn cả dòng về sổ viện phí nhưng vẫn tách đúng đồng chi trả và phần tự trả.

### 11.3. Build và triển khai DLL (đã thực hiện 13/08/2026)

`MOS.LibraryBillTwoBook` build lại ở cấu hình **Release** (Rebuild, 0 cảnh báo 0 lỗi) và đã thả vào các vị trí frontend đang dùng:

| Vị trí | Vai trò | Trước | Sau |
|---|---|---|---|
| `e:\IVT DEV\FRONTEND\LIB\MOS\MOS.LibraryBillTwoBook.dll` | Tham chiếu biên dịch của plugin (`HintPath` trong csproj) | 14.336 bytes, 01/06/2026 | 14.848 bytes, 13/08/2026 |
| `...\hisnguonmo\HIS\HIS.Desktop\bin\Debug\ReferencedAssemblies\MOS.LibraryBillTwoBook.dll` | Runtime của app desktop khi chạy môi trường dev | 14.336 bytes, 29/06/2026 | 14.848 bytes, 13/08/2026 |

Bản cũ được sao lưu trước khi ghi đè. Kiểm chứng trên chính DLL đã thả (nạp assembly và gọi factory):

```
option 1 -> CtoTWCalculator        option 4 -> NtpCalculator
option 2 -> Hcm115Calculator       option 5 -> Hcm115Nq399Calculator
option 3 -> QbhCubaCalculator      option 6 -> throw "Khong lay duoc cau hinh thanh toan hai so"
```

Các vị trí **không cần thả** vì đã tự cập nhật khi build backend: `MOS.API\bin`, `MOS.MANAGER\bin\Debug`, `MOS.QuartzScheduler\bin\Debug` (đã kiểm tra: đều chứa `Hcm115Nq399Calculator`).
Vị trí **cố tình không chạm**: `e:\svn\IMSys\RELEASE\MOS\MOS.LibraryBillTwoBook.dll` (bản 11/2024, thuộc quy trình phát hành cho hệ thống khác) và các thư mục `obj\`, `PackageTmp\`.

### 11.4. Frontend: build và triển khai 3 plugin (đã thực hiện 13/08/2026)

Cả 3 plugin đã **build thành công** và đã thả vào thư mục app nạp plugin:

| Plugin | Kết quả build | Đã thả vào `HIS.Desktop\bin\Debug\Plugins\Module\` | Trước |
|---|---|---|---|
| `HIS.Desktop.Plugins.TransactionBillTwoInOne` | OK, 342 KB | 13/08/2026 11:13 | 339 KB, 02/07/2026 |
| `HIS.Desktop.Plugins.TransactionList` | OK, 331 KB | 13/08/2026 11:17 | 323 KB, 06/07/2026 |
| `HIS.Desktop.Plugins.ExpMestSaleTransactionList` | OK, 135 KB | 13/08/2026 11:16 | 135 KB, 29/06/2026 |

Bản cũ đã sao lưu. Kiểm chứng cuối: cả 3 DLL plugin đều chứa `HCM_115_NQ399`, và `ReferencedAssemblies\MOS.LibraryBillTwoBook.dll` chứa `Hcm115Nq399Calculator`.

#### Công thức build (checkout này không build được theo cách thông thường)

Checkout frontend có **4 vướng mắc có sẵn**, không liên quan việc 54227. Tất cả đã xử lý được **mà không sửa file nào trong repo**, bằng cách truyền tham số lúc build:

```
MSBuild <plugin>.csproj
  /p:Configuration=Debug
  /p:TargetFrameworkVersion=v4.5.2
  /p:PostBuildEvent=
  /p:CustomAfterMicrosoftCommonTargets=<đường dẫn>\SkipMissingLicx.targets
  /m
```

| # | Vướng mắc | Cách xử lý |
|---|---|---|
| 1 | **Lệch target framework**: `HIS.Desktop.Utilities` target .NET 4.5 nhưng `Inventec.Common.FlexCelPrint.dll` phụ thuộc gián tiếp `HIS.Desktop.Utility` đã build cho .NET 4.5.2 (`MSB3275` → `CS0234` ở `FormBase.cs`) | `/p:TargetFrameworkVersion=v4.5.2` – build cả cây ở 4.5.2, khớp với binary đang lưu hành |
| 2 | **Thiếu `Properties\licenses.licx`**: 810 csproj khai báo, chỉ ~5 file tồn tại ⇒ `error LC0000` | Target `ClaudeDropMissingLicx` bỏ các `EmbeddedResource` `.licx` không tồn tại |
| 3 | **`HintPath` trỏ sai sang thư mục `histest`** (máy dev khác) cho: `HIS.Desktop.Plugins.Library.MedicalExpenseGuarantee`, `Inventec.Common.FlexCelPrint`, `MPS.Processor.Mps000479.PDO`, `ACS.EFMODEL`, `ACS.Filter`, `AutoMapper`, `HIS.Desktop.Plugins.Library.BankHub`, `HIS.UC.Icd`, `log4net`, `MPS`, `MPS.ProcessorBase`… | Target `ClaudeFixHintPaths` + `ClaudeFixHintPathsByName`: khi `HintPath` không tồn tại thì lấy tên file từ chính `HintPath` và tìm lại trong `HIS.Desktop\bin\Debug\ReferencedAssemblies` (và `lib\HIS`, `lib\MPSv2\MPS.PDO`) |
| 4 | **`MPS.Processor.Mps000148.PDO.dll` trong `LIB` cũ hơn source** (thiếu `Mps000148PDO._Treatment`) ⇒ `CS1061` | Build lại project PDO từ repo `MPS` rồi trỏ `HintPath` vào bản mới. Lưu ý project PDO có post-build copy sang `D:\Work\...` của máy khác ⇒ dùng `/p:PostBuildEvent=` để bỏ qua |

File `SkipMissingLicx.targets` chứa các vá trên nằm ngoài repo (thư mục tạm của phiên làm việc). **Nếu nhóm frontend muốn build được lâu dài thì nên xử lý gốc**: sửa `HintPath` sai trong csproj, bổ sung `licenses.licx` vào SVN (hoặc bỏ khai báo), cập nhật `MPS.Processor.Mps000148.PDO.dll` trong `LIB`, và thống nhất target framework.

### 11.5. Bản vá cho branch `MOS_2.408.0` (đã port 13/08/2026)

Toàn bộ thay đổi backend đã được port sang `E:\svn\IMSys\BACKEND\MOS_2.408.0` để tạo bản vá phát hành. 6 file:

| # | File | Loại |
|---|---|---|
| 1 | `MOS.LibraryBillTwoBook\Calculator\BillCalcFields.cs` | Thêm mới |
| 2 | `MOS.LibraryBillTwoBook\Calculator\Hcm115Nq399Calculator.cs` | Thêm mới |
| 3 | `MOS.LibraryBillTwoBook\Calculator\BillCalculatorFactory.cs` | Thêm `case 5` |
| 4 | `MOS.LibraryBillTwoBook\MOS.LibraryBillTwoBook.csproj` | Khai báo 2 file mới |
| 5 | `MOS.MANAGER\Config\CFG\HisTransactionCFG.cs` | Thêm `ENUM_BILL_OPTION.HCM_115_NQ399 = 5` |
| 6 | `MOS.MANAGER\...\BillTwoBook\HisTransactionBillTwoBookCreate.cs` | 6 điểm: bỏ `using MOS.LibraryBillTwoBook`; whitelist → `Enum.IsDefined`; xóa dead code `priceProcessor`; `ProcessSereServBill` nhận thêm `existsSereServBill`; thêm `SetBangKe697Detail`; **thêm `GetCopayAmount`** |

**Khác biệt so với bản trên trunk:** branch 2.408.0 chưa có hàm `GetCopayAmount` (hàm này thuộc tính năng "hoãn thu đồng chi trả" chỉ có trên trunk), nên bản vá **tự chứa** hàm đó – không kéo theo tính năng khác của trunk.

**Kết quả kiểm chứng trên branch:**
- `MOS.LibraryBillTwoBook` (Release, Rebuild): **build thành công, 0 lỗi 0 cảnh báo**.
- Bộ ca §9.1 chạy trên DLL build từ branch: **đúng toàn bộ**, khớp từng số với bản trunk.
- `MOS.MANAGER`: **0 lỗi và 0 cảnh báo ở các file thuộc việc này**; toàn project chưa build được do **58 lỗi có sẵn không liên quan** – thiếu entity `HIS_ECDS_MALARIA_MEDICINE`, `HIS_ECDS_TRAVEL_HISTORY` trong `MOS.EFMODEL` của branch (nhóm `HisEcdsMalariaMedicine`, `HisEcdsTravelHistory`). Cần người phụ trách ECDS xử lý mới build ra được `MOS.MANAGER.dll` cho bản vá.

**Điều kiện tiên quyết khi phát hành bản vá này** – branch 2.408.0 **không có** hai cấu hình `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.ALLOW_COLLECT_SHORTFALL` và `...COPAY_AFTER_TREATMENT_FINISH`, trong khi frontend hiện tại **đọc và áp dụng cả hai** (`HisConfig.cs:51-123`, có chú thích "PHẢI khớp với HisTransactionCFG… bên MOS"). Vì vậy khi chạy backend 2.408.0 với frontend hiện tại, **hai cấu hình này phải để TẮT**; nếu bật, frontend trừ phần đã thu theo từng sổ / hoãn thu đồng chi trả mà backend không làm ⇒ lệch tiền ⇒ server chặn giao dịch.

### 11.6. Việc còn lại trước khi bật cấu hình

1. ~~Chờ 3 lỗi có sẵn ở `HisDispense` được xử lý~~ – **đã xong**: working copy nay có overload `GenSql(List<long>, long, Dictionary<string, object>)` và nơi gọi đã đưa về 2 tham số ⇒ `MOS.MANAGER` build được (bản trong `MOS.API\bin` build lúc 10:34 ngày 13/08/2026).
2. ~~Triển khai DLL `MOS.LibraryBillTwoBook` cho frontend~~ – **đã xong** (§11.3).
3. **Build 3 plugin frontend** trên máy build của nhóm và thả vào `Plugins\Module` (§11.4).
4. Xác nhận ngữ nghĩa `BILL_OPTION` (§2.4) và hai giả định ở §13.
5. Cấu hình danh mục dịch vụ + chạy script §7.3.
6. Bổ sung mẫu in bảng kê 697 ở MPS (§8.4).

---

## 12. Nội dung mô tả cấu hình `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION` (509)

Phần bổ sung cho mô tả cấu hình, viết cùng văn phong với các giá trị 1–4 đang có:

> **5: Hcm115Nq399 — Tính theo mô hình Bệnh viện 115 HCM theo NQ 399/NQ 11, đáp ứng bảng kê 697. Quyết định dựa trên cấu hình hóa đơn của từng dịch vụ trong danh mục (Hóa đơn thường/Hóa đơn dịch vụ/Tách chênh lệch vào hóa đơn dịch vụ), xét lần lượt:**
> - Dịch vụ đánh dấu Hóa đơn thường (vận chuyển người bệnh, kỹ thuật cao DSA, dịch vụ bệnh viện chỉ định ngoại lệ): toàn bộ vào biên lai.
> - Dịch vụ đánh dấu Hóa đơn dịch vụ (suất ăn dinh dưỡng, thuốc - vật tư kinh doanh tại nhà thuốc): toàn bộ vào hóa đơn.
> - Thuốc, vật tư y tế, máu và chế phẩm máu không kinh doanh: toàn bộ vào biên lai, áp dụng cho mọi đối tượng thanh toán, kể cả phần vượt trần (gói vật tư tiêu hao, stent của kỹ thuật cao).
> - BN BHYT có thu chênh lệch (có đối tượng phụ thu hoặc dịch vụ đánh dấu tách): phần đồng chi trả theo giá BHYT vào biên lai, phần chênh lệch vào hóa đơn.
> - BN không thuộc nhóm BHYT, viện phí và nhóm không phải hóa đơn dịch vụ (BN dịch vụ, VIP, yêu cầu): tiền khám và các dịch vụ còn lại vào hóa đơn.
> - BN có đối tượng phụ thu và dịch vụ đánh dấu Tách chênh lệch vào hóa đơn dịch vụ (phẫu thuật yêu cầu): so sánh giá BN với giá trần; phần trong trần vào biên lai, phần vượt vào hóa đơn.
> - BN có đối tượng phụ thu nhưng dịch vụ không đánh dấu tách (giường dịch vụ): toàn bộ vào hóa đơn.
> - Các trường hợp còn lại, gồm cả phần BN tự trả ngoài phạm vi BHYT của dịch vụ không phụ thu: toàn bộ vào biên lai.
> - Ngoài ra ghi tách phần đồng chi trả BHYT và phần BN tự trả trên từng dòng chứng từ để in bảng kê 697.

### 12.1. Câu lệnh cập nhật mô tả cấu hình (Oracle)

Nội dung mô tả được lưu ở `HIS_CONFIG.DESCRIPTION` (kiểu **CLOB**), không có trong mã nguồn. Câu lệnh dưới đây **fix cứng nguyên văn** phần mô tả của giá trị 1–4 đang dùng và bổ sung giá trị 5; bản đầy đủ nằm ở file `docs/54227_Config509_Description.sql`.

Hai điểm kỹ thuật cần lưu ý:

- Kết quả dài **3.340 ký tự / 4.292 byte UTF-8**. Cột là CLOB nên chứa được, **nhưng** phép nối các chuỗi *literal* được Oracle tính trong miền `VARCHAR2` (tối đa 4.000 byte, hoặc 32.767 khi `MAX_STRING_SIZE=EXTENDED`) ⇒ nếu không bọc `TO_CLOB()` cho literal đầu tiên sẽ gặp **`ORA-01489: result of string concatenation is too long`**.
- Ngắt dòng dùng `CHR(13) || CHR(10)` giống các key cấu hình khác của hệ thống.

```sql
-- Viec 54227 - BVND 115: cap nhat mo ta cau hinh he thong 509
-- Key: MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION
-- Noi dung cu (gia tri 1..4) duoc fix cung nguyen van, bo sung gia tri 5.
-- DESCRIPTION la CLOB. Literal dau tien boc TO_CLOB() vi phep noi cac chuoi literal
-- tinh trong mien VARCHAR2 (toi da 4000 byte) => khong boc se gap ORA-01489.
-- Do dai ket qua: 3340 ky tu / 4292 byte UTF-8.

UPDATE HIS_CONFIG SET
description =
  TO_CLOB('Cấu hình phương án tách tiền vào hóa đơn/biên lai khi thanh toán theo mô hình từng bệnh viện.')
  || CHR(13) || CHR(10) || '1: CtoTW — Tính theo mô hình Bệnh viện Cần Thơ.'
  || CHR(13) || CHR(10) || '- BN dịch vụ, bao gồm cả trường hợp đối tượng phụ thu là dịch vụ: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại khám, BN BHYT, giá BN vượt giá BHYT: phần BHYT vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại giường, BN BHYT, giá BN vượt giá BHYT: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại: toàn bộ vào biên lai; nếu giá BN vượt giá BHYT thì tách phần BHYT chi trả và phần BN tự trả.'
  || CHR(13) || CHR(10) || '2: Hcm115 — Tính theo mô hình Bệnh viện 115 HCM.'
  || CHR(13) || CHR(10) || '- BN BHYT hoặc viện phí, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN thuộc nhóm không phải hóa đơn dịch vụ, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN không thuộc các nhóm trên: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu: so sánh giá BN với giá trần; nếu vượt giá trần thì phần trong trần vào biên lai, phần vượt vào hóa đơn; nếu không vượt thì toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '3: QbhCuba — Tính theo mô hình Bệnh viện Cuba Quảng Bình.'
  || CHR(13) || CHR(10) || '- BN không phải BHYT và không phải viện phí: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN viện phí, không có đối tượng phụ thu: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN viện phí, có đối tượng phụ thu: so sánh giá BN với giá trần; nếu vượt giá trần thì phần trong trần vào biên lai, phần vượt vào hóa đơn; nếu không vượt thì toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN BHYT, có đối tượng phụ thu hoặc dịch vụ loại giường/khám: so sánh giá BN với giá BHYT, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN BHYT còn lại: toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '4: NTP — Tính theo mô hình Bệnh viện Nguyễn Tri Phương.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu hoặc loại BN là dịch vụ: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại khám, BN BHYT, giá BN vượt giá BHYT: phần BHYT chi trả vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ loại giường, BN BHYT, giá BN vượt giá BHYT: toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại: toàn bộ vào biên lai; nếu giá BN vượt giá BHYT thì tách phần BHYT chi trả và phần BN tự trả.'
  || CHR(13) || CHR(10) || '5: Hcm115Nq399 — Tính theo mô hình Bệnh viện 115 HCM theo NQ 399/NQ 11, đáp ứng bảng kê 697. Quyết định dựa trên cấu hình hóa đơn của từng dịch vụ trong danh mục (Hóa đơn thường/Hóa đơn dịch vụ/Tách chênh lệch vào hóa đơn dịch vụ), xét lần lượt:'
  || CHR(13) || CHR(10) || '- Dịch vụ đánh dấu Hóa đơn thường (vận chuyển người bệnh, thuốc - vật tư nội viện, dịch vụ bệnh viện chỉ định ngoại lệ): toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- BN BHYT có phát sinh đồng chi trả: phần đồng chi trả theo giá BHYT vào biên lai, phần còn lại (chênh lệch, ngoài phạm vi BHYT) vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Dịch vụ đánh dấu Hóa đơn dịch vụ (suất ăn dinh dưỡng, thuốc - vật tư kinh doanh tại nhà thuốc): toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN không thuộc nhóm BHYT, viện phí và nhóm không phải hóa đơn dịch vụ (BN dịch vụ, VIP, yêu cầu): thuốc, vật tư y tế, máu và chế phẩm máu vào biên lai; các dịch vụ còn lại (tiền khám VIP, tiền khám yêu cầu) vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu và dịch vụ đánh dấu Tách chênh lệch vào hóa đơn dịch vụ (phẫu thuật yêu cầu, kỹ thuật cao DSA): so sánh giá BN với giá trần; phần trong trần vào biên lai, phần vượt vào hóa đơn.'
  || CHR(13) || CHR(10) || '- BN có đối tượng phụ thu nhưng dịch vụ không đánh dấu tách (giường dịch vụ): toàn bộ vào hóa đơn.'
  || CHR(13) || CHR(10) || '- Các trường hợp còn lại (giá thu bằng giá theo nghị quyết, không có đối tượng phụ thu): toàn bộ vào biên lai.'
  || CHR(13) || CHR(10) || '- Ngoài ra ghi tách phần đồng chi trả BHYT và phần BN tự trả trên từng dòng chứng từ để in bảng kê 697.'
WHERE key = 'MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION';
COMMIT;

-- Kiem tra sau khi chay
SELECT LENGTH(description) so_ky_tu, LENGTHB(description) so_byte,
       CASE WHEN INSTR(description, 'Hcm115Nq399') > 0 THEN 'CO' ELSE 'CHUA' END da_co_gia_tri_5
  FROM HIS_CONFIG WHERE key = 'MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION';
```

Kỳ vọng sau khi chạy câu kiểm tra ở cuối: `3445` ký tự / `4436` byte / `CO`.

Nếu chốt sửa theo §3.5 (chỉ tách khi **có phụ thu**) thì dòng mô tả *"BN BHYT có phát sinh đồng chi trả…"* phải đổi thành *"BN BHYT **có phụ thu**: phần đồng chi trả vào biên lai, phần chênh vào hóa đơn"* — sửa đồng thời code, tài liệu và câu SQL này.

Ánh xạ sang ma trận §3 để đối chiếu khi kiểm thử:

| Câu trong mô tả cấu hình | Dòng ma trận §3.3 |
|---|---|
| Dịch vụ "Hóa đơn thường" | 1 |
| Dịch vụ "Hóa đơn dịch vụ" | 2 |
| Thuốc, vật tư, máu không kinh doanh (mọi đối tượng) | 3 |
| BN BHYT có thu chênh lệch | 4 |
| BN dịch vụ/VIP/yêu cầu – tiền khám và dịch vụ còn lại | 5 |
| Có phụ thu + "Tách chênh lệch" | 6 |
| Có phụ thu, không đánh dấu tách | 7 |
| Còn lại (gồm phần tự trả ngoài phạm vi BHYT khi không phụ thu) | 8 |

---

## 13. Giả định đang áp dụng & việc cần chốt

Thiết kế trên đang giả định:
- **(A)** DVKT thông thường tại khu VIP / Yêu cầu ra sổ viện phí bằng **cấu hình từng dịch vụ** (`BILL_OPTION = 1`), không đảo mặc định theo loại dịch vụ. Phương án đảo mặc định (khám → sổ dịch vụ, còn lại → sổ viện phí) ít cấu hình hơn nhưng đổi hành vi cho **toàn bộ** đối tượng dịch vụ và sẽ đẩy sai "mổ dịch vụ đăng ký trực tiếp" về sổ viện phí ⇒ không khuyến nghị.
- **(B)** Ô "hóa đơn thường" do **người quản trị tích trên danh mục dịch vụ**. Nếu BV muốn **thu ngân tích trên từng dòng ở màn thanh toán** thì phát sinh: cột checkbox trên cây dịch vụ (frontend), trường mới trong `HisTransactionBillTwoBookSDO` (danh sách `SERE_SERV_ID` ép về sổ viện phí), truyền vào `BillCalcInput`, ghi vết người tích ⇒ **bắt buộc sửa frontend**, ngoài phạm vi bản thiết kế này.

Việc cần chốt, theo mức độ chặn:

1. Giả định **(B)** – ai tích "hóa đơn thường", ở đâu.
3. Giả định **(A)** – cách xử lý DVKT tại khu VIP / Yêu cầu.
4. Kết quả SQL §2.4 (`null` hay `0` là "Hóa đơn dịch vụ").
5. DSA: xác nhận **toàn bộ** chi phí DSA ra sổ viện phí (cấu hình `BILL_OPTION = 1`, theo bản sửa 14/08/2026); phần vượt trần 45 tháng lương cơ sở đã nằm trong `VIR_TOTAL_PATIENT_PRICE_BHYT`; "gói VTTH" là các dòng sere_serv riêng.
6. Mẫu bảng kê 697 – xác nhận dùng 4 mẫu sẵn có `MPS000508`–`MPS000511` (đã làm theo PTTK 2689, lấy số liệu theo dịch vụ) hay cần mẫu mới đọc 2 cột chi tiết theo chứng từ (§8.4).
7. BN **BHYT có phụ thu VIP / Yêu cầu**: xác nhận đồng chi trả vẫn ra sổ viện phí, phần theo giá VIP ra sổ dịch vụ.
8. Đối tượng thanh toán là **Dịch vụ** (không phụ thu, ví dụ mổ dịch vụ đăng ký trực tiếp): xác nhận vẫn ra sổ dịch vụ như hành vi hiện tại.
