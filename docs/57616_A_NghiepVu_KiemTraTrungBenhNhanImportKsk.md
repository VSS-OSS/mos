# 57616 — Quản lý lịch sử khám chữa bệnh nhiều lần của khách hàng khám sức khỏe theo hợp đồng

**Chức năng:** Nhập khẩu danh sách bệnh nhân khám sức khỏe theo hợp đồng

**Đối tượng sử dụng:** Cán bộ thực hiện import danh sách KSK · Bác sĩ, cán bộ nghiệp vụ tra cứu hồ sơ

---

## 1. Vấn đề đang gặp

Bệnh nhân khám sức khỏe theo hợp đồng được đưa vào phần mềm bằng cách import từ file Excel, không đi
qua quầy tiếp đón. Mỗi lần import, phần mềm sinh một mã bệnh nhân mới cho từng dòng dữ liệu, **không
kiểm tra người đó đã có hồ sơ trên hệ thống hay chưa**.

Hậu quả với một người khám nhiều đợt:

| Đợt khám | Mã bệnh nhân | Dữ liệu chứa |
|---|---|---|
| Tháng 3/2024 | BN0001234 | Chỉ kết quả đợt 3/2024 |
| Tháng 3/2025 | BN0009876 | Chỉ kết quả đợt 3/2025 |
| Tháng 3/2026 | BN0015432 | Chỉ kết quả đợt 3/2026 |

- Không tra cứu được lịch sử khám chữa bệnh: mỗi đợt nằm ở một mã riêng, không liên kết với nhau.
- Không so sánh được kết quả cận lâm sàng giữa các đợt, mất giá trị theo dõi sức khỏe người lao động
  theo thời gian.

---

## 2. Kết quả sau khi sửa

Mỗi người chỉ còn **một mã bệnh nhân duy nhất**, gắn với nhiều mã điều trị tương ứng nhiều đợt khám:

| Mã bệnh nhân | Mã điều trị | Đợt khám |
|---|---|---|
| BN0001234 | DT00045678 | Tháng 3/2024 |
| BN0001234 | DT00098765 | Tháng 3/2025 |
| BN0001234 | DT00154321 | Tháng 3/2026 |

Tra cứu theo mã bệnh nhân sẽ thấy đầy đủ các đợt khám sức khỏe đã import, cùng các lần khám chữa
bệnh khác của người đó tại đơn vị (nếu có).

---

## 3. Phần mềm xác định "cùng một bệnh nhân" như thế nào

Việc kiểm tra chạy **tự động cho từng dòng** trong file import, cán bộ không phải thao tác thêm.
Phạm vi đối chiếu là **toàn bộ bệnh nhân đã có của đơn vị**, không giới hạn theo hợp đồng hay đợt khám.

### 3.1 Thứ tự xét

| Thứ tự | Căn cứ | Điều kiện |
|---|---|---|
| 1 | **Mã bệnh nhân** điền tay trong file | Cột *Mã bệnh nhân* có giá trị và đúng mã trên hệ thống |
| 2 | **Số giấy tờ tùy thân** | Dòng import có số CCCD **hoặc** số CMND trùng với bệnh nhân đã có |

Không thỏa điều kiện nào → phần mềm sinh mã bệnh nhân mới như trước đây.

> **Số giấy tờ tùy thân là căn cứ định danh duy nhất.** CCCD và CMND có giá trị ngang nhau, chỉ
> cần một trong hai. Phần mềm **không** đối chiếu theo Họ tên, Giới tính, Ngày sinh hay Nơi làm việc.
> Dòng nào không có cả hai số thì luôn được sinh mã bệnh nhân mới.

### 3.2 Cách đối chiếu dữ liệu

- Ưu tiên số CCCD; dòng nào không có CCCD thì lấy số CMND.
- Đối chiếu **chéo** cả hai ô: dòng ghi số ở CMND vẫn khớp được bệnh nhân đang lưu số đó ở CCCD,
  và ngược lại.
- Bỏ khoảng trắng thừa ở đầu, cuối và giữa các từ. Không phân biệt chữ hoa, chữ thường.

### 3.3 Hai điểm cần nhớ

**Không có cả CCCD lẫn CMND → luôn là bệnh nhân mới.** Kể cả khi họ tên, giới tính, ngày sinh,
nơi làm việc giống hệt một người đã có trên hệ thống. Phần mềm sẽ ghi cảnh báo cho dòng đó.

**Có CMND mà không có CCCD vẫn đối chiếu bình thường** và không bị cảnh báo.

---

## 4. Các tình huống đặc biệt

