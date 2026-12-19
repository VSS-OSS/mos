using MOS.EFMODEL.DataModels;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.SDO;
using MOS.MANAGER.Token;
using Inventec.Common.Logging;
using MOS.MANAGER.Config.CFG;

namespace MOS.MANAGER.Config
{
    public class HisTreatmentCFG
    {
        public class StartCodeConfig
        {
            public long StartNumber { get; set; }
            public long StartYear { get; set; }
        }

        //Cac option sinh so ra vien
        public enum EndCodeOption
        {
            /// <summary>
            /// Mã ra viện có dạng: XXXXXX/YY. Trong đó:
            /// X: số tự tăng;
            /// Y: 2 chữ số cuối của năm
            /// </summary>
            OPTION1 = 1,

            /// <summary>
            /// Mã ra viện có dạng TT/XXXXXX/YY. Trong đó: 
            /// T: mã diện điều trị;
            /// X: số tự tăng
            /// Y: 2 chữ số cuối của năm;
            /// </summary>
            OPTION2 = 2,

            /// <summary>
            /// Mã ra viện có dạng YYTT-XXXXXX. Trong đó: 
            /// T: ma khoa ket thuc dieu tri
            /// X: so tu tang theo nam, theo ma khoa
            /// Y: 2 chữ số cuối của năm;
            /// </summary>
            OPTION3 = 3,

            /// <summary>
            /// Mã ra viện có dạng XXXXXX/KK/YY. Trong đó: 
            /// K: ma khoa 
            /// X: so tu tang theo nam, theo ma khoa
            /// Y: 2 chữ số cuối của năm;
            /// </summary>
            OPTION4 = 4,

            /// <summary>
            /// Mã ra viện có dạng TTTTT/KK/DD/CAPD/YY. Trong đó: 
            /// TTTTT: số thứ tự tự tăng
            /// KK: mã khoa kết thúc
            /// DD: mã diện điều trị
            /// CAPD là bệnh nhân điều trị lọc máu màng bụng
            /// YY: 2 chữ số cuối của năm
            /// </summary>
            /// 
            OPTION5 = 5,

            /// <summary>      
            /// Mã ra viện có dạng YYTT-XXXXXX. Trong đó: 
            /// T: ma khoa ket thuc dieu tri
            /// X: so tu tang theo nam, theo ma khoa
            /// Y: 2 chữ số cuối của năm;
            /// </summary>
            OPTION6 = 6

        }

        //Cac option sinh so ra vien
        public enum XML2076ResultOption
        {
            /// <summary>
            /// Đồng bộ thất bại
            /// Tải file thất bại/nội dung xử lý thất bại
            /// </summary>
            OPTION1 = 1,

            /// <summary>
            /// Đồng bộ thành công
            /// </summary>
            OPTION2 = 2
        }

        /// <summary>
        /// Cac option cau hinh cho phep tao nhieu ho so dieu tri trong 1 ngay
        /// </summary>
        public enum ManyTreatmentPerDayOption
        {
            /// <summary>
            /// Cho phep
            /// </summary>
            ALLOW = 1,
            /// <summary>
            /// Chi cho phep voi loai la cap cuu
            /// </summary>
            EMERGENCY = 2,
            /// <summary>
            /// Khong cho phep co 2 ho so la BHYT trong 1 ngay
            /// </summary>
            NO_2_BHYT = 3,
            /// <summary>
            /// Khong cho phep
            /// </summary>
            NOT_ALLOW = 4,
            /// <summary>
            /// Neu ko phai BHYT thi ko check
            /// Neu la BHYT thi bat buoc chi co 1 ho so ko phai la "cap cuu"
            /// </summary>
            NO_2_NON_EMERGENCY_BHYT = 5
        }

        //Cac option sinh ma luu tru
        public enum StoreCodeOption
        {
            /// <summary>
            /// Mã lưu trữ có dạng: XXXXXX/YY. Trong đó:
            /// X: số tự tăng;
            /// Y: 2 chữ số cuối của năm
            /// (sinh theo trigger trong DB)
            /// </summary>
            OPTION1 = 1,

            /// <summary>
            /// Mã lưu trữ có dạng PYYXXXXXX. Trong đó: 
            /// P: mã đối tượng bệnh nhân;
            /// Y: 2 chữ số cuối của năm;
            /// X: số tự tăng
            /// </summary>
            OPTION2 = 2,

            /// <summary>
            /// Mã lưu trữ có dạng: KKKKKTTTTT/YY. Trong đó:
            /// KKKKK: Mã khoa kết thúc điều trị ( Tối đa 5 kí tự)
            /// TTTTT :Thứ tự lưu trữ của hồ sơ đó của khoa (Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ)
            /// YY : Năm lưu trữ 
            /// </summary>
            OPTION3 = 3,

            /// <summary>
            /// Mã lưu trữ có dạng: KKKKKTTTTT/YY. Trong đó:
            /// KKKKK: Mã kho lưu trữ ( Tối đa 5 kí tự)
            /// TTTTT :Thứ tự lưu trữ của hồ sơ đó trong kho (Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ)
            /// YY : Năm lưu trữ 
            /// </summary>
            OPTION4 = 4,

            /// <summary>
            /// Mã lưu trữ có dạng: KKKKK/TTTTT/YY. Trong đó:
            /// KKKKK: Mã kho lưu trữ ( Tối đa 5 kí tự)
            /// TTTTT: Thứ tự lưu trữ (có 5 kí tự) của hồ sơ đó trong kho (Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ)
            /// YY : Năm lưu trữ 
            /// </summary>
            OPTION5 = 5,

            /// <summary>
            /// Mã lưu trữ có dạng: KKKKKYY-TTTT. Trong đó:
            /// KKKKK: Mã kho lưu trữ (Tối đa 5 kí tự)
            /// TTTT :Thứ tự lưu trữ của hồ sơ đó trong kho (Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ)
            /// YY : Năm lưu trữ 
            /// (Sinh theo trigger trong DB)
            /// </summary>
            OPTION6 = 6,

            /// <summary>
            /// Mã lưu trữ có dạng: KKKKK/TTTTTT/YY. Trong đó:
            /// KKKKK: Mã kho lưu trữ ( Tối đa 5 kí tự)
            /// TTTTTT: Thứ tự lưu trữ (có 6 kí tự) của hồ sơ đó trong kho (Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ)
            /// YY : Năm lưu trữ 
            /// </summary>
            OPTION7 = 7,
            /// <summary>
            /// Mã lưu trữ có dạng TTTTT/KKKKK/TM/YY. trong đó:
            /// TTTTT: Thứ tự lưu trữ của hồ sơ đó của khoa(Trong trường hợp có 1 hồ sơ được lấy đi, hồ sơ mới được lưu vào sẽ chiếm chỗ của hồ sơ cũ).
            /// KKKKK: Mã khoa kết thúc điều trị.
            /// TMM: là định dạng T + tháng lưu trữ
            /// YY: là năm lưu trữ
            /// </summary>
            OPTION8 = 8,
            /// <summary>
            /// Mã lưu trữ có dạng KK/TTTTT/YY. trong đó:
            /// TTTT: Thứ tự lưu trữ của hồ sơ đó. Nếu hồ sơ bị hủy lưu trữ thì số lưu trữ sẽ bị mất và không được cấp lại cho hồ sơ khác (dải số lưu trữ sẽ không liên tục).
            /// KK: Mã khoa
            /// YY: Năm lưu trữ.
            /// </summary>
            OPTION9 = 9,

            /// <summary>
            /// Mã lưu trữ có dạng TTTTT/KK/DD/CAPD/YY. trong đó:
            /// TTTTT: Thứ tự lưu trữ của hồ sơ đó. Nếu hồ sơ bị hủy lưu trữ thì số lưu trữ sẽ bị mất và không được cấp lại cho hồ sơ khác (dải số lưu trữ sẽ không liên tục).
            /// KK: mã khoa kết thúc
            /// DD: mã diện điều trị
            /// CAPD là bệnh nhân điều trị lọc máu màng bụng
            /// YY: 2 chữ số cuối của năm.
            /// </summary>
            OPTION10 = 10,

            /// <summary>
            /// Mong muốn: viện muốn sinh số lưu trữ theo định dạng KK/YYTTTTT. Nếu hồ sơ bị hủy lưu trữ thì số lưu trữ sẽ bị mất và không được cấp lại cho hồ sơ khác (dải số lưu trữ sẽ không liên tục)
            /// KK: mã khoa
            /// YY: 2 số cuối của năm lưu trữ
            /// TTTTT: số thứ tự tăng dần
            /// </summary>
            OPTION11 = 11,      
        }

        //Cac option lay hau to nam khi sinh ma luu tru
        public enum StoreCodeSeedTimeOption
        {
            //Lay theo thoi gian luu tru (store_time)
            BY_STORE_TIME = 1,
            //Lay theo thoi gian ket thuc dieu tri
            BY_OUT_TIME = 2,
            //Lay theo thoi gian vao vien
            BY_IN_TIME = 3,
        }

        //Cac option sinh mã lưu trữ bảng kê
        public enum StoreBordereauSeedCodeOption
        {
            //Lay theo diện điều trị (TDL_TREATMENT_TYPE_ID)
            BY_TREATMENT_TYPE = 1,
            //Lay theo Tài khoản đăng nhập theo token
            BY_LOGINNAME = 2,
            BY_STORAGE_ACCOUNT_DATE = 3
        }

        //Cac option sinh ma luu tru
        public enum InCodeFormatOption
        {
            /// <summary>
            /// Mã nhap vien có dạng: XXXXXX/YY. Trong đó:
            /// X: số tự tăng;
            /// Y: 2 chữ số cuối của năm
            /// </summary>
            OPTION1 = 1,

            /// <summary>
            /// Mã nhap vien có dạng: XXXXXX/KK/TT/YY. Trong đó:
            /// X: Số tự tăng;
            /// K: Mã khoa BN nhập vào
            /// T: Mã diện điều trị
            /// Y: 2 chữ số cuối của năm
            /// </summary>
            OPTION2 = 2,

            /// <summary>
            /// Mã nhap vien có dạng: XXXXXX/KK/TT/YY. Trong đó:
            /// X: Số tự tăng;
            /// K: Mã khoa (theo quy dinh cua BHYT) BN nhập vào
            /// T: Mã diện điều trị
            /// Y: 2 chữ số cuối của năm
            /// </summary>
            OPTION3 = 3,
            /// <summary>
            /// Mã nhap vien có dạng: XXXXXX/DD/YY. Trong đó:
            /// X: Số tự tăng;
            /// T: Mã diện điều trị
            /// Y: 2 chữ số cuối của năm
            /// </summary> 
            OPTION4 = 4,

            /// <summary>
            /// Mã nhap vien có dạng: TTTTT/KK/DD/CAPD/YY. Trong đó:
            /// TTTTT: số thứ tự tự tăng
            /// KK: mã khoa mà BN nhập vào
            /// DD: mã diện điều trị yêu cầu BN nhập viện
            /// CAPD là bệnh nhân điều trị lọc máu màng bụng
            /// YY: 2 chữ số cuối của năm
            /// </summary>
            OPTION5 = 5
        }

        //Cac option tai su dung IN_CODE cho treatment ngoai tru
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

        //Cac option lay hau to nam khi sinh ma luu tru
        public enum InCodeGenerateOption
        {
            /// <summary>
            /// Sinh khi tiep nhan vao noi tru
            /// </summary>
            BY_RECV = 1,
            /// <summary>
            /// Sinh khi yeu cau nhap vien tai phong kham
            /// </summary>
            BY_REQ = 2,
        }

        //Cac option tu dong duyet BHYT sau khi khoa vien phi
        public enum AutoHeinApprovalAfterFeeLockOption
        {
            /// <summary>
            /// Khong thuc hien tu dong duyet
            /// </summary>
            NONE = 0,
            /// <summary>
            /// Tu dong duyet tat ca
            /// </summary>
            ALL = 1,
            /// <summary>
            /// Chi tu dong voi kham va dieu tri ngoai tru
            /// </summary>
            OUT_PATIENT = 2,
        }

        //Cac option tu dong duyet BHYT sau khi khoa vien phi
        public enum GenerateStoreBordereauCodeWhenLockHeinOption
        {
            /// <summary>
            /// Hiển thị số lưu trữ bảng kê tại chức năng duyệt hồ sơ BHYT
            /// </summary>
            OPTION1 = 1,
            /// <summary>
            /// Hiển thị số lưu trữ bảng kê tại chức năng duyệt hồ sơ BHYT và sinh số lưu trữ bảng kê khi tự động khóa BHYT theo cấu hình MOS.HIS_TREATMENT.AUTO_LOCK_AFTER_HEIN_APPROVAL
            /// </summary>
            OPTION2 = 2
            /// Khác 1,2: Không sử dụng số lưu trữ bảng kê
        }

        //Cac option tu dong duyet BHYT sau khi khoa vien phi
        public enum AlowManyTreatmentOpeningOption
        {
            /// <summary>
            /// Khong cho phep
            /// </summary>
            NO = 0,
            /// <summary>
            /// Cho phep
            /// </summary>
            YES = 1,
            /// <summary>
            /// Chi cho phep neu ho so dang mo thuoc chi nhanh khac voi chi nhanh dang dang ky
            /// </summary>
            YES_IF_OTHER_OPENING = 2,
            /// <summary>
            /// Khong gioi han voi ho so khong phai la bao hiem y te
            /// </summary>
            UNLIMIT_WITH_NOT_BHYT_TREATMENT = 3,
            /// <summary>
            /// trường hợp nhập viện hoặc chuyển viện
            /// </summary>
            HOSPITALIZED_OR_TRANSFERRED = 4,
            /// <summary>
            /// khong gioi han ho so khong phai BHYT. Benh nhan BHYT con dot dieu tri noi tru/Ban ngay/Ngoai tru chua ket thuc dieu tri thi khong cho phep tiep don(ngoai tru truong hop Cap Cuu)
            /// </summary>
            NO_LIMIT_INSURANCE = 5,
            /// <summary>
            /// Benh nhan con dot dieu tri noi tru/kham co tich cap cuu chua ket thuc dieu tri thi chan khong cho phep tiep don. Benh nhan con dot dieu tri ngoai tru/dieu tri ban ngay/kham khong tich cap cuu chua ket thuc dieu tri thi hien thi canh bao
            /// </summary>
            OPTION_6 = 6,
            /// <summary>
            /// Giong option 3 (UNLIMIT_WITH_NOT_BHYT_TREATMENT) nhung KHONG loai tru ho so cu co tich "Cap cuu": ho so cu la cap cuu van bi chan
            /// </summary>
            OPTION_7 = 7
        }

