# TÀI LIỆU THIẾT KẾ NGHIỆP VỤ
## Việc 54227 – BVND 115: Option tách tiền vào hóa đơn / biên lai, đáp ứng bảng kê 697

| Thông tin | Nội dung |
|---|---|
| Mã việc | 54227 |
| Đơn vị | Bệnh viện Nhân dân 115 – Phòng Tài chính Kế toán |
| Cấu hình liên quan | Cấu hình hệ thống **509** – `MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION`, thêm giá trị **5** |
| Cơ sở pháp lý áp dụng giá | Nghị quyết 399/NQ-HĐND; Nghị quyết 11/NQ-HĐND (sửa đổi Điều 3 NQ 399) |
| Tài liệu kỹ thuật kèm theo | 54227_B_KyThuat_ThanhToanHaiSo_Option5 |

---

## 1. Mục đích

Bổ sung một **cách tính tách tiền thanh toán hai sổ** mới cho BVND 115, dựa trên cách tính hai sổ hiện có của bệnh viện, nhằm:

1. Thể hiện đúng chủ trương của Phòng Tài chính Kế toán: chi phí theo giá quy định của Nhà nước ra **sổ hóa đơn viện phí**, chi phí mang tính dịch vụ – kinh doanh – phần chênh lệch ra **sổ hóa đơn dịch vụ**.
2. Cho phép bệnh viện **chủ động cấu hình từng dịch vụ** thuộc sổ nào, thay vì phần mềm quyết định cứng theo đối tượng thanh toán.
3. Lưu đủ dữ liệu chi tiết *đồng chi trả BHYT* và *phần bệnh nhân tự trả* trên từng dòng chứng từ để in được **bảng kê 697**.

Cách tính hiện tại **không bị thay đổi**. Cách tính mới chỉ có hiệu lực khi bệnh viện bật cấu hình 509 sang giá trị mới, và có thể quay lại cách tính cũ bất cứ lúc nào.

---

## 2. Thuật ngữ và cách hiểu trong phần mềm

| Thuật ngữ nghiệp vụ | Tương ứng trong phần mềm |
|---|---|
| PTBL – Phiếu thu biên lai (Hóa đơn bán hàng / 2K26TBL) | **Sổ hóa đơn viện phí** |
| PTHĐ – Phiếu thu hóa đơn (2K26TDV) | **Sổ hóa đơn dịch vụ** |
| PTT – Phiếu thu tiền (2K26TNT), nhà thuốc | Dùng **cùng sổ hóa đơn dịch vụ** (hệ thống chỉ cần 2 sổ) |
| Giá NQ = giá BHYT | Giá của đối tượng thanh toán BHYT trong chính sách giá |
| Giá thu phí | Giá của đối tượng thanh toán Thu phí (viện phí) |
| Giá dịch vụ / giá VIP / giá yêu cầu (cao hơn giá NQ) | Giá của **đối tượng phụ thu** gán trên dòng chỉ định |
| Phần đồng chi trả theo giá BHYT | Phần bệnh nhân trả trong phạm vi BHYT (đã bao gồm phần vượt trần, ví dụ vượt 45 tháng lương cơ sở của kỹ thuật cao) |
| Phần chênh lệch | Giá dịch vụ − giá BHYT (hoặc − giá thu phí), chỉ tính khi lớn hơn 0 |
| "Hóa đơn thường" | Ô đánh dấu trên **danh mục dịch vụ**: dịch vụ này luôn xuất sổ hóa đơn viện phí |
| "Có thu chênh lệch" | Trên dòng chỉ định **có gán đối tượng phụ thu** |
| "Không thu chênh lệch" | Không gán đối tượng phụ thu, hoặc dịch vụ BHYT được đánh dấu "không tính giá chênh lệch" (giá thu = giá BHYT) |

---

## 3. Luồng nghiệp vụ hiện tại với cấu hình 2 (Hcm115)

### 3.1. Trình tự thao tác

