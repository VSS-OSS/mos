using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.Config
{
    class HisServiceReqCFG
    {
        /// <summary>
        /// Chon cac he thong LIS tich hop
        /// </summary>
        public enum ManyDaysPrescriptionOption
        {
            /// <summary>
            /// Theo ca don
            /// </summary>
            BY_PRES = 1,
            /// <summary>
            /// Theo tung thuoc/vat tu trong don
            /// </summary>
            BY_ITEM = 2,
        }

        /// <summary>
        /// Chon cac he thong LIS tich hop
        /// </summary>
        public enum AutoCreateSaleExpMestOption
        {
            /// <summary>
            /// 1: Tự động tạo phiếu xuất bán cho thuốc vật tư mua ngoài khi kê đơn phòng khám
            /// </summary>
            OPTION_1 = 1,
            /// <summary>
            /// 2: Tự động tạo phiếu xuất bán cho thuốc vật tư mua ngoài khi kê đơn phòng khám và kê đơn buồng bệnh
            /// </summary>
            OPTION_2 = 2,
            /// <summary>
            /// 3: Không tự động tạo phiếu xuất bán, chỉ khóa (giữ chỗ) khả dụng tại nhà thuốc được chọn khi kê đơn phòng khám thuốc vật tư mua ngoài.
            /// Nhà thuốc tạo phiếu xuất bán theo đơn thì giải phóng phần giữ chỗ (việc 57209)
            /// </summary>
            OPTION_3 = 3,
        }

        public enum AutoSetMainExamWhichFinishOption
        {
            /// <summary>
            /// Tu dung cap nhat cong kham xu tri ra vien la cong kham chinh
            /// </summary>
            OPT1 = 1,
            /// <summary>
            /// Tu dong cap nhạt cong kham xu tri dau tien la cong kham chinh
            /// </summary>
            OPT2 = 2,
        }
        

        /// <summary>
        /// Cac tuy chon tach don thuoc theo nhom/loai thuoc/vat tu
        /// </summary>
        public enum SpitPresByByGroupOption
        {
            /// <summary>
            /// Tach thanh 4 loai: 
            /// - Gay nghien
            /// - Huong than
            /// - San pham ho tro (bao gom Vat tu + Thuc pham chuc nang)
            /// - Thuoc thuong (thuoc con lai)
            /// </summary>
            OPT1 = 1,
            /// <summary>
            /// Tach thanh 4 loai: 
            /// - Gay nghien
            /// - Huong than
            /// - San pham ho tro (Thuc pham chuc nang)
            /// - Thuoc thuong (thuoc con lai) + Vat tu
            /// </summary>
            OPT2 = 2,
        }

        /// <summary>
        /// Cau hinh tach don theo cap (Chay than x Mang ve) - toi da 4 y lenh:
        /// A. CT-khongMV, B. CT-coMV, C. Thuong-khongMV, D. Thuong-coMV.
        /// 0/unset: tat -> giu hanh vi tach cu (khong tach theo kidney/MV muc dong).
        /// </summary>
        public enum SplitPresByKidneyHomePresOption
        {
            /// <summary>
            /// Bat: tach toi da 4 y lenh theo cap (Chay than x Mang ve) + doc MV muc dong
            /// </summary>
            OPT1 = 1,
        }

        /// <summary>
        ///1: Gay nghien, 2: Huong than, 3: san pham ho tro (thuc pham chuc nang + vat tu), 4: Thuoc thuong
        /// </summary>
        public enum PresGroup
        {
            GAY_NGHIEN = 1,
            HUONG_THAN = 2,
            HO_TRO = 3,
            THUONG = 4
        }


        /// <summary>
        ///1: Khong chan theo doi tuong BN,
        ///2: Khong chan theo doi tuong thanh toan la BHYT va co dong chi tra
        ///4: khong chan doi tuong dieu trị ngoai tru va noi tru
        ///Khac: chan
        /// </summary>
        public enum NotRequireFeeOption
        {
            BY_PATIENT_TYPE = 1,
            BY_PAYMENT_PATIENT_TYPE = 2,
            BY_PAYMENT_PATIENT_TYPE_AND_NOT_OUT_PATIENT = 3,//ko chan ca doi tuong dieu tri ngoai tru
            BY_IN_PATIENT_AND_OUT_PATIENT = 4,
        }

        /// <summary>
        ///0: Tự động chuyển trạng thái về "Hoàn thành" khi trả đủ kểt quả của các dịch vụ trong y lệnh
        ///1: Không tự động chuyển trạng thái về "Hoàn thành"
        ///2: Tự động chuyển trạng thái về "Hoàn thành" (trường hợp này cả trả từng phần hay trả đủ kểt quả của các dịch vụ trong y lệnh đều tự động cập nhật hoành thành )
        /// </summary>
        public enum DoNotFinishTestServiceReqWhenReceivingResultOption
        {
            OPTION0 = 0,
            OPTION1 = 1,
            OPTION2 = 2,
        }

        public enum AllowModifyingStartedOption
        {
            ALL = 1,
            JUST_EXAM = 2
        }

        public enum ChangingExamOption
        {
            NO_CREATE_NEW_IF_PAID_SAME_PRICE_AND_NON_BHYT = 1,
            NO_CREATE_NEW_IF_UNPAID = 2,
            CREATE_NEW = 0
        }

        public enum NumOrderIssueOption
        {
            /// <summary>
            /// Theo thu tu tao, tao truoc thi co so thu tu nho
            /// </summary>
            BY_CREATING_ORDER = 1,

            /// <summary>
            /// Theo tung block thoi gian chon
            /// </summary>
            BY_BLOCK_TIME = 2
        }

        public enum GenrateBarcodeOption
        {
            NUMBER = 0,
            DAY_WITH_NUMBER = 1,
        }

        public enum AssignRoomByExecutedOption
        {
            PRIORITIZED_PREVIOUSLY_EXECUTED_ROOM = 1,
            EXACTLY_PREVIOUSLY_EXECUTED_ROOM = 2
        }

        public enum TestStartTimeOption
        {
            /// <summary>
            /// thoi gian bat dau y lenh(START_TIME) bang thoi gian lay mau SampleTime
            /// </summary>
            BY_SAMPLE_TIME = 1,

            /// <summary>
            /// thoi gian bat dau y lenh(START_TIME) bang thoi gian tiep nhan mau ReceiveSampleTime
            /// </summary>
            BY_RECEIVE_SAMPLE_TIME = 2
        }
        public enum MustFinishAllServicesBeforeExamAddition
        {
            /// <summary>
            /// chan khong cho ket thuc kham neu cac dich vu can lam sang, lam sang chua hoan thanh
            /// </summary>
            BLOCK_CLINICAL_NOT_COMPLETED = 1,

            /// <summary>
            /// canh bao khong cho ket thuc kham neu cac dich vu can lam sang, lam sang chưa hoàn thành
            /// </summary>
            WARNING_CLINICAL_NOT_COMPLETED = 2
        }

        /// <summary>
        /// Co che tu dong phan phong xu ly
        /// </summary>
        public enum AssignRoomPriorityOption
        {
            /// <summary>
            /// Giu nguyen co che cu (mac dinh)
            /// </summary>
            LEGACY = 0,

            /// <summary>
            /// Uu tien phong it y lenh cho nhat + gom dich vu cung loai vao 1 phong
            /// </summary>
            LOAD_BALANCE = 1,
        }

        /// <summary>
        /// Che do phan quyen huy ket thuc / huy bat dau y lenh tai phong CLS
        /// </summary>
        public enum UnfinishUnstartPermissionOption
        {
            /// <summary>
            /// Khong khai key trong HIS_CONFIG => khong phan quyen, ai cung duoc huy
            /// </summary>
            NONE = 0,

            /// <summary>
            /// Moi tai khoan deu duoc huy (mac dinh, tuong thich nguoc)
            /// </summary>
            ALL = 1,

            /// <summary>
            /// Chi tai khoan duoc tich co HIS_EMPLOYEE.ALLOW_UNFINISH_UNSTART_SEREREQ moi duoc huy
            /// </summary>
            ONLY_PERMITTED = 2,
        }

        private const string ASSIGN_ROOM_PRIORITY_OPTION_CFG = "MOS.HIS_SERVICE_REQ.ASSIGN_ROOM_PRIORITY_OPTION";
        private const string UNFINISH_UNSTART_PERMISSION_MODE_CFG = "MOS.HIS_SERVICE_REQ.CLS.UNFINISH_UNSTART_PERMISSION_MODE";
        private const string NOT_REQUIRE_FEE_FOR_BHYT_CFG = "MOS.HIS_SERVICE_REQ.NOT_REQUIRE_FEE_FOR_BHYT";
        private const string PAYLATER_ON_SAVE_OPTION_CFG = "MOS.HIS_SERVICE_REQ.PAYLATER_WARNING.ON_SAVE_OPTION";
        private const string ALLOW_MODIFYING_OF_STARTED_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_MODIFYING_OF_STARTED";
        private const string SPLIT_BY_PATIENT_TYPE_CFG = "MOS.HIS_SERVICE_REQ.SPLIT_BY_PATIENT_TYPE";
        //1: chi dinh che pham mau theo tui - cac dong cung "ma tui mau" (BloodBagCode) tao thanh 1 y lenh rieng
        private const string SPLIT_BLOOD_SERVICE_BY_BAG_CFG = "MOS.HIS_SERVICE_REQ.SPLIT_BLOOD_SERVICE_BY_BAG";
        //Ten dang nhap tai khoan kho mau ngoai (Minh Tam) goi HIS, nhieu tai khoan cach nhau dau phay. Trong: tat tinh nang
        //gui tui mau sang kho mau khi chi dinh theo tui + trang thai kho tren y lenh tui + khoa/mo dong mau theo trang thai kho
        internal const string BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME_CFG = "MOS.HIS_SERVICE_REQ.BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME";
        //Anh xa ma dich vu che pham -> ma loai mau khi gui tui sang kho mau ngoai, dang "MA_DICH_VU:MA_LOAI_MAU", nhieu cap cach nhau
        //dau ; hoac dau phay. Dich vu khong co trong cau hinh => tim loai mau cung ma dich vu (nhu cu)
        internal const string BLOOD_BAG_EXTERNAL_STOCK_BLOOD_TYPE_MAP_CFG = "MOS.HIS_SERVICE_REQ.BLOOD_BAG_EXTERNAL_STOCK_BLOOD_TYPE_MAP";
        private const string NUM_ORDER_ISSUE_OPTION_CFG = "MOS.HIS_SERVICE_REQ.NUM_ORDER_ISSUE_OPTION";

        //Tach rieng don ke ngoai kho
        private const string PRESCRIPTION_SPLIT_OUT_MEDISTOCK_CFG = "MOS.HIS_SERVICE_REQ.PRESCRIPTION_SPLIT_OUT_MEDISTOCK";
        //Tuy chon cach ke don nhieu ngay
        private const string MANY_DAYS_PRESCRIPTION_OPTION_CFG = "MOS.HIS_SERVICE_REQ.MANY_DAYS_PRESCRIPTION_OPTION";

        //Tu dong tao phieu xuat ban khi ke don ngoai kho
        private const string IS_AUTO_CREATE_SALE_EXP_MEST_CFG = "MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST";

        //Tu sinh yeu cau thanh toan va ma QR cho phan thuoc/vat tu mua ngoai khi luu don tai phong kham
        private const string QR_PAYMENT_FOR_OUT_STOCK_PRES_CFG = "MOS.HIS_SERVICE_REQ.QR_PAYMENT_FOR_OUT_STOCK_PRES";

        //So ngay hieu luc cua ma QR don thuoc mua ngoai. Khong khai hoac <= 0 thi ma khong het han
        private const string QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY_CFG = "MOS.HIS_SERVICE_REQ.QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY";

        //1: Ngan hang bao co thi thuc xuat luon phieu ban cua don thuoc mua ngoai
        private const string QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT_CFG = "MOS.HIS_SERVICE_REQ.QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT";

        //1: Không cho phòng khám xử lý vượt quá số lượng BN quy định (không tính BN nội trú chuyển khám chuyên khoa).
        //0: Không kiểm tra
        private const string CHECK_EXAM_ROOM_LIMIT_CFG = "MOS.HIS_SERVICE_REQ.CHECK_EXAM_ROOM_LIMIT";

        //1: Cho phep kham phu co the chuyen khoa, tich kham them nhu kham chinh
        private const string ALLOW_SUB_EXAM_CHANGE_DEPARTMENT_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_SUB_EXAM_CHANGE_DEPARTMENT";

        //1: Chi cho phep bac si chi dinh dich vu kỹ thuật (không tin giường, khám , khác)
        private const string JUST_ALLOW_DOCTOR_ASSIGN_SERVICE_CFG = "MOS.HIS_SERVICE_REQ.JUST_ALLOW_DOCTOR_ASSIGN_SERVICE";

        //1: Chi cho phep bac si ke don
        public const string JUST_ALLOW_DOCTOR_PRESCRIPTION_CFG = "MOS.HIS_SERVICE_REQ.JUST_ALLOW_DOCTOR_PRESCRIPTION";

        //1: Chi cho phep tai khoan co thong tin chung chi hanh nghe ra y lenh cho BN
        private const string REQ_USER_MUST_HAVE_DIPLOMA_CFG = "MOS.HIS_SERVICE_REQ.REQ_USER_MUST_HAVE_DIPLOMA";

        //1: Khong cho phep xu ly dich vu ngoai pham vi chuyen mon cua tai khoan dang nhap
        private const string DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY_CFG = "MOS.HIS_SERVICE_REQ.DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY";

        private const string INTEGRATED_DAY_NUMBER_SYNC_CFG = "MOS.INTEGRATED_SYSTEM.DAY_NUMBER.SYNC";

        //Cho phep xu ly cac y lenh can lam sang sau khi khoa ho so dieu tri hay khong
        private const string IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT_CFG = "MOS.HIS_SERVICE_REQ.IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT";

        //Cau hinh tuy chon che do sua cong kham
        private const string CHANGING_EXAM_OPTION_CFG = "MOS.HIS_SERVICE_REQ.CHANGING_EXAM_OPTION";
        /// <summary>
        /// Cho phep sua thong tin xu ly PTTT sau khi da khoa ho so dieu tri
        /// </summary>
        private const string ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT";

        /// <summary>
        /// Bat buoc nhap Mo ta truoc khi ket thuc y lenh Phau thuat/Thu thuat
        /// 0/trong = khong bat buoc; 1 = bat buoc voi ca Phau thuat va Thu thuat; 2 = chi bat buoc voi Phau thuat
        /// </summary>
        private const string IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH_CFG = "MOS.HIS_SERVICE_REQ.IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH";

        /// <summary>
        /// Chi cho phep nguoi dung admin duoc phep huy ket thuc doi voi cac y/c kham
        /// co thoi gian chi dinh truoc thoi gian nhap vien
        /// </summary>
        private const string ALLOW_ONLY_ADMIN_UNFINISH_EXAM_WHICH_BEFORE_HOSPITALIZATION_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_ONLY_ADMIN_UNFINISH_EXAM_WHICH_BEFORE_HOSPITALIZATION";

        /// <summary>
        /// Co kiem tra quyen cap nhat ket qua cua nguoi khac tra hay ko
        /// Neu co, chi cho phep nguoi duoc gan quyen duoc phep cap nhat ket qua dich vu cua nguoi khac tra
        /// </summary>
        private const string IS_CHECKING_PERMISSION_OF_RESULTING_SUBCINICAL_CFG = "MOS.HIS_SERVICE_REQ.IS_CHECKING_PERMISSION_OF_RESULTING_SUBCINICAL";

        /// <summary>
        /// Doi tuong benh nhan mac dinh khi tu dong tao phieu xuat ban khi ke don nha thuoc (ke don ngoai kho)
        /// </summary>
        private const string DEFAULT_DRUG_STORE_PATIENT_TYPE_CODE_CFG = "MOS.HIS_SERVICE_REQ.DEFAULT_DRUG_STORE_PATIENT_TYPE_CODE";

        /// <summary>
        /// Các STT "để dành" ngăn cách nhau bằng dấu phẩy. Hệ thống khi tự sinh STT sẽ không bỏ qua các STT này
        /// </summary>
        private const string RESERVED_NUM_ORDER_CFG = "MOS.HIS_SERVICE_REQ.RESERVED_NUM_ORDER";

        /// <summary>
        /// Su dung STT khac doi voi cac chi dinh "uu tien"
        /// </summary>
        private const string IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED_CFG = "MOS.HIS_SERVICE_REQ.IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED";

        /// <summary>
        /// Cau hinh tach don theo nhom (GN, HT, TPCN, ...) (chi su dung doi voi don phong kham)
        /// </summary>
        private const string SPLIT_PRES_BY_GROUP_OPTION_CFG = "MOS.HIS_SERVICE_REQ.SPLIT_PRES_BY_GROUP_OPTION";

        /// <summary>
        /// Cau hinh tach don theo cap Chay than x Mang ve (toi da 4 y lenh). 0/unset: giu hanh vi cu
        /// </summary>
        private const string SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION_CFG = "MOS.HIS_SERVICE_REQ.SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION";

        /// <summary>
        /// Tu dong chuyen doi tuong thanh toan tu BHYT sang vien phi neu thuoc duoc ke vuot qua han thau 1 so ngay quy dinh
        /// </summary>
        private const string AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED_CFG = "MOS.HIS_SERVICE_REQ.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED";

        /// <summary>
        /// So ngay quy dinh ap dung cho key cau hinh MOS.HIS_SERVICE_REQ.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED
        /// </summary>
        private const string AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY_CFG = "MOS.HIS_SERVICE_REQ.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED.NUMBER_OF_DAY";

        private const string MAX_SUSPENDING_DAY_ALLOWED_FOR_IN_PATIENT_PRESCRIPTION_CFG = "MOS.HIS_SERVICE_REQ.MAX_SUSPENDING_DAY_ALLOWED_FOR_IN_PATIENT_PRESCRIPTION";

        /// <summary>
        /// Bat buoc phai co "chung chi hanh nghe" moi duoc phep xu ly kham
        /// </summary>
        private const string EXAM_USER_MUST_HAS_DIPLOMA_CFG = "MOS.HIS_SERVICE_REQ.EXAM_USER_MUST_HAS_DIPLOMA";

        private const string DO_NOT_ALLOW_TO_PROCESS_EXECUTE_ASSIGNED_SERVICE_REQ_BY_ANOTHER_CFG = "MOS.DO_NOT_ALLOW_TO_PROCESS_EXECUTE_ASSIGNED_SERVICE_REQ_BY_ANOTHER";

        private const string AUTO_SET_MAIN_EXAM_WHICH_HOSPITALIZE_CFG = "MOS.HIS_SERVICE_REQ.AUTO_SET_MAIN_EXAM_WHICH_HOSPITALIZE";

        /// <summary>
        /// 1:Tự động cập nhật công khám xử trí ra viện là công khám chính
        /// </summary>
        private const string AUTO_SET_MAIN_EXAM_WHICH_FINISH_CFG = "MOS.HIS_SERVICE_REQ.AUTO_SET_MAIN_EXAM_WHICH_FINISH";

        private const string DO_NOT_FINISH_TEST_SERVICE_REQ_WHEN_RECEIVING_RESULT_CFG = "MOS.HIS_SERVICE_REQ.DO_NOT_FINISH_TEST_SERVICE_REQ_WHEN_RECEIVING_RESULT";

        //1: y lenh xet nghiem bo qua dich vu "khong thuc hien" khi xet du ket qua de tu hoan thanh,
        //va tu hoan thanh y lenh khi tich "khong thuc hien" ma cac dich vu con lai da co ket qua
        private const string AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE_CFG = "MOS.HIS_SERVICE_REQ.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE";

        private const string LIS_SID_LENGTH_CFG = "MOS.HIS_SERVICE_REQ.LIS_SID_LENGTH";

        private const string DO_NOT_ALLOW_TO_EDIT_IF_PAID_CFG = "MOS.HIS_SERVICE_REQ.DO_NOT_ALLOW_TO_EDIT_IF_PAID";

        //DUNG CHUNG key voi Frontend (plugin Xu ly kham) - 1 key bat ca yeu cau "2 to dieu tri rieng biet":
        //vua tach to dieu tri theo phong kham, vua khong chep Qua trinh benh ly / Ly do kham
        //tu y lenh kham goc sang y lenh kham them luc tao.
        //Mac dinh tat (khong khai bao / khac 1) => giu nguyen hanh vi cu.
        private const string FAST_TRACKING_CREATE_BY_SERVICE_REQ_CFG = "HIS.Desktop.Plugins.ExamServiceReqExecute.FastTrackingCreateByServiceReq";

        private const string UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST_CFG = "MOS.HIS_SERVICE_REQ.UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST";

        private const string IS_USING_SUB_PRESCRIPTION_MECHANISM_CFG = "MOS.HIS_SERVICE_REQ.IS_USING_SUB_PRESCRIPTION_MECHANISM";

        private const string SURG_EXECUTE_TAKE_INTRUCION_TIME_BY_SERVICE_REQ_CFG = "HIS.Desktop.Plugins.SurgServiceReqExecute.TakeIntrucionTimeByServiceReq";
        private const string IS_SPLIT_BLOOD_PRESCRIPTION_BY_TYPE_CFG = "MOS.HIS_SERVICE_REQ.IS_SPLIT_BLOOD_PRESCRIPTION_BY_TYPE";
        private const string IS_PRESCRIPTION_MEST_ROOM_OPTION_CFG = "MOS.HIS_SERVICE_REQ.PRESCRIPTION.MEST_ROOM_OPTION";
        private const string IS_ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD_CFG = "MOS.HIS_SERVISE_REQ.ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD";
        private const string IS_ALLOW_ASSIGN_OXYGEN_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_ASSIGN_OXYGEN";
        private const string GENERATE_BARCODE_OPTION_CFG = "MOS.HIS_SERVICE_REQ.GENERATE_BARCODE.OPTION";
        private const string IS_ASSIGN_ROOM_BY_EXECUTED_CFG = "MOS.HIS_SERVICE_REQ.ASSIGN_ROOM_BY_EXECUTED";
        private const string IS_ALLOW_FINISH_WHEN_ACCOUNT_IS_DOCTOR_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_FINISH_WHEN_ACCOUNT_IS_DOCTOR";
        private const string IS_ALLOW_AUTO_ADD_RATION_SUM_CFG = "MOS.HIS_SERVICE_REQ.AUTO_ADD_RATION_SUM";
        private const string AUTO_CREATE_RATION_WITH_TIME_OPTION_CFG = "MOS.HIS_SERVICE_REQ.AUTO_CREATE_RATION.TIME_OPTION";
        private const string IS_CHECK_SIMULTANEITY_OPTION_CFG = "MOS.HIS_SERVICE_REQ.CHECK_SIMULTANEITY_OPTION";
        private const string ICD_CODE_TO_APPLY_RESTRICT_PATIENT_TYPE_BY_OTHER_SOURCE_PAID_CFG = "MOS.HIS_SERVICE_REQ.ICD_CODE_TO_APPLY_RESTRICT_PATIENT_TYPE_BY_OTHER_SOURCE_PAID";
        private const string DO_NOT_CHECK_MIN_PROCESS_TIME_EXAM_IN_CASE_OF_HOSPITALIZE_CFG = "MOS.HIS_SERVICE_REQ.DO_NOT_CHECK_MIN_PROCESS_TIME_EXAM_IN_CASE_OF_HOSPITALIZE";

        /// <summary>
        /// Khong cho phep ke don co thoi gian y lenh nam ngoai khoang thoi gian hieu luc cua thau 
        /// </summary>
        private const string DO_NOT_ALLOW_PRES_WHEN_INTRUCTION_TIME_OUT_OF_BID_VALID_DATE_CFG = "MOS.SERVICE_REQ.DO_NOT_ALLOW_PRES_WHEN_INTRUCTION_TIME_OUT_OF_BID_VALID_DATE";

        private const string KIOT_AUTO_REQUIRE_FEE_INCASE_OF_EXAM_HAS_ATTACHMENT_CFG = "MOS.HIS_SERVICE_REQ.KIOSK.AUTO_REQUIRE_FEE_INCASE_OF_EXAM_HAS_ATTACHMENT";

        private const string TEST_START_TIME_OPTION_CFG = "MOS.HIS_SERVICE_REQ.TEST_START_TIME_OPTION";

        private const string AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_CODE_CFG = "MOS.HIS_SERVICE_REQ.AUTO_ADD_EXCUTE_ROLE.SERVICE_REQ_TYPE_CODE";
        private const string AUTO_LOAD_FILE_DAY_NUMBER__XML4210_CFG = "HIS.DESKTOP.XML4210.AUTO_LOAD_FILE.DAY_NUMBER";
        private const string MIN_DURATION_BETWEEN_2_START_TIME_CFG = "MOS.HIS_SERVICE_REQ.MIN_DURATION_BETWEEN_2_START_TIME";
        private const string AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM_CFG = "MOS.HIS_SERVICE_REQ.AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM";
        private const string SAME_PERSON_MATCHING_THRESHOLD_CFG = "MOS.HIS_SERVICE_REQ.SAME_PERSON_MATCHING_THRESHOLD";

        private const string AUTO_MOS_BENH_NHAN_NOTIFY_OPTION_CFG = "MOS.BENH_NHAN.NOTIFY.OPTION";
        private const string AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE_CFG = "MOS.BENH_NHAN.NOTIFY.NUM_ORDER_BEFORE";
        private const string AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE_CFG = "MOS.BENH_NHAN.NOTIFY.APPOINTMENT_DATE_BEFORE";
        private const string ASSIGN_SERVICE_SIMULTANEITY_OPTION_CFG = "MOS.HIS_SERVICE_REQ.ASSIGN_SERVICE_SIMULTANEITY_OPTION";
        private const string ASSIGN_ROOM_BY_PATIENT_TYPE_CFG = "MOS.HIS_SERVICE_REQ.ASSIGN_ROOM_BY_PATIENT_TYPE";

        private const string MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION_CFG = "MOS.HIS_SERVICE_REQ.MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION";

        private const string MOS_INTEGRATED_SYSTEM_UPDATE_RESULT_AFTER_FINISH_CFG = "MOS.INTEGRATED_SYSTEM.UPDATE_RESULT_AFTER_FINISH";

        private const string MOS_AUTO_APPROVED_WHEN_ASSIGN_IN_PROCESS_SURGERY_CFG  =  "MOS.AUTO_APPROVED_WHEN_ASSIGN_IN_PROCESS_SURGERY";

        private const string NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_FINISH_EXAM_CFG = "MOS.HIS_SERVICE_REQ.NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_FINISH_EXAM";

        //Viec 60694: giu nguyen nguoi thuc hien y lenh CLS (nguoi bat dau xu ly) khi nguoi khac luu ket qua/ket thuc
        //  1: bat
        //  Khac 1 / khong khai bao (mac dinh): tat
        private const string NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_RESULTING_SUBCLINICAL_CFG = "MOS.HIS_SERVICE_REQ.NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_RESULTING_SUBCLINICAL";

        private const string ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING";

        //Viec 59315: nhan ket qua xet nghiem tu LIS (api UpdateResult) - LIS chi gui nguoi duyet ket qua o cap phieu
        //  1: dien nguoi duyet (ApproverLoginname/Username) lam nguoi tra ket qua cho cac dich vu chua co nguoi theo dong
        //  Khac 1 / khong khai bao (mac dinh): tat
        private const string FILL_SUBCLINICAL_RESULT_BY_APPROVER_WHEN_RECEIVING_TEST_RESULT_CFG = "MOS.HIS_SERVICE_REQ.FILL_SUBCLINICAL_RESULT_BY_APPROVER_WHEN_RECEIVING_TEST_RESULT";

        //Tu dong dien giuong duoc chi dinh gan nhat trong buong benh nhan dang nam khi chi dinh dich vu giuong
        //  1: tu dien giuong gan nhat, hoi xac nhan khi doi giuong, chan giuong da du so nguoi nam toi da (nhu cu)
        //  2: nhu 1, them giu giuong (viec 63227): benh nhan con nam buong, chua chuyen khoa, chua ra vien thi giu
        //     giuong duoc chi dinh gan nhat, benh nhan khac khong ke vao duoc khi giuong da du nguoi
        //  Khac 1, 2: tat
        private const string DEFAULT_BED_BY_LAST_ASSIGNED_CFG = "MOS.HIS_SERVICE_REQ.DEFAULT_BED_BY_LAST_ASSIGNED";

        //1: nguoi lam viec cung khoa chi dinh duoc xoa y lenh do nguoi khac chi dinh (chua xu ly, chua thanh toan, chua ky so)
        private const string ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT_CFG = "MOS.HIS_SERVICE_REQ.ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT";

        private static bool? AllowNotifyWhenTestValueWarning;
        public static bool ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING
        {
            get
            {
                if (!AllowNotifyWhenTestValueWarning.HasValue)
                {
                    AllowNotifyWhenTestValueWarning = ConfigUtil.GetIntConfig(ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING_CFG) == 1;
                }
                return AllowNotifyWhenTestValueWarning.Value;
            }
        }

        private static int? NotUpdateExecuteLoginnameWhenFinishExam;

        public static int NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_FINISH_EXAM
        {
            get
            {
                if (!NotUpdateExecuteLoginnameWhenFinishExam.HasValue)
                {
                    NotUpdateExecuteLoginnameWhenFinishExam = ConfigUtil.GetIntConfig(NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_FINISH_EXAM_CFG);
                }
                return NotUpdateExecuteLoginnameWhenFinishExam.Value;
            }
        }

        private static bool? notUpdateExecuteLoginnameWhenResultingSubclinical;
        public static bool NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_RESULTING_SUBCLINICAL
        {
            get
            {
                if (!notUpdateExecuteLoginnameWhenResultingSubclinical.HasValue)
                {
                    notUpdateExecuteLoginnameWhenResultingSubclinical = ConfigUtil.GetIntConfig(NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_RESULTING_SUBCLINICAL_CFG) == 1;
                }
                return notUpdateExecuteLoginnameWhenResultingSubclinical.Value;
            }
        }


        private static bool? isUpdateResultAfterFinish;


        private static int? autoApprovedWhenAssignInProcessSugery;
        public static int AUTO_APPROVED_WHEN_ASSIGN_IN_PROCESS_SURGERY
        {
            get
            {
                if (!autoApprovedWhenAssignInProcessSugery.HasValue)
                {
                    autoApprovedWhenAssignInProcessSugery = ConfigUtil.GetIntConfig(MOS_AUTO_APPROVED_WHEN_ASSIGN_IN_PROCESS_SURGERY_CFG);
                }
                return autoApprovedWhenAssignInProcessSugery.Value;
            }
        }
        public static bool IS_UPDATE_RESULT_AFTER_FINISH
        {
            get
            {
                if (!isUpdateResultAfterFinish.HasValue)
                {
                    isUpdateResultAfterFinish = ConfigUtil.GetIntConfig(MOS_INTEGRATED_SYSTEM_UPDATE_RESULT_AFTER_FINISH_CFG) == 1;
                }
                return isUpdateResultAfterFinish.Value;
            }
        }

        private static bool? autoFinishTestServiceReqIgnoringNoExecute;
        public static bool AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE
        {
            get
            {
                if (!autoFinishTestServiceReqIgnoringNoExecute.HasValue)
                {
                    autoFinishTestServiceReqIgnoringNoExecute = ConfigUtil.GetIntConfig(AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE_CFG) == 1;
                }
                return autoFinishTestServiceReqIgnoringNoExecute.Value;
            }
        }

        private static ManyDaysPrescriptionOption manyDaysPrescriptionOption;
        public static ManyDaysPrescriptionOption MANY_DAYS_PRESCRIPTION_OPTION
        {
            get
            {
                if (manyDaysPrescriptionOption == 0)
                {
                    manyDaysPrescriptionOption = (ManyDaysPrescriptionOption)ConfigUtil.GetIntConfig(MANY_DAYS_PRESCRIPTION_OPTION_CFG);
                }
                return manyDaysPrescriptionOption;
            }
        }

        private static SpitPresByByGroupOption spitPresByByGroupOption;
        public static SpitPresByByGroupOption SPLIT_PRES_BY_GROUP_OPTION
        {
            get
            {
                if (spitPresByByGroupOption == 0)
                {
                    spitPresByByGroupOption = (SpitPresByByGroupOption)ConfigUtil.GetIntConfig(SPLIT_PRES_BY_GROUP_OPTION_CFG);
                }
                return spitPresByByGroupOption;
            }
        }

        private static SplitPresByKidneyHomePresOption splitPresByKidneyHomePresOption;
        public static SplitPresByKidneyHomePresOption SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION
        {
            get
            {
                if (splitPresByKidneyHomePresOption == 0)
                {
                    splitPresByKidneyHomePresOption = (SplitPresByKidneyHomePresOption)ConfigUtil.GetIntConfig(SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION_CFG);
                }
                return splitPresByKidneyHomePresOption;
            }
        }

        private static NumOrderIssueOption numOrderIssueOption;
        public static NumOrderIssueOption NUM_ORDER_ISSUE_OPTION
        {
            get
            {
                if (numOrderIssueOption == 0)
                {
                    numOrderIssueOption = (NumOrderIssueOption)ConfigUtil.GetIntConfig(NUM_ORDER_ISSUE_OPTION_CFG);
                }
                return numOrderIssueOption;
            }
        }

        private static long defaultDrugStorePatientTypeId;
        public static long DEFAULT_DRUG_STORE_PATIENT_TYPE_ID
        {
            get
            {
                if (defaultDrugStorePatientTypeId == 0)
                {
                    defaultDrugStorePatientTypeId = GetPatientTypeId(DEFAULT_DRUG_STORE_PATIENT_TYPE_CODE_CFG);
                }
                return defaultDrugStorePatientTypeId;
            }
        }

        private static int maxSuspendingDayAllowedForInPatientPrescription;
        public static int MAX_SUSPENDING_DAY_ALLOWED_FOR_IN_PATIENT_PRESCRIPTION
        {
            get
            {
                if (maxSuspendingDayAllowedForInPatientPrescription == 0)
                {
                    maxSuspendingDayAllowedForInPatientPrescription = ConfigUtil.GetIntConfig(MAX_SUSPENDING_DAY_ALLOWED_FOR_IN_PATIENT_PRESCRIPTION_CFG);
                }
                return maxSuspendingDayAllowedForInPatientPrescription;
            }
        }

        private static int lisSidLength;
        public static int LIS_SID_LENGTH
        {
            get
            {
                if (lisSidLength == 0)
                {
                    lisSidLength = ConfigUtil.GetIntConfig(LIS_SID_LENGTH_CFG);
                }
                return lisSidLength;
            }
        }

        private static bool? isUsingSubPrescriptionMechanism;
        public static bool IS_USING_SUB_PRESCRIPTION_MECHANISM
        {
            get
            {
                if (!isUsingSubPrescriptionMechanism.HasValue)
                {
                    isUsingSubPrescriptionMechanism = ConfigUtil.GetIntConfig(IS_USING_SUB_PRESCRIPTION_MECHANISM_CFG) == 1;
                }
                return isUsingSubPrescriptionMechanism.Value;
            }
        }

        private static bool? autoSetMainExamWhichHospitalize;
        public static bool AUTO_SET_MAIN_EXAM_WHICH_HOSPITALIZE
        {
            get
            {
                if (!autoSetMainExamWhichHospitalize.HasValue)
                {
                    autoSetMainExamWhichHospitalize = ConfigUtil.GetIntConfig(AUTO_SET_MAIN_EXAM_WHICH_HOSPITALIZE_CFG) == 1;
                }
                return autoSetMainExamWhichHospitalize.Value;
            }
        }

        private static AutoSetMainExamWhichFinishOption? autoSetMainExamWhichFinish;
        public static AutoSetMainExamWhichFinishOption AUTO_SET_MAIN_EXAM_WHICH_FINISH
        {
            get
            {
                if (!autoSetMainExamWhichFinish.HasValue)
                {
                    autoSetMainExamWhichFinish = (AutoSetMainExamWhichFinishOption)ConfigUtil.GetIntConfig(AUTO_SET_MAIN_EXAM_WHICH_FINISH_CFG);
                }
                return autoSetMainExamWhichFinish.Value;
            }
        }

        private static bool? allowOnlyAdminUnfinishExamWhichBeforeHospitalization;
        public static bool ALLOW_ONLY_ADMIN_UNFINISH_EXAM_WHICH_BEFORE_HOSPITALIZATION
        {
            get
            {
                if (!allowOnlyAdminUnfinishExamWhichBeforeHospitalization.HasValue)
                {
                    allowOnlyAdminUnfinishExamWhichBeforeHospitalization = ConfigUtil.GetIntConfig(ALLOW_ONLY_ADMIN_UNFINISH_EXAM_WHICH_BEFORE_HOSPITALIZATION_CFG) == 1;
                }
                return allowOnlyAdminUnfinishExamWhichBeforeHospitalization.Value;
            }
        }

        /// <summary>
        /// BAT (= 1): khi tao y lenh kham them, KHONG chep Qua trinh benh ly va Ly do kham
        /// tu y lenh kham goc sang. Bac si phong kham them mo man hinh thay 2 o do trong,
        /// tu nhap noi dung cua phong minh => to dieu tri cua 2 phong doc lap.
        /// TAT (= 0 / khong khai bao - mac dinh): giu nguyen hanh vi cu, van chep sang.
        ///
        /// CO Y KHONG cache vao bien static nhu cac key khac: doc thang tu Loader.CONFIGs moi lan goi
        /// de sua cau hinh xong la an ngay, khong phai nho bo sung vao Reload() cung khong phai restart.
        /// Chi chay 1 lan moi luot tao y lenh kham them nen chi phi khong dang ke.
        /// </summary>
        public static bool FAST_TRACKING_CREATE_BY_SERVICE_REQ
        {
            get
            {
                return ConfigUtil.GetIntConfig(FAST_TRACKING_CREATE_BY_SERVICE_REQ_CFG) == 1;
            }
        }

        #region Viec vCongTBD: chuyen y lenh vao phong thuc hien theo thoi gian du tru

        //Man hinh phong xu ly xep y lenh du tru vao NGAY DU TRU (HIS_SERVICE_REQ.USE_TIME)
        //thay vi ngay chi dinh (INTRUCTION_TIME):
        //  1: chi ap dung cho y lenh ke TU LAN SUA GAN NHAT cua chinh dong cau hinh nay tro di
        //     (khong hoi to) - y lenh ke truoc do van xep theo ngay chi dinh.
        //  2: ap dung cho MOI y lenh du tru, khong xet thoi diem ke (co hoi to).
        //  Khac 1 va 2 / khong khai bao (mac dinh): giu nguyen hanh vi cu - xep theo ngay chi dinh.
        private const string IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_CFG = "MOS.HIS_SERVICE_REQ.IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME";

        public enum MovingToExecuteRoomByUseTimeOption
        {
            /// <summary>Tat (mac dinh)</summary>
            NONE = 0,

            /// <summary>Bat, chi ap dung cho y lenh ke tu luc bat cau hinh tro di</summary>
            FROM_CONFIG_MODIFY_TIME = 1,

            /// <summary>Bat, ap dung cho moi y lenh du tru ke ca y lenh cu</summary>
            ALL = 2,
        }

        /// <summary>
        /// CO Y KHONG cache vao bien static: doc thang tu Loader.CONFIGs moi lan goi de doi cau hinh
        /// la an ngay. Chi chay 1 lan moi luot load danh sach phong xu ly nen chi phi khong dang ke.
        /// </summary>
        public static MovingToExecuteRoomByUseTimeOption MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_OPTION
        {
            get
            {
                int value = ConfigUtil.GetIntConfig(IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_CFG);
                if (value == (int)MovingToExecuteRoomByUseTimeOption.FROM_CONFIG_MODIFY_TIME)
                {
                    return MovingToExecuteRoomByUseTimeOption.FROM_CONFIG_MODIFY_TIME;
                }
                if (value == (int)MovingToExecuteRoomByUseTimeOption.ALL)
                {
                    return MovingToExecuteRoomByUseTimeOption.ALL;
                }
                return MovingToExecuteRoomByUseTimeOption.NONE;
            }
        }

        public static bool IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME
        {
            get
            {
                return MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_OPTION != MovingToExecuteRoomByUseTimeOption.NONE;
            }
        }

        /// <summary>
        /// Moc ap dung, doi chieu voi CREATE_TIME cua y lenh:
        ///   - Gia tri 1: MODIFY_TIME cua ban ghi cau hinh (thieu thi lay CREATE_TIME) => khong hoi to.
        ///   - Gia tri 2: tra ve 0 => ap dung cho moi y lenh du tru, khong xet thoi diem ke.
        ///   - Tat: tra ve null, ben goi phai coi nhu khong y lenh nao thoa.
        /// Tra ve null khi bat nhung khong xac dinh duoc moc (khong tim thay ban ghi hoac ca 2 moc
        /// deu trong) - luc do ben goi coi nhu ap dung cho moi y lenh.
        /// </summary>
        public static long? MOVING_TO_EXECUTE_ROOM_BY_USE_TIME__APPLY_FROM
        {
            get
            {
                try
                {
                    MovingToExecuteRoomByUseTimeOption option = MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_OPTION;
                    if (option == MovingToExecuteRoomByUseTimeOption.NONE)
                    {
                        return null;
                    }
                    if (option == MovingToExecuteRoomByUseTimeOption.ALL)
                    {
                        return 0;
                    }

                    MOS.EFMODEL.DataModels.HIS_CONFIG config = Loader.GetConfig(IS_MOVING_TO_EXECUTE_ROOM_BY_USE_TIME_CFG);
                    if (config == null)
                    {
                        return null;
                    }
                    return config.MODIFY_TIME ?? config.CREATE_TIME;
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    return null;
                }
            }
        }

        #endregion

        private static bool? doNotAllowToEditIfPaid;
        public static bool DO_NOT_ALLOW_TO_EDIT_IF_PAID
        {
            get
            {
                if (!doNotAllowToEditIfPaid.HasValue)
                {
                    doNotAllowToEditIfPaid = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_EDIT_IF_PAID_CFG) == 1;
                }
                return doNotAllowToEditIfPaid.Value;
            }
        }

        private static bool? autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded;
        public static bool AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED
        {
            get
            {
                if (!autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded.HasValue)
                {
                    autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded = ConfigUtil.GetIntConfig(AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED_CFG) == 1;
                }
                return autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded.Value;
            }
        }

        private static int autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded_NumberOfDay;
        public static int AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY
        {
            get
            {
                if (autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded_NumberOfDay == 0)
                {
                    autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded_NumberOfDay = ConfigUtil.GetIntConfig(AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY_CFG);
                }
                return autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded_NumberOfDay;
            }
        }

        private static bool? isCheckingPermissionOfResultingSubclinical;
        public static bool IS_CHECKING_PERMISSION_OF_RESULTING_SUBCINICAL
        {
            get
            {
                if (!isCheckingPermissionOfResultingSubclinical.HasValue)
                {
                    isCheckingPermissionOfResultingSubclinical = ConfigUtil.GetIntConfig(IS_CHECKING_PERMISSION_OF_RESULTING_SUBCINICAL_CFG) == 1;
                }
                return isCheckingPermissionOfResultingSubclinical.Value;
            }
        }

        private static AutoCreateSaleExpMestOption? AutoCreateSaleExpMest;
        public static AutoCreateSaleExpMestOption AUTO_CREATE_SALE_EXP_MEST
        {
            get
            {
                if (!AutoCreateSaleExpMest.HasValue)
                {
                    AutoCreateSaleExpMest = (AutoCreateSaleExpMestOption)ConfigUtil.GetIntConfig(IS_AUTO_CREATE_SALE_EXP_MEST_CFG);
                }
                return AutoCreateSaleExpMest.Value;
            }
        }

        /// <summary>
        /// MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3: giu cho kha dung nha thuoc khi ke don phong kham ngoai kho
        /// </summary>
        public static bool IS_RESERVE_DRUG_STORE_AVAILABLE
        {
            get
            {
                return AUTO_CREATE_SALE_EXP_MEST == AutoCreateSaleExpMestOption.OPTION_3;
            }
        }

        private static bool? qrPaymentForOutStockPres;
        /// <summary>
        /// - 1: Khi luu don tai phong kham, tu sinh yeu cau thanh toan cho phan thuoc/vat tu
        ///      mua ngoai de cap ma QR in len don thuoc.
        /// - Khac 1 (mac dinh): khong sinh, giu nguyen toan bo hanh vi hien tai.
        ///
        /// KHONG rang buoc ngan hang nao. Ngan hang va thong tin ket noi lay tu nhom cau hinh
        /// HIS.Desktop.Plugins.PaymentQrCode.* san co, nen doi ngan hang chi can doi cau hinh.
        /// </summary>
        public static bool QR_PAYMENT_FOR_OUT_STOCK_PRES
        {
            get
            {
                if (!qrPaymentForOutStockPres.HasValue)
                {
                    qrPaymentForOutStockPres = ConfigUtil.GetIntConfig(QR_PAYMENT_FOR_OUT_STOCK_PRES_CFG) == 1;
                }
                return qrPaymentForOutStockPres.Value;
            }
        }

        private static bool? qrPaymentOutStockPresAutoExport;
        /// <summary>
        /// - 1: Ngan hang bao co thi THUC XUAT luon phieu ban cua don thuoc mua ngoai.
        ///      Duoc si khong phai bam gi them.
        /// - Khac 1 (MAC DINH): phieu dung o trang thai duyet, duoc si bam thuc xuat tai
        ///      man Danh sach xuat khi giao thuoc cho nguoi benh.
        ///
        /// KHAI RIENG, khong dung lai MOS.TRANSACTION.EXP_MEST_SALE.IS_AUTO_EXPORT:
        /// khoa do dang duoc doc o hai noi voi y nghia NGUOC NHAU (quay nha thuoc tu xuat khi
        /// khoa KHAC 1, bien lai ban hang tu xuat khi khoa BANG 1), nen dung lai se keo theo
        /// hai luong dang chay doi hanh vi theo hai chieu khac nhau.
        /// </summary>
        public static bool QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT
        {
            get
            {
                if (!qrPaymentOutStockPresAutoExport.HasValue)
                {
                    qrPaymentOutStockPresAutoExport = ConfigUtil.GetIntConfig(QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT_CFG) == 1;
                }
                return qrPaymentOutStockPresAutoExport.Value;
            }
        }

        private static long? qrPaymentOutStockPresExpireByDay;
        /// <summary>
        /// So ngay hieu luc cua ma QR don thuoc mua ngoai.
        /// Khong khai bao hoac &lt;= 0 (MAC DINH): ma KHONG het han.
        /// </summary>
        public static long QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY
        {
            get
            {
                if (!qrPaymentOutStockPresExpireByDay.HasValue)
                {
                    qrPaymentOutStockPresExpireByDay = ConfigUtil.GetLongConfig(QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY_CFG);
                }
                return qrPaymentOutStockPresExpireByDay.Value;
            }
        }

        private static bool? updateStatusAlongWithSaleExpMest;
        public static bool UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST
        {
            get
            {
                if (!updateStatusAlongWithSaleExpMest.HasValue)
                {
                    updateStatusAlongWithSaleExpMest = ConfigUtil.GetIntConfig(UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST_CFG) == 1;
                }
                return updateStatusAlongWithSaleExpMest.Value;
            }
        }

        private static bool? isUsingOtherNumOrderForPrioritized;
        public static bool IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED
        {
            get
            {
                if (!isUsingOtherNumOrderForPrioritized.HasValue)
                {
                    isUsingOtherNumOrderForPrioritized = ConfigUtil.GetIntConfig(IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED_CFG) == 1;
                }
                return isUsingOtherNumOrderForPrioritized.Value;
            }
        }

        private static ChangingExamOption? changeExamOption;
        public static ChangingExamOption CHANGING_EXAM_OPTION
        {
            get
            {
                if (!changeExamOption.HasValue)
                {
                    changeExamOption = (ChangingExamOption)ConfigUtil.GetIntConfig(CHANGING_EXAM_OPTION_CFG);
                }
                return changeExamOption.Value;
            }
        }

        private static NotRequireFeeOption? notRequireFeeForBhyt;
        public static NotRequireFeeOption NOT_REQUIRE_FEE_FOR_BHYT
        {
            get
            {
                if (!notRequireFeeForBhyt.HasValue)
                {
                    notRequireFeeForBhyt = (NotRequireFeeOption)ConfigUtil.GetIntConfig(NOT_REQUIRE_FEE_FOR_BHYT_CFG);
                }
                return notRequireFeeForBhyt.Value;
            }
        }

        private static HisTreatmentCFG.PaylaterWarningOption? paylaterOnSaveOption;
        public static HisTreatmentCFG.PaylaterWarningOption PAYLATER_ON_SAVE_OPTION
        {
            get
            {
                if (!paylaterOnSaveOption.HasValue)
                {
                    paylaterOnSaveOption = (HisTreatmentCFG.PaylaterWarningOption)ConfigUtil.GetIntConfig(PAYLATER_ON_SAVE_OPTION_CFG);
                }
                return paylaterOnSaveOption.Value;
            }
        }

        private static bool? reqUserMustHaveDiploma;
        public static bool REQ_USER_MUST_HAVE_DIPLOMA
        {
            get
            {
                if (!reqUserMustHaveDiploma.HasValue)
                {
                    reqUserMustHaveDiploma = ConfigUtil.GetIntConfig(REQ_USER_MUST_HAVE_DIPLOMA_CFG) == 1;
                }
                return reqUserMustHaveDiploma.Value;
            }
        }

        private static bool? doNotExecuteServicesOutsideSpeciality;
        public static bool DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY
        {
            get
            {
                if (!doNotExecuteServicesOutsideSpeciality.HasValue)
                {
                    doNotExecuteServicesOutsideSpeciality = ConfigUtil.GetIntConfig(DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY_CFG) == 1;
                }
                return doNotExecuteServicesOutsideSpeciality.Value;
            }
        }

        private static bool? splitByPatientType;
        public static bool SPLIT_BY_PATIENT_TYPE
        {
            get
            {
                if (!splitByPatientType.HasValue)
                {
                    splitByPatientType = ConfigUtil.GetIntConfig(SPLIT_BY_PATIENT_TYPE_CFG) == 1;
                }
                return splitByPatientType.Value;
            }
        }

        private static bool? splitBloodServiceByBag;
        public static bool SPLIT_BLOOD_SERVICE_BY_BAG
        {
            get
            {
                if (!splitBloodServiceByBag.HasValue)
                {
                    splitBloodServiceByBag = ConfigUtil.GetIntConfig(SPLIT_BLOOD_SERVICE_BY_BAG_CFG) == 1;
                }
                return splitBloodServiceByBag.Value;
            }
        }

        private static List<string> bloodBagExternalStockLoginnames;
        /// <summary>
        /// Danh sach ten dang nhap cua kho mau ngoai (da trim, bo dong rong). Rong = tat tinh nang kho mau ngoai cho y lenh tui
        /// </summary>
        public static List<string> BLOOD_BAG_EXTERNAL_STOCK_LOGINNAMES
        {
            get
            {
                if (bloodBagExternalStockLoginnames == null)
                {
                    bloodBagExternalStockLoginnames = GetLoginnames(BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME_CFG);
                }
                return bloodBagExternalStockLoginnames;
            }
        }

        private static List<string> GetLoginnames(string code)
        {
            List<string> codes = ConfigUtil.GetStrConfigs(code);
            return codes != null ? codes.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).Distinct().ToList() : new List<string>();
        }

        private static Dictionary<string, string> bloodBagExternalStockBloodTypeMap;
        /// <summary>
        /// Anh xa ma dich vu che pham -> ma loai mau (khong phan biet hoa thuong). Rong = khong co anh xa
        /// </summary>
        public static Dictionary<string, string> BLOOD_BAG_EXTERNAL_STOCK_BLOOD_TYPE_MAP
        {
            get
            {
                if (bloodBagExternalStockBloodTypeMap == null)
                {
                    bloodBagExternalStockBloodTypeMap = GetCodeMap(BLOOD_BAG_EXTERNAL_STOCK_BLOOD_TYPE_MAP_CFG);
                }
                return bloodBagExternalStockBloodTypeMap;
            }
        }

        /// <summary>
        /// Doc cau hinh dang "A:B;C:D" (cac cap cach nhau dau ; dau phay hoac xuong dong).
        /// Cap sai dinh dang (thieu dau hai cham, thieu ma) bi bo qua; ma ben trai trung nhau thi lay cap dau tien
        /// </summary>
        private static Dictionary<string, string> GetCodeMap(string code)
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string str = ConfigUtil.GetStrConfig(code);
            if (String.IsNullOrWhiteSpace(str))
            {
                return result;
            }
            foreach (string pair in str.Split(new char[] { ';', ',', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int index = pair.IndexOf(':');
                if (index <= 0)
                {
                    continue;
                }
                string left = pair.Substring(0, index).Trim();
                string right = pair.Substring(index + 1).Trim();
                if (left.Length == 0 || right.Length == 0 || result.ContainsKey(left))
                {
                    continue;
                }
                result[left] = right;
            }
            return result;
        }

        private static bool? prescriptionSplitOutMediStock;
        public static bool PRESCRIPTION_SPLIT_OUT_MEDISTOCK
        {
            get
            {
                if (!prescriptionSplitOutMediStock.HasValue)
                {
                    prescriptionSplitOutMediStock = ConfigUtil.GetIntConfig(PRESCRIPTION_SPLIT_OUT_MEDISTOCK_CFG) == 1;
                }
                return prescriptionSplitOutMediStock.Value;
            }
        }

        private static bool? checkExamRoomLimit;
        public static bool CHECK_EXAM_ROOM_LIMIT
        {
            get
            {
                if (!checkExamRoomLimit.HasValue)
                {
                    checkExamRoomLimit = ConfigUtil.GetIntConfig(CHECK_EXAM_ROOM_LIMIT_CFG) == 1;
                }
                return checkExamRoomLimit.Value;
            }
        }

        private static AllowModifyingStartedOption? allowModifyingOfStarted;
        public static AllowModifyingStartedOption ALLOW_MODIFYING_OF_STARTED
        {
            get
            {
                if (!allowModifyingOfStarted.HasValue)
                {
                    allowModifyingOfStarted = (AllowModifyingStartedOption)ConfigUtil.GetIntConfig(ALLOW_MODIFYING_OF_STARTED_CFG);
                }
                return allowModifyingOfStarted.Value;
            }
        }

        private static bool? allowSubExamChangeDepartment;
        public static bool ALLOW_SUB_EXAM_CHANGE_DEPARTMENT
        {
            get
            {
                if (!allowSubExamChangeDepartment.HasValue)
                {
                    allowSubExamChangeDepartment = ConfigUtil.GetIntConfig(ALLOW_SUB_EXAM_CHANGE_DEPARTMENT_CFG) == 1;
                }
                return allowSubExamChangeDepartment.Value;
            }
        }

        private static bool? justAllowDoctorAssignService;
        public static bool JUST_ALLOW_DOCTOR_ASSIGN_SERVICE
        {
            get
            {
                if (!justAllowDoctorAssignService.HasValue)
                {
                    justAllowDoctorAssignService = ConfigUtil.GetIntConfig(JUST_ALLOW_DOCTOR_ASSIGN_SERVICE_CFG) == 1;
                }
                return justAllowDoctorAssignService.Value;
            }
        }

        private static int? justAllowDoctorPrecription;
        public static int? JUST_ALLOW_DOCTOR_PRESCRIPTION
        {
            get
            {
                if (!justAllowDoctorPrecription.HasValue)
                {
                    justAllowDoctorPrecription = ConfigUtil.GetIntConfig(JUST_ALLOW_DOCTOR_PRESCRIPTION_CFG);
                }
                return justAllowDoctorPrecription;
            }
        }

        private static int? integrateSystemDayNumSync;
        public static int INTEGRATE_SYSTEM_DAY_NUM_SYNC
        {
            get
            {
                if (!integrateSystemDayNumSync.HasValue)
                {
                    integrateSystemDayNumSync = ConfigUtil.GetIntConfig(INTEGRATED_DAY_NUMBER_SYNC_CFG);
                }
                return integrateSystemDayNumSync.Value;
            }
        }

        private static int? isRequiredPtttDescriptionWhenFinish;
        /// <summary>
        /// 0/trong = khong bat buoc; 1 = bat buoc voi ca Phau thuat va Thu thuat; 2 = chi bat buoc voi Phau thuat
        /// </summary>
        public static int IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH
        {
            get
            {
                if (!isRequiredPtttDescriptionWhenFinish.HasValue)
                {
                    isRequiredPtttDescriptionWhenFinish = ConfigUtil.GetIntConfig(IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH_CFG);
                }
                return isRequiredPtttDescriptionWhenFinish.Value;
            }
        }

        private static bool? isAllowingProcessingSubclinicalAfterLockingTreatment;
        public static bool IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT
        {
            get
            {
                if (!isAllowingProcessingSubclinicalAfterLockingTreatment.HasValue)
                {
                    isAllowingProcessingSubclinicalAfterLockingTreatment = ConfigUtil.GetIntConfig(IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT_CFG) == 1;
                }
                return isAllowingProcessingSubclinicalAfterLockingTreatment.Value;
            }
            set
            {
                isAllowingProcessingSubclinicalAfterLockingTreatment = value;
            }
        }

        private static bool? allowUpdateSurgInfoAfterLockingTreatment;
        public static bool ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT
        {
            get
            {
                if (!allowUpdateSurgInfoAfterLockingTreatment.HasValue)
                {
                    allowUpdateSurgInfoAfterLockingTreatment = ConfigUtil.GetIntConfig(ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT_CFG) == 1;
                }
                return allowUpdateSurgInfoAfterLockingTreatment.Value;
            }
            set
            {
                allowUpdateSurgInfoAfterLockingTreatment = value;
            }
        }

        private static bool? examUserMustHasDiploma;
        public static bool EXAM_USER_MUST_HAS_DIPLOMA
        {
            get
            {
                if (!examUserMustHasDiploma.HasValue)
                {
                    examUserMustHasDiploma = ConfigUtil.GetIntConfig(EXAM_USER_MUST_HAS_DIPLOMA_CFG) == 1;
                }
                return examUserMustHasDiploma.Value;
            }
            set
            {
                examUserMustHasDiploma = value;
            }
        }

        private static bool? doNotAllowToProcessExecuteAssignedServiceReqByAnother;
        public static bool DO_NOT_ALLOW_TO_PROCESS_EXECUTE_ASSIGNED_SERVICE_REQ_BY_ANOTHER
        {
            get
            {
                if (!doNotAllowToProcessExecuteAssignedServiceReqByAnother.HasValue)
                {
                    doNotAllowToProcessExecuteAssignedServiceReqByAnother = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_PROCESS_EXECUTE_ASSIGNED_SERVICE_REQ_BY_ANOTHER_CFG) == 1;
                }
                return doNotAllowToProcessExecuteAssignedServiceReqByAnother.Value;
            }
        }

        private static long GetPatientTypeId(string code)
        {
            long result = -1;//de chi thuc hien load 1 lan
            try
            {
                string value = ConfigUtil.GetStrConfig(code);
                if (value != null)
                {
                    var data = HisPatientTypeCFG.DATA.Where(o => o.PATIENT_TYPE_CODE == value).FirstOrDefault();
                    if (data == null) throw new ArgumentNullException(code);
                    result = data.ID;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static string reservedNumOrder;
        public static string RESERVED_NUM_ORDER
        {
            get
            {
                if (reservedNumOrder == null)
                {
                    reservedNumOrder = ConfigUtil.GetStrConfig(RESERVED_NUM_ORDER_CFG);
                }
                return reservedNumOrder;
            }
        }

        public static DoNotFinishTestServiceReqWhenReceivingResultOption? DoNotFinishTestServiceReqWhenReceivingResult(long branchId)
        {
            DoNotFinishTestServiceReqWhenReceivingResultOption result = new DoNotFinishTestServiceReqWhenReceivingResultOption();
            try
            {
                List<HIS_CONFIG> configs = Loader.GetConfig(DO_NOT_FINISH_TEST_SERVICE_REQ_WHEN_RECEIVING_RESULT_CFG, branchId);
                if (configs != null && configs.Count > 0)
                {
                    HIS_CONFIG config = configs.Where(o => o.BRANCH_ID == branchId).FirstOrDefault();
                    if (config == null)
                    {
                        config = configs.Where(o => !o.BRANCH_ID.HasValue).FirstOrDefault();
                    }

                    if (config != null)
                    {
                        string configValue = !String.IsNullOrEmpty(config.VALUE) ? config.VALUE : (!String.IsNullOrEmpty(config.DEFAULT_VALUE) ? config.DEFAULT_VALUE : "");
                        result = (DoNotFinishTestServiceReqWhenReceivingResultOption)Int64.Parse(configValue);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Doc theo chi nhanh cua phong thuc hien: uu tien ban ghi co BRANCH_ID, khong co thi lay ban ghi dung chung.
        /// Doc tu Loader.CONFIGs (da nap san trong bo nho) nen ResetAll la an ngay, khong can them vao Reload().
        /// </summary>
        public static bool IsFillSubclinicalResultByApproverWhenReceivingTestResult(long? branchId)
        {
            bool result = false;
            try
            {
                List<HIS_CONFIG> configs = Loader.GetConfig(FILL_SUBCLINICAL_RESULT_BY_APPROVER_WHEN_RECEIVING_TEST_RESULT_CFG, branchId ?? 0);
                if (configs != null && configs.Count > 0)
                {
                    HIS_CONFIG config = branchId.HasValue ? configs.FirstOrDefault(o => o.BRANCH_ID == branchId) : null;
                    if (config == null)
                    {
                        config = configs.FirstOrDefault(o => !o.BRANCH_ID.HasValue);
                    }

                    if (config != null)
                    {
                        string configValue = !String.IsNullOrEmpty(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE;
                        result = configValue != null && configValue.Trim() == "1";
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static bool? surgExecuteTakeIntrucionTimeByServiceReq;
        public static bool SURG_EXECUTE_TAKE_INTRUCION_TIME_BY_SERVICE_REQ
        {
            get
            {
                if (!surgExecuteTakeIntrucionTimeByServiceReq.HasValue)
                {
                    surgExecuteTakeIntrucionTimeByServiceReq = ConfigUtil.GetIntConfig(SURG_EXECUTE_TAKE_INTRUCION_TIME_BY_SERVICE_REQ_CFG) == 1;
                }
                return surgExecuteTakeIntrucionTimeByServiceReq.Value;
            }
            set
            {
                surgExecuteTakeIntrucionTimeByServiceReq = value;
            }
        }

        private static bool? isSplitBloodPrescriptionByType;
        public static bool IS_SPLIT_BLOOD_PRESCRIPTION_BY_TYPE
        {
            get
            {
                if (!isSplitBloodPrescriptionByType.HasValue)
                {
                    isSplitBloodPrescriptionByType = ConfigUtil.GetIntConfig(IS_SPLIT_BLOOD_PRESCRIPTION_BY_TYPE_CFG) == 1;
                }
                return isSplitBloodPrescriptionByType.Value;
            }
        }

        private static bool? isPrescriptionMestRoomOption;
        public static bool IS_PRESCRIPTION_MEST_ROOM_OPTION
        {
            get
            {
                if (!isPrescriptionMestRoomOption.HasValue)
                {
                    isPrescriptionMestRoomOption = ConfigUtil.GetIntConfig(IS_PRESCRIPTION_MEST_ROOM_OPTION_CFG) == 1;
                }
                return isPrescriptionMestRoomOption.Value;
            }
        }

        private static bool? isAllowProcessingTestServiceReqWhenApproveBlood;
        public static bool IS_ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD
        {
            get
            {
                if (!isAllowProcessingTestServiceReqWhenApproveBlood.HasValue)
                {
                    isAllowProcessingTestServiceReqWhenApproveBlood = ConfigUtil.GetIntConfig(IS_ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD_CFG) == 1;
                }
                return isAllowProcessingTestServiceReqWhenApproveBlood.Value;
            }
        }

        private static bool? isAllowAssignOxygen;
        public static bool IS_ALLOW_ASSIGN_OXYGEN
        {
            get
            {
                if (!isAllowAssignOxygen.HasValue)
                {
                    isAllowAssignOxygen = ConfigUtil.GetIntConfig(IS_ALLOW_ASSIGN_OXYGEN_CFG) == 1;
                }
                return isAllowAssignOxygen.Value;
            }
        }

        private static GenrateBarcodeOption? genrateBarcodeOption;
        public static GenrateBarcodeOption GENERATE_BARCODE_OPTION
        {
            get
            {
                if (!genrateBarcodeOption.HasValue)
                {
                    genrateBarcodeOption = (GenrateBarcodeOption)ConfigUtil.GetIntConfig(GENERATE_BARCODE_OPTION_CFG);
                }
                return genrateBarcodeOption.Value;
            }
        }

        private static AssignRoomPriorityOption? assignRoomPriorityOption;
        /// <summary>
        /// Bat/tat co che phan phong theo can bang tai + gom dich vu cung loai
        /// </summary>
        public static AssignRoomPriorityOption ASSIGN_ROOM_PRIORITY_OPTION
        {
            get
            {
                if (!assignRoomPriorityOption.HasValue)
                {
                    assignRoomPriorityOption = (AssignRoomPriorityOption)ConfigUtil.GetIntConfig(ASSIGN_ROOM_PRIORITY_OPTION_CFG);
                }
                return assignRoomPriorityOption.Value;
            }
        }

        /// <summary>
        /// Tien loi: co bat co che can bang tai hay khong
        /// </summary>
        public static bool IS_ASSIGN_ROOM_BY_LOAD_BALANCE
        {
            get
            {
                return ASSIGN_ROOM_PRIORITY_OPTION == AssignRoomPriorityOption.LOAD_BALANCE;
            }
        }

        private static AssignRoomByExecutedOption? assignRoomByExecutedOption;
        public static AssignRoomByExecutedOption ASSIGN_ROOM_BY_EXECUTED_OPTION
        {
            get
            {
                if (!assignRoomByExecutedOption.HasValue)
                {
                    assignRoomByExecutedOption = (AssignRoomByExecutedOption)ConfigUtil.GetIntConfig(IS_ASSIGN_ROOM_BY_EXECUTED_CFG);
                }
                return assignRoomByExecutedOption.Value;
            }
        }

        private static bool? isAllowFinishWhenAccountIsDoctor;
        public static bool IS_ALLOW_FINISH_WHEN_ACCOUNT_IS_DOCTOR
        {
            get
            {
                if (!isAllowFinishWhenAccountIsDoctor.HasValue)
                {
                    isAllowFinishWhenAccountIsDoctor = ConfigUtil.GetIntConfig(IS_ALLOW_FINISH_WHEN_ACCOUNT_IS_DOCTOR_CFG) == 1;
                }
                return isAllowFinishWhenAccountIsDoctor.Value;
            }
        }

        private static bool? isAllowAutoAddRationSum;
        public static bool IS_ALLOW_AUTO_ADD_RATION_SUM
        {
            get
            {
                if (!isAllowAutoAddRationSum.HasValue)
                {
                    isAllowAutoAddRationSum = ConfigUtil.GetIntConfig(IS_ALLOW_AUTO_ADD_RATION_SUM_CFG) == 1;
                }
                return isAllowAutoAddRationSum.Value;
            }
        }

        private static string autoCreateRationWithTimeOption;
        public static string AUTO_CREATE_RATION_WITH_TIME_OPTION
        {
            get
            {
                if (autoCreateRationWithTimeOption == null)
                {
                    autoCreateRationWithTimeOption = ConfigUtil.GetStrConfig(AUTO_CREATE_RATION_WITH_TIME_OPTION_CFG);
                }
                return autoCreateRationWithTimeOption;
            }
        }

        private static bool? isCheckSimultaneity;
        public static bool IS_CHECK_SIMULTANEITY
        {
            get
            {
                if (!isCheckSimultaneity.HasValue)
                {
                    isCheckSimultaneity = ConfigUtil.GetIntConfig(IS_CHECK_SIMULTANEITY_OPTION_CFG) == 1;
                }
                return isCheckSimultaneity.Value;
            }
        }

        private static string icdCodeToPayRestrictPatientTypeByOtherSourcePaid;
        public static string ICD_CODE_TO_APPLY_RESTRICT_PATIENT_TYPE_BY_OTHER_SOURCE_PAID
        {
            get
            {
                if (icdCodeToPayRestrictPatientTypeByOtherSourcePaid == null)
                {
                    icdCodeToPayRestrictPatientTypeByOtherSourcePaid = ConfigUtil.GetStrConfig(ICD_CODE_TO_APPLY_RESTRICT_PATIENT_TYPE_BY_OTHER_SOURCE_PAID_CFG);
                }
                return icdCodeToPayRestrictPatientTypeByOtherSourcePaid;
            }
        }

        private static bool? doNotAllowPresWhenIntructionTimeOutOfBidValidDate;
        public static bool DO_NOT_ALLOW_PRES_WHEN_INTRUCTION_TIME_OUT_OF_BID_VALID_DATE
        {
            get
            {
                if (doNotAllowPresWhenIntructionTimeOutOfBidValidDate == null)
                {
                    doNotAllowPresWhenIntructionTimeOutOfBidValidDate = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_PRES_WHEN_INTRUCTION_TIME_OUT_OF_BID_VALID_DATE_CFG) == 1;
                }
                return doNotAllowPresWhenIntructionTimeOutOfBidValidDate.Value;
            }
        }

        private static bool? KiotAutoRequireFeeIncaseOfExamHasAttachment;
        public static bool KIOT_AUTO_REQUIRE_FEE_INCASE_OF_EXAM_HAS_ATTACHMENT
        {
            get
            {
                if (!KiotAutoRequireFeeIncaseOfExamHasAttachment.HasValue)
                {
                    KiotAutoRequireFeeIncaseOfExamHasAttachment = ConfigUtil.GetIntConfig(KIOT_AUTO_REQUIRE_FEE_INCASE_OF_EXAM_HAS_ATTACHMENT_CFG) == 1;
                }
                return KiotAutoRequireFeeIncaseOfExamHasAttachment.Value;
            }
        }

        private static bool? DoNotCheckMinProcessTimeExamInCaseOfHospitalize;
        public static bool DO_NOT_CHECK_MIN_PROCESS_TIME_EXAM_IN_CASE_OF_HOSPITALIZE
        {
            get
            {
                if (!DoNotCheckMinProcessTimeExamInCaseOfHospitalize.HasValue)
                {
                    DoNotCheckMinProcessTimeExamInCaseOfHospitalize = ConfigUtil.GetIntConfig(DO_NOT_CHECK_MIN_PROCESS_TIME_EXAM_IN_CASE_OF_HOSPITALIZE_CFG) == 1;
                }
                return DoNotCheckMinProcessTimeExamInCaseOfHospitalize.Value;
            }
        }
        private static TestStartTimeOption testStartTimeOption;
        public static TestStartTimeOption TEST_START_TIME_OPTION
        {
            get
            {
                if (testStartTimeOption == 0)
                {
                    testStartTimeOption = (TestStartTimeOption)ConfigUtil.GetIntConfig(TEST_START_TIME_OPTION_CFG);
                }
                return testStartTimeOption;
            }
        }

        private static List<long> AutoAddExcuteRoleServiceReqTypeId;
        public static List<long> AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_ID
        {
            get
            {
                if (AutoAddExcuteRoleServiceReqTypeId == null)
                {
                    AutoAddExcuteRoleServiceReqTypeId = GetIds(AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_CODE_CFG);
                }
                return AutoAddExcuteRoleServiceReqTypeId;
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
                    result = HisServiceReqTypeCFG.DATA.Where(o => codes.Contains(o.SERVICE_REQ_TYPE_CODE)).Select(o => o.ID).ToList();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private static int? autoLoadFileDayNumberXml4210;
        public static int AUTO_LOAD_FILE_DAY_NUMBER_XML4210
        {
            get
            {
                if (!autoLoadFileDayNumberXml4210.HasValue)
                {
                    autoLoadFileDayNumberXml4210 = ConfigUtil.GetIntConfig(AUTO_LOAD_FILE_DAY_NUMBER__XML4210_CFG);
                }
                return autoLoadFileDayNumberXml4210.Value;
            }
        }
        private static int? minDurationBetween2StartTime;
        public static int MIN_DURATION_BETWEEN_2_START_TIME
        {
            get
            {
                if (!minDurationBetween2StartTime.HasValue)
                {
                    minDurationBetween2StartTime = ConfigUtil.GetIntConfig(MIN_DURATION_BETWEEN_2_START_TIME_CFG);
                }
                return minDurationBetween2StartTime.Value;
            }
        }

        private static bool? autoSetIcdWhenPrescriptionExam;
        public static bool AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM
        {
            get
            {
                if (!autoSetIcdWhenPrescriptionExam.HasValue)
                {
                    autoSetIcdWhenPrescriptionExam = ConfigUtil.GetIntConfig(AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM_CFG) == 1;
                }
                return autoSetIcdWhenPrescriptionExam.Value;
            }
        }
        private static string samePersonMatchingThreshold;
        public static string SAME_PERSON_MATCHING_THRESHOLD
        {
            get
            {
                if (samePersonMatchingThreshold == null)
                {
                    samePersonMatchingThreshold = ConfigUtil.GetStrConfig(SAME_PERSON_MATCHING_THRESHOLD_CFG);
                }
                return samePersonMatchingThreshold;
            }
        }

        private static bool? autoMosBenhNhanNotifyOption;
        public static bool AUTO_MOS_BENHNHAN_NOTIFY_OPTION
        {
            get
            {
                if (!autoMosBenhNhanNotifyOption.HasValue)
                {
                    autoMosBenhNhanNotifyOption = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_OPTION_CFG) == 1;
                }
                return autoMosBenhNhanNotifyOption.Value;
            }
        }
        private static int? autoMosBenhNhanNotifyNumOrderBefore;
        public static int? AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE
        {
            get
            {
                if (!autoMosBenhNhanNotifyNumOrderBefore.HasValue)
                {
                    autoMosBenhNhanNotifyNumOrderBefore = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE_CFG);
                }
                return autoMosBenhNhanNotifyNumOrderBefore.Value;
            }
        }
        private static int? autoMosBenhNhanNotifyAppointmentDateBefore;
        public static int? AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE
        {
            get
            {
                if (!autoMosBenhNhanNotifyAppointmentDateBefore.HasValue)
                {
                    autoMosBenhNhanNotifyAppointmentDateBefore = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE_CFG);
                }
                return autoMosBenhNhanNotifyAppointmentDateBefore.Value;
            }
        }

        private static bool? assignServiceSimultaneityOption;
        public static bool ASSIGN_SERVICE_SIMULTANEITY_OPTION
        {
            get
            {
                if (!assignServiceSimultaneityOption.HasValue)
                {
                    assignServiceSimultaneityOption = ConfigUtil.GetIntConfig(ASSIGN_SERVICE_SIMULTANEITY_OPTION_CFG) == 1;
                }
                return assignServiceSimultaneityOption.Value;
            }
        }

        private static bool? assignRoomByPatientType;
        public static bool ASSIGN_ROOM_BY_PATIENT_TYPE
        {
            get
            {
                if (!assignRoomByPatientType.HasValue)
                {
                    assignRoomByPatientType = ConfigUtil.GetIntConfig(ASSIGN_ROOM_BY_PATIENT_TYPE_CFG) == 1;
                }
                return assignRoomByPatientType.Value;
            }
        }

        private static MustFinishAllServicesBeforeExamAddition? mustFinishAllServiceBeforeExamAddition;
        public static MustFinishAllServicesBeforeExamAddition MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION
        {
            get
            {
                if (!mustFinishAllServiceBeforeExamAddition.HasValue)
                {
                    mustFinishAllServiceBeforeExamAddition = (MustFinishAllServicesBeforeExamAddition)ConfigUtil.GetIntConfig(MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION_CFG);
                }
                return mustFinishAllServiceBeforeExamAddition.Value;
            }
        }

        private static bool? defaultBedByLastAssigned;
        public static bool DEFAULT_BED_BY_LAST_ASSIGNED
        {
            get
            {
                if (!defaultBedByLastAssigned.HasValue)
                {
                    int value = ConfigUtil.GetIntConfig(DEFAULT_BED_BY_LAST_ASSIGNED_CFG);
                    defaultBedByLastAssigned = value == 1 || value == 2;
                }
                return defaultBedByLastAssigned.Value;
            }
        }

        private static bool? holdBedUntilLeave;
        /// <summary>
        /// Khoa 01412 = 2: giu giuong cho benh nhan toi khi roi buong, chuyen khoa hoac ra vien
        /// </summary>
        public static bool HOLD_BED_UNTIL_LEAVE
        {
            get
            {
                if (!holdBedUntilLeave.HasValue)
                {
                    holdBedUntilLeave = ConfigUtil.GetIntConfig(DEFAULT_BED_BY_LAST_ASSIGNED_CFG) == 2;
                }
                return holdBedUntilLeave.Value;
            }
        }

        private static bool? allowDeleteBySameRequestDepartment;
        public static bool ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT
        {
            get
            {
                if (!allowDeleteBySameRequestDepartment.HasValue)
                {
                    allowDeleteBySameRequestDepartment = ConfigUtil.GetIntConfig(ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT_CFG) == 1;
                }
                return allowDeleteBySameRequestDepartment.Value;
            }
        }

        private static UnfinishUnstartPermissionOption? unfinishUnstartPermissionMode;
        /// <summary>
        /// Che do phan quyen huy ket thuc / huy bat dau y lenh tai phong CLS.
        /// Luu y: khong khai key thi GetIntConfig tra ve 0 (NONE) => phai kiem tra duong tinh voi ONLY_PERMITTED,
        /// khong duoc viet != ALL (se chan het moi nguoi tren DB chua ap seed).
        /// </summary>
        public static UnfinishUnstartPermissionOption UNFINISH_UNSTART_PERMISSION_MODE
        {
            get
            {
                if (!unfinishUnstartPermissionMode.HasValue)
                {
                    unfinishUnstartPermissionMode = (UnfinishUnstartPermissionOption)ConfigUtil.GetIntConfig(UNFINISH_UNSTART_PERMISSION_MODE_CFG);
                }
                return unfinishUnstartPermissionMode.Value;
            }
        }


        public static void Reload()
        {
            //Ba khoa cua tinh nang ma QR don thuoc mua ngoai - phai co o day thi goi
            //api/HisConfig/ResetAll moi lam moi duoc, khong phai khoi dong lai ung dung
            qrPaymentForOutStockPres = ConfigUtil.GetIntConfig(QR_PAYMENT_FOR_OUT_STOCK_PRES_CFG) == 1;
            qrPaymentOutStockPresExpireByDay = ConfigUtil.GetLongConfig(QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY_CFG);
            qrPaymentOutStockPresAutoExport = ConfigUtil.GetIntConfig(QR_PAYMENT_OUT_STOCK_PRES_AUTO_EXPORT_CFG) == 1;

            examUserMustHasDiploma = ConfigUtil.GetIntConfig(EXAM_USER_MUST_HAS_DIPLOMA_CFG) == 1;
            notRequireFeeForBhyt = (NotRequireFeeOption)ConfigUtil.GetIntConfig(NOT_REQUIRE_FEE_FOR_BHYT_CFG);
            paylaterOnSaveOption = (HisTreatmentCFG.PaylaterWarningOption)ConfigUtil.GetIntConfig(PAYLATER_ON_SAVE_OPTION_CFG);
            splitByPatientType = ConfigUtil.GetIntConfig(SPLIT_BY_PATIENT_TYPE_CFG) == 1;
            splitBloodServiceByBag = ConfigUtil.GetIntConfig(SPLIT_BLOOD_SERVICE_BY_BAG_CFG) == 1;
            bloodBagExternalStockLoginnames = GetLoginnames(BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME_CFG);
            bloodBagExternalStockBloodTypeMap = GetCodeMap(BLOOD_BAG_EXTERNAL_STOCK_BLOOD_TYPE_MAP_CFG);
            allowModifyingOfStarted = (AllowModifyingStartedOption)ConfigUtil.GetIntConfig(ALLOW_MODIFYING_OF_STARTED_CFG);
            prescriptionSplitOutMediStock = ConfigUtil.GetIntConfig(PRESCRIPTION_SPLIT_OUT_MEDISTOCK_CFG) == 1;
            checkExamRoomLimit = ConfigUtil.GetIntConfig(CHECK_EXAM_ROOM_LIMIT_CFG) == 1;
            justAllowDoctorAssignService = ConfigUtil.GetIntConfig(JUST_ALLOW_DOCTOR_ASSIGN_SERVICE_CFG) == 1;
            justAllowDoctorPrecription = ConfigUtil.GetIntConfig(JUST_ALLOW_DOCTOR_PRESCRIPTION_CFG);
            integrateSystemDayNumSync = ConfigUtil.GetIntConfig(INTEGRATED_DAY_NUMBER_SYNC_CFG);
            isAllowingProcessingSubclinicalAfterLockingTreatment = ConfigUtil.GetIntConfig(IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT_CFG) == 1;
            changeExamOption = (ChangingExamOption)ConfigUtil.GetIntConfig(CHANGING_EXAM_OPTION_CFG);
            allowUpdateSurgInfoAfterLockingTreatment = ConfigUtil.GetIntConfig(ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT_CFG) == 1;
            isRequiredPtttDescriptionWhenFinish = ConfigUtil.GetIntConfig(IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH_CFG);
            allowOnlyAdminUnfinishExamWhichBeforeHospitalization = ConfigUtil.GetIntConfig(ALLOW_ONLY_ADMIN_UNFINISH_EXAM_WHICH_BEFORE_HOSPITALIZATION_CFG) == 1;
            reqUserMustHaveDiploma = ConfigUtil.GetIntConfig(REQ_USER_MUST_HAVE_DIPLOMA_CFG) == 1;
            doNotExecuteServicesOutsideSpeciality = ConfigUtil.GetIntConfig(DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY_CFG) == 1;
            AutoCreateSaleExpMest = (AutoCreateSaleExpMestOption)ConfigUtil.GetIntConfig(IS_AUTO_CREATE_SALE_EXP_MEST_CFG);
            isSplitBloodPrescriptionByType = ConfigUtil.GetIntConfig(IS_SPLIT_BLOOD_PRESCRIPTION_BY_TYPE_CFG) == 1;
            isPrescriptionMestRoomOption = ConfigUtil.GetIntConfig(IS_PRESCRIPTION_MEST_ROOM_OPTION_CFG) == 1;
            manyDaysPrescriptionOption = (ManyDaysPrescriptionOption)ConfigUtil.GetIntConfig(MANY_DAYS_PRESCRIPTION_OPTION_CFG);
            isCheckingPermissionOfResultingSubclinical = ConfigUtil.GetIntConfig(IS_CHECKING_PERMISSION_OF_RESULTING_SUBCINICAL_CFG) == 1;
            reservedNumOrder = ConfigUtil.GetStrConfig(RESERVED_NUM_ORDER_CFG);
            isUsingOtherNumOrderForPrioritized = ConfigUtil.GetIntConfig(IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED_CFG) == 1;
            spitPresByByGroupOption = (SpitPresByByGroupOption)ConfigUtil.GetIntConfig(SPLIT_PRES_BY_GROUP_OPTION_CFG);
            autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded_NumberOfDay = ConfigUtil.GetIntConfig(AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY_CFG);
            autoChangeBhytToHospitalFeeIfBidExpiredDateIsExceeded = ConfigUtil.GetIntConfig(AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED_CFG) == 1;
            maxSuspendingDayAllowedForInPatientPrescription = ConfigUtil.GetIntConfig(MAX_SUSPENDING_DAY_ALLOWED_FOR_IN_PATIENT_PRESCRIPTION_CFG);
            doNotAllowToProcessExecuteAssignedServiceReqByAnother = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_PROCESS_EXECUTE_ASSIGNED_SERVICE_REQ_BY_ANOTHER_CFG) == 1;
            autoSetMainExamWhichHospitalize = ConfigUtil.GetIntConfig(AUTO_SET_MAIN_EXAM_WHICH_HOSPITALIZE_CFG) == 1;
            autoSetMainExamWhichFinish = autoSetMainExamWhichFinish = (AutoSetMainExamWhichFinishOption)ConfigUtil.GetIntConfig(AUTO_SET_MAIN_EXAM_WHICH_FINISH_CFG);
            lisSidLength = ConfigUtil.GetIntConfig(LIS_SID_LENGTH_CFG);
            doNotAllowToEditIfPaid = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_EDIT_IF_PAID_CFG) == 1;
            updateStatusAlongWithSaleExpMest = ConfigUtil.GetIntConfig(UPDATE_STATUS_ALONG_WITH_SALE_EXP_MEST_CFG) == 1;
            numOrderIssueOption = (NumOrderIssueOption)ConfigUtil.GetIntConfig(NUM_ORDER_ISSUE_OPTION_CFG);
            isUsingSubPrescriptionMechanism = ConfigUtil.GetIntConfig(IS_USING_SUB_PRESCRIPTION_MECHANISM_CFG) == 1;
            surgExecuteTakeIntrucionTimeByServiceReq = ConfigUtil.GetIntConfig(SURG_EXECUTE_TAKE_INTRUCION_TIME_BY_SERVICE_REQ_CFG) == 1;
            isAllowProcessingTestServiceReqWhenApproveBlood = ConfigUtil.GetIntConfig(IS_ALLOW_PROCESSING_TEST_SERVICE_REQ_WHEN_APPROVE_BLOOD_CFG) == 1;
            isAllowAssignOxygen = ConfigUtil.GetIntConfig(IS_ALLOW_ASSIGN_OXYGEN_CFG) == 1;
            genrateBarcodeOption = (GenrateBarcodeOption)ConfigUtil.GetIntConfig(GENERATE_BARCODE_OPTION_CFG);
            assignRoomByExecutedOption = (AssignRoomByExecutedOption)ConfigUtil.GetIntConfig(IS_ASSIGN_ROOM_BY_EXECUTED_CFG);
            assignRoomPriorityOption = (AssignRoomPriorityOption)ConfigUtil.GetIntConfig(ASSIGN_ROOM_PRIORITY_OPTION_CFG);
            isAllowFinishWhenAccountIsDoctor = ConfigUtil.GetIntConfig(IS_ALLOW_FINISH_WHEN_ACCOUNT_IS_DOCTOR_CFG) == 1;
            isAllowAutoAddRationSum = ConfigUtil.GetIntConfig(IS_ALLOW_AUTO_ADD_RATION_SUM_CFG) == 1;
            autoCreateRationWithTimeOption = ConfigUtil.GetStrConfig(AUTO_CREATE_RATION_WITH_TIME_OPTION_CFG);
            isCheckSimultaneity = ConfigUtil.GetIntConfig(IS_CHECK_SIMULTANEITY_OPTION_CFG) == 1;
            icdCodeToPayRestrictPatientTypeByOtherSourcePaid = ConfigUtil.GetStrConfig(ICD_CODE_TO_APPLY_RESTRICT_PATIENT_TYPE_BY_OTHER_SOURCE_PAID_CFG);
            doNotAllowPresWhenIntructionTimeOutOfBidValidDate = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_PRES_WHEN_INTRUCTION_TIME_OUT_OF_BID_VALID_DATE_CFG) == 1;
            KiotAutoRequireFeeIncaseOfExamHasAttachment = ConfigUtil.GetIntConfig(KIOT_AUTO_REQUIRE_FEE_INCASE_OF_EXAM_HAS_ATTACHMENT_CFG) == 1;
            DoNotCheckMinProcessTimeExamInCaseOfHospitalize = ConfigUtil.GetIntConfig(DO_NOT_CHECK_MIN_PROCESS_TIME_EXAM_IN_CASE_OF_HOSPITALIZE_CFG) == 1;
            testStartTimeOption = (TestStartTimeOption)ConfigUtil.GetIntConfig(TEST_START_TIME_OPTION_CFG);
            AutoAddExcuteRoleServiceReqTypeId = GetIds(AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_CODE_CFG);
            autoLoadFileDayNumberXml4210 = ConfigUtil.GetIntConfig(AUTO_LOAD_FILE_DAY_NUMBER__XML4210_CFG);
            minDurationBetween2StartTime = ConfigUtil.GetIntConfig(MIN_DURATION_BETWEEN_2_START_TIME_CFG);
            autoSetIcdWhenPrescriptionExam = ConfigUtil.GetIntConfig(AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM_CFG) == 1;
            samePersonMatchingThreshold = ConfigUtil.GetStrConfig(SAME_PERSON_MATCHING_THRESHOLD_CFG);
            defaultDrugStorePatientTypeId = GetPatientTypeId(DEFAULT_DRUG_STORE_PATIENT_TYPE_CODE_CFG);
            autoMosBenhNhanNotifyOption = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_OPTION_CFG) == 1 ;
            autoMosBenhNhanNotifyNumOrderBefore = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE_CFG);
            autoMosBenhNhanNotifyAppointmentDateBefore = ConfigUtil.GetIntConfig(AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE_CFG);
            assignServiceSimultaneityOption = ConfigUtil.GetIntConfig(ASSIGN_SERVICE_SIMULTANEITY_OPTION_CFG) == 1;
            assignRoomByPatientType = ConfigUtil.GetIntConfig(ASSIGN_ROOM_BY_PATIENT_TYPE_CFG) == 1;
            mustFinishAllServiceBeforeExamAddition = (MustFinishAllServicesBeforeExamAddition)ConfigUtil.GetIntConfig(MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION_CFG);
            isUpdateResultAfterFinish = ConfigUtil.GetIntConfig(MOS_INTEGRATED_SYSTEM_UPDATE_RESULT_AFTER_FINISH_CFG) == 1;
            autoFinishTestServiceReqIgnoringNoExecute = ConfigUtil.GetIntConfig(AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE_CFG) == 1;
            autoApprovedWhenAssignInProcessSugery = ConfigUtil.GetIntConfig(MOS_AUTO_APPROVED_WHEN_ASSIGN_IN_PROCESS_SURGERY_CFG);
            NotUpdateExecuteLoginnameWhenFinishExam = ConfigUtil.GetIntConfig(NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_FINISH_EXAM_CFG);
            notUpdateExecuteLoginnameWhenResultingSubclinical = ConfigUtil.GetIntConfig(NOT_UPDATE_EXECUTE_LOGINNAME_WHEN_RESULTING_SUBCLINICAL_CFG) == 1;
            AllowNotifyWhenTestValueWarning = ConfigUtil.GetIntConfig(ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING_CFG) == 1;
            unfinishUnstartPermissionMode = (UnfinishUnstartPermissionOption)ConfigUtil.GetIntConfig(UNFINISH_UNSTART_PERMISSION_MODE_CFG);
            int defaultBedByLastAssignedValue = ConfigUtil.GetIntConfig(DEFAULT_BED_BY_LAST_ASSIGNED_CFG);
            defaultBedByLastAssigned = defaultBedByLastAssignedValue == 1 || defaultBedByLastAssignedValue == 2;
            holdBedUntilLeave = defaultBedByLastAssignedValue == 2;
            allowDeleteBySameRequestDepartment = ConfigUtil.GetIntConfig(ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT_CFG) == 1;

        }
    }
}