        //Cac option co cho phep duyet khoa vien phi truoc khi duyet benh an khong
        public enum ApproveMediRecordBeforeLockFeeOption
        {
            /// <summary>
            /// Khong chan
            /// </summary>
            ALLOW = 0,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi ho so dien kham
            /// </summary>
            EXAM = 1,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi ho so dien ngoai tru
            /// </summary>
            OUT_TREAT = 2,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi ho so dien dieu tri ban ngay
            /// </summary>
            DAY_TREAT = 3,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi ho so dien dieu tri noi tru
            /// </summary>
            IN_TREAT = 4,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi ho so dien dieu tri khac kham
            /// </summary>
            NOT_EXAM = 5,

            /// <summary>
            /// Chan duyet khoa vp khi chua duyet benh an voi tat ca cac dien dieu tri
            /// </summary>
            ALL = 6,
        }


        //Cac option chan ket thuc dieu tri khi suat an chua duyet
        public enum MustApproveRationBeforeFinishTreatment
        {
            /// <summary>
            /// Khong chan
            /// </summary>
            NONE = 0,
            /// <summary>
            /// Chi canh bao neu chua thong hop hoac chua duyet
            /// </summary>
            WARNING = 1,
            /// <summary>
            /// Chan neu chua thong hop hoac chua duyet
            /// </summary>
            BLOCK = 2,
        }

        public enum CheckPreviousDebtOption
        {
            /// <summary>
            /// Hien thi chan
            /// </summary>
            WARNING = 1,
            /// <summary>
            /// Hien thi chan doi voi ho so BHYT con no vien phi
            /// </summary>
            WARNING_WITH_BHYT = 2,
            WARNING_AS_FIRST = 3,
            WARNING_HAVE_TO_PAY_MORE = 4,
            WARNING_AMOUNT_INSURANCE = 5,
        }

        public enum MustFinishAllServicesBeforeFinishTreatment
        {
            // Kiểm tra các dịch vụ đã kết thúc hay chưa khi kết thúc điều trị
            /// <summary>
            /// Không hiển thị
            /// </summary>
            NONE = 0,
            /// <summary>
            /// Không cho kết thúc điều trị và Có hiển thị cảnh báo
            /// </summary>
            BLOCK_AND_WARNING = 1,
            /// <summary>
            /// Không cho kết thúc điều trị và hiển thị cảnh báo đối với diện điều trị nội trú
            /// </summary>
            BLOCK_AND_WARNING_WITH_NOI_TRU = 2,
            /// <summary>
            /// Không cho kết thúc điều trị và Có hiển thị cảnh báo với các dịch vụ cận lâm sàng và đơn máu
            /// </summary>
            BLOCK_AND_WARNING_WITH_CLS_AND_BLOOD = 3,
            /// <summary>
            /// Không cho kết thúc điều trị và Có hiển thị cảnh báo với các dịch vụ cận lâm sàng đối tượng thanh toán bhyt
            /// </summary>
            BLOCK_AND_WARNING_WITH_CLS_PAYMENT_BHYT = 4,
        }

        /// <summary>
        /// Can cu xac dinh mot ho so thuoc dien thu sau
        /// </summary>
        public enum PaylaterDetermineOption
        {
            /// <summary>
            /// Tat toan bo tinh nang canh bao vien phi voi benh nhan dien thu sau
            /// </summary>
            DISABLED = 0,
            /// <summary>
            /// Chi can cu theo y lenh: ho so co it nhat mot y lenh con hieu luc duoc tich thu sau
            /// </summary>
            BY_SERVICE_REQ = 1,
            /// <summary>
            /// Chi can cu theo dau cap cuu cua ho so
            /// </summary>
            BY_EMERGENCY = 2,
            /// <summary>
            /// Thoa mot trong hai can cu tren
            /// </summary>
            BY_EMERGENCY_OR_SERVICE_REQ = 3,
            /// <summary>
            /// Can cu theo danh dau cho no vien phi tren ho so
            /// </summary>
            BY_OWE_TYPE = 4,
        }

        /// <summary>
        /// Muc canh bao cong no voi ho so dien thu sau
        /// </summary>
        public enum PaylaterWarningOption
        {
            /// <summary>
            /// Khong canh bao
            /// </summary>
            DISABLED = 0,
            /// <summary>
            /// Canh bao nhung van cho thuc hien tiep
            /// </summary>
            WARNING = 1,
            /// <summary>
            /// Chan han, khong cho thuc hien khi con no
            /// </summary>
            BLOCK = 2,
        }

        /// <summary>
        /// Muc ap dung cua tinh nang thanh toan vien phi truoc khi ket thuc dieu tri.
        /// Gia tri 1 giu dung hanh vi da chay tu truoc nen vien dang khai 1 khong bi doi.
        /// </summary>
        public enum PayBeforeFinishOption
        {
            /// <summary>
            /// Tat han
            /// </summary>
            DISABLED = 0,
            /// <summary>
            /// Chan han: con no thi khong cho ket thuc, da co hoa don thi khong cho ke them
            /// </summary>
            BLOCK = 1,
            /// <summary>
            /// Canh bao co xac nhan: nguoi dung dong y thi van di tiep duoc
            /// </summary>
            WARNING = 2,
        }

        public enum UsingExamSubIcdWhenFinishOption
        {
            /// <summary>
            /// Lấy dữ liệu từ client truyền lên
            /// </summary>
            BY_CLIENT = 1,
            /// <summary>
            /// Không cho kết thúc điều trị và hiển thị cảnh báo đối với diện điều trị nội trú
            /// </summary>
            BY_EXAM_REQS = 2,
            /// <summary>
            /// Bệnh phụ của hồ sơ luôn lấy theo trường "CĐ phụ ra viện" ở màn hình "Xử lý khám".
            /// </summary>
            BY_SUB_CODE = 3,

        }

        public enum AutoSetIcdWhenFinishInAdditionExamOption
        {
            /// <summary>
            /// Lấy dữ liệu từ tất cả các y lệnh đã chỉ định cho hồ sơ
            /// </summary>
            BY_REQS_NOT_MAIN = 1,
            /// <summary>
            /// Lấy dữ liệu từ tất cả các y lệnh Khám đã chỉ định cho hồ sơ 
            /// </summary>
            BY_EXAM_REQS_NOT_MAIN = 2,
        }
        public enum AutoLockAfterFinishIfHasNoPatientPrice
        {
            /// <summary>
            /// Tự động khóa viện phí sau khi kết thúc điều trị nếu hồ sơ có số tiền bệnh nhân phải trả bằng 0.
            /// </summary>
            AUTOMATICALLY_LOCK_AMOUNT = 1,
            /// <summary>
            /// Tự động khóa viện phí sau khi kết thúc điều trị nếu hồ sơ có số tiền bệnh nhân phải trả bằng 0 với các đối tượng khác BHYT, không tự động khóa viện phí với đối tượng BHYT.
            /// </summary>
            AUTOMATICALLY_LOCK_AMOUNT_ISNURANCE = 2,

            /// <summary>   
            /// Không tự động
            /// </summary>
            NOT_AUTOMATICALLY = 0,
        }      
        public class DeathSyncInfo
        {
            public string HeinMediOrgCode { get; set; }
            public string User { get; set; }
            public string Password { get; set; }
            public string Url { get; set; }
            public string CertificateLink { get; set; }
            public string CertificatePass { get; set; }
        }

        //Tu dong nhan dien khoa don tiep su dung phong xu ly kham dau tien
        private const string IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM_CFG = "MOS.IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM";
        //Chon cau hinh cho phep tao nhieu ho so dieu tri trong 1 ngay tuong ung voi 1 benh nhan hay khong
        private const string MANY_TREATMENT_PER_DAY_OPTION_CFG = "MOS.TREATMENT.MANY_TREATMENT_PER_DAY_OPTION";
        //Cho phep mo nhieu ho so dieu tri cho cung 1 BN hay ko
        private const string ALLOW_MANY_TREATMENT_OPENING_OPTION_CFG = "MOS.TREATMENT.ALLOW_MANY_TREATMENT_OPENING_OPTION";
        private const string MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT_CFG = "MOS.HIS_TREATMENT.MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT";
        private const string MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT_CFG = "MOS.HIS_TREATMENT.MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT";
        private const string AUTO_LOCK_AFTER_BILL_CFG = "MOS.HIS_TREATMENT.AUTO_LOCK_AFTER_BILL";
        private const string AUTO_LOCK_AFTER_REPAY_CFG = "MOS.HIS_TREATMENT.AUTO_LOCK_AFTER_REPAY";
        private const string AUTO_LOCK_AFTER_HEIN_APPROVAL_CFG = "MOS.HIS_TREATMENT.AUTO_LOCK_AFTER_HEIN_APPROVAL";
        private const string AUTO_LOCK_AFTER_FINISH_IF_HAS_NO_PATIENT_PRICE_CFG = "MOS.HIS_TREATMENT.AUTO_LOCK_AFTER_FINISH_IF_HAS_NO_PATIENT_PRICE";
        //Cac option tu dong duyet BHYT sau khi khoa vien phi
        private const string AUTO_HEIN_APPROVAL_AFTER_FEE_LOCK_OPTION_CFG = "MOS.HIS_TREATMENT.AUTO_HEIN_APPROVAL_AFTER_FEE_LOCK_OPTION";
        //=1 (hoac chua cau hinh): tu dong duyet ho so benh an khi chon Dat (null -> CHOT). Khac 1: KHONG tu dong duyet (Dat: null -> Dang xu ly(3); Duyet: 3 -> CHOT(1))
        private const string IS_AUTO_APPROVAL_STORE_CFG = "MOS.HIS_TREATMENT.IS_AUTO_APPROVAL_STORE";

        /// <summary>
        /// Lua chon cau hinh sinh so vao vien
        /// 1: sinh theo cu phap STT/Nam
        /// 2: sinh theo cu phap STT/Ma khoa/NgT - NT/nam
        /// </summary>
        private const string IN_CODE_FORMAT_OPTION_CFG = "MOS.HIS_TREATMENT.IN_CODE_FORMAT_OPTION";
        /// <summary>
        /// 1: sinh khi tiep nhan vao noi tru
        /// 2: sinh khi co yeu cau nhap vien (tu phong kham)
        /// </summary>
        private const string IN_CODE_GENERATE_OPTION_CFG = "MOS.HIS_TREATMENT.IN_CODE_GENERATE_OPTION";

        private const string STORE_CODE_OPTION_CFG = "MOS.HIS_TREATMENT.STORE_CODE_OPTION";
        private const string STORE_CODE_SEED_TIME_OPTION_CFG = "MOS.HIS_TREATMENT.STORE_CODE_SEED_TIME_OPTION";
        private const string CHECK_PREVIOUS_DEBT_OPTION_CFG = "MOS.HIS_TREATMENT.CHECK_PREVIOUS_DEBT_OPTION";
        private const string IS_CHECK_PREVIOUS_PRESCRIPTION_CFG = "MOS.HIS_TREATMENT.IS_CHECK_PREVIOUS_PRESCRIPTION";
        private const string IS_CHECK_PREVIOUS_PRESCRIPTION_EXAM_CFG = "MOS.HIS_TREATMENT.IS_CHECK_PREVIOUS_PRESCRIPTION_EXAM";
        private const string IS_CHECK_TODAY_FINISH_TREATMENT_CFG = "MOS.HIS_TREATMENT.IS_CHECK_TODAY_FINISH_TREATMENT";
        private const string IS_MANUAL_END_CODE_CFG = "MOS.HIS_TREATMENT.IS_MANUAL_END_CODE";
        private const string IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM_CFG = "MOS.HIS_TREATMENT.IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM";
        private const string FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME_CFG = "MOS.HIS_TREATMENT.FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME";
        private const string IS_USING_LASTEST_ICD_CFG = "MOS.HIS_TREATMENT.IS_USING_LASTEST_ICD";
        private const string DO_NOT_ALLOW_TO_LOCK_FEE_IF_MUST_PAY = "MOS.HIS_TREATMENT.DO_NOT_ALLOW_TO_LOCK_FEE_IF_MUST_PAY";
        private const string GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN_CFG = "MOS.HIS_TREATMENT.GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN";
        private const string COMPENSATION_REFUND_ENABLE_CFG = "MOS.HIS_TREATMENT.COMPENSATION_REFUND_ENABLE";

        #region vCong60263 - Nhat ky gui XML 130
        //"1" = ghi nhat ky moi lan gui XML 130 + hien nut Nhat ky o man Xuat XML 130. Khac "1"/khong khai = tat hoan toan.
        private const string XML130_SAVE_SEND_LOG_CFG = "MOS.HIS_TREATMENT.XML130_SAVE_SEND_LOG";
        //So ngay giu lai dong nhat ky. Khong khai/khong hop le = 90. Nho hon 7 thi nang len 7 de khong don nham du lieu vua ghi.
        private const string XML130_SEND_LOG_KEEP_DAYS_CFG = "MOS.HIS_TREATMENT.XML130_SEND_LOG_KEEP_DAYS";

        internal const int XML130_SEND_LOG_KEEP_DAYS_DEFAULT = 90;
        internal const int XML130_SEND_LOG_KEEP_DAYS_MIN = 7;

        /// <summary>
        /// vCong60263: Co ghi nhat ky gui XML 130 hay khong. Mac dinh TAT (an toan da vien).
        /// Doc truc tiep moi lan goi - ConfigUtil da co lop cache ben trong, va moi lan gui chi doc mot lan.
        /// </summary>
        public static bool XML130_SAVE_SEND_LOG
        {
            get
            {
                return ConfigUtil.GetIntConfig(XML130_SAVE_SEND_LOG_CFG) == 1;
            }
        }

        /// <summary>
        /// vCong60263: So ngay giu lai dong nhat ky gui XML 130.
        /// </summary>
        public static int XML130_SEND_LOG_KEEP_DAYS
        {
            get
            {
                int days = ConfigUtil.GetIntConfig(XML130_SEND_LOG_KEEP_DAYS_CFG);
                if (days <= 0)
                {
                    days = XML130_SEND_LOG_KEEP_DAYS_DEFAULT;
                }
                if (days < XML130_SEND_LOG_KEEP_DAYS_MIN)
                {
                    days = XML130_SEND_LOG_KEEP_DAYS_MIN;
                }
                return days;
            }
        }
        #endregion