| Bước | Ai làm | Nội dung |
|---|---|---|
| 1 | Thu ngân | Mở màn hình Thanh toán viện phí hai sổ, tìm bệnh nhân theo mã điều trị |
| 2 | Phần mềm | Tải danh sách dịch vụ phải thu của hồ sơ; bỏ dịch vụ không thu tiền, không thực hiện, dịch vụ thuộc gói bệnh nhân đã trả, và dịch vụ đã có chứng từ chưa hủy |
| 3 | Phần mềm | **Với từng dịch vụ**, tự tách thành hai cột tiền: phần vào *sổ hóa đơn viện phí* và phần vào *sổ hóa đơn dịch vụ* theo quy tắc ở mục 3.4 |
| 4 | Thu ngân | Tích chọn các dịch vụ cần thu; phần mềm cộng "Số tiền" và "Cần thu" riêng cho từng sổ |
| 5 | Thu ngân | Nhập sổ và số biên lai, sổ và số hóa đơn, hình thức thanh toán (một hoặc nhiều hình thức mỗi sổ), miễn giảm – chiết khấu (một hoặc nhiều dòng), quỹ chi trả, lý do giao dịch, thông tin người mua (mã số thuế, tài khoản, tổ chức) nếu cần |
| 6 | Phần mềm | Nếu hồ sơ còn tiền tạm ứng: tính **kết chuyển** – dùng tiền hiện dư bù vào số phải thu, trừ hết sổ viện phí trước rồi mới sang sổ dịch vụ; "Cần thu" là phần còn lại sau kết chuyển |
| 7 | Thu ngân | Bấm Lưu |
| 8 | Phần mềm | Kiểm tra điều kiện (mục 3.2). Nếu hợp lệ: tạo **1–2 chứng từ trong cùng một lần lưu** – một trên sổ viện phí, một trên sổ dịch vụ; hai chứng từ mang cùng mã phiên để nhận biết là một cặp |
| 9 | Phần mềm | Ghi nhận từng dịch vụ thuộc chứng từ nào (để biết dịch vụ đã thu ở sổ nào, phục vụ hủy chứng từ, thu bổ sung, bảng kê) |
| 10 | Phần mềm | Cập nhật mã số thuế / tài khoản / tổ chức vào hồ sơ bệnh nhân nếu thu ngân có nhập |
| 11 | Phần mềm | Nếu tích "Tự động hoàn ứng", hồ sơ đã kết thúc và còn dư tiền tạm ứng: tự tạo **phiếu hoàn ứng** trên sổ hoàn ứng đã chọn |
| 12 | Phần mềm | Nếu bật cấu hình tự động duyệt khóa: hồ sơ đã kết thúc và không còn phải thu thì **tự duyệt khóa viện phí** |
| 13 | Thu ngân | In biên lai và hóa đơn (mô hình 115 dùng mẫu riêng Mps000317 / Mps000318); phát hành hóa đơn điện tử theo từng sổ |
| 14 | Thu ngân | Nếu có sai sót: hủy chứng từ **theo từng sổ**, không bắt buộc hủy cả cặp |

### 3.2. Điều kiện phần mềm kiểm tra khi lưu

- Phòng làm việc phải là phòng thu ngân.
- Hồ sơ không đang được thu ngân khác thanh toán cùng lúc.
- Sổ biên lai và sổ hóa đơn chưa bị khóa, chưa chốt kỳ tài chính.
- Số biên lai và số hóa đơn hợp lệ; nếu dùng tích hợp hệ thống hóa đơn cũ thì phần mềm xin số tự động.
- Tổng tiền chi tiết dịch vụ phải bằng số tiền của chứng từ; miễn giảm cộng quỹ chi trả không vượt số tiền; tiền chuyển khoản hoặc quẹt thẻ không vượt số tiền; thanh toán bằng thẻ bắt buộc có mã giao dịch.
- Dịch vụ chưa bị chốt nợ; tổng tiền đã thu của một dịch vụ không vượt số tiền bệnh nhân phải trả.
- Thời điểm thanh toán không nhỏ hơn giờ ra viện (khi diện điều trị có yêu cầu này).
- Vật tư y tế phải có thông tin hóa đơn nhập.
- **Số tiền màn hình gửi lên phải khớp số tiền phần mềm tính lại ở máy chủ**; lệch quá mức làm tròn thì không cho lưu. Đây là lý do bản cài trên máy thu ngân và cấu hình hệ thống phải đồng bộ với máy chủ.

### 3.3. Những gì không phụ thuộc cách tách tiền

Tổng số tiền bệnh nhân phải trả, tiền tạm ứng, tiền hiện dư, số còn phải thu, hoàn ứng và duyệt khóa viện phí đều tính trên **tổng** – không phụ thuộc việc tiền nằm ở sổ nào. Vì vậy đổi cách tách tiền **không làm đổi số tiền thu của bệnh nhân**, chỉ đổi cơ cấu giữa hai sổ.

