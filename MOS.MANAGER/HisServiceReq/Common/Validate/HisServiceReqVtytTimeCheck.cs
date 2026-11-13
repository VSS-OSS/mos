using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Common.Validate
{
    class HisServiceReqVtytTimeCheck : BusinessBase
    {
        internal HisServiceReqVtytTimeCheck()
            : base()
        {
        }

        internal HisServiceReqVtytTimeCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        internal bool Check(HIS_SERVICE_REQ vtytServiceReq, HIS_SERVICE_REQ ptServiceReq)
        {
            bool valid = true;
            try
            {
                if (vtytServiceReq == null || ptServiceReq == null)
                    return true;

                // 1. VTYT phai co PARENT_ID, neu khong co thi bo qua
                if (!vtytServiceReq.PARENT_ID.HasValue)
                    return true;

                // 2. PT da bi xoa thi bo qua
                if (ptServiceReq.IS_DELETE.HasValue && ptServiceReq.IS_DELETE.Value == Constant.IS_TRUE)
                    return true;

                // 3. PT phai la loai PT hoac TT
                if (ptServiceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT
                    && ptServiceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT)
                    return true;

                // 4. VTYT phai la loai DONDT hoac DONTT
                if (vtytServiceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                    && vtytServiceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT)
                    return true;

                // 5. Thu thap MATERIAL_TYPE_ID tu 2 nguon:
                //    - HIS_SERVICE_REQ_MATY (luong DONDT - ke material type khi tao y lenh)
                //    - HIS_SERE_SERV.MATERIAL_ID -> HIS_MATERIAL.MATERIAL_TYPE_ID (luong DONTT - vat tu lay tu tu truc)
                HashSet<long> materialTypeIdSet = new HashSet<long>();

                List<HIS_SERVICE_REQ_MATY> matys = new HisServiceReqMatyGet(param).GetByServiceReqId(vtytServiceReq.ID);
                if (IsNotNullOrEmpty(matys))
                {
                    foreach (HIS_SERVICE_REQ_MATY maty in matys)
                    {
                        if (maty.MATERIAL_TYPE_ID.HasValue)
                            materialTypeIdSet.Add(maty.MATERIAL_TYPE_ID.Value);
                    }
                }

                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(vtytServiceReq.ID);
                if (IsNotNullOrEmpty(sereServs))
                {
                    List<long> materialIds = sereServs
                        .Where(o => o.MATERIAL_ID.HasValue)
                        .Select(o => o.MATERIAL_ID.Value)
                        .Distinct()
                        .ToList();
                    if (IsNotNullOrEmpty(materialIds))
                    {
                        List<HIS_MATERIAL> materials = new HisMaterialGet().GetByIds(materialIds);
                        if (IsNotNullOrEmpty(materials))
                        {
                            foreach (HIS_MATERIAL m in materials)
                            {
                                if (m.MATERIAL_TYPE_ID > 0)
                                    materialTypeIdSet.Add(m.MATERIAL_TYPE_ID);
                            }
                        }
                    }
                }

                if (materialTypeIdSet.Count == 0)
                    return true;

                List<HIS_MATERIAL_TYPE> materialTypes = new HisMaterialTypeGet(param).GetByIds(materialTypeIdSet.ToList());
                if (!IsNotNullOrEmpty(materialTypes))
                    return true;

                bool hasRequireTimeValidate = materialTypes.Any(o =>
                    o.IS_REQUIRE_TIME_VALIDATE.HasValue && o.IS_REQUIRE_TIME_VALIDATE.Value == Constant.IS_TRUE);

                if (!hasRequireTimeValidate)
                    return true;

                // 6. Validate chuoi thoi gian
                // Cho an toan: neu y lenh chua co du thong tin thoi gian -> bo qua kiem tra (return true).
                // Validate chain chi chay khi VTYT va PT deu co du INTRUCTION/START/FINISH.
                string vtytCode = vtytServiceReq.SERVICE_REQ_CODE ?? "";
                string ptCode = ptServiceReq.SERVICE_REQ_CODE ?? "";

                if (vtytServiceReq.INTRUCTION_TIME <= 0) return true;
                if (!vtytServiceReq.START_TIME.HasValue || vtytServiceReq.START_TIME.Value <= 0) return true;
                if (!vtytServiceReq.FINISH_TIME.HasValue || vtytServiceReq.FINISH_TIME.Value <= 0) return true;
                if (!ptServiceReq.START_TIME.HasValue || ptServiceReq.START_TIME.Value <= 0) return true;
                if (!ptServiceReq.FINISH_TIME.HasValue || ptServiceReq.FINISH_TIME.Value <= 0) return true;

                long vtytIntruction = vtytServiceReq.INTRUCTION_TIME;
                long vtytStart = vtytServiceReq.START_TIME.Value;
                long vtytFinish = vtytServiceReq.FINISH_TIME.Value;
                long ptIntruction = ptServiceReq.INTRUCTION_TIME;
                long ptStart = ptServiceReq.START_TIME.Value;
                long ptFinish = ptServiceReq.FINISH_TIME.Value;

                string vtytIntructionStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(vtytIntruction);
                string vtytStartStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(vtytStart);
                string vtytFinishStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(vtytFinish);
                string ptIntructionStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(ptIntruction);
                string ptStartStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(ptStart);
                string ptFinishStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(ptFinish);

                // PT.INTRUCTION < VTYT.INTRUCTION
                if (ptIntruction >= vtytIntruction)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisServiceReq_VtytTimeCheck_VtytIntructionMustAfterPtIntruction,
                        vtytCode, vtytIntructionStr, ptCode, ptIntructionStr);
                    return false;
                }

                // VTYT.INTRUCTION < PT.START
                if (vtytIntruction >= ptStart)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisServiceReq_VtytTimeCheck_VtytIntructionMustBeforePtStart,
                        vtytCode, vtytIntructionStr, ptCode, ptStartStr);
                    return false;
                }

                // PT.START < VTYT.START
                if (ptStart >= vtytStart)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisServiceReq_VtytTimeCheck_VtytStartMustAfterPtStart,
                        vtytCode, vtytStartStr, ptCode, ptStartStr);
                    return false;
                }

                // VTYT.START < VTYT.FINISH
                if (vtytStart >= vtytFinish)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisServiceReq_VtytTimeCheck_VtytFinishMustAfterVtytStart,
                        vtytCode, vtytFinishStr, vtytStartStr);
                    return false;
                }

                // VTYT.FINISH < PT.FINISH
                if (vtytFinish >= ptFinish)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                        MOS.LibraryMessage.Message.Enum.HisServiceReq_VtytTimeCheck_VtytFinishMustBeforePtFinish,
                        vtytCode, vtytFinishStr, ptCode, ptFinishStr);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
