using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.XmlPrecheck
{
    /// <summary>
    /// Luu ket qua kiem tra loi ho so XML (man hinh Xuat XML 130)
    /// Duoc goi nhieu lan trong mot luot chay: mot lan ghi nhan da gui (ten tep, thoi diem gui,
    /// trang thai Chua co ket qua), roi nhieu lan nua de luu tang dan ket qua cua tung nhom ho so
    ///
    /// LUU Y BAO MAT (QT-28): cot XML_PRECHECK_DESC chua ho ten, ma benh nhan va chan doan.
    /// Duoc luu xuong CSDL noi bo, nhung TUYET DOI khong ghi noi dung nay ra tep nhat ky —
    /// nhat ky chi ghi ma dinh danh dot dieu tri va ly do dang nghiep vu
    /// </summary>
    class HisTreatmentUpdateXmlPrecheckResult : BusinessBase
    {
        /// <summary>
        /// So ho so toi da mot luot goi. Vuot thi phan mem tram tu chia nho roi goi lai
        /// </summary>
        private const int MAX_ITEM_PER_CALL = 200;

        /// <summary>
        /// Do dai toi da cua cot XML_PRECHECK_DESC (VARCHAR2(4000)).
        /// Vuot thi cat tai ranh gioi dong loi cuoi cung con nguyen ven va chen dong ghi chu
        /// </summary>
        private const int MAX_DESC_LENGTH = 4000;

        /// <summary>
        /// Dong ghi chu chen vao khi noi dung bi cat
        /// </summary>
        private const string TRUNCATED_NOTE = "... (noi dung da bi cat vi vuot gioi han luu tru)";

        internal HisTreatmentUpdateXmlPrecheckResult()
            : base()
        {

        }

        internal HisTreatmentUpdateXmlPrecheckResult(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTreatmentUpdateXmlPrecheckResultSDO data, ref HisTreatmentXmlPrecheckSaveResultSDO resultData)
        {
            bool result = false;
            try
            {
                resultData = new HisTreatmentXmlPrecheckSaveResultSDO();
                resultData.Success = false;
                resultData.FailList = new List<HisTreatmentXmlPrecheckFailADO>();

                List<HisTreatmentXmlPrecheckResultADO> items = data != null ? data.XmlPrecheckResults : null;

                //Buoc 2: kiem tra danh sach dau vao truoc khi doc cau hinh de khong phat sinh truy van vo ich
                if (!IsNotNullOrEmpty(items))
                {
                    resultData.Message = "Không có dữ liệu để ghi nhận";
                    return false;
                }

                if (items.Count > MAX_ITEM_PER_CALL)
                {
                    resultData.Message = "Vượt số hồ sơ cho phép trong một lượt ghi nhận";
                    return false;
                }

                //Buoc 1: cong tac bat/tat toan bo chuc nang. Thoat som, khong phat sinh truy van hay cap nhat nao
                if (MdInsightConnectionADO.Parse(HisMdInsightCFG.ConnectionInfo()) == null)
                {
                    resultData.Message = "Tính năng soát lỗi XML chưa được kích hoạt";
                    return false;
                }

                //Buoc 3: doc cac ho so ton tai va chua bi xoa
                List<long> treatmentIds = items.Select(o => o.TreatmentId).Distinct().ToList();
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(treatmentIds);
                Dictionary<long, HIS_TREATMENT> treatmentDic = new Dictionary<long, HIS_TREATMENT>();
                if (IsNotNullOrEmpty(treatments))
                {
                    foreach (HIS_TREATMENT treatment in treatments)
                    {
                        if (!treatmentDic.ContainsKey(treatment.ID))
                        {
                            treatmentDic.Add(treatment.ID, treatment);
                        }
                    }
                }

                List<HIS_TREATMENT> updates = new List<HIS_TREATMENT>();
                foreach (HisTreatmentXmlPrecheckResultADO item in items)
                {
                    try
                    {
                        string message = null;
                        if (!Valid(item, treatmentDic, ref message))
                        {
                            //Mot ho so hong khong lam mat ket qua cua ca lo
                            resultData.FailList.Add(new HisTreatmentXmlPrecheckFailADO()
                            {
                                TreatmentId = item.TreatmentId,
                                Message = message
                            });
                            continue;
                        }

                        updates.Add(Fill(item, treatmentDic[item.TreatmentId]));
                    }
                    catch (Exception ex)
                    {
                        //Chi ghi ma dinh danh va ly do dang nghiep vu, khong ghi noi dung chi tiet loi (QT-28)
                        LogSystem.Error("Ghi nhan ket qua soat loi XML that bai. TreatmentId: " + item.TreatmentId, ex);
                        resultData.FailList.Add(new HisTreatmentXmlPrecheckFailADO()
                        {
                            TreatmentId = item.TreatmentId,
                            Message = "Ghi nhận kết quả thất bại"
                        });
                    }
                }

                if (updates.Count > 0)
                {
                    if (!DAOWorker.HisTreatmentDAO.UpdateList(updates))
                    {
                        throw new Exception("Update ket qua soat loi XML that bai");
                    }
                }

                //Buoc 9: toan bo danh sach ghi nhan thanh cong hay chua
                resultData.Success = resultData.FailList.Count == 0;
                result = resultData.Success;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Kiem tra mot phan tu. Khong dat thi bo qua phan tu do, van xu ly tiep cac phan tu con lai
        /// </summary>
        private bool Valid(HisTreatmentXmlPrecheckResultADO item, Dictionary<long, HIS_TREATMENT> treatmentDic, ref string message)
        {
            //Validate 4
            if (!treatmentDic.ContainsKey(item.TreatmentId))
            {
                message = "Không tìm thấy hồ sơ điều trị";
                return false;
            }

            //Validate 6
            if (!Enum.IsDefined(typeof(XmlPrecheckResultOption), (int)item.XmlPrecheckResult))
            {
                message = "Trạng thái kiểm tra không hợp lệ";
                return false;
            }

            XmlPrecheckResultOption option = (XmlPrecheckResultOption)item.XmlPrecheckResult;

            //Validate 5: bat buoc co ten tep khi trang thai thuoc 1/2/3/4; duoc de trong khi trang thai la 5
            bool hasFileName = !string.IsNullOrWhiteSpace(item.XmlPrecheckFileName);
            if (option != XmlPrecheckResultOption.NOT_CHECKED && !hasFileName)
            {
                message = "Tên tệp không hợp lệ";
                return false;
            }

            if (hasFileName && item.XmlPrecheckFileName.Trim().Length > 255)
            {
                message = "Tên tệp không hợp lệ";
                return false;
            }

            //Validate 7
            if (item.XmlPrecheckCrtNum.HasValue && item.XmlPrecheckErrNum.HasValue
                && item.XmlPrecheckCrtNum.Value > item.XmlPrecheckErrNum.Value)
            {
                message = "Số lỗi nghiêm trọng không hợp lệ";
                return false;
            }

            //Validate 6+7: hai con so dem khong duoc am
            if (item.XmlPrecheckErrNum.HasValue && item.XmlPrecheckErrNum.Value < 0)
            {
                message = "Số liệu lỗi không khớp trạng thái kiểm tra";
                return false;
            }

            if (item.XmlPrecheckCrtNum.HasValue && item.XmlPrecheckCrtNum.Value < 0)
            {
                message = "Số lỗi nghiêm trọng không hợp lệ";
                return false;
            }

            //Validate 8
            if (item.XmlPrecheckCrtNum.HasValue && !item.XmlPrecheckErrNum.HasValue)
            {
                message = "Thiếu tổng số lỗi";
                return false;
            }

            //Validate 9: hai con so dem phai khop trang thai tong the
            if (!ValidNumberMatchResult(item, option))
            {
                message = "Số liệu lỗi không khớp trạng thái kiểm tra";
                return false;
            }

            //Validate 10
            if (!ValidTimeNumber(item.XmlPrecheckSendTime) || !ValidTimeNumber(item.XmlPrecheckTime))
            {
                message = "Thời điểm không hợp lệ";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate 9: doi chieu hai con so dem voi trang thai tong the
        /// </summary>
        private bool ValidNumberMatchResult(HisTreatmentXmlPrecheckResultADO item, XmlPrecheckResultOption option)
        {
            if (option == XmlPrecheckResultOption.CRITICAL
                && item.XmlPrecheckCrtNum.HasValue && item.XmlPrecheckCrtNum.Value == 0)
            {
                return false;
            }

            if (option == XmlPrecheckResultOption.WARNING)
            {
                if (item.XmlPrecheckErrNum.HasValue && item.XmlPrecheckErrNum.Value == 0)
                {
                    return false;
                }
                if (item.XmlPrecheckCrtNum.HasValue && item.XmlPrecheckCrtNum.Value > 0)
                {
                    return false;
                }
            }

            if (option == XmlPrecheckResultOption.CLEAN
                && item.XmlPrecheckErrNum.HasValue && item.XmlPrecheckErrNum.Value > 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate 10: dung dinh dang yyyyMMddHHmmss. De trong thi bo qua
        /// </summary>
        private bool ValidTimeNumber(long? timeNumber)
        {
            if (!timeNumber.HasValue)
            {
                return true;
            }
            return Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(timeNumber.Value) != null;
        }

        /// <summary>
        /// Buoc 5 + 6: xac dinh loai luot ghi va gan gia tri.
        /// Quy tac ghi de: truong khong co gia tri thi giu nguyen gia tri cu, khong xoa.
        /// Ngoai le duy nhat la hai truong hop xoa co chu dich ben duoi
        /// </summary>
        private HIS_TREATMENT Fill(HisTreatmentXmlPrecheckResultADO item, HIS_TREATMENT raw)
        {
            XmlPrecheckResultOption option = (XmlPrecheckResultOption)item.XmlPrecheckResult;
            string fileName = !string.IsNullOrWhiteSpace(item.XmlPrecheckFileName) ? item.XmlPrecheckFileName.Trim() : null;
            string desc = Sanitize(item.XmlPrecheckDesc);

            raw.XML_PRECHECK_RESULT = item.XmlPrecheckResult;

            if (item.XmlPrecheckSendTime.HasValue)
            {
                //Ghi nhan mot luot gui moi (QT-07): moi lan gui lai la mot lan kiem moi, khong lan ket qua cu
                raw.XML_PRECHECK_FILE_NAME = fileName;
                raw.XML_PRECHECK_SEND_TIME = item.XmlPrecheckSendTime;

                raw.XML_PRECHECK_TIME = item.XmlPrecheckTime;
                raw.XML_PRECHECK_ERR_NUM = item.XmlPrecheckErrNum;
                raw.XML_PRECHECK_CRT_NUM = item.XmlPrecheckCrtNum;
                raw.XML_PRECHECK_DESC = desc;
            }
            else if (option == XmlPrecheckResultOption.NOT_CHECKED && fileName == null)
            {
                //Ho so chua he sinh duoc hoac chua gui duoc tep trong luot chay nay: cung la mot luot kiem moi.
                //Phai xoa ca ten tep va thoi diem gui cu, neu khong nut Lay ket qua se tra nham sang tep cu
                raw.XML_PRECHECK_FILE_NAME = null;
                raw.XML_PRECHECK_SEND_TIME = null;

                raw.XML_PRECHECK_TIME = item.XmlPrecheckTime;
                raw.XML_PRECHECK_ERR_NUM = null;
                raw.XML_PRECHECK_CRT_NUM = null;
                raw.XML_PRECHECK_DESC = desc;
            }
            else
            {
                //Ghi nhan ket qua cua luot gui dang co: chi cap nhat nhung truong co gia tri.
                //Giu nguyen thoi diem gui vi day la can cu ket luan ho so sach (QT-16) va tinh han 24 gio
                if (fileName != null)
                {
                    raw.XML_PRECHECK_FILE_NAME = fileName;
                }
                if (item.XmlPrecheckTime.HasValue)
                {
                    raw.XML_PRECHECK_TIME = item.XmlPrecheckTime;
                }
                if (item.XmlPrecheckErrNum.HasValue)
                {
                    raw.XML_PRECHECK_ERR_NUM = item.XmlPrecheckErrNum;
                }
                if (item.XmlPrecheckCrtNum.HasValue)
                {
                    raw.XML_PRECHECK_CRT_NUM = item.XmlPrecheckCrtNum;
                }
                if (desc != null)
                {
                    raw.XML_PRECHECK_DESC = desc;
                }
            }

            return raw;
        }

        /// <summary>
        /// Buoc 4: lam sach truong chi tiet loi truoc khi luu.
        /// Loai bo ky tu dieu khien (giu lai ky tu xuong dong dung trong quy cach), chi chap nhan van ban thuan.
        /// Vuot gioi han thi cat tai ranh gioi dong loi cuoi cung con nguyen ven va chen dong ghi chu
        /// </summary>
        private string Sanitize(string desc)
        {
            if (desc == null)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder(desc.Length);
            foreach (char c in desc)
            {
                if (c == '\n')
                {
                    builder.Append(c);
                }
                else if (c == '\r' || c == '\t')
                {
                    //Chuan hoa ve khoang trang de khong pha quy cach dong
                    builder.Append(' ');
                }
                else if (!char.IsControl(c))
                {
                    builder.Append(c);
                }
            }

            string result = builder.ToString();
            if (result.Length <= MAX_DESC_LENGTH)
            {
                return result;
            }

            return Truncate(result);
        }

        /// <summary>
        /// Cat tai ranh gioi dong loi cuoi cung con nguyen ven, chen dong ghi chu cho biet da bi cat.
        /// Khong tu choi ca phan tu, vi hai con so dem va trang thai tong the van dung
        /// </summary>
        private string Truncate(string desc)
        {
            int keepLength = MAX_DESC_LENGTH - TRUNCATED_NOTE.Length - 1;
            if (keepLength <= 0)
            {
                return desc.Substring(0, MAX_DESC_LENGTH);
            }

            string kept = desc.Substring(0, keepLength);
            int lastBreak = kept.LastIndexOf('\n');
            if (lastBreak > 0)
            {
                kept = kept.Substring(0, lastBreak);
            }

            return kept + "\n" + TRUNCATED_NOTE;
        }
    }
}
