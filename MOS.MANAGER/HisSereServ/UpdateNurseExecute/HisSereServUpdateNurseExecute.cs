using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.UpdateNurseExecute
{
    /// <summary>
    /// PTTK_XXXXX_Thuc_Hien_Y_Lenh_CLS_Man_Hinh_Buong_Benh
    /// Dieu duong buong benh danh dau / go dau "da thuc hien y lenh" cho dich vu can lam sang.
    /// Ghi truc tiep 4 cot IS_NURSE_EXECUTED / NURSE_EXECUTE_TIME / NURSE_EXECUTE_LOGINNAME / NURSE_EXECUTE_USERNAME
    /// tren HIS_SERE_SERV, khong tinh lai gia, khong phu thuoc trang thai xu ly / tra ket qua cua phong CLS
    /// (doi xung voi cach "Thuoc/vt da dung" ghi IS_USED / USED_TIME tren dong thuoc da xuat).
    /// </summary>
    internal class HisSereServUpdateNurseExecute : BusinessBase
    {
        internal HisSereServUpdateNurseExecute()
            : base()
        {
        }

        internal HisSereServUpdateNurseExecute(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(List<HisSereServNurseExecuteSDO> data, ref List<HIS_SERE_SERV> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServUpdateNurseExecuteCheck checker = new HisSereServUpdateNurseExecuteCheck(param);
                List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>();
                valid = valid && checker.IsValidInput(data);
                valid = valid && checker.VerifySereServs(data, sereServs);
                valid = valid && checker.IsValidExecuteInfo(data, sereServs);
                if (valid)
                {
                    string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string userName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    foreach (HIS_SERE_SERV sereServ in sereServs)
                    {
                        HisSereServNurseExecuteSDO sdo = data.First(o => o.SereServId == sereServ.ID);
                        if (sdo.IsExecuted)
                        {
                            sereServ.IS_NURSE_EXECUTED = Constant.IS_TRUE;
                            sereServ.NURSE_EXECUTE_TIME = sdo.ExecuteTime;
                            sereServ.NURSE_EXECUTE_LOGINNAME = loginName;
                            sereServ.NURSE_EXECUTE_USERNAME = userName;
                        }
                        else
                        {
                            // Go dau: xoa ca 4 cot, dich vu tro lai trang thai chua thuc hien
                            sereServ.IS_NURSE_EXECUTED = null;
                            sereServ.NURSE_EXECUTE_TIME = null;
                            sereServ.NURSE_EXECUTE_LOGINNAME = null;
                            sereServ.NURSE_EXECUTE_USERNAME = null;
                        }
                    }
                    if (!DAOWorker.HisSereServDAO.UpdateList(sereServs))
                    {
                        BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServ_CapNhatThatBai);
                        throw new Exception("Cap nhat dau dieu duong thuc hien y lenh CLS that bai." + LogUtil.TraceData("data", data));
                    }
                    resultData = sereServs;
                    result = true;
                }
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