### 3.4. Quy tắc tách tiền của cấu hình 2

| Trường hợp | Sổ hóa đơn viện phí | Sổ hóa đơn dịch vụ |
|---|---|---|
| Bệnh nhân BHYT hoặc Thu phí, **không** có đối tượng phụ thu | Toàn bộ | 0 |
| Bệnh nhân thuộc nhóm "không xuất hóa đơn dịch vụ", **không** có phụ thu | Toàn bộ | 0 |
| Bệnh nhân **không** thuộc các nhóm trên (dịch vụ / VIP / yêu cầu) | 0 | Toàn bộ |
| Bệnh nhân Thu phí **có** phụ thu | Phần trong giá thu phí | Phần vượt giá thu phí |
| Bệnh nhân BHYT **có** phụ thu | Phần đồng chi trả BHYT | Phần còn lại |

### 3.5. Bốn điểm cách tính hiện tại chưa đáp ứng

| # | Yêu cầu của bệnh viện | Hiện trạng |
|---|---|---|
| 1 | Cùng là *bệnh nhân thu phí có phụ thu*: **phẫu thuật yêu cầu** phải bóc tách (giá thu phí ra sổ viện phí, chênh lệch ra sổ dịch vụ), nhưng **giường dịch vụ** phải 100% ra sổ dịch vụ | Phần mềm xử lý giống nhau cho cả hai (đều bóc tách) vì không có căn cứ nào phân biệt |
| 2 | Bệnh nhân khu khám VIP / Yêu cầu: **thuốc, vật tư y tế, máu và dịch vụ kỹ thuật thông thường** phải ra sổ viện phí, chỉ tiền khám VIP / yêu cầu ra sổ dịch vụ | Toàn bộ chi phí của bệnh nhân này bị đẩy sang sổ dịch vụ |
| 3 | **Suất ăn dinh dưỡng** và **thuốc / vật tư kinh doanh tại nhà thuốc** phải ra sổ dịch vụ, kể cả khi bệnh nhân là BHYT hoặc Thu phí | Bị đưa về sổ viện phí vì không có phụ thu |
| 4 | Bảng kê 697 cần tách rõ **đồng chi trả BHYT** và **phần bệnh nhân tự trả** trên từng dòng chi phí | Hai chỉ tiêu này không được lưu khi thanh toán |

**Kết luận nghiệp vụ:** điểm số 1 cho thấy không thể phân biệt bằng dữ liệu của bệnh nhân hay đối tượng thanh toán, mà **bắt buộc phải cấu hình theo từng dịch vụ**. Đây là căn cứ chính của thiết kế.

---

## 4. Nguyên tắc của cách tính mới

Cách tính mới xét theo ba nguyên tắc, ưu tiên từ trên xuống:

1. **Bệnh viện có quyền quyết định trước tiên** – dịch vụ nào được tích "hóa đơn thường" trên danh mục thì luôn ra sổ hóa đơn viện phí.
2. **Dịch vụ mang tính kinh doanh luôn ở sổ hóa đơn dịch vụ** – dịch vụ nào được đánh dấu "hóa đơn dịch vụ" trên danh mục thì luôn ra sổ dịch vụ, kể cả bệnh nhân BHYT hoặc Thu phí.
3. **Thuốc, vật tư y tế, máu và chế phẩm máu không kinh doanh luôn ở sổ hóa đơn viện phí** – áp dụng cho **mọi đối tượng bệnh nhân**, kể cả phần vượt trần (gói vật tư tiêu hao, stent của kỹ thuật cao).
4. **Chỉ tách đồng chi trả BHYT khi thực sự có thu chênh lệch** – tức dịch vụ có gán đối tượng phụ thu hoặc được đánh dấu "tách chênh lệch". Khi đó đồng chi trả ra sổ viện phí, phần chênh ra sổ dịch vụ. Nếu không có chênh lệch giá dịch vụ thì phần bệnh nhân tự trả (ngoài phạm vi BHYT, vượt trần) vẫn ở sổ viện phí.

Sau ba nguyên tắc trên, phần còn lại xử lý theo đối tượng thanh toán và việc có gán đối tượng phụ thu hay không.

---

