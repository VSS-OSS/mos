using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqUpdate : BusinessBase
    {
        /// <summary>
        /// Cập nhật hướng xử lý (điều phối CLS) cho y lệnh.
        /// Ghi nhận SOLUTION_DES và người xem (VIEW_LOGINNAME = tài khoản đang đăng nhập).
        /// Theo yêu cầu nghiệp vụ: sử dụng SQL cập nhật trực tiếp.
        /// </summary>
        internal bool UpdateCoordination(HisServiceReqUpdateCoordinationSDO sdo)
        {
            bool result = false;
            try
            {
                if (sdo == null || sdo.Id <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                HIS_SERVICE_REQ raw = null;
                HisServiceReqCheck checker = new HisServiceReqCheck(param);

                bool valid = true;
                //Kiem tra y lenh ton tai (bao gom kiem tra da xoa)
                valid = valid && checker.VerifyId(sdo.Id, ref raw);
                //Kiem tra y lenh khong bi khoa
                valid = valid && checker.IsUnLock(raw);

                if (valid)
                {
                    string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                    string sql = "UPDATE HIS_SERVICE_REQ SET SOLUTION_DES = :param1, VIEW_LOGINNAME = :param2 WHERE ID = :param3";
                    if (!DAOWorker.SqlDAO.Execute(sql, sdo.SolutionDes, loginName, raw.ID))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.CapNhatThatBai);
                        throw new Exception("Cap nhat huong xu ly dieu phoi CLS that bai." + LogUtil.TraceData("id", raw.ID));
                    }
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
