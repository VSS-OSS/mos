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
    /// Doc lai ket qua kiem tra da luu cua ho so (man hinh Xuat XML 130)
    /// Chi doc, khong cap nhat gi. Doc thang tu HIS_TREATMENT de khong phu thuoc vao view dieu tri
    ///
    /// LUU Y BAO MAT (QT-28): noi dung tra ve co chua du lieu benh nhan.
    /// Khong ghi noi dung nay ra nhat ky o bat ky tang nao
    /// </summary>
    class HisTreatmentGetXmlPrecheckDetail : BusinessBase
    {
        /// <summary>
        /// So ho so toi da mot luot doc. Vuot thi phan mem tram tu chia nho roi goi lai
        /// </summary>
        private const int MAX_ITEM_PER_CALL = 50;

        internal HisTreatmentGetXmlPrecheckDetail()
            : base()
        {

        }

        internal HisTreatmentGetXmlPrecheckDetail(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTreatmentGetXmlPrecheckDetailSDO data, ref List<HisTreatmentXmlPrecheckDetailADO> resultData)
        {
            bool result = false;
            try
            {
                List<long> treatmentIds = data != null ? data.TreatmentIds : null;

                //Buoc 2: kiem tra danh sach dau vao
                if (!IsNotNullOrEmpty(treatmentIds))
                {
                    param.HasException = true;
                    param.Messages.Add("Không có hồ sơ để lấy kết quả");
                    return false;
                }

                if (treatmentIds.Count > MAX_ITEM_PER_CALL)
                {
                    param.HasException = true;
                    param.Messages.Add("Vượt số hồ sơ cho phép trong một lượt đọc");
                    return false;
                }

                //Buoc 1: cong tac bat/tat toan bo chuc nang. Thoat som, khong phat sinh truy van nao
                if (MdInsightConnectionADO.Parse(HisMdInsightCFG.ConnectionInfo()) == null)
                {
                    param.HasException = true;
                    param.Messages.Add("Tính năng soát lỗi XML chưa được kích hoạt");
                    resultData = new List<HisTreatmentXmlPrecheckDetailADO>();
                    return false;
                }

                resultData = new List<HisTreatmentXmlPrecheckDetailADO>();

                //Buoc 3: ho so khong tim thay thi khong tra phan tu tuong ung, khong bao loi ca luot goi
                //Buoc 4: ho so chua tung kiem tra thi cac truong ket qua de trong
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(treatmentIds.Distinct().ToList());
                if (IsNotNullOrEmpty(treatments))
                {
                    foreach (HIS_TREATMENT treatment in treatments)
                    {
                        resultData.Add(new HisTreatmentXmlPrecheckDetailADO()
                        {
                            TreatmentId = treatment.ID,
                            XmlPrecheckFileName = treatment.XML_PRECHECK_FILE_NAME,
                            XmlPrecheckSendTime = treatment.XML_PRECHECK_SEND_TIME,
                            XmlPrecheckTime = treatment.XML_PRECHECK_TIME,
                            XmlPrecheckResult = treatment.XML_PRECHECK_RESULT,
                            XmlPrecheckErrNum = treatment.XML_PRECHECK_ERR_NUM,
                            XmlPrecheckCrtNum = treatment.XML_PRECHECK_CRT_NUM,
                            XmlPrecheckDesc = treatment.XML_PRECHECK_DESC
                        });
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