## 5. Quy tắc chi tiết

### 5.1. Hướng 1 – các chi phí vào SỔ HÓA ĐƠN VIỆN PHÍ

| # | Chi phí | Cần cấu hình danh mục |
|---|---|---|
| 1.1 | Dịch vụ không có chênh lệch: toàn bộ chi phí của bệnh nhân BHYT hoặc Thu phí khi giá thu = giá quy định | Không |
| 1.2 | Phần đồng chi trả BHYT của mọi dịch vụ BHYT | Không |
| 1.3 | Phần "trong trần" của dịch vụ có phụ thu: giá gốc / giá BHYT của phẫu thuật yêu cầu, giường dịch vụ (bệnh nhân BHYT) | Không |
| 1.4 | Kỹ thuật cao (DSA): **toàn bộ chi phí** – giá BHYT + gói vật tư tiêu hao + phần chênh lệch so với 45 tháng lương cơ sở + phần chênh lệch giá dịch vụ | Tích "Hóa đơn thường" cho dịch vụ DSA |
| 1.5 | Phần theo giá thu phí của phẫu thuật yêu cầu (bệnh nhân Thu phí) | Tích "Tách chênh lệch" |
| 1.6 | Chi phí vận chuyển người bệnh | Tích "Hóa đơn thường" |
| 1.7 | Thuốc, vật tư y tế **không kinh doanh**, máu, chế phẩm máu nội viện – **mọi đối tượng bệnh nhân, gồm cả phần vượt trần** (gói vật tư tiêu hao, stent của kỹ thuật cao) | Không |
| 1.8 | Khu khám VIP / Yêu cầu: thuốc, vật tư y tế không kinh doanh | Không |
| 1.9 | Khu khám VIP / Yêu cầu: dịch vụ kỹ thuật thông thường theo yêu cầu của bệnh viện | Tích "Hóa đơn thường" |
| 1.10 | Ngoại lệ: dịch vụ có giá thu phí > giá BHYT nhưng bệnh viện muốn xuất sổ viện phí | Tích "Hóa đơn thường" |
| 1.11 | Phần bệnh nhân tự trả ngoài phạm vi BHYT / vượt trần của dịch vụ **không có phụ thu** | Không |

### 5.2. Hướng 2 – các chi phí vào SỔ HÓA ĐƠN DỊCH VỤ

| # | Chi phí | Cần cấu hình danh mục |
|---|---|---|
| 2.1 | Tiền khám VIP (theo giá VIP), tiền khám Yêu cầu (theo giá yêu cầu) | Không |
| 2.2 | Suất ăn dinh dưỡng | Tích "Hóa đơn dịch vụ" |
| 2.3 | Thuốc, vật tư y tế được đánh dấu **kinh doanh** trong danh mục loại, mua tại nhà thuốc bệnh viện | Tích "Hóa đơn dịch vụ" (có thể cập nhật hàng loạt theo dấu "kinh doanh") |
| 2.4 | Phần chênh lệch (lớn hơn 0) của phẫu thuật yêu cầu, giường dịch vụ – tức các dịch vụ **có gán đối tượng phụ thu** | Theo cấu hình ở mục 1.5 |
| 2.5 | Bệnh nhân Thu phí nằm giường dịch vụ: 100% theo giá dịch vụ, không bóc tách | Không (để trống) |

### 5.3. Trình tự xét của phần mềm

Mỗi dòng chi phí được xét lần lượt, dừng lại ở điều kiện khớp đầu tiên:

| Bước | Điều kiện | Sổ hóa đơn viện phí | Sổ hóa đơn dịch vụ |
|---|---|---|---|
| 1 | Dịch vụ được tích **"Hóa đơn thường"** | Toàn bộ | 0 |
| 2 | Dịch vụ được tích **"Hóa đơn dịch vụ"** | 0 | Toàn bộ |
| 3 | Dòng là **thuốc – vật tư y tế – máu – chế phẩm máu** không kinh doanh (**mọi đối tượng bệnh nhân**) | Toàn bộ | 0 |
| 4 | Đối tượng **BHYT** có đồng chi trả **và có thu chênh lệch** (có phụ thu hoặc dịch vụ tích "Tách chênh lệch") | Phần đồng chi trả | Phần chênh lệch |
| 5 | Bệnh nhân khu dịch vụ / VIP / yêu cầu – tiền khám và các dịch vụ còn lại | 0 | Toàn bộ |
| 6 | Dịch vụ được tích **"Tách chênh lệch"** và có đối tượng phụ thu | Phần theo giá đối tượng chính | Phần vượt |
| 7 | Có đối tượng phụ thu (không tích tách) | 0 | Toàn bộ |
| 8 | Các trường hợp còn lại – gồm phần bệnh nhân tự trả ngoài phạm vi BHYT của dịch vụ không phụ thu | Toàn bộ | 0 |