        private static bool? isAutoDetectReceivingDepartmentByFirstExamExecuteRoom;
        public static bool IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM
        {
            get
            {
                if (!isAutoDetectReceivingDepartmentByFirstExamExecuteRoom.HasValue)
                {
                    isAutoDetectReceivingDepartmentByFirstExamExecuteRoom = ConfigUtil.GetIntConfig(IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM_CFG) == 1;
                }
                return isAutoDetectReceivingDepartmentByFirstExamExecuteRoom.Value;
            }
            set
            {
                isAutoDetectReceivingDepartmentByFirstExamExecuteRoom = value;
            }
        }
        /// <summary>
        /// Danh sach ma dich vu se tu dong ket thuc yeu cau khi ho so dieu tri duoc ket thuc
        /// </summary>
        private const string SERVICE_CODE__AUTO_FINISH_WHEN_TREATMENT_FINISH = "MOS.HIS_TREATMENT.AUTO_FINISH_SERVICE_REQ.SERVICE_CODE";
        private const string IS_USING_APPOINTMENT_SERVICE_IN_KIOSK_RECEPTION_CFG = "MOS.HIS_TREATMENT.IS_USING_APPOINTMENT_SERVICE_IN_KIOSK_RECEPTION";
        private const string ALLOWED_APPOINTMENT_DAY_BEFORE_CFG = "MOS.HIS_TREATMENT.ALLOWED_APPOINTMENT_DAY_BEFORE";
        private const string ALLOWED_APPOINTMENT_DAY_AFTER_CFG = "MOS.HIS_TREATMENT.ALLOWED_APPOINTMENT_DAY_AFTER";
        private const string IS_KEEPING_STORE_CODE_CFG = "MOS.HIS_TREATMENT.IS_KEEPING_STORE_CODE";
        private const string END_CODE_OPTION_CFG = "MOS.HIS_TREATMENT.END_CODE_OPTION";
        /// <summary>
        /// Cho phep cau hinh so bat dau khi sinh so ra vien
        /// </summary>
        private const string START_END_CODE_CFG = "MOS.HIS_TREATMENT.START_END_CODE";
        /// <summary>
        /// Cho phep cau hinh so bat dau khi sinh so nhap vien
        /// </summary>
        private const string START_IN_CODE_CFG = "MOS.HIS_TREATMENT.START_IN_CODE";
        /// <summary>
        /// Cho phep cau hinh so bat dau khi sinh so luu tru benh an
        /// </summary>
        private const string START_STORE_CODE_CFG = "MOS.HIS_TREATMENT.START_STORE_CODE";
        /// <summary>
        /// Không cho phép thay đổi bệnh nhân (ghép mã) trong trường hợp nếu khi thay đổi sẽ dẫn đến có tình trạng 2 BN có cùng số thẻ
        /// </summary>
        private const string IS_NOT_ALLOWING_CHANGING_PATIENT_IF_HEIN_CARD_CONFLICT_CFG = "MOS.HIS_TREATMENT.IS_NOT_ALLOWING_CHANGING_PATIENT_IF_HEIN_CARD_CONFLICT";
        /// <summary>
        /// Ko cho phep xoa ho so trong truong hop co giao dich
        /// </summary>
        private const string DO_NOT_ALLOW_DELETING_IF_EXIST_TRANSACTION_CFG = "MOS.HIS_TREATMENT.DO_NOT_ALLOW_DELETING_IF_EXIST_TRANSACTION";
        /// <summary>
        /// Lay thoi gian duyet khoa vien phi theo thoi gian ra vien trong truong hop tu dong thuc hien duyet
        /// </summary>
        private const string IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO_CFG = "MOS.HIS_TREATMENT.IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO";
        /// <summary>
        /// Cho phep thoi gian duyet khoa vien phi lon hon thoi gian hien tai hay ko
        /// </summary>
        private const string ALLOW_FEE_LOCK_TIME_GREATER_THAN_SYSTEM_TIME_CFG = "MOS.HIS_TREATMENT.ALLOW_FEE_LOCK_TIME_GREATER_THAN_SYSTEM_TIME";
        /// <summary>
        /// Co sinh so "chuyen vien" trong truong hop "luu tam" khi ket thuc dieu tri hay khong
        /// </summary>
        private const string GENERATE_OUT_CODE_IN_CASE_OF_TEMP_FINISHING_CFG = "MOS.HIS_TREATMENT.GENERATE_OUT_CODE_IN_CASE_OF_TEMP_FINISHING";

        /// <summary>
        /// Co sinh so "ra vien" trong truong hop "luu tam" khi ket thuc dieu tri hay khong
        /// </summary>
        private const string GENERATE_END_CODE_IN_CASE_OF_TEMP_FINISHING_CFG = "MOS.HIS_TREATMENT.GENERATE_END_CODE_IN_CASE_OF_TEMP_FINISHING";

        /// <summary>
        /// Co canh bao tong tien benh nhan cung chi tra lon hon 6 thang luong co ban hay khong
        /// </summary>
        private const string CONFIG_KEY__WARNING_OVER_SIX_MONTH = "MOS.HIS_TREATMENT.BHYT.FIVE_YEAR.WARNING_OVER_SIX_MONTHS";

        /// <summary>
        /// Ket thuc het tat ca cac yeu cau kham truoc khi kham them
        /// </summary>
        private const string CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_ADD_EXAM = "MOS.HIS_TREATMENT.MUST_FINISH_ALL_EXAM_FOR_ADD_EXAM";

        /// <summary>
        /// Ket thuc het tat ca cac yeu cau kham truoc khi nhap vien
        /// </summary>
        private const string CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_HOSPITALIZE = "MOS.HIS_TREATMENT.MUST_FINISH_ALL_EXAM_FOR_HOSPITALIZE";

        /// <summary>
        /// Bat/tat viec kiem tra cac dich vu duoc danh dau "Chan nhap vien" phai hoan thanh
        /// truoc khi ghi nhan nhap vien tai nghiep vu xu tri kham (1 = bat, khac 1 = tat)
        /// </summary>
        private const string MUST_FINISH_SERVICE_FOR_HOSPITALIZE_CFG = "MOS.HIS_TREATMENT.MUST_FINISH_SERVICE_FOR_HOSPITALIZE";

        /// <summary>
        /// Cap so thu tu tiep don theo phong tiep don khi luu tiep don
        /// (1 = cap theo dai so cua phong tiep don dang lam viec, dem lai moi ngay; khac 1 = khong cap)
        /// </summary>
        private const string IS_ISSUE_RECEPTION_NUM_ORDER_CFG = "MOS.HIS_TREATMENT.IS_ISSUE_RECEPTION_NUM_ORDER";

        /// <summary>
        /// Cap so phieu bang ke (HIS_TREATMENT.SOPHIEUMAU38) chay tu 1 theo ngay, moi dien dieu tri mot day
        /// (1 = cap, khac 1 = khong cap)
        /// </summary>
        private const string IS_ISSUE_EXAM_ORDER_CFG = "MOS.HIS_TREATMENT.IS_ISSUE_EXAM_ORDER";
        private const string APPOINTMENT_ONLY_ONE_PER_TREATMENT_CFG = "MOS.HIS_TREATMENT.APPOINTMENT.ONLY_ONE_PER_TREATMENT";

        /// <summary>
        /// Khong cho phep tao, sua, xoa to dieu tri neu ho so dieu tri da ket thuc
        /// </summary>
        private const string CONFIG_KEY__DOT_NOT_ALLOW_CREATE_OR_EDIT_TRACKING = "MOS.HIS_TRACKING.DO_NOT_ALLOW_CREATING_OR_MODIFYING_AFTER_FINISHING";

        /// <summary>
        /// Co gui notify duyet benh an khi ket thuc dieu tri hay khong
        /// </summary> 
        private const string CONFIG_KEY__NOTIFY_APPROVE_MEDI_REOCORD_WHEN_FINISH_TREATMENT = "MOS.HIS_TREATMENT.FINISH.NOTIFY_APPROVE_MEDICAL_RECORD";

        /// <summary>
        /// Co chan duyet khoa vien phi khi chua duyet benh an hay khong
        /// </summary> 
        private const string CONFIG_KEY__HIS_TREATMENT__LOCK_FEE_AFTER_APPROVE_MEDI_RECORD__OPTION = "MOS.HIS_TREATMENT.LOCK_FEE_AFTER_APPROVE_MEDI_RECORD.OPTION";

        private const string MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT_CFG = "MOS.HIS_TREATMENT.MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT";

        private const string AUTO_STORE_MEDI_RECORD_BY_PROGRAM_CFG = "MOS.HIS_TREATMENT.AUTO_STORE_MEDI_RECORD_BY_PROGRAM";

        private const string STORE_MEDI_RECORD_BY_PROGRAM_INCASE_OF_TEMPORARY_FINISHING_CFG = "MOS.HIS_TREATMENT.STORE_MEDI_RECORD_BY_PROGRAM_INCASE_OF_TEMPORARY_FINISHING";

        /// <summary>
        /// Kiem tra vat tu thieu so thong tin hoa don chung tu truoc khi duyet khoa vien phi hay khong
        /// </summary>
        private const string VERIFY_INVOICE_INFO_MATERIAL_BEFORE_LOCK_FEE_CFG = "MOS.HIS_TREATMENT.VERIFY_INVOICE_INFO_MATERIAL_BEFORE_LOCK_FEE";

        /// <summary>
        /// Thu muc luu file xml4210 thong tuyen (file xuat khi ho so chua duyet khoa vien phi ma co check chon)
        /// </summary>
        private const string XML4210_COLLINEAR_FOLDER_PATH_CFG = "MOS.HIS_TREATMENT.XML4210_COLLINEAR_FOLDER_PATH";

        /// <summary>
        /// XML thong tuyen xuat luc ket thuc dieu tri: 1 = chi lay dich vu doi tuong thanh toan BHYT; khac 1 = moi dich vu (TKT-949)
        /// </summary>
        private const string XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE_CFG = "MOS.HIS_TREATMENT.XML_COLLINEAR.ONLY_BHYT_PATIENT_TYPE";

        /// <summary>
        /// Cau hinh chan ket thuc dieu tri loai hen kham voi benh nhan bhyt trai tuyen hoac tg hen kham > tg han den cua the BHYT
        /// </summary>
        private const string CONFIG_KEY__FINISH__BLOCK_APPOINTMENT = "MOS.HIS_TREATMENT.FINISH.BLOCK_APPOINTMENT";

        /// <summary>
        /// Bat/tat tinh nang phan loai cap cuu (1 = bat, khac 1 = tat)
        /// </summary>
        private const string EMERGENCY_CLASSIFY_CFG = "MOS.HIS_TREATMENT.EMERGENCY_CLASSIFY";

        private const string IS_MANUAL_IN_CODE_CFG = "MOS.HIS_TREATMENT.IS_MANUAL_IN_CODE";

        /// <summary>
        /// Thu muc luu file xml2076 ho so chung tu
        /// </summary>
        private const string XML2076_FOLDER_PATH_CFG = "MOS.HIS_TREATMENT.FINISH.XML2076_FOLDER_PATH";

        private const string XML_CHECK_IN_FOLDER_PATH_CFG = "MOS.EXPORT_XML.XML_CHECK_IN_FOLDER_PATH";
        private const string AUTO_EXPORT_XML_CHECK_IN_CFG = "MOS.EXPORT_XML.IS_AUTO_EXPORT_XML_CHECK_IN";
        /// <summary>
        /// Phai duyet tat ca suat an truoc khi ket thuc ra vien
        /// </summary>
        private const string FINISH_MUST_APPROVE_ALL_RATION_CFG = "MOS.HIS_TREATMENT.FINISH.MUST_APPROVE_ALL_RATION";

        /// <summary>
        /// Tuy chon lay thong tin benh phu khi ket thuc dieu tri
        /// </summary>
        private const string USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON_CFG = "MOS.HIS_TREATMENT.IS_USING_EXAM_SUB_ICD_WHEN_FINISH";

        /// <summary>
        /// Can cu xac dinh ho so dien thu sau
        /// </summary>
        private const string PAYLATER_DETERMINE_OPTION_CFG = "MOS.HIS_TREATMENT.PAYLATER_WARNING.DETERMINE_OPTION";

        /// <summary>
        /// Muc canh bao cong no khi ket thuc ho so
        /// </summary>
        private const string PAYLATER_ON_FINISH_OPTION_CFG = "MOS.HIS_TREATMENT.PAYLATER_WARNING.ON_FINISH_OPTION";

        /// <summary>
        /// Nguong tien bat dau canh bao cong no
        /// </summary>
        private const string PAYLATER_MIN_DEBT_AMOUNT_CFG = "MOS.HIS_TREATMENT.PAYLATER_WARNING.MIN_DEBT_AMOUNT";

        /// <summary>
        /// Tùy chọn cho phép không xóa thông tin thời gian ra viện khi mở lại hồ sơ điều trị
        /// </summary>
        private const string DONOT_CLEAR_OUT_TIME_WHEN_REOPENING_CFG = "MOS.HIS_TREATMENT.DONOT_CLEAR_OUT_TIME_WHEN_REOPENING";

        /// <summary>
        /// Thanh toan vien phi truoc khi ket thuc dieu tri. Khong khai bao hoac 0 = tat.
        /// Bat (1): hien cot/bo loc trang thai duyet du dieu kien ra vien, hien cua so tra cuu lich su duyet,
        /// kiem tra hoan tat vien phi khi ket thuc dieu tri, chan huy va canh bao ke them voi dich vu da len hoa don,
        /// bo sung ngay du kien ra vien vao du lieu in bang ke.
        /// Viec ghi nhat ky duyet/bo duyet KHONG nam sau khoa nay - chay cho moi vien.
        /// </summary>
        private const string PAY_BEFORE_FINISH_OPTION_CFG = "MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION";

        /// <summary>
        /// tuy chon sua thong tin ho so
        /// </summary>
        private const string UPDATE_INFO_OPTION_CFG = "MOS.HIS_TREATMENT.UPDATE_INFO_OPTION";


        /// <summary>
        /// Thông tin ký số HSM cho check in
        /// </summary>
        private const string HSM_IS_USE_HSM_CFG = "MOS.CHECK_IN.HSM.IS_USE_HSM";

        private const string CFG_MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS = "MOS.HIS_TREATMENT.MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS";
        private const string INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME_CFG = "MOS.HIS_TREATMENT.INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME";
        private const string DEFAULT_OF_AUTO_END_CFG = "MOS.HIS_TREATMENT_END_TYPE.TREATMENT_END_TYPE_CODE.DEFAULT_OF_AUTO_END";

