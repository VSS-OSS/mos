using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Base.BaseHandler;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Approve;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.MANAGER.HisMediStock;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.BaseDelete
{
    class HisExpMestBaseDelete : BusinessBase
    {
        internal HisExpMestBaseDelete()
            : base()
        {

        }

        internal HisExpMestBaseDelete(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisExpMestSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_EXP_MEST data2 = null;
                List<HIS_EXP_MEST_METY_REQ> metyReqs = null;
                List<HIS_EXP_MEST_MATY_REQ> matyReqs = null;
                WorkPlaceSDO workPlace = null;
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                HisExpMestBaseHandlerCheck hisExpMestBaseHandlerCheck = new HisExpMestBaseHandlerCheck(base.param);
                HisExpMestApproveCheck hisExpMestApproveCheck = new HisExpMestApproveCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestCheck.VerifyId(data.ExpMestId, ref data2) && hisExpMestCheck.IsUnlock(data2) && hisExpMestCheck.IsChmsAdditionOrReduction(data2) && HasWorkPlaceInfo(data.ReqRoomId, ref workPlace) && hisExpMestBaseHandlerCheck.IsNotExistsImpMest(data2) && hisExpMestCheck.IsInRequest(data2) && hisExpMestCheck.IsUnNotTaken(data2) && hisExpMestCheck.HasNotInExpMestAggr(data2) && hisExpMestCheck.HasNoNationalCode(data2) && hisExpMestCheck.HasNotBill(data2) && ValidData(data2, workPlace, ref metyReqs, ref matyReqs))
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    list.Add("DELETE HIS_EXP_MEST_METY_REQ WHERE EXP_MEST_ID = :" + SqlBind.AddP(dictionary, data2.ID));
                    list.Add("DELETE HIS_EXP_MEST_MATY_REQ WHERE EXP_MEST_ID = :" + SqlBind.AddP(dictionary, data2.ID));
                    list.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(dictionary, data2.ID));
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        throw new Exception("Sqls: " + list.ToString());
                    }
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_XoaPhieuThayDoiCoSo).ExpMestCode(data2.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool ValidData(HIS_EXP_MEST expMest, WorkPlaceSDO workPlace, ref List<HIS_EXP_MEST_METY_REQ> metyReqs, ref List<HIS_EXP_MEST_MATY_REQ> matyReqs)
        {
            bool valid = true;
            try
            {
                if (!workPlace.MediStockId.HasValue)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_BanDangKhongLamViecTaiKho);
                    return false;
                }

                metyReqs = new HisExpMestMetyReqGet().GetByExpMestId(expMest.ID);
                matyReqs = new HisExpMestMatyReqGet().GetByExpMestId(expMest.ID);

                List<HIS_EXP_MEST_MEDICINE> medicines = new HisExpMestMedicineGet().GetByExpMestId(expMest.ID);
                List<HIS_EXP_MEST_MATERIAL> materials = new HisExpMestMaterialGet().GetByExpMestId(expMest.ID);

                if (IsNotNullOrEmpty(medicines) || IsNotNullOrEmpty(materials))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    throw new Exception("Ton tai HIS_EXP_MEST_MEDICINE or HIS_EXP_MEST_MATERIAL. kiem tra lai du lieu");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