### 5.4. Trường hợp "không thu chênh lệch"

Phần mềm hiểu **"có thu chênh lệch" = trên dòng chỉ định có gán đối tượng phụ thu**. Do đó:

- Đối tượng **Thu phí**, không thu chênh lệch (giá thu phí = giá BHYT): không gán phụ thu ⇒ rơi vào bước 8 ⇒ toàn bộ ra sổ hóa đơn viện phí. Đúng yêu cầu.
- Đối tượng **BHYT**, không thu chênh lệch: dịch vụ được đánh dấu "không tính giá chênh lệch" ngay từ khi chỉ định ⇒ phần bệnh nhân trả đúng bằng đồng chi trả ⇒ bước 2 cho ra sổ dịch vụ bằng 0. Đúng yêu cầu.

Không cần thao tác thêm của thu ngân trong hai trường hợp này.

---

## 6. Ví dụ minh họa bằng số

Giả thiết chung: dịch vụ có giá theo Nghị quyết (giá BHYT) là **500.000**; giá dịch vụ của đối tượng phụ thu là **1.200.000**; BHYT chi trả 80% của 500.000 = **400.000**; đồng chi trả của bệnh nhân = **100.000**.

| Ca | Cách tính hiện tại | Cách tính mới | Thay đổi |
|---|---|---|---|
| Bệnh nhân **BHYT** + phụ thu (bệnh nhân phải trả 800.000) | Viện phí 100.000 / Dịch vụ 700.000 | Viện phí 100.000 / Dịch vụ 700.000 | Không |
| Bệnh nhân **Thu phí** + phụ thu, **giường dịch vụ** (phải trả 1.200.000) | Viện phí 500.000 / Dịch vụ 700.000 | Viện phí 0 / **Dịch vụ 1.200.000** | **Có** |
| Bệnh nhân **Thu phí** + phụ thu, **phẫu thuật yêu cầu** (tích "Tách chênh lệch") | Viện phí 500.000 / Dịch vụ 700.000 | Viện phí 500.000 / Dịch vụ 700.000 | Không |
| Thuốc nội viện của bệnh nhân **khu VIP** (phải trả 200.000) | Viện phí 0 / Dịch vụ 200.000 | **Viện phí 200.000** / Dịch vụ 0 | **Có** |
| Suất ăn của bệnh nhân Thu phí, 60.000 (tích "Hóa đơn dịch vụ") | Viện phí 60.000 / Dịch vụ 0 | Viện phí 0 / **Dịch vụ 60.000** | **Có** |
| Thuốc kinh doanh nhà thuốc, bệnh nhân Thu phí | Viện phí toàn bộ | **Dịch vụ toàn bộ** | **Có** |
| Dịch vụ giá theo Nghị quyết, bệnh nhân Thu phí, không phụ thu | Viện phí toàn bộ | Viện phí toàn bộ | Không |
| Bệnh nhân BHYT không có phụ thu, phần tự trả ngoài phạm vi BHYT 200.000 (thuốc ngoài danh mục, phần vượt trần) | Viện phí 300.000 / Dịch vụ 0 | Viện phí 300.000 / Dịch vụ 0 | Không |
| **Stent của bệnh nhân BHYT** – bệnh nhân trả 15.150.000 gồm 7.200.000 đồng chi trả và 7.950.000 vượt trần | Viện phí 15.150.000 / Dịch vụ 0 | Viện phí 15.150.000 / Dịch vụ 0 | Không |

---

## 6.1. Tổng hợp khác biệt giữa cách tính hiện tại và cách tính mới

Bảng dưới đây tổng hợp theo **tình huống nghiệp vụ** (kết quả được kiểm chứng bằng cách chạy cả hai cách tính trên cùng dữ liệu):