        private const string SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME_OPTION_CFG = "MOS.HIS_TREATMENT.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME_OPTION";
        private const string AUTO_SET_ICD_WHEN_FINISH_IN_ADDITION_EXAM_OPTION_CFG = "MOS.HIS_TREATMENT.AUTO_SET_ICD_WHEN_FINISH_IN_ADDITION_EXAM";
        private const string IS_WARN_DUPLICATE_RECEPTION_IN_DAY_CFG = "MOS.HIS_TREATMENT.IS_WARN_DUPLICATE_RECEPTION_IN_DAY";
        private const string IS_ALLOW_DELETING_IF_EXIST_SERVICE_REQ_CFG = "MOS.HIS_TREATMENT.ALLOW_DELETING_IF_EXIST_SERVICE_REQ";
        private const string IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION_CFG = "MOS.HIS_TREATMENT.IN_CODE_GENERATE_TYPE_OPTION";
        private const string AUTO_CREATE_WHEN_APPOINTMENT_CFG = "MOS.HIS_TREATMENT.AUTO_CREATE_WHEN_APPOINTMENT";
        private const string DEATH_CONNECTION_INFO_CFG = "MOS.HIS_DEATH.CONNECTION_INFO";

        private const string IS_REQUIRED_MR_SUMMARY_DETAIL_WHEN_STORE_CFG = "MOS.HIS_TREATMENT.IS_REQUIRED_MR_SUMMARY_DETAIL_WHEN_STORE";
        private const string SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_PRES_TIME_OPTION_CFG = "MOS.HIS_TREATMENT.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_PRES_TIME_OPTION";
        private const string XML_CHECK_IN__PATIENT_TYPE_CODES_CFG = "MOS.EXPORT_XML.XML_CHECK_IN.PATIENT_TYPE_CODES";
        private const string FINISH_DHST_REQUIRED_WEIGHT_CFG = "MOS.HIS_TREATMENT_FINISH_DHST_REQUIRED_WEIGHT";
        private const string STORE_BORDEREAU_CODE_OPTION_CFG = "MOS.HIS_TREATMENT.STORE_BORDEREAU_CODE_OPTION";

        private const string IS_MUST_CONFIRM_WHEN_UNFINISH_CFG = "MOS.HIS_TREATMENT.FINISH.MUST_CONFIRM_WHEN_UNFINISH";

        private const string USE_OUTPATIENT_IN_CODE_BY_YEAR_CFG = "MOS.TREATMENT.USE_OUTPATIENT_IN_CODE_BY_YEAR";
        private const string USE_OUTPATIENT_STORE_CODE_BY_PROGRAM_CFG = "MOS.TREATMENT.USE_OUTPATIENT_STORE_CODE_BY_PROGRAM";
        private const string REQUIRE_CCCD_WHEN_FINISH_CFG = "MOS.TREATMENT.REQUIRE_CCCD_WHEN_FINISH";
        private const string ALLOW_FINISH_DIFFERENT_DEPARTMENT_CFG = "MOS.HIS_TREATMENT.ALLOW_FINISH_DIFFERENT_DEPARTMENT";
        private const string IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG = "MOS.HIS_TREATMENT.IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT";
        private const string IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG = "MOS.HIS_TREATMENT.IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT";
        private const string STORE_CODE_OPTION_DETAIL_CFG = "MOS.HIS_TREATMENT.STORE_CODE_OPTION_DETAIL";
        private const string UNABLE_TO_FINISH_AFTER_TIME_OPTION_CFG = "MOS.HIS_TREATMENT.UNABLE_TO_FINISH_AFTER_TIME_OPTION";
        private const string CHECK_USED_DRUG_QUANTITY_MISMATCH_CFG = "MOS.HIS_TREATMENT.FINISH.CHECK_USED_DRUG_QUANTITY_MISMATCH";
        private const string CHRONIC_CHANGE_TREATMENT_TYPE_OPTION_CFG = "MOS.HIS_TREATMENT.FINISH.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION";
        private const string ALLOW_EDIT_CHRONIC_OPTION_CFG = "MOS.HIS_TREATMENT.FINISH.ALLOW_EDIT_CHRONIC_OPTION";
        private const string EMERGENCY_IN_PATIENT_HOURS_CFG = "MOS.HIS_TREATMENT.EMERGENCY_IN_PATIENT_HOURS";
        private const string EMERGENCY_EXAM_PATIENT_TYPE_CODE_CFG = "MOS.HIS_TREATMENT.EMERGENCY_EXAM_PATIENT_TYPE_CODE";

        private static string UnableToFinishAfterTimeOption;
        public static string UNABLE_TO_FINISH_AFTER_TIME_OPTION
        {
            get
            {
                if (UnableToFinishAfterTimeOption == null)
                {
                    UnableToFinishAfterTimeOption = ConfigUtil.GetStrConfig(UNABLE_TO_FINISH_AFTER_TIME_OPTION_CFG);
                }
                return UnableToFinishAfterTimeOption;
            }
        }
        private static bool? isNotAllowBedEndGreaterThanFinishingWithStayInPatient;
        public static bool IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT
        {
            get
            {
                if (!isNotAllowBedEndGreaterThanFinishingWithStayInPatient.HasValue)
                {
                    isNotAllowBedEndGreaterThanFinishingWithStayInPatient = ConfigUtil.GetIntConfig(IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG) == 2;
                }
                return isNotAllowBedEndGreaterThanFinishingWithStayInPatient.Value;
            }
        }

        private static bool? mustFinishServiceForHospitalize;
        /// <summary>
        /// Chan xu tri nhap vien neu con dich vu duoc danh dau "Chan nhap vien" ma y lenh chua hoan thanh.
        /// Mac dinh TAT, chi bat tai vien co nhu cau.
        /// </summary>
        public static bool MUST_FINISH_SERVICE_FOR_HOSPITALIZE
        {
            get
            {
                if (!mustFinishServiceForHospitalize.HasValue)
                {
                    mustFinishServiceForHospitalize = ConfigUtil.GetIntConfig(MUST_FINISH_SERVICE_FOR_HOSPITALIZE_CFG) == 1;
                }
                return mustFinishServiceForHospitalize.Value;
            }
        }

        private static bool? isIssueReceptionNumOrder;
        /// <summary>
        /// Cap so thu tu tiep don theo dai so cua phong tiep don dang lam viec khi luu tiep don.
        /// Mac dinh TAT, chi bat tai vien co nhu cau.
        /// </summary>
        public static bool IS_ISSUE_RECEPTION_NUM_ORDER
        {
            get
            {
                if (!isIssueReceptionNumOrder.HasValue)
                {
                    isIssueReceptionNumOrder = ConfigUtil.GetIntConfig(IS_ISSUE_RECEPTION_NUM_ORDER_CFG) == 1;
                }
                return isIssueReceptionNumOrder.Value;
            }
        }

        private static bool? isIssueExamOrder;
        /// <summary>
        /// Cap so phieu bang ke chay tu 1 theo ngay, moi dien dieu tri mot day.
        /// Dien Kham chi cap cho ho so BHYT, cac dien khac cap cho moi doi tuong.
        /// Mac dinh TAT, chi bat tai vien co nhu cau.
        /// </summary>
        public static bool IS_ISSUE_EXAM_ORDER
        {
            get
            {
                if (!isIssueExamOrder.HasValue)
                {
                    isIssueExamOrder = ConfigUtil.GetIntConfig(IS_ISSUE_EXAM_ORDER_CFG) == 1;
                }
                return isIssueExamOrder.Value;
            }
        }

        private static bool? isAppointmentOnlyOnePerTreatment;
        /// <summary>
        /// Rang buoc chi 1 giay hen trong 1 dot kham: moi ho so chi mot phong kham duoc hen,
        /// phong hen dau tien duoc cap ngay so giay hen (HIS_TREATMENT.APPOINTMENT_PAPER_CODE).
        /// Mac dinh TAT.
        /// </summary>
        public static bool IS_APPOINTMENT_ONLY_ONE_PER_TREATMENT
        {
            get
            {
                if (!isAppointmentOnlyOnePerTreatment.HasValue)
                {
                    isAppointmentOnlyOnePerTreatment = ConfigUtil.GetIntConfig(APPOINTMENT_ONLY_ONE_PER_TREATMENT_CFG) == 1;
                }
                return isAppointmentOnlyOnePerTreatment.Value;
            }
        }

        private static bool? checkUsedDrugQuantityMismatch;
        public static bool CHECK_USED_DRUG_QUANTITY_MISMATCH
        {
            get
            {
                if (!checkUsedDrugQuantityMismatch.HasValue)
                {
                    checkUsedDrugQuantityMismatch = ConfigUtil.GetIntConfig(CHECK_USED_DRUG_QUANTITY_MISMATCH_CFG) == 1;
                }
                return checkUsedDrugQuantityMismatch.Value;
            }
        }

        private static bool? chronicChangeTreatmentTypeOption;
        /// <summary>
        /// Cho phep khi tich chon "man tinh" tai man ket thuc dieu tri thi tu dong
        /// chuyen dien dieu tri sang "Dieu tri ngoai tru" (va thu hoi khi bo tich).
        /// Mac dinh TAT, chi bat tai vien co nhu cau.
        /// </summary>
        public static bool CHRONIC_CHANGE_TREATMENT_TYPE_OPTION
        {
            get
            {
                if (!chronicChangeTreatmentTypeOption.HasValue)
                {
                    chronicChangeTreatmentTypeOption = ConfigUtil.GetIntConfig(CHRONIC_CHANGE_TREATMENT_TYPE_OPTION_CFG) == 1;
                }
                return chronicChangeTreatmentTypeOption.Value;
            }
        }

        private static int? emergencyInPatientHours;
        /// <summary>
        /// So gio luu phong Cap cuu de he thong tu dong chuyen benh nhan sang dien dieu tri Noi tru (TT39/BYT).
        /// Khong khai bao hoac <= 0 = TAT toan bo tinh nang, he thong chay nhu hien tai.
        /// </summary>
        public static int EMERGENCY_IN_PATIENT_HOURS
        {
            get
            {
                if (!emergencyInPatientHours.HasValue)
                {
                    emergencyInPatientHours = ConfigUtil.GetIntConfig(EMERGENCY_IN_PATIENT_HOURS_CFG);
                }
                return emergencyInPatientHours.Value;
            }
        }

        private static string emergencyExamPatientTypeCode;
        /// <summary>
        /// Ma doi tuong thanh toan ap cho dong cong kham khi benh nhan luu Cap cuu du gio.
        /// Moi vien khai theo danh muc Doi tuong thanh toan cua minh (vien ap dung khai 03 - Dich vu).
        /// </summary>
        public static string EMERGENCY_EXAM_PATIENT_TYPE_CODE
        {
            get
            {
                if (emergencyExamPatientTypeCode == null)
                {
                    emergencyExamPatientTypeCode = ConfigUtil.GetStrConfig(EMERGENCY_EXAM_PATIENT_TYPE_CODE_CFG);
                }
                return emergencyExamPatientTypeCode;
            }
        }

        private static bool? allowEditChronicOption;
        /// <summary>
        /// Cho phep tich / bo tich "man tinh" tai man Ket thuc dieu tri ke ca khi dot da man tinh.
        /// Bo tich thi bo co man tinh cua dot va thu hoi dong dien dieu tri ngoai tru do man tinh sinh.
        /// Mac dinh TAT.
        /// </summary>
        public static bool ALLOW_EDIT_CHRONIC_OPTION
        {
            get
            {
                if (!allowEditChronicOption.HasValue)
                {
                    allowEditChronicOption = ConfigUtil.GetIntConfig(ALLOW_EDIT_CHRONIC_OPTION_CFG) == 1;
                }
                return allowEditChronicOption.Value;
            }
        }

        private static bool? isNotAllowPrescriptionEndGreaterThanFinishingWithStayInPatient;
        public static bool IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT
        {
            get
            {
                if (!isNotAllowPrescriptionEndGreaterThanFinishingWithStayInPatient.HasValue)
                {
                    isNotAllowPrescriptionEndGreaterThanFinishingWithStayInPatient = ConfigUtil.GetIntConfig(IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG) == 2;
                }
                return isNotAllowPrescriptionEndGreaterThanFinishingWithStayInPatient.Value;
            }
        }

        private static int? AllowFinishDiffrentDepartment;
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
        private static bool? requireCccdWhenFinish;
        public static bool REQUIRE_CCCD_WHEN_FINISH
        {
            get
            {
                if (!requireCccdWhenFinish.HasValue)
                {
                    requireCccdWhenFinish = ConfigUtil.GetIntConfig(REQUIRE_CCCD_WHEN_FINISH_CFG) == 1;
                }
                return requireCccdWhenFinish.Value;
            }
        }

        /// <summary>
        /// Bat (1) canh bao khi luu tiep don ma nguoi benh da co dot con hieu luc trong cung ngay
        /// </summary>
        private static bool? isWarnDuplicateReceptionInDay;
        public static bool IS_WARN_DUPLICATE_RECEPTION_IN_DAY
        {
            get
            {
                if (!isWarnDuplicateReceptionInDay.HasValue)
                {
                    isWarnDuplicateReceptionInDay = ConfigUtil.GetIntConfig(IS_WARN_DUPLICATE_RECEPTION_IN_DAY_CFG) == 1;
                }
                return isWarnDuplicateReceptionInDay.Value;
            }
        }
        private static bool? mustConfirmWhenUnfinish;
        public static bool MUST_CONFIRM_WHEN_UNFINISH
        {
            get
            {
                if (!mustConfirmWhenUnfinish.HasValue)
                {
                    mustConfirmWhenUnfinish = ConfigUtil.GetIntConfig(IS_MUST_CONFIRM_WHEN_UNFINISH_CFG) == 1;
                }
                return mustConfirmWhenUnfinish.Value;
            }
        }

        private static string xmlCheckInFolderPath;
        public static string XML_CHECK_IN_FOLDER_PATH
        {
            get
            {
                if (xmlCheckInFolderPath == null)
                {
                    xmlCheckInFolderPath = ConfigUtil.GetStrConfig(XML_CHECK_IN_FOLDER_PATH_CFG);
                }
                return xmlCheckInFolderPath;
            }
        }

        private static UsingExamSubIcdWhenFinishOption? usingExamSubIcdWhenFinishOption;
        public static UsingExamSubIcdWhenFinishOption USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON
        {
            get
            {
                if (!usingExamSubIcdWhenFinishOption.HasValue)
                {
                    usingExamSubIcdWhenFinishOption = (UsingExamSubIcdWhenFinishOption)ConfigUtil.GetIntConfig(USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON_CFG);
                }
                return usingExamSubIcdWhenFinishOption.Value;
            }
        }