| Tình huống | Phần mềm xử lý |
|---|---|
| Trùng CCCD nhưng khác nơi làm việc, hoặc họ tên đã sửa | Vẫn gắn vào mã bệnh nhân đã có — CCCD là căn cứ ưu tiên |
| Một dòng trùng với **nhiều** bệnh nhân đã có (dữ liệu cũ vốn đã trùng) | Gắn vào mã bệnh nhân **được tạo sớm nhất**. Không có cảnh báo riêng cho trường hợp này |
| Trong cùng một file có **nhiều dòng** cùng số giấy tờ | Chỉ nhận dòng đầu tiên. Các dòng còn lại bị loại, có cảnh báo chỉ rõ trùng với dòng số mấy. **Các dòng khác của file vẫn import bình thường** |
| Dòng chỉ có số CMND, không có CCCD | Đối chiếu bình thường theo số CMND. **Không cảnh báo** |
| Dòng có CCCD nhưng bệnh nhân cũ lưu số đó ở ô CMND | Vẫn khớp — phần mềm đối chiếu chéo cả hai ô |
| Dòng không có cả CCCD lẫn CMND | Vẫn import được, sinh mã bệnh nhân mới, kèm cảnh báo |
| Hai dòng trong file đều không có số giấy tờ, thông tin giống hệt nhau | **Cả hai đều được nhận**, mỗi dòng một mã bệnh nhân. Không có căn cứ để coi là trùng |

**Cảnh báo khác với lỗi.** Dòng có cảnh báo vẫn được import, chỉ là đề nghị người dùng xem lại.
Dòng lỗi mới là dòng không import được.

---

## 5. Thông tin bệnh nhân cũ có bị thay đổi không

Khi gắn đợt khám mới vào một mã bệnh nhân đã có, phần mềm **chỉ điền thêm vào những ô đang để trống**
trên hồ sơ cũ: số CCCD, số CMND, nơi làm việc, điện thoại, email, địa chỉ.

Thông tin đã có trên hồ sơ cũ **được giữ nguyên, không bị ghi đè**.

Ví dụ: hồ sơ cũ chưa có số điện thoại, file import lần này có → phần mềm điền vào. Hồ sơ cũ đã có số
điện thoại khác với file import → giữ nguyên số cũ.

Kết quả lâm sàng, kết quả cận lâm sàng của các đợt khám trước **không bị sửa hay ghi đè trong mọi
trường hợp**.

---

## 6. Màn hình sau khi import

Sau khi bấm Lưu, danh sách hiển thị thêm 3 cột ở **cuối bảng**, sau các cột nghiệp vụ:

| Cột | Nội dung |
|---|---|
| **Kết quả** | *Sinh mã bệnh nhân mới* · *Gắn vào mã bệnh nhân đã có* · *Trùng dòng trong file - không nhận* |
| **Mã BN khớp** | Mã bệnh nhân đã có được gắn thêm đợt khám này |
| **Cảnh báo** | Nội dung cảnh báo của dòng, nếu có |

Người dùng đối chiếu kết quả **trực tiếp trên danh sách** qua ba cột này. Phần mềm **không** hiện
hộp thoại tổng hợp sau khi lưu.

Chức năng xuất file nay lấy **cả dòng có cảnh báo**, không chỉ dòng lỗi như trước.

> Trước đây import thành công thì màn hình chỉ báo một câu chung, người dùng không xem lại được từng
> dòng. Nay danh sách luôn được cập nhật, cả khi thành công lẫn khi có lỗi.

---

## 7. Bảy tình huống sử dụng

| # | Tình huống | Kết quả |
|---|---|---|
| 1 | Bệnh nhân chưa từng có hồ sơ | Sinh mã bệnh nhân mới và mã điều trị mới |
| 2 | Đã khám đợt trước, lần này cùng số CCCD | Không sinh mã mới; chỉ sinh mã điều trị của đợt mới và gắn vào mã cũ |
| 3 | Không có CCCD và CMND, trùng đủ 4 thông tin hành chính | **Sinh mã bệnh nhân mới** kèm cảnh báo — xem mục 10 |
| 4 | Không có CCCD và CMND, trùng họ tên + giới tính + ngày sinh nhưng **khác nơi làm việc** | Sinh mã bệnh nhân mới kèm cảnh báo |
| 4b | Đợt trước khai CMND, đợt này khai CCCD (hoặc ngược lại) của cùng một người | Khớp được nếu số khai trùng với một trong hai ô đang lưu trên hồ sơ cũ |
| 5 | Đổi sang hợp đồng của đơn vị mới, cùng số CCCD | Vẫn xác định là một người, gắn vào mã bệnh nhân đã có |
| 6 | File bị nhập lặp, 2 dòng cùng số giấy tờ | Chỉ nhận một dòng, cảnh báo và chỉ rõ dòng trùng còn lại |
| 7 | Bác sĩ tra cứu hồ sơ theo mã bệnh nhân | Hiển thị đầy đủ các đợt khám theo từng mã điều trị, so sánh được kết quả giữa các đợt |

