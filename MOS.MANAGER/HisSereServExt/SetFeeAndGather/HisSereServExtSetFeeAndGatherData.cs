using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Token;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using AutoMapper;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.UTILITY;
using MOS.MANAGER.HisServiceReq;

namespace MOS.MANAGER.HisSereServExt.SetFeeAndGather
{
    partial class HisSereServExtSetFeeAndGatherData : BusinessBase
    {
        internal HisSereServExtSetFeeAndGatherData()
            : base()
        {
        }

        internal HisSereServExtSetFeeAndGatherData(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(SetFeeAndGatherDataSDO data, ref List<HIS_SERE_SERV_EXT> resultData)
        {
            bool result = false;

            try
            {
                bool valid = true;
                List<HIS_SERE_SERV_EXT> lstSereServExt = null;
                resultData = new List<HIS_SERE_SERV_EXT>();
                List<HIS_SERE_SERV_EXT> lstSereServExtCreate = new List<HIS_SERE_SERV_EXT>();
                List<HIS_SERE_SERV_EXT> lstSereServExtUpdate = new List<HIS_SERE_SERV_EXT>();

                List<HIS_SERE_SERV> lstSereServ = null;
                HisSereServExtSetFeeAndGatherDataCheck checker = new HisSereServExtSetFeeAndGatherDataCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.IsAllow(data, ref lstSereServ, ref lstSereServExt);
                if (valid)
                {
                    foreach (var sereServ in lstSereServ)
                    {
                        HIS_SERE_SERV_EXT ssExt = lstSereServExt.Where(o => o.SERE_SERV_ID == sereServ.ID).FirstOrDefault();
                        if (ssExt == null)
                        {
                            ssExt = new HIS_SERE_SERV_EXT();
                            ssExt.IS_GATHER_DATA = Constant.IS_TRUE;
                            ssExt.IS_FEE = Constant.IS_TRUE;

                            HisSereServExtUtil.SetTdl(ssExt, sereServ);
                        }
                        ssExt.IS_FEE = null;
                        ssExt.IS_GATHER_DATA = null;
                        // Nếu có trong danh sách Fees -> tích cả 2
                        if (IsNotNullOrEmpty(data.Fees) && data.Fees.Any(o => o == sereServ.ID))
                        {
                            ssExt.IS_FEE = Constant.IS_TRUE;
                            ssExt.IS_GATHER_DATA = Constant.IS_TRUE;
                        }
                        // Nếu có trong GatherDatas -> chỉ tích lấy dữ liệu
                        else if (IsNotNullOrEmpty(data.GatherDatas) && data.GatherDatas.Any(o => o == sereServ.ID))
                        {
                            ssExt.IS_GATHER_DATA = Constant.IS_TRUE;
                        }

                        if (ssExt.ID == 0) lstSereServExtCreate.Add(ssExt);
                        else lstSereServExtUpdate.Add(ssExt);
                    }

                    if (IsNotNullOrEmpty(lstSereServExtCreate))
                    {
                        result = DAOWorker.HisSereServExtDAO.CreateList(lstSereServExtCreate);
                    }
                    if (IsNotNullOrEmpty(lstSereServExtUpdate)) 
                    {
                        result = DAOWorker.HisSereServExtDAO.UpdateList(lstSereServExtUpdate);
                    }
                    if (result)
                    {
                        resultData.AddRange(lstSereServExtCreate);
                        resultData.AddRange(lstSereServExtUpdate);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }
    }
}