        private static PaylaterDetermineOption? paylaterDetermineOption;
        public static PaylaterDetermineOption PAYLATER_DETERMINE_OPTION
        {
            get
            {
                if (!paylaterDetermineOption.HasValue)
                {
                    paylaterDetermineOption = (PaylaterDetermineOption)ConfigUtil.GetIntConfig(PAYLATER_DETERMINE_OPTION_CFG);
                }
                return paylaterDetermineOption.Value;
            }
        }

        private static PaylaterWarningOption? paylaterOnFinishOption;
        public static PaylaterWarningOption PAYLATER_ON_FINISH_OPTION
        {
            get
            {
                if (!paylaterOnFinishOption.HasValue)
                {
                    paylaterOnFinishOption = (PaylaterWarningOption)ConfigUtil.GetIntConfig(PAYLATER_ON_FINISH_OPTION_CFG);
                }
                return paylaterOnFinishOption.Value;
            }
        }

        private static decimal? paylaterMinDebtAmount;
        public static decimal PAYLATER_MIN_DEBT_AMOUNT
        {
            get
            {
                if (!paylaterMinDebtAmount.HasValue)
                {
                    paylaterMinDebtAmount = ConfigUtil.GetIntConfig(PAYLATER_MIN_DEBT_AMOUNT_CFG);
                }
                return paylaterMinDebtAmount.Value;
            }
        }

        private static int? payBeforeFinishOption;
        /// <summary>
        /// Muc ap dung doc tu khoa MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION.
        /// Khong khai bao thi ConfigUtil tra ve 0 nen mac dinh la tat.
        /// Gia tri la khac 1 va 2 cung coi la tat, de khai nham khong lam viec khac di.
        /// </summary>
        public static PayBeforeFinishOption PAY_BEFORE_FINISH_OPTION
        {
            get
            {
                if (!payBeforeFinishOption.HasValue)
                {
                    payBeforeFinishOption = ConfigUtil.GetIntConfig(PAY_BEFORE_FINISH_OPTION_CFG);
                }
                if (payBeforeFinishOption.Value == (int)PayBeforeFinishOption.BLOCK)
                {
                    return PayBeforeFinishOption.BLOCK;
                }
                if (payBeforeFinishOption.Value == (int)PayBeforeFinishOption.WARNING)
                {
                    return PayBeforeFinishOption.WARNING;
                }
                return PayBeforeFinishOption.DISABLED;
            }
        }

        /// <summary>
        /// Tinh nang co duoc bat hay khong, khong phan biet muc.
        /// Cac hanh vi khong chia muc (bo loc man Vien phi, ngay du kien ra vien tren bang ke,
        /// chan huy dich vu da len hoa don) dung thuoc tinh nay.
        /// </summary>
        public static bool IS_PAY_BEFORE_FINISH
        {
            get
            {
                return PAY_BEFORE_FINISH_OPTION != PayBeforeFinishOption.DISABLED;
            }
        }


        private static string storeCodeOptionDetail;
        public static string STORE_CODE_OPTION_DETAIL
        {
            get
            {
                if (storeCodeOptionDetail == null)
                {
                    storeCodeOptionDetail = ConfigUtil.GetStrConfig(STORE_CODE_OPTION_DETAIL_CFG);
                }
                return storeCodeOptionDetail;
            }
        }

        private static bool? emergencyClassify;
        public static bool EMERGENCY_CLASSIFY
        {
            get
            {
                if (!emergencyClassify.HasValue)
                {
                    emergencyClassify = ConfigUtil.GetIntConfig(EMERGENCY_CLASSIFY_CFG) == 1;
                }
                return emergencyClassify.Value;
            }
        }

        private static bool? autoExportXmlCheckIn;
        public static bool AUTO_EXPORT_XML_CHECK_IN
        {
            get
            {
                if (!autoExportXmlCheckIn.HasValue)
                {
                    autoExportXmlCheckIn = ConfigUtil.GetIntConfig(AUTO_EXPORT_XML_CHECK_IN_CFG) == 1;
                }
                return autoExportXmlCheckIn.Value;
            }
        }

        private static string xml4210CollinearFolderPath;
        public static string XML4210_COLLINEAR_FOLDER_PATH
        {
            get
            {
                if (xml4210CollinearFolderPath == null)
                {
                    xml4210CollinearFolderPath = ConfigUtil.GetStrConfig(XML4210_COLLINEAR_FOLDER_PATH_CFG);
                }
                return xml4210CollinearFolderPath;
            }
        }

        private static bool? isXmlCollinearOnlyBhytPatientType;
        public static bool IS_XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE
        {
            get
            {
                if (!isXmlCollinearOnlyBhytPatientType.HasValue)
                {
                    isXmlCollinearOnlyBhytPatientType = ConfigUtil.GetIntConfig(XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE_CFG) == 1;
                }
                return isXmlCollinearOnlyBhytPatientType.Value;
            }
        }

        private static string xml2076FolderPath;
        public static string XML2076_FOLDER_PATH
        {
            get
            {
                if (xml2076FolderPath == null)
                {
                    xml2076FolderPath = ConfigUtil.GetStrConfig(XML2076_FOLDER_PATH_CFG);
                }
                return xml2076FolderPath;
            }
        }

        private static string hsmIsUseHsmCfg;
        public static string HSM_IS_USE_HSM
        {
            get
            {
                if (hsmIsUseHsmCfg == null)
                {
                    hsmIsUseHsmCfg = ConfigUtil.GetStrConfig(HSM_IS_USE_HSM_CFG);
                }
                return hsmIsUseHsmCfg;
            }
        }

        public static List<long> AutoFinishServiceIds(long branchId)
        {
            List<long> result = new List<long>();
            try
            {
                List<HIS_CONFIG> configs = Loader.GetConfig(SERVICE_CODE__AUTO_FINISH_WHEN_TREATMENT_FINISH, branchId);
                if (configs != null && configs.Count > 0)
                {
                    HIS_CONFIG config = configs.Where(o => o.BRANCH_ID == branchId).FirstOrDefault();
                    if (config == null)
                    {
                        config = configs.Where(o => !o.BRANCH_ID.HasValue).FirstOrDefault();
                    }

                    if (config != null)
                    {
                        string value = string.Format(",{0},", config.VALUE);
                        result = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW
                            .Where(o => value.Contains("," + o.SERVICE_CODE + ","))
                            .Select(o => o.ID)
                            .ToList() : null;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static bool? mustSetProgramWhenFinishingInPatient;
        public static bool MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT
        {
            get
            {
                if (!mustSetProgramWhenFinishingInPatient.HasValue)
                {
                    mustSetProgramWhenFinishingInPatient = ConfigUtil.GetIntConfig(MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT_CFG) == 1;
                }
                return mustSetProgramWhenFinishingInPatient.Value;
            }
        }

        private static bool? verifyInvoiceInfoMaterialBeforeLockFee;
        public static bool VERIFY_INVOICE_INFO_MATERIAL_BEFORE_LOCK_FEE
        {
            get
            {
                if (!verifyInvoiceInfoMaterialBeforeLockFee.HasValue)
                {
                    verifyInvoiceInfoMaterialBeforeLockFee = ConfigUtil.GetIntConfig(VERIFY_INVOICE_INFO_MATERIAL_BEFORE_LOCK_FEE_CFG) == 1;
                }
                return verifyInvoiceInfoMaterialBeforeLockFee.Value;
            }
        }

        private static bool? autoStoreMediRecordByProgram;
        public static bool AUTO_STORE_MEDI_RECORD_BY_PROGRAM
        {
            get
            {
                if (!autoStoreMediRecordByProgram.HasValue)
                {
                    autoStoreMediRecordByProgram = ConfigUtil.GetIntConfig(AUTO_STORE_MEDI_RECORD_BY_PROGRAM_CFG) == 1;
                }
                return autoStoreMediRecordByProgram.Value;
            }
        }

        private static bool? isNotAllowingChangingPatientIfHeinCardConflict;
        public static bool IS_NOT_ALLOWING_CHANGING_PATIENT_IF_HEIN_CARD_CONFLICT
        {
            get
            {
                if (!isNotAllowingChangingPatientIfHeinCardConflict.HasValue)
                {
                    isNotAllowingChangingPatientIfHeinCardConflict = ConfigUtil.GetIntConfig(IS_NOT_ALLOWING_CHANGING_PATIENT_IF_HEIN_CARD_CONFLICT_CFG) == 1;
                }
                return isNotAllowingChangingPatientIfHeinCardConflict.Value;
            }
        }

        private static bool? doNotAllowDeletingIfExistTransaction;
        public static bool DO_NOT_ALLOW_DELETING_IF_EXIST_TRANSACTION
        {
            get
            {
                if (!doNotAllowDeletingIfExistTransaction.HasValue)
                {
                    doNotAllowDeletingIfExistTransaction = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_DELETING_IF_EXIST_TRANSACTION_CFG) == 1;
                }
                return doNotAllowDeletingIfExistTransaction.Value;
            }
        }

        private static bool? isUsingLastestIcd;
        public static bool IS_USING_LASTEST_ICD
        {
            get
            {
                if (!isUsingLastestIcd.HasValue)
                {
                    isUsingLastestIcd = ConfigUtil.GetIntConfig(IS_USING_LASTEST_ICD_CFG) == 1;
                }
                return isUsingLastestIcd.Value;
            }
        }

        private static bool? isManualEndCode;
        public static bool IS_MANUAL_END_CODE
        {
            get
            {
                if (!isManualEndCode.HasValue)
                {
                    isManualEndCode = ConfigUtil.GetIntConfig(IS_MANUAL_END_CODE_CFG) == 1;
                }
                return isManualEndCode.Value;
            }
        }

        private static bool? isPricingFirstExamAsMainExam;
        public static bool IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM
        {
            get
            {
                if (!isPricingFirstExamAsMainExam.HasValue)
                {
                    isPricingFirstExamAsMainExam = ConfigUtil.GetIntConfig(IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM_CFG) == 1;
                }
                return isPricingFirstExamAsMainExam.Value;
            }
        }

        private static bool? isManualInCode;
        public static bool IS_MANUAL_IN_CODE
        {
            get
            {
                if (!isManualInCode.HasValue)
                {
                    isManualInCode = ConfigUtil.GetIntConfig(IS_MANUAL_IN_CODE_CFG) == 1;
                }
                return isManualInCode.Value;
            }
        }

        private static bool? isAutoInCodeMustReceive;
        /// <summary>
        /// MOS.HIS_TREATMENT.IS_MANUAL_IN_CODE = 2: tu dong sinh so vao vien,
        /// nhung nhap vien vao cung khoa voi phong kham van phai qua nghiep vu tiep nhan chuyen khoa
        /// (thoi gian vao khoa, vao buong lay theo thoi gian tiep nhan)
        /// </summary>
        public static bool IS_AUTO_IN_CODE_MUST_RECEIVE
        {
            get
            {
                if (!isAutoInCodeMustReceive.HasValue)
                {
                    isAutoInCodeMustReceive = ConfigUtil.GetIntConfig(IS_MANUAL_IN_CODE_CFG) == 2;
                }
                return isAutoInCodeMustReceive.Value;
            }
        }

        private static bool? storeMediRecordByProgramIncaseOfTemporaryFinishing;
        public static bool STORE_MEDI_RECORD_BY_PROGRAM_INCASE_OF_TEMPORARY_FINISHING
        {
            get
            {
                if (!storeMediRecordByProgramIncaseOfTemporaryFinishing.HasValue)
                {
                    storeMediRecordByProgramIncaseOfTemporaryFinishing = ConfigUtil.GetIntConfig(STORE_MEDI_RECORD_BY_PROGRAM_INCASE_OF_TEMPORARY_FINISHING_CFG) == 1;
                }
                return storeMediRecordByProgramIncaseOfTemporaryFinishing.Value;
            }
        }

        private static int? manyTreatmentPerDayOption;
        public static int MANY_TREATMENT_PER_DAY_OPTION
        {
            get
            {
                if (!manyTreatmentPerDayOption.HasValue)
                {
                    manyTreatmentPerDayOption = ConfigUtil.GetIntConfig(MANY_TREATMENT_PER_DAY_OPTION_CFG);
                }
                return manyTreatmentPerDayOption.Value;
            }
            set
            {
                manyTreatmentPerDayOption = value;
            }
        }

        private static AlowManyTreatmentOpeningOption? allowManyTreatmentOpeningOption;
        public static AlowManyTreatmentOpeningOption ALLOW_MANY_TREATMENT_OPENING_OPTION
        {
            get
            {
                if (!allowManyTreatmentOpeningOption.HasValue)
                {
                    allowManyTreatmentOpeningOption = (AlowManyTreatmentOpeningOption)ConfigUtil.GetIntConfig(ALLOW_MANY_TREATMENT_OPENING_OPTION_CFG);

                }
                return allowManyTreatmentOpeningOption.Value;
            }
        }

        private static int? storeCodeOption;
        public static int STORE_CODE_OPTION
        {
            get
            {
                if (!storeCodeOption.HasValue)
                {
                    storeCodeOption = ConfigUtil.GetIntConfig(STORE_CODE_OPTION_CFG);
                }
                return storeCodeOption.Value;
            }
        }
        public static int ALLOW_FINISH_DIFFERENT_DEPARTMENT
        {
            get
            {
                if (!AllowFinishDiffrentDepartment.HasValue)
                {
                    AllowFinishDiffrentDepartment = ConfigUtil.GetIntConfig(ALLOW_FINISH_DIFFERENT_DEPARTMENT_CFG);
                }
                return AllowFinishDiffrentDepartment.Value;
            }
        }
        private static int? inCodeFormatOption;
        public static int IN_CODE_FORMAT_OPTION
        {
            get
            {
                if (!inCodeFormatOption.HasValue)
                {
                    inCodeFormatOption = ConfigUtil.GetIntConfig(IN_CODE_FORMAT_OPTION_CFG);
                }
                return inCodeFormatOption.Value;
            }
        }

        private static int? inCodeGenerateOption;
        public static int IN_CODE_GENERATE_OPTION
        {
            get
            {
                if (!inCodeGenerateOption.HasValue)
                {
                    inCodeGenerateOption = ConfigUtil.GetIntConfig(IN_CODE_GENERATE_OPTION_CFG);
                }
                return inCodeGenerateOption.Value;
            }
        }

        private static int? storeCodeSeedTimeOption;
        public static int STORE_CODE_SEED_TIME_OPTION
        {
            get
            {
                if (!storeCodeSeedTimeOption.HasValue)
                {
                    storeCodeSeedTimeOption = ConfigUtil.GetIntConfig(STORE_CODE_SEED_TIME_OPTION_CFG);
                }
                return storeCodeSeedTimeOption.Value;
            }
        }

        private static MustFinishAllServicesBeforeFinishTreatment? mustFinishAllServicesBeforeFinishTreatment;
        public static MustFinishAllServicesBeforeFinishTreatment MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT
        {
            get
            {
                if (!mustFinishAllServicesBeforeFinishTreatment.HasValue)
                {
                    mustFinishAllServicesBeforeFinishTreatment = (MustFinishAllServicesBeforeFinishTreatment)ConfigUtil.GetIntConfig(MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT_CFG);
                }
                return mustFinishAllServicesBeforeFinishTreatment.Value;
            }
        }

        private static bool? mustFinishAllExamBeforeFinishTreatment;
        public static bool MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT
        {
            get
            {
                if (!mustFinishAllExamBeforeFinishTreatment.HasValue)
                {
                    mustFinishAllExamBeforeFinishTreatment = ConfigUtil.GetIntConfig(MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT_CFG) == 1;
                }
                return mustFinishAllExamBeforeFinishTreatment.Value;
            }
        }

        private static CheckPreviousDebtOption? checkPreviousDebtOption;
        public static CheckPreviousDebtOption CHECK_PREVIOUS_DEBT_OPTION
        {
            get
            {
                if (!checkPreviousDebtOption.HasValue)
                {
                    checkPreviousDebtOption = (CheckPreviousDebtOption)ConfigUtil.GetIntConfig(CHECK_PREVIOUS_DEBT_OPTION_CFG);
                }
                return checkPreviousDebtOption.Value;
            }
        }

        private static bool? isCheckPreviousPrescription;
        public static bool IS_CHECK_PREVIOUS_PRESCRIPTION
        {
            get
            {
                if (!isCheckPreviousPrescription.HasValue)
                {
                    isCheckPreviousPrescription = ConfigUtil.GetIntConfig(IS_CHECK_PREVIOUS_PRESCRIPTION_CFG) == 1;
                }
                return isCheckPreviousPrescription.Value;
            }
        }

        private static bool? isCheckPreviousPrescriptionExam;
        public static bool IS_CHECK_PREVIOUS_PRESCRIPTION_EXAM
        {
            get
            {
                if (!isCheckPreviousPrescriptionExam.HasValue)
                {
                    isCheckPreviousPrescriptionExam = ConfigUtil.GetIntConfig(IS_CHECK_PREVIOUS_PRESCRIPTION_EXAM_CFG) == 1;
                }
                return isCheckPreviousPrescriptionExam.Value;
            }
        }

        private static bool? isCheckTodayFinish;
        public static bool IS_CHECK_TODAY_FINISH_TREATMENT
        {
            get
            {
                if (!isCheckTodayFinish.HasValue)
                {
                    isCheckTodayFinish = ConfigUtil.GetIntConfig(IS_CHECK_TODAY_FINISH_TREATMENT_CFG) == 1;
                }
                return isCheckTodayFinish.Value;
            }
        }

        private static bool? autoLockAfterBill;
        public static bool AUTO_LOCK_AFTER_BILL
        {
            get
            {
                if (!autoLockAfterBill.HasValue)
                {
                    autoLockAfterBill = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_BILL_CFG) == 1;
                }
                return autoLockAfterBill.Value;
            }
        }

        private static bool? autoLockAfterRepay;
        public static bool AUTO_LOCK_AFTER_REPAY
        {
            get
            {
                if (!autoLockAfterRepay.HasValue)
                {
                    autoLockAfterRepay = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_REPAY_CFG) == 1;
                }
                return autoLockAfterRepay.Value;
            }
        }

        private static bool? autoLockAfterHeinApproval;
        public static bool AUTO_LOCK_AFTER_HEIN_APPROVAL
        {
            get
            {
                if (!autoLockAfterHeinApproval.HasValue)
                {
                    autoLockAfterHeinApproval = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_HEIN_APPROVAL_CFG) == 1;
                }
                return autoLockAfterHeinApproval.Value;
            }
        }

