using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServExt.SetFeeAndGather
{
    class HisSereServExtSetFeeAndGatherDataCheck : BusinessBase
    {
        internal HisSereServExtSetFeeAndGatherDataCheck()
            : base()
        {

        }

        internal HisSereServExtSetFeeAndGatherDataCheck(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// kiểm tra dữ liệu có thoa man khong
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsAllow(SetFeeAndGatherDataSDO data, ref List<HIS_SERE_SERV> lstSereServ, ref List<HIS_SERE_SERV_EXT> lstSereServExt)
        {
            bool valid = true;
            try
            {
                List<long> lstSereServId = new List<long>();
                if (IsNotNullOrEmpty(data.GatherDatas))
                    lstSereServId.AddRange(data.GatherDatas);
                if (IsNotNullOrEmpty(data.Fees))
                    lstSereServId.AddRange(data.Fees);
                if (IsNotNullOrEmpty(data.UnGatherDatas))
                    lstSereServId.AddRange(data.UnGatherDatas);
                if (IsNotNullOrEmpty(data.UnFees))
                    lstSereServId.AddRange(data.UnFees);

                lstSereServId = lstSereServId.Distinct().ToList();
                lstSereServ = new HisSereServGet().GetByIds(lstSereServId);

                if (!IsNotNullOrEmpty(lstSereServ) || lstSereServ.Count != lstSereServId.Count)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    valid = false;
                }

                if (HisSereServExtCFG.ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH == Constant.IS_TRUE)
                {
                    List<HIS_SERVICE_REQ> lstServiceReq = new HisServiceReqGet().GetByIds(lstSereServ.Select(o => o.SERVICE_REQ_ID ?? 0).ToList());
                    if (IsNotNullOrEmpty(lstServiceReq))
                    {
                        List<HIS_SERVICE_REQ> lstServiceReqChuaHT = lstServiceReq.Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT).ToList();
                        if (IsNotNullOrEmpty(lstServiceReqChuaHT))
                        {
                            string serviceReqCode = string.Join(", ", lstServiceReqChuaHT.Select(o => o.SERVICE_REQ_CODE).ToList());
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_YLenhChuaHoanThanhChuaChoPhepTinhChiPhiHoacLayDuLieuBaoCao, serviceReqCode);
                            return false;
                        }
                    }
                }

                lstSereServExt = new HisSereServExtGet().GetBySereServIds(lstSereServId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyRequireField(SetFeeAndGatherDataSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNullOrEmpty(data.GatherDatas) && !IsNotNullOrEmpty(data.Fees) && !IsNotNullOrEmpty(data.UnGatherDatas) && !IsNotNullOrEmpty(data.UnFees)) throw new ArgumentNullException("SereServIds");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