| Tình huống | Cách tính hiện tại | Cách tính mới |
|---|---|---|
| Bệnh nhân BHYT có phụ thu | Đồng chi trả → viện phí; chênh lệch → dịch vụ | **Giữ nguyên** |
| Bệnh nhân Thu phí có phụ thu, dịch vụ **không** đánh dấu tách | Bóc tách theo giá thu phí | **Toàn bộ → sổ dịch vụ** |
| Bệnh nhân Thu phí có phụ thu, dịch vụ đánh dấu **Tách chênh lệch** | Bóc tách theo giá thu phí | **Giữ nguyên** |
| Thuốc, vật tư, máu của bệnh nhân khu VIP / Yêu cầu | Toàn bộ → sổ dịch vụ | **Toàn bộ → sổ viện phí** |
| Tiền khám VIP / Yêu cầu | Toàn bộ → sổ dịch vụ | **Giữ nguyên** |
| Suất ăn dinh dưỡng, thuốc – vật tư kinh doanh (đánh dấu **Hóa đơn dịch vụ**) | Theo đối tượng, thường → sổ viện phí | **Toàn bộ → sổ dịch vụ** |
| Dịch vụ đánh dấu **Hóa đơn thường** | Không có cơ chế này | **Toàn bộ → sổ viện phí**, kể cả phần chênh lệch |
| Dịch vụ giá thu = giá theo nghị quyết, không phụ thu | Toàn bộ → sổ viện phí | **Giữ nguyên** |
| Bệnh nhân BHYT được miễn đồng chi trả, có phụ thu | Toàn bộ → sổ dịch vụ | **Giữ nguyên** |
| Bệnh nhân BHYT **không phụ thu** nhưng tự trả phần ngoài phạm vi BHYT / vượt trần | Toàn bộ → sổ viện phí | **Giữ nguyên** |
| Thuốc, vật tư, máu của bệnh nhân BHYT có đồng chi trả và vượt trần (stent…) | Toàn bộ → sổ viện phí | **Giữ nguyên** |

Điểm cốt lõi: cách tính hiện tại quyết định **theo đối tượng thanh toán**, cách tính mới cho bệnh viện quyết định **theo từng dịch vụ** trên danh mục; phần còn lại phần mềm xử lý như cũ.

---

## 7. Công việc cấu hình của bệnh viện

Trên **danh mục dịch vụ**, ô cấu hình hóa đơn có 3 lựa chọn sẵn có. Nội dung cần rà soát và tích (những nhóm không nêu ở đây thì để trống, phần mềm tự xử lý theo nguyên tắc mục 4):

| Nhóm dịch vụ | Tích lựa chọn | Mục yêu cầu |
|---|---|---|
| Phẫu thuật yêu cầu | Tách chênh lệch vào hóa đơn dịch vụ | 1.5, 2.4 |
| Kỹ thuật cao / DSA | Hóa đơn thường | 1.4 |
| Suất ăn dinh dưỡng | Hóa đơn dịch vụ | 2.2 |
| Thuốc, vật tư y tế kinh doanh (nhà thuốc) | Hóa đơn dịch vụ | 2.3 |
| Vận chuyển người bệnh | Hóa đơn thường | 1.6 |
| Thuốc, vật tư y tế, máu **không kinh doanh** | Để trống – phần mềm tự đưa về sổ viện phí | 1.7, 1.8 |
| Dịch vụ kỹ thuật tại khu VIP / Yêu cầu cần ra sổ viện phí | Hóa đơn thường | 1.9 |
| Dịch vụ bệnh viện chỉ định ngoại lệ ra sổ viện phí | Hóa đơn thường | 1.10 |
| Dịch vụ thường, giường dịch vụ | Để trống | 1.1, 2.5 |

**Lưu ý quan trọng về thời điểm:** thông tin cấu hình được ghi nhận vào dòng chỉ định **tại thời điểm chỉ định dịch vụ**. Vì vậy các hồ sơ đã chỉ định trước khi cấu hình sẽ chưa mang giá trị mới; bộ phận kỹ thuật sẽ chạy chương trình đồng bộ cho các hồ sơ **chưa thanh toán** ngay trước khi bật cấu hình.

---

## 8. Ảnh hưởng nghiệp vụ cần lưu ý