        private static AutoHeinApprovalAfterFeeLockOption? autoHeinApprovalAfterFeeLockOption;
        public static AutoHeinApprovalAfterFeeLockOption AUTO_HEIN_APPROVAL_AFTER_FEE_LOCK_OPTION
        {
            get
            {
                if (!autoHeinApprovalAfterFeeLockOption.HasValue)
                {
                    autoHeinApprovalAfterFeeLockOption = (AutoHeinApprovalAfterFeeLockOption)ConfigUtil.GetIntConfig(AUTO_HEIN_APPROVAL_AFTER_FEE_LOCK_OPTION_CFG);
                }
                return autoHeinApprovalAfterFeeLockOption.Value;
            }
        }

        private static bool? isAutoApprovalStore;
        /// <summary>
        /// Tu dong duyet ho so benh an khi chon Dat.
        /// =1 => true: tu dong duyet (Dat: null -> CHOT).
        /// Trong (CHUA cau hinh) hoac khac 1 => false: KHONG tu dong duyet (ApprovalStore toggle: null -> Dang xu ly(3); 3 -> CHOT(1)).
        /// Luu y: default cua gia tri trong phai KHOP voi HIS.Desktop (Desktop coi trong = 2 buoc).
        /// </summary>
        public static bool IS_AUTO_APPROVAL_STORE
        {
            get
            {
                if (!isAutoApprovalStore.HasValue)
                {
                    string value = ConfigUtil.GetStrConfig(IS_AUTO_APPROVAL_STORE_CFG);
                    isAutoApprovalStore = !string.IsNullOrWhiteSpace(value) && value.Trim() == "1";
                }
                return isAutoApprovalStore.Value;
            }
        }

        private static bool? DoNotClearOutTimeWhenReopening;
        public static bool DONOT_CLEAR_OUT_TIME_WHEN_REOPENING
        {
            get
            {
                if (!DoNotClearOutTimeWhenReopening.HasValue)
                {
                    DoNotClearOutTimeWhenReopening = ConfigUtil.GetIntConfig(DONOT_CLEAR_OUT_TIME_WHEN_REOPENING_CFG) == 1;
                }
                return DoNotClearOutTimeWhenReopening.Value;
            }
        }


        private static AutoLockAfterFinishIfHasNoPatientPrice? autoLockAfterFinishIfHasNoPatientPrice;
        public static AutoLockAfterFinishIfHasNoPatientPrice AUTO_LOCK_AFTER_FINISH_IF_HAS_NO_PATIENT_PRICE
        {
            get
            {
                if (!autoLockAfterFinishIfHasNoPatientPrice.HasValue)
                {
                    autoLockAfterFinishIfHasNoPatientPrice = (AutoLockAfterFinishIfHasNoPatientPrice)ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_FINISH_IF_HAS_NO_PATIENT_PRICE_CFG);
                }
                return autoLockAfterFinishIfHasNoPatientPrice.Value;
            }
        }