---

## 8. Phạm vi

### Có áp dụng

- Chức năng import danh sách bệnh nhân khám sức khỏe theo hợp đồng.

### Không áp dụng

- Bệnh nhân tiếp đón thông thường tại quầy — quy trình tiếp đón giữ nguyên.
- Không thay đổi cấu trúc mẫu file import và quy trình nghiệp vụ khám sức khỏe theo hợp đồng.
- Không tự động sửa hoặc ghi đè dữ liệu lâm sàng, kết quả cận lâm sàng của các đợt khám trước.
- Không đối chiếu theo Họ tên, Giới tính, Ngày sinh, Nơi làm việc. Chỉ dùng số CCCD/CMND và mã bệnh nhân nhập tay.

---

## 9. Lưu ý khi triển khai

**Tính năng luôn bật, không có cấu hình tắt.** Ngay khi cập nhật phần mềm, mọi đơn vị đang dùng chức
năng import KSK đều đổi hành vi. Đơn vị nào trước đây chủ ý để một người có nhiều mã bệnh nhân theo
từng hợp đồng cần được thông báo trước.

**Chưa có chức năng gỡ tự động.** Nếu một đợt import gắn nhầm bệnh nhân, việc tách ra phải xử lý thủ
công. Vì vậy đề nghị đơn vị:

1. Chạy thử trên môi trường test với một file mẫu trước khi dùng thật.
2. Ở vài đợt import đầu, rà soát kỹ cột **Kết quả** và cột **Cảnh báo** trên danh sách, đặc biệt
   các dòng được gắn vào mã bệnh nhân đã có và các dòng thiếu số giấy tờ.

**Rủi ro cần biết:** Toàn bộ hiệu quả của tính năng phụ thuộc vào việc file import **có số giấy
tờ tùy thân** — CCCD hoặc CMND đều được. Đợt khám nào file không có cả hai thì người đó vẫn bị
sinh mã bệnh nhân mới như trước, mục tiêu "mỗi người một mã bệnh nhân" không đạt được cho những
dòng đó. Đề nghị đơn vị yêu cầu đơn vị sử dụng lao động cung cấp đủ số giấy tờ trong file danh sách.

---

## 10. Điểm cần nghiệp vụ xác nhận

### 10.1 Điều kiện 2 của đặc tả đã được bỏ

Đặc tả gốc mô tả **Điều kiện 2**: dòng không có CCCD thì đối chiếu theo Họ tên + Giới tính +
Ngày tháng năm sinh + Nơi làm việc. Theo yêu cầu, điều kiện này **không được cài đặt**.

Hệ quả cần nghiệp vụ nắm rõ:

| Nội dung đặc tả | Trạng thái |
|---|---|
| Điều kiện 1 — đối chiếu theo CCCD | Có cài đặt |
| Điều kiện 2 — đối chiếu theo 4 thông tin hành chính | **Không cài đặt** |
| Kịch bản 3 — không CCCD, trùng đủ 4 thông tin → gắn vào mã cũ | **Không còn đáp ứng.** Dòng đó sinh mã bệnh nhân mới |
| Kịch bản 4 — không CCCD, lệch nơi làm việc → sinh mã mới | Vẫn đúng (vì mọi dòng không CCCD đều sinh mã mới) |

Nghĩa là mục tiêu "mỗi người một mã bệnh nhân" chỉ đạt được với những dòng **có số CCCD** trong
file import.

### 10.2 Các điểm khác

Phần mềm đang chạy theo hướng dưới đây, **đề nghị xác nhận lại**:

| # | Nội dung | Đang thực hiện |
|---|---|---|
| 1 | Đặc tả nói "file import bắt buộc nhập CCCD" | **Không chặn** dòng thiếu số giấy tờ, chỉ cảnh báo và sinh mã bệnh nhân mới |
| 2 | Số CMND có được coi là căn cứ định danh như CCCD không | **Có** — CCCD và CMND ngang nhau, chỉ cần một trong hai |
| 3 | Người dùng điền tay cột *Mã bệnh nhân* mà kết quả kiểm tra trùng lại ra người khác thì theo cái nào | Theo **mã điền tay** |
| 4 | Đặc tả nói "thông tin của đợt khám được ghi nhận theo dữ liệu import của đợt đó" — ghi vào đâu | Chỉ điền thêm vào ô đang trống trên hồ sơ bệnh nhân, xem mục 5 |