| Nội dung | Ảnh hưởng |
|---|---|
| Số tiền thu của bệnh nhân | **Không đổi tổng số tiền**; chỉ đổi việc tiền nằm ở sổ nào |
| Tạm ứng, kết chuyển, hoàn ứng, duyệt khóa viện phí | Không đổi (tính trên tổng số tiền phải thu) |
| Hóa đơn điện tử | Nội dung hóa đơn của từng sổ sẽ thay đổi theo cách tách mới ⇒ cần nghiệm thu mẫu hóa đơn sau khi bật cấu hình |
| Số hóa đơn / số biên lai | Nhịp sử dụng số của mỗi sổ thay đổi (một sổ dùng nhiều hơn, sổ kia ít hơn) |
| Mẫu in biên lai / hóa đơn | **Giữ nguyên** mẫu bệnh viện đang dùng (Mps000317 / Mps000318). Phần mềm đã được cập nhật để mẫu in không bị đổi khi bật cấu hình mới |
| Báo cáo doanh thu theo sổ | Cơ cấu doanh thu giữa hai sổ dịch chuyển ⇒ **số liệu trước và sau ngày bật cấu hình không so sánh trực tiếp được**. Đề nghị Phòng TCKT ghi nhận mốc ngày bật |
| Bảng kê 697 | Bốn mẫu bảng kê 697/QĐ-BYT **đã có sẵn** trong phần mềm (ngoại trú/nội trú × BHYT/viện phí) và lấy số liệu theo dịch vụ, nên **in ra vẫn đúng** sau khi bật cấu hình mới. Ngoài ra phần mềm lưu thêm hai chỉ tiêu đồng chi trả / tự trả trên từng dòng chứng từ để đối chiếu biên lai – hóa đơn với bảng kê. Nếu Phòng TCKT cần mẫu bảng kê **mới** có hai chỉ tiêu này thì đề nghị cung cấp mẫu chính thức |
| Thu nhiều lần trên cùng một sổ | Vẫn hoạt động; phần đồng chi trả chỉ được ghi nhận một lần, không cộng trùng giữa các lần thu |

---

## 9. Nội dung đề nghị nghiệp vụ xác nhận

| # | Nội dung | Vì sao cần xác nhận |
|---|---|---|
| 1 | Ô "hóa đơn thường" do **người quản trị tích trên danh mục dịch vụ** (áp dụng cho mọi bệnh nhân), hay do **thu ngân tích trên từng dòng ở màn hình thanh toán** (áp dụng theo từng lần thu)? | Hai cách khác nhau về khối lượng công việc: cách thứ hai phải bổ sung giao diện màn thanh toán |
| 2 | Dịch vụ kỹ thuật thông thường tại khu VIP / Yêu cầu ra sổ viện phí bằng cách **tích từng dịch vụ trên danh mục**, hay muốn phần mềm **tự động** đưa mọi chi phí trừ tiền khám về sổ viện phí? | Cách tự động ít cấu hình nhưng sẽ ảnh hưởng cả các trường hợp đăng ký dịch vụ trực tiếp (ví dụ mổ dịch vụ) |
| 3 | Kỹ thuật cao (DSA): xác nhận **toàn bộ** chi phí DSA ra sổ hóa đơn viện phí, kể cả phần chênh lệch giá dịch vụ (theo bản sửa ngày 14/08/2026); "gói vật tư tiêu hao" là các dòng chi phí riêng | Quyết định cách cấu hình danh mục cho DSA: "Hóa đơn thường" thay vì "Tách chênh lệch" |
| 4 | Mẫu bảng kê 697 chính thức | Để chốt các chỉ tiêu cần lưu và triển khai mẫu in |
| 5 | Bệnh nhân **BHYT có phụ thu VIP / Yêu cầu**: xác nhận phần đồng chi trả vẫn ra sổ viện phí, phần theo giá VIP ra sổ dịch vụ | Tránh hiểu khác giữa mục 2.1 và nguyên tắc đồng chi trả |
| 6 | Bệnh nhân đăng ký trực tiếp theo **đối tượng dịch vụ** (không phụ thu, ví dụ mổ dịch vụ): xác nhận vẫn ra sổ hóa đơn dịch vụ như hiện nay | Giữ nguyên hành vi đang chạy |

---

## 10. Kế hoạch triển khai và nghiệm thu