        private static bool? IsDoNotAllowToLockFeeIfMustPay;
        public static bool IS_DO_NOT_ALLOW_TO_LOCK_FEE_IF_MUST_PAY
        {
            get
            {
                if (!IsDoNotAllowToLockFeeIfMustPay.HasValue)
                {
                    IsDoNotAllowToLockFeeIfMustPay = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_LOCK_FEE_IF_MUST_PAY) == 1;
                }
                return IsDoNotAllowToLockFeeIfMustPay.Value;
            }
        }

        private static bool? finishTimeNotGreaterThanCurrentTime;
        public static bool FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME
        {
            get
            {
                if (!finishTimeNotGreaterThanCurrentTime.HasValue)
                {
                    finishTimeNotGreaterThanCurrentTime = ConfigUtil.GetIntConfig(FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME_CFG) == 1;
                }
                return finishTimeNotGreaterThanCurrentTime.Value;
            }
        }

        /// <summary>
        /// Co su dung "dich vu hen kham" khi dang ky tiep don tren kiosk hay khong
        /// </summary>
        private static bool? isUsingAppointmentServiceInKioskReception;
        public static bool IS_USING_APPOINTMENT_SERVICE_IN_KIOSK_RECEPTION
        {
            get
            {
                if (!isUsingAppointmentServiceInKioskReception.HasValue)
                {
                    isUsingAppointmentServiceInKioskReception = ConfigUtil.GetIntConfig(IS_USING_APPOINTMENT_SERVICE_IN_KIOSK_RECEPTION_CFG) == 1;
                }
                return isUsingAppointmentServiceInKioskReception.Value;
            }
        }

        /// <summary>
        /// So ngay cho phep den muon hon so voi ngay hen kham
        /// </summary>
        private static int? allowedAppointmentDayAfter;
        public static int ALLOWED_APPOINTMENT_DAY_AFTER
        {
            get
            {
                if (!allowedAppointmentDayAfter.HasValue)
                {
                    allowedAppointmentDayAfter = ConfigUtil.GetIntConfig(ALLOWED_APPOINTMENT_DAY_AFTER_CFG);
                }
                return allowedAppointmentDayAfter.Value;
            }
        }

        /// <summary>
        /// So ngay cho phep den som hon so voi ngay hen kham
        /// </summary>
        private static int? allowedAppointmentDayBefore;
        public static int ALLOWED_APPOINTMENT_DAY_BEFORE
        {
            get
            {
                if (!allowedAppointmentDayBefore.HasValue)
                {
                    allowedAppointmentDayBefore = ConfigUtil.GetIntConfig(ALLOWED_APPOINTMENT_DAY_BEFORE_CFG);
                }
                return allowedAppointmentDayBefore.Value;
            }
        }

        /// <summary>
        /// Cau hinh cho phep giu "ma luu tru" khi xoa ho so khoi tu luu tru hay khong
        /// </summary>
        private static bool? isKeepingStoreCode;
        public static bool IS_KEEPING_STORE_CODE
        {
            get
            {
                if (!isKeepingStoreCode.HasValue)
                {
                    isKeepingStoreCode = ConfigUtil.GetIntConfig(IS_KEEPING_STORE_CODE_CFG) == 1;
                }
                return isKeepingStoreCode.Value;
            }
        }

        private static EndCodeOption endCodeOption;
        public static EndCodeOption END_CODE_OPTION
        {
            get
            {
                if (endCodeOption == 0)
                {
                    try
                    {
                        endCodeOption = (EndCodeOption)ConfigUtil.GetIntConfig(END_CODE_OPTION_CFG);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                }
                return endCodeOption;
            }
        }

        private static StartCodeConfig startInCode;
        public static StartCodeConfig START_IN_CODE
        {
            get
            {
                if (startInCode == null)
                {
                    startInCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_IN_CODE_CFG));
                }
                return startInCode;
            }
        }

        private static StartCodeConfig startStoreCode;
        public static StartCodeConfig START_STORE_CODE
        {
            get
            {
                if (startStoreCode == null)
                {
                    startStoreCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_STORE_CODE_CFG));
                }
                return startStoreCode;
            }
        }

        private static StartCodeConfig startEndCode;
        public static StartCodeConfig START_END_CODE
        {
            get
            {
                if (startEndCode == null)
                {
                    startEndCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_END_CODE_CFG));
                }
                return startEndCode;
            }
        }

        /// <summary>
        /// Co su dung thoi gian ra vien cho thoi gian khoa vien phi trong truong hop tu dong hay ko
        /// </summary>
        private static bool? isUsingOutTimeForFeeLockTimeInCaseOfAuto;
        public static bool IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO
        {
            get
            {
                if (!isUsingOutTimeForFeeLockTimeInCaseOfAuto.HasValue)
                {
                    isUsingOutTimeForFeeLockTimeInCaseOfAuto = ConfigUtil.GetIntConfig(IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO_CFG) == 1;
                }
                return isUsingOutTimeForFeeLockTimeInCaseOfAuto.Value;
            }
        }

        /// <summary>
        /// Co cho phep thoi gian duyet khoa vien phi lon hon thoi gian hien tai hay ko
        /// </summary>
        private static bool? allowFeeLockTimeGreaterThanSystemTime;
        public static bool ALLOW_FEE_LOCK_TIME_GREATER_THAN_SYSTEM_TIME
        {
            get
            {
                if (!allowFeeLockTimeGreaterThanSystemTime.HasValue)
                {
                    allowFeeLockTimeGreaterThanSystemTime = ConfigUtil.GetIntConfig(ALLOW_FEE_LOCK_TIME_GREATER_THAN_SYSTEM_TIME_CFG) == 1;
                }
                return allowFeeLockTimeGreaterThanSystemTime.Value;
            }
        }

        private static bool? generateOutCodeInCaseOfTempFinishing;
        public static bool GENERATE_OUT_CODE_IN_CASE_OF_TEMP_FINISHING
        {
            get
            {
                if (!generateOutCodeInCaseOfTempFinishing.HasValue)
                {
                    generateOutCodeInCaseOfTempFinishing = ConfigUtil.GetIntConfig(GENERATE_OUT_CODE_IN_CASE_OF_TEMP_FINISHING_CFG) == 1;
                }
                return generateOutCodeInCaseOfTempFinishing.Value;
            }
        }

        private static bool? generateEndCodeInCaseOfTempFinishing;
        public static bool GENERATE_END_CODE_IN_CASE_OF_TEMP_FINISHING
        {
            get
            {
                if (!generateEndCodeInCaseOfTempFinishing.HasValue)
                {
                    generateEndCodeInCaseOfTempFinishing = ConfigUtil.GetIntConfig(GENERATE_END_CODE_IN_CASE_OF_TEMP_FINISHING_CFG) == 1;
                }
                return generateEndCodeInCaseOfTempFinishing.Value;
            }
        }

        private static bool? warningOverSixMonths;
        public static bool FIVE_YEAR_WARNING_OVER_SIX_MONTHS
        {
            get
            {
                if (!warningOverSixMonths.HasValue)
                {
                    warningOverSixMonths = ConfigUtil.GetIntConfig(CONFIG_KEY__WARNING_OVER_SIX_MONTH) == 1;
                }
                return warningOverSixMonths.Value;
            }
        }

        private static bool? mustFinishAllExamForAddExam;
        public static bool MUST_FINISH_ALL_EXAM_FOR_ADD_EXAM
        {
            get
            {
                if (!mustFinishAllExamForAddExam.HasValue)
                {
                    mustFinishAllExamForAddExam = ConfigUtil.GetIntConfig(CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_ADD_EXAM) == 1;
                }
                return mustFinishAllExamForAddExam.Value;
            }
        }

        private static bool? mustFinishAllExamForHospitalize;
        public static bool MUST_FINISH_ALL_EXAM_FOR_HOSPITALIZE
        {
            get
            {
                if (!mustFinishAllExamForHospitalize.HasValue)
                {
                    mustFinishAllExamForHospitalize = ConfigUtil.GetIntConfig(CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_HOSPITALIZE) == 1;
                }
                return mustFinishAllExamForHospitalize.Value;
            }
        }

        private static bool? doNotAllowCreateOrEditTracking;
        public static bool DO_NOT_ALLOW_CREATE_OR_EDIT_TRACKING
        {
            get
            {
                if (!doNotAllowCreateOrEditTracking.HasValue)
                {
                    doNotAllowCreateOrEditTracking = ConfigUtil.GetIntConfig(CONFIG_KEY__DOT_NOT_ALLOW_CREATE_OR_EDIT_TRACKING) == 1;
                }
                return doNotAllowCreateOrEditTracking.Value;
            }
        }

        private static bool? notifyApproveMediRecordWhenTreatmentFinish;
        public static bool NOTIFY_APPROVE_MEDI_RECORD_WHEN_TREATMENT_FINISH
        {
            get
            {
                if (!notifyApproveMediRecordWhenTreatmentFinish.HasValue)
                {
                    notifyApproveMediRecordWhenTreatmentFinish = ConfigUtil.GetIntConfig(CONFIG_KEY__NOTIFY_APPROVE_MEDI_REOCORD_WHEN_FINISH_TREATMENT) == 1;
                }
                return notifyApproveMediRecordWhenTreatmentFinish.Value;
            }
        }

        private static int? blockAppointmentOption;
        public static int BLOCK_APPOINTMENT_OPTION
        {
            get
            {
                if (!blockAppointmentOption.HasValue)
                {
                    blockAppointmentOption = ConfigUtil.GetIntConfig(CONFIG_KEY__FINISH__BLOCK_APPOINTMENT);
                }
                return blockAppointmentOption.Value;
            }
        }

        private static bool? updateInfoOption;
        public static bool UPDATE_INFO_OPTION
        {
            get
            {
                if (!updateInfoOption.HasValue)
                {
                    updateInfoOption = ConfigUtil.GetIntConfig(UPDATE_INFO_OPTION_CFG) == 1;
                }
                return updateInfoOption.Value;
            }
        }

        private static ApproveMediRecordBeforeLockFeeOption? approveMediRecordBeforeLockFeeOption;
        public static ApproveMediRecordBeforeLockFeeOption APPROVE_MEDI_RECORD_BEFORE_LOCK_FEE_OPTION
        {
            get
            {
                if (!approveMediRecordBeforeLockFeeOption.HasValue)
                {
                    approveMediRecordBeforeLockFeeOption = (ApproveMediRecordBeforeLockFeeOption)ConfigUtil.GetIntConfig(CONFIG_KEY__HIS_TREATMENT__LOCK_FEE_AFTER_APPROVE_MEDI_RECORD__OPTION);

                }
                return approveMediRecordBeforeLockFeeOption.Value;
            }
        }

        private static MustApproveRationBeforeFinishTreatment? mustApproveRationBeforeFinish;
        public static MustApproveRationBeforeFinishTreatment MUST_APPROVE_RATION_BEFORE_FINISH
        {
            get
            {
                if (!mustApproveRationBeforeFinish.HasValue)
                {
                    mustApproveRationBeforeFinish = (MustApproveRationBeforeFinishTreatment)ConfigUtil.GetIntConfig(FINISH_MUST_APPROVE_ALL_RATION_CFG);

                }
                return mustApproveRationBeforeFinish.Value;
            }
        }

        private static StartCodeConfig GetStartCodeConfig(string input)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(input))
                {
                    string[] cfgs = input.Split(':');
                    if (cfgs != null && cfgs.Length >= 2)
                    {
                        StartCodeConfig rs = new StartCodeConfig();
                        rs.StartNumber = long.Parse(cfgs[0]);
                        rs.StartYear = long.Parse(cfgs[1]);
                        return rs;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        private static int? miniumTimesForExamWithSubclinicals;
        public static int? MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS
        {
            get
            {
                if (!miniumTimesForExamWithSubclinicals.HasValue)
                {
                    miniumTimesForExamWithSubclinicals = ConfigUtil.GetIntConfig(CFG_MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS);
                }

                return miniumTimesForExamWithSubclinicals.Value;
            }
        }

        private static bool? isIntructionTimeMustNotGreaterThanFinishTime;
        public static bool IS_INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME
        {
            get
            {
                if (!isIntructionTimeMustNotGreaterThanFinishTime.HasValue)
                {
                    isIntructionTimeMustNotGreaterThanFinishTime = ConfigUtil.GetIntConfig(INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME_CFG) == 1;
                }
                return isIntructionTimeMustNotGreaterThanFinishTime.Value;
            }
        }

        private static int? serviceFinishTimeMustBeLessThanOutTime;
        public static int SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME
        {
            get
            {
                if (!serviceFinishTimeMustBeLessThanOutTime.HasValue)
                {
                    serviceFinishTimeMustBeLessThanOutTime = ConfigUtil.GetIntConfig(SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME_OPTION_CFG);
                }
                return serviceFinishTimeMustBeLessThanOutTime.Value;
            }
        }

        private static string defaultOfAutoEnd;
        public static string DEFAULT_OF_AUTO_END
        {
            get
            {
                if (defaultOfAutoEnd == null)
                {
                    defaultOfAutoEnd = ConfigUtil.GetStrConfig(DEFAULT_OF_AUTO_END_CFG);
                }
                return defaultOfAutoEnd;
            }
        }

        private static AutoSetIcdWhenFinishInAdditionExamOption? autoSetIcdWhenFinishInAdditionExamOption;
        public static AutoSetIcdWhenFinishInAdditionExamOption AUTO_SET_ICD_WHEN_FINISH_IN_ADDITION_EXAM_OPTION
        {
            get
            {
                if (!autoSetIcdWhenFinishInAdditionExamOption.HasValue)
                {
                    autoSetIcdWhenFinishInAdditionExamOption = (AutoSetIcdWhenFinishInAdditionExamOption)ConfigUtil.GetIntConfig(AUTO_SET_ICD_WHEN_FINISH_IN_ADDITION_EXAM_OPTION_CFG);
                }
                return autoSetIcdWhenFinishInAdditionExamOption.Value;
            }
        }

        private static GenerateStoreBordereauCodeWhenLockHeinOption? generateStoreBordereauCodeWhenLockHein;
        public static GenerateStoreBordereauCodeWhenLockHeinOption GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN
        {
            get
            {
                if (!generateStoreBordereauCodeWhenLockHein.HasValue)
                {
                    generateStoreBordereauCodeWhenLockHein = (GenerateStoreBordereauCodeWhenLockHeinOption)ConfigUtil.GetIntConfig(GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN_CFG);
                }
                return generateStoreBordereauCodeWhenLockHein.Value;
            }
        }

        /// <summary>
        /// Bat tinh nang den bu hoan ung (cho phep hoan ung vuot muc khi HIS_TREATMENT.IS_COMPENSATION = 1).
        /// 1: Bat - check IS_COMPENSATION cua ho so, neu = 1 thi bo qua chan "so tien con phai tra > 0"
        /// 0 / khac 1: Tat - giu nguyen logic chan cu
        /// </summary>
        private static bool? isCompensationRefundEnable;
        public static bool IS_COMPENSATION_REFUND_ENABLE
        {
            get
            {
                if (!isCompensationRefundEnable.HasValue)
                {
                    isCompensationRefundEnable = ConfigUtil.GetIntConfig(COMPENSATION_REFUND_ENABLE_CFG) == 1;
                }
                return isCompensationRefundEnable.Value;
            }
        }

        private static bool? isAllowDeletingIfExistServiceReq;
        public static bool IS_ALLOW_DELETING_IF_EXIST_SERVICE_REQ
        {
            get
            {
                if (!isAllowDeletingIfExistServiceReq.HasValue)
                {
                    isAllowDeletingIfExistServiceReq = ConfigUtil.GetIntConfig(IS_ALLOW_DELETING_IF_EXIST_SERVICE_REQ_CFG) == 1;
                }
                return isAllowDeletingIfExistServiceReq.Value;
            }
        }

        private static bool? isAllowInCodeGenerateTypeOption;
        public static bool IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION
        {
            get
            {
                if (!isAllowInCodeGenerateTypeOption.HasValue)
                {
                    isAllowInCodeGenerateTypeOption = ConfigUtil.GetIntConfig(IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION_CFG) == 1;
                }
                return isAllowInCodeGenerateTypeOption.Value;
            }
        }

        private static bool? autoCreateWhenAppointment;
        public static bool AUTO_CREATE_WHEN_APPOINTMENT
        {
            get
            {
                if (!autoCreateWhenAppointment.HasValue)
                {
                    autoCreateWhenAppointment = ConfigUtil.GetIntConfig(AUTO_CREATE_WHEN_APPOINTMENT_CFG) == 1;
                }
                return autoCreateWhenAppointment.Value;
            }
        }

        private static List<DeathSyncInfo> deathSyncInfo;
        public static List<DeathSyncInfo> DEATH_SYNC_INFO
        {
            get
            {
                if (deathSyncInfo == null)
                {
                    deathSyncInfo = GetByKey(DEATH_CONNECTION_INFO_CFG);
                }
                return deathSyncInfo;
            }
            set
            {
                deathSyncInfo = value;
            }
        }

        private static bool? isRequiredMrSummaryDetailWhenStore;
        public static bool IS_REQUIRED_MR_SUMMARY_DETAIL_WHEN_STORE
        {
            get
            {
                if (!isRequiredMrSummaryDetailWhenStore.HasValue)
                {
                    isRequiredMrSummaryDetailWhenStore = ConfigUtil.GetIntConfig(IS_REQUIRED_MR_SUMMARY_DETAIL_WHEN_STORE_CFG) == 1;
                }
                return isRequiredMrSummaryDetailWhenStore.Value;
            }
        }

        private static int? serviceFinishTimeMustBeLessThanPresTime;
        public static int SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_PRES_TIME
        {
            get
            {
                if (!serviceFinishTimeMustBeLessThanPresTime.HasValue)
                {
                    serviceFinishTimeMustBeLessThanPresTime = ConfigUtil.GetIntConfig(SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_PRES_TIME_OPTION_CFG);
                }
                return serviceFinishTimeMustBeLessThanPresTime.Value;
            }
        }

        private static bool? finishDhstRequiredWeight;
        public static bool FINISH_DHST_REQUIRED_WEIGHT
        {
            get
            {
                if (!finishDhstRequiredWeight.HasValue)
                {
                    finishDhstRequiredWeight = ConfigUtil.GetIntConfig(FINISH_DHST_REQUIRED_WEIGHT_CFG) == 1;
                }
                return finishDhstRequiredWeight.Value;
            }
        }

        private static List<DeathSyncInfo> GetByKey(string code)
        {
            List<DeathSyncInfo> result = new List<DeathSyncInfo>();
            try
            {
                string data = ConfigUtil.GetStrConfig(code);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    string[] branchGroup = data.Split('|');
                    foreach (var item in branchGroup)
                    {
                        string[] sp = item.Split(';');
                        if (sp.Length > 4)
                        {
                            DeathSyncInfo info = new DeathSyncInfo();
                            info.HeinMediOrgCode = sp[0];
                            info.User = sp[1];
                            info.Password = sp[2];
                            info.Url = sp[3];
                            if (sp.Length > 4)
                            {
                                info.CertificateLink = sp[4];
                            }
                            if (sp.Length > 5)
                            {
                                info.CertificatePass = sp[5];
                            }

                            result.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = new List<DeathSyncInfo>();
            }

            return result;
        }

        private static List<long> XmlCheckInPatientTypeIds;
        public static List<long> XML_CHECK_IN__PATIENT_TYPE_IDs
        {
            get
            {
                if (XmlCheckInPatientTypeIds == null)
                {
                    XmlCheckInPatientTypeIds = GetIds(XML_CHECK_IN__PATIENT_TYPE_CODES_CFG);
                }
                return XmlCheckInPatientTypeIds;
            }
        }

        private static StoreBordereauSeedCodeOption? storeBordereauCodeOption;
        public static StoreBordereauSeedCodeOption STORE_BORDEREAU_CODE_OPTION

        {
            get
            {
                if (!storeBordereauCodeOption.HasValue)
                {
                    storeBordereauCodeOption = (StoreBordereauSeedCodeOption)ConfigUtil.GetIntConfig(STORE_BORDEREAU_CODE_OPTION_CFG);
                }
                return storeBordereauCodeOption.Value;
            }
        }
        private static List<long> GetIds(string code)
        {
            List<long> result = null;
            try
            {
                List<string> codes = ConfigUtil.GetStrConfigs(code);
                if (codes != null)
                {
                    List<string> codeStrs = new List<string>();
                    foreach (var item in codes)
                    {
                        string[] arr = item.Split('|');
                        if (arr != null)
                        {
                            codeStrs.AddRange(arr);
                        }
                    }
                    if (codeStrs != null && codeStrs.Count > 0)
                    {
                        result = HisPatientTypeCFG.DATA.Where(o => codeStrs.Contains( o.PATIENT_TYPE_CODE)).Select(o => o.ID).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public static void Reload()
        {
            isAutoDetectReceivingDepartmentByFirstExamExecuteRoom = ConfigUtil.GetIntConfig(IS_AUTO_DETECT_RECEIVING_DEPARTMENT_BY_FIRST_EXAM_EXECUTE_ROOM_CFG) == 1;
            manyTreatmentPerDayOption = ConfigUtil.GetIntConfig(MANY_TREATMENT_PER_DAY_OPTION_CFG);
            allowManyTreatmentOpeningOption = (AlowManyTreatmentOpeningOption)ConfigUtil.GetIntConfig(ALLOW_MANY_TREATMENT_OPENING_OPTION_CFG);
            storeCodeOption = ConfigUtil.GetIntConfig(STORE_CODE_OPTION_CFG);
            storeCodeSeedTimeOption = ConfigUtil.GetIntConfig(STORE_CODE_SEED_TIME_OPTION_CFG);
            inCodeGenerateOption = ConfigUtil.GetIntConfig(IN_CODE_GENERATE_OPTION_CFG);
            inCodeFormatOption = ConfigUtil.GetIntConfig(IN_CODE_FORMAT_OPTION_CFG);
            mustFinishAllServicesBeforeFinishTreatment = (MustFinishAllServicesBeforeFinishTreatment)ConfigUtil.GetIntConfig(MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT_CFG);
            mustFinishAllExamBeforeFinishTreatment = ConfigUtil.GetIntConfig(MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT_CFG) == 1;
            checkPreviousDebtOption = (CheckPreviousDebtOption)ConfigUtil.GetIntConfig(CHECK_PREVIOUS_DEBT_OPTION_CFG);
            isCheckPreviousPrescription = ConfigUtil.GetIntConfig(IS_CHECK_PREVIOUS_PRESCRIPTION_CFG) == 1;
            isCheckPreviousPrescriptionExam = ConfigUtil.GetIntConfig(IS_CHECK_PREVIOUS_PRESCRIPTION_EXAM_CFG) == 1;
            autoLockAfterBill = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_BILL_CFG) == 1;
            autoLockAfterRepay = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_REPAY_CFG) == 1;
            autoLockAfterHeinApproval = ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_HEIN_APPROVAL_CFG) == 1;
            autoHeinApprovalAfterFeeLockOption = (AutoHeinApprovalAfterFeeLockOption)ConfigUtil.GetIntConfig(AUTO_HEIN_APPROVAL_AFTER_FEE_LOCK_OPTION_CFG);
            {
                string autoApprovalStoreValue = ConfigUtil.GetStrConfig(IS_AUTO_APPROVAL_STORE_CFG);
                isAutoApprovalStore = !string.IsNullOrWhiteSpace(autoApprovalStoreValue) && autoApprovalStoreValue.Trim() == "1";
            }
            isWarnDuplicateReceptionInDay = ConfigUtil.GetIntConfig(IS_WARN_DUPLICATE_RECEPTION_IN_DAY_CFG) == 1;
            isManualEndCode = ConfigUtil.GetIntConfig(IS_MANUAL_END_CODE_CFG) == 1;
            isPricingFirstExamAsMainExam = ConfigUtil.GetIntConfig(IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM_CFG) == 1;
            finishTimeNotGreaterThanCurrentTime = ConfigUtil.GetIntConfig(FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME_CFG) == 1;
            isUsingLastestIcd = ConfigUtil.GetIntConfig(IS_USING_LASTEST_ICD_CFG) == 1;
            isCheckTodayFinish = ConfigUtil.GetIntConfig(IS_CHECK_TODAY_FINISH_TREATMENT_CFG) == 1;
            isUsingAppointmentServiceInKioskReception = ConfigUtil.GetIntConfig(IS_USING_APPOINTMENT_SERVICE_IN_KIOSK_RECEPTION_CFG) == 1;
            allowedAppointmentDayAfter = ConfigUtil.GetIntConfig(ALLOWED_APPOINTMENT_DAY_AFTER_CFG);
            allowedAppointmentDayBefore = ConfigUtil.GetIntConfig(ALLOWED_APPOINTMENT_DAY_BEFORE_CFG);
            isKeepingStoreCode = ConfigUtil.GetIntConfig(IS_KEEPING_STORE_CODE_CFG) == 1;
            DoNotClearOutTimeWhenReopening = ConfigUtil.GetIntConfig(DONOT_CLEAR_OUT_TIME_WHEN_REOPENING_CFG) == 1;
            mustSetProgramWhenFinishingInPatient = ConfigUtil.GetIntConfig(MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT_CFG) == 1;
            xml2076FolderPath = ConfigUtil.GetStrConfig(XML2076_FOLDER_PATH_CFG);
            hsmIsUseHsmCfg = ConfigUtil.GetStrConfig(HSM_IS_USE_HSM_CFG);
            XmlCheckInPatientTypeIds = GetIds(XML_CHECK_IN__PATIENT_TYPE_CODES_CFG);
            AllowFinishDiffrentDepartment = ConfigUtil.GetIntConfig(ALLOW_FINISH_DIFFERENT_DEPARTMENT_CFG);
            try
            {
                endCodeOption = (EndCodeOption)ConfigUtil.GetIntConfig(END_CODE_OPTION_CFG);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            isNotAllowingChangingPatientIfHeinCardConflict = ConfigUtil.GetIntConfig(IS_NOT_ALLOWING_CHANGING_PATIENT_IF_HEIN_CARD_CONFLICT_CFG) == 1;

            startEndCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_END_CODE_CFG));
            startInCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_IN_CODE_CFG));
            startStoreCode = HisTreatmentCFG.GetStartCodeConfig(ConfigUtil.GetStrConfig(START_STORE_CODE_CFG));
            doNotAllowDeletingIfExistTransaction = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_DELETING_IF_EXIST_TRANSACTION_CFG) == 1;
            autoLockAfterFinishIfHasNoPatientPrice = (AutoLockAfterFinishIfHasNoPatientPrice)ConfigUtil.GetIntConfig(AUTO_LOCK_AFTER_FINISH_IF_HAS_NO_PATIENT_PRICE_CFG);
            IsDoNotAllowToLockFeeIfMustPay = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_LOCK_FEE_IF_MUST_PAY) == 1;
            isUsingOutTimeForFeeLockTimeInCaseOfAuto = ConfigUtil.GetIntConfig(IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO_CFG) == 1;
            allowFeeLockTimeGreaterThanSystemTime = ConfigUtil.GetIntConfig(ALLOW_FEE_LOCK_TIME_GREATER_THAN_SYSTEM_TIME_CFG) == 1;
            generateOutCodeInCaseOfTempFinishing = ConfigUtil.GetIntConfig(GENERATE_OUT_CODE_IN_CASE_OF_TEMP_FINISHING_CFG) == 1;
            warningOverSixMonths = ConfigUtil.GetIntConfig(CONFIG_KEY__WARNING_OVER_SIX_MONTH) == 1;
            mustFinishAllExamForAddExam = ConfigUtil.GetIntConfig(CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_ADD_EXAM) == 1;
            mustFinishAllExamForHospitalize = ConfigUtil.GetIntConfig(CONFIG_KEY__MUST_FINISH_ALL_EXAM_FOR_HOSPITALIZE) == 1;
            mustFinishServiceForHospitalize = ConfigUtil.GetIntConfig(MUST_FINISH_SERVICE_FOR_HOSPITALIZE_CFG) == 1;
            isIssueReceptionNumOrder = ConfigUtil.GetIntConfig(IS_ISSUE_RECEPTION_NUM_ORDER_CFG) == 1;
            isIssueExamOrder = ConfigUtil.GetIntConfig(IS_ISSUE_EXAM_ORDER_CFG) == 1;
            isAppointmentOnlyOnePerTreatment = ConfigUtil.GetIntConfig(APPOINTMENT_ONLY_ONE_PER_TREATMENT_CFG) == 1;
            doNotAllowCreateOrEditTracking = ConfigUtil.GetIntConfig(CONFIG_KEY__DOT_NOT_ALLOW_CREATE_OR_EDIT_TRACKING) == 1;
            notifyApproveMediRecordWhenTreatmentFinish = ConfigUtil.GetIntConfig(CONFIG_KEY__NOTIFY_APPROVE_MEDI_REOCORD_WHEN_FINISH_TREATMENT) == 1;
            autoStoreMediRecordByProgram = ConfigUtil.GetIntConfig(AUTO_STORE_MEDI_RECORD_BY_PROGRAM_CFG) == 1;
            generateEndCodeInCaseOfTempFinishing = ConfigUtil.GetIntConfig(GENERATE_END_CODE_IN_CASE_OF_TEMP_FINISHING_CFG) == 1;

            try
            {
                approveMediRecordBeforeLockFeeOption = (ApproveMediRecordBeforeLockFeeOption)ConfigUtil.GetIntConfig(CONFIG_KEY__HIS_TREATMENT__LOCK_FEE_AFTER_APPROVE_MEDI_RECORD__OPTION);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            verifyInvoiceInfoMaterialBeforeLockFee = ConfigUtil.GetIntConfig(VERIFY_INVOICE_INFO_MATERIAL_BEFORE_LOCK_FEE_CFG) == 1;
            xml4210CollinearFolderPath = ConfigUtil.GetStrConfig(XML4210_COLLINEAR_FOLDER_PATH_CFG);
            isXmlCollinearOnlyBhytPatientType = ConfigUtil.GetIntConfig(XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE_CFG) == 1;
            blockAppointmentOption = ConfigUtil.GetIntConfig(CONFIG_KEY__FINISH__BLOCK_APPOINTMENT);
            isManualInCode = ConfigUtil.GetIntConfig(IS_MANUAL_IN_CODE_CFG) == 1;
            isAutoInCodeMustReceive = ConfigUtil.GetIntConfig(IS_MANUAL_IN_CODE_CFG) == 2;

            mustConfirmWhenUnfinish = ConfigUtil.GetIntConfig(IS_MUST_CONFIRM_WHEN_UNFINISH_CFG) == 1;

            storeMediRecordByProgramIncaseOfTemporaryFinishing = ConfigUtil.GetIntConfig(STORE_MEDI_RECORD_BY_PROGRAM_INCASE_OF_TEMPORARY_FINISHING_CFG) == 1;
            xmlCheckInFolderPath = ConfigUtil.GetStrConfig(XML_CHECK_IN_FOLDER_PATH_CFG);
            autoExportXmlCheckIn = ConfigUtil.GetIntConfig(AUTO_EXPORT_XML_CHECK_IN_CFG) == 1;
            emergencyClassify = ConfigUtil.GetIntConfig(EMERGENCY_CLASSIFY_CFG) == 1;
            usingExamSubIcdWhenFinishOption = (UsingExamSubIcdWhenFinishOption)ConfigUtil.GetIntConfig(USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON_CFG);
            paylaterDetermineOption = (PaylaterDetermineOption)ConfigUtil.GetIntConfig(PAYLATER_DETERMINE_OPTION_CFG);
            paylaterOnFinishOption = (PaylaterWarningOption)ConfigUtil.GetIntConfig(PAYLATER_ON_FINISH_OPTION_CFG);
            paylaterMinDebtAmount = ConfigUtil.GetIntConfig(PAYLATER_MIN_DEBT_AMOUNT_CFG);
            payBeforeFinishOption = ConfigUtil.GetIntConfig(PAY_BEFORE_FINISH_OPTION_CFG);
            updateInfoOption = ConfigUtil.GetIntConfig(UPDATE_INFO_OPTION_CFG) == 1;
            isIntructionTimeMustNotGreaterThanFinishTime = ConfigUtil.GetIntConfig(INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME_CFG) == 1;
            serviceFinishTimeMustBeLessThanOutTime = ConfigUtil.GetIntConfig(SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME_OPTION_CFG);
            autoSetIcdWhenFinishInAdditionExamOption = (AutoSetIcdWhenFinishInAdditionExamOption)ConfigUtil.GetIntConfig(AUTO_SET_ICD_WHEN_FINISH_IN_ADDITION_EXAM_OPTION_CFG);
            generateStoreBordereauCodeWhenLockHein = (GenerateStoreBordereauCodeWhenLockHeinOption)ConfigUtil.GetIntConfig(GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN_CFG);
            isCompensationRefundEnable = ConfigUtil.GetIntConfig(COMPENSATION_REFUND_ENABLE_CFG) == 1;
            isAllowDeletingIfExistServiceReq = ConfigUtil.GetIntConfig(IS_ALLOW_DELETING_IF_EXIST_SERVICE_REQ_CFG) == 1;
            defaultOfAutoEnd = ConfigUtil.GetStrConfig(DEFAULT_OF_AUTO_END_CFG);
            isAllowInCodeGenerateTypeOption = ConfigUtil.GetIntConfig(IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION_CFG) == 1;
            storeCodeOptionDetail = ConfigUtil.GetStrConfig(STORE_CODE_OPTION_DETAIL_CFG);
            try
            {
                mustApproveRationBeforeFinish = (MustApproveRationBeforeFinishTreatment)ConfigUtil.GetIntConfig(FINISH_MUST_APPROVE_ALL_RATION_CFG);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            try
            {
                miniumTimesForExamWithSubclinicals = ConfigUtil.GetIntConfig(CFG_MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            autoCreateWhenAppointment = ConfigUtil.GetIntConfig(AUTO_CREATE_WHEN_APPOINTMENT_CFG) == 1;
            deathSyncInfo = GetByKey(DEATH_CONNECTION_INFO_CFG);
            isRequiredMrSummaryDetailWhenStore = ConfigUtil.GetIntConfig(IS_REQUIRED_MR_SUMMARY_DETAIL_WHEN_STORE_CFG) == 1;
            serviceFinishTimeMustBeLessThanPresTime = ConfigUtil.GetIntConfig(SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_PRES_TIME_OPTION_CFG);
            finishDhstRequiredWeight = ConfigUtil.GetIntConfig(FINISH_DHST_REQUIRED_WEIGHT_CFG) == 1;
            storeBordereauCodeOption = (StoreBordereauSeedCodeOption)ConfigUtil.GetIntConfig(STORE_BORDEREAU_CODE_OPTION_CFG);
            useOutpatientInCodeByYearOption = ConfigUtil.GetIntConfig(USE_OUTPATIENT_IN_CODE_BY_YEAR_CFG);
            useOutpatientStoreCodeByProgram = ConfigUtil.GetIntConfig(USE_OUTPATIENT_STORE_CODE_BY_PROGRAM_CFG) == 1;
            requireCccdWhenFinish = ConfigUtil.GetIntConfig(REQUIRE_CCCD_WHEN_FINISH_CFG) == 1;
            checkUsedDrugQuantityMismatch = ConfigUtil.GetIntConfig(CHECK_USED_DRUG_QUANTITY_MISMATCH_CFG) == 1;
            chronicChangeTreatmentTypeOption = ConfigUtil.GetIntConfig(CHRONIC_CHANGE_TREATMENT_TYPE_OPTION_CFG) == 1;
            allowEditChronicOption = ConfigUtil.GetIntConfig(ALLOW_EDIT_CHRONIC_OPTION_CFG) == 1;
            emergencyInPatientHours = ConfigUtil.GetIntConfig(EMERGENCY_IN_PATIENT_HOURS_CFG);
            emergencyExamPatientTypeCode = ConfigUtil.GetStrConfig(EMERGENCY_EXAM_PATIENT_TYPE_CODE_CFG);
            isNotAllowPrescriptionEndGreaterThanFinishingWithStayInPatient = ConfigUtil.GetIntConfig(IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG) == 2;
            isNotAllowBedEndGreaterThanFinishingWithStayInPatient = ConfigUtil.GetIntConfig(IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT_CFG) == 2;
            UnableToFinishAfterTimeOption = ConfigUtil.GetStrConfig(UNABLE_TO_FINISH_AFTER_TIME_OPTION_CFG);
        }
    }
}
