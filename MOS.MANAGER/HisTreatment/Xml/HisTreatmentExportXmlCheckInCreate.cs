using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Xml
{
    class HisTreatmentExportXmlCheckInCreate : BusinessBase
    {
        internal HisTreatmentExportXmlCheckInCreate()
            : base()
        {

        }

        internal HisTreatmentExportXmlCheckInCreate(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<long> ids, ref List<V_HIS_TREATMENT_1> resultData)
        {
            bool result = false;
            try
            {
                if (string.IsNullOrWhiteSpace(HisTreatmentCFG.XML_CHECK_IN_FOLDER_PATH))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaCauHinhThuMucLuuXmlCheckin);
                    return false;
                }

                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(ids);
                LogSystem.Info(string.Format("XmlJob has {0} treatments:", treatments.Count.ToString()));
                if (treatments != null && treatments.Count > 0)
                {
                    //lấy các y lệnh khám
                    HisServiceReqFilterQuery reqFilter = new HisServiceReqFilterQuery();
                    reqFilter.TREATMENT_IDs = ids;
                    //reqFilter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(reqFilter);
                    //lấy tất cả diện điều trị của hồ sơ
                    List<HIS_PATIENT_TYPE_ALTER> lstpta = new HisPatientTypeAlterGet().GetByTreatmentIds(ids);
                    foreach (var treatment in treatments)
                    {
                        HIS_SERVICE_REQ ServiceReq = serviceReqs.FirstOrDefault(o => o.TREATMENT_ID == treatment.ID);
                        if (IsNotNull(ServiceReq))
                        {
                            //lấy chi nhánh tiếp đón hồ sơ
                            HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                            //lấy diện điều trị cuối cùng của hồ sơ
                            HIS_PATIENT_TYPE_ALTER pta = lstpta.Where(o => o.TREATMENT_ID == treatment.ID).OrderByDescending(o => o.LOG_TIME).ThenByDescending(t => t.ID).FirstOrDefault();
                            //gán null để pass qua điều kiện kiểm tra của hàm xuất XML check-in
                            treatment.XML_CHECKIN_URL = null;
                            new HisTreatmentAutoExportXmlProcessor().Run(treatment, branch, pta, ServiceReq);
                        }
                        else
                        {
                            Inventec.Common.Logging.LogSystem.Warn("Ho so khong co y lenh nao khong xuat xml check-in : " + treatment.TREATMENT_CODE);
                        }
                    }
                }

                //lấy lại dữ liệu XML check-in được cập nhật
                HisTreatmentView1FilterQuery filter = new HisTreatmentView1FilterQuery();
                filter.IDs = ids;
                resultData = new HisTreatmentGet().GetView1(filter);
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