| Bước | Nội dung | Bộ phận thực hiện |
|---|---|---|
| 1 | Xác nhận các nội dung mục 9 | Phòng TCKT |
| 2 | Lập trình và kiểm thử nội bộ | Bộ phận kỹ thuật |
| 3 | Rà soát và tích cấu hình danh mục dịch vụ trên môi trường kiểm thử (theo mục 7) | Phòng TCKT + kỹ thuật |
| 4 | Bật cấu hình trên môi trường kiểm thử, chạy bộ ca kiểm thử (phụ lục) | Kỹ thuật |
| 5 | Nghiệm thu: đối chiếu chứng từ, hóa đơn điện tử và bảng kê 697 in ra với chứng từ mẫu của Phòng TCKT | Phòng TCKT |
| 6 | Triển khai thật: cập nhật chương trình, cấu hình danh mục, đồng bộ dữ liệu, bật cấu hình **ngoài giờ thu ngân** sau khi các hồ sơ trong ngày đã thu xong | Kỹ thuật |
| 7 | Theo dõi tuần đầu: đối chiếu cơ cấu doanh thu hai sổ, số hóa đơn đã dùng | Phòng TCKT |

**Đường lùi:** nếu phát sinh vướng mắc, bộ phận kỹ thuật đặt lại cấu hình về cách tính cũ; các chứng từ đã phát hành theo cách tính mới được giữ nguyên, không tính lại.

---

## Phụ lục – Bộ ca nghiệm thu nghiệp vụ

| # | Tình huống kiểm thử | Kết quả mong đợi | Đạt |
|---|---|---|---|
| 1 | Bệnh nhân BHYT, dịch vụ giá theo Nghị quyết, không phụ thu | Toàn bộ ra sổ viện phí | ☐ |
| 2 | Bệnh nhân BHYT có phụ thu dịch vụ | Đồng chi trả ra sổ viện phí, chênh lệch ra sổ dịch vụ | ☐ |
| 3 | Bệnh nhân Thu phí có phụ thu, giường dịch vụ | Toàn bộ ra sổ dịch vụ | ☐ |
| 4 | Bệnh nhân Thu phí có phụ thu, phẫu thuật yêu cầu | Giá thu phí ra sổ viện phí, chênh lệch ra sổ dịch vụ | ☐ |
| 5 | Bệnh nhân khu VIP: tiền khám VIP | Ra sổ dịch vụ | ☐ |
| 6 | Bệnh nhân khu VIP: thuốc, vật tư, máu nội viện | Ra sổ viện phí | ☐ |
| 6b | **Stent / vật tư tiêu hao của bệnh nhân BHYT có đồng chi trả và vượt trần** | **Toàn bộ ra sổ viện phí** | ☐ |
| 6c | Dịch vụ kỹ thuật của bệnh nhân BHYT **không phụ thu**, bệnh nhân trả nhiều hơn đồng chi trả | **Toàn bộ ra sổ viện phí** | ☐ |
| 7 | Thuốc kinh doanh mua tại nhà thuốc | Ra sổ dịch vụ | ☐ |
| 8 | Suất ăn dinh dưỡng của bệnh nhân Thu phí | Ra sổ dịch vụ | ☐ |
| 9 | Dịch vụ được tích "hóa đơn thường" dù giá thu phí > giá BHYT | Toàn bộ ra sổ viện phí | ☐ |
| 10 | Dịch vụ đánh dấu không tính giá chênh lệch | Toàn bộ ra sổ viện phí | ☐ |
| 11 | Kỹ thuật cao DSA vượt 45 tháng lương cơ sở | **Toàn bộ ra sổ viện phí** – gồm đồng chi trả, phần vượt trần và phần chênh giá dịch vụ | ☐ |
| 12 | Vận chuyển người bệnh | Ra sổ viện phí | ☐ |
| 13 | Thanh toán có kết chuyển tạm ứng | Kết chuyển trừ hết sổ viện phí trước, còn lại sang sổ dịch vụ | ☐ |
| 14 | Thanh toán có hoàn ứng tự động, tự động duyệt khóa viện phí | Hoạt động như hiện nay | ☐ |
| 15 | Thu bổ sung lần hai trên cùng một sổ | Chỉ thu phần còn thiếu, đồng chi trả không bị tính hai lần | ☐ |
| 16 | In bảng kê 697 | Cột đồng chi trả và cột tự trả khớp chứng từ | ☐ |
| 17 | Phát hành hóa đơn điện tử sau khi bật cấu hình | Nội dung hóa đơn khớp chứng từ | ☐ |
