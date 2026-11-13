using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.MediRecord
{
    //Luu tam noi dung khong dat (chua ket luan): chi ghi 4 cot REJECT_STORE_DRAFT*, khong doi trang thai chot duyet,
    //khong ghi nhat ky "Tu choi duyet", khong thong bao, khong dong bo EMR. Ban tam bi xoa khi Tu choi luu tru (HisTreatmentRejectStore)
    class HisTreatmentSaveRejectStoreDraft : BusinessBase
    {
        internal HisTreatmentSaveRejectStoreDraft()
            : base()
        {

        }

        internal HisTreatmentSaveRejectStoreDraft(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTreatmentRejectStoreDraftSDO data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                string draft = data != null && data.Draft != null ? data.Draft.Trim() : null;

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyId(data.TreatmentId, ref raw);
                valid = valid && this.HasNoDataStoreId(raw);
                valid = valid && checker.IsValidRejectStoreReasonLength(draft);

                if (valid)
                {
                    string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                    if (!string.IsNullOrEmpty(draft))
                    {
                        string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        long time = (Inventec.Common.DateTime.Get.Now() ?? 0);

                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET REJECT_STORE_DRAFT = :param1, REJECT_STORE_DRAFT_TIME = :param2, REJECT_STORE_DRAFT_LOGINNAME = :param3, REJECT_STORE_DRAFT_USERNAME = :param4, MODIFIER = :param5  WHERE ID = :param6", draft, time, loginname, username, loginname, raw.ID))
                        {
                            throw new Exception("Update HisTreatment that bai");
                        }
                        raw.REJECT_STORE_DRAFT = draft;
                        raw.REJECT_STORE_DRAFT_TIME = time;
                        raw.REJECT_STORE_DRAFT_LOGINNAME = loginname;
                        raw.REJECT_STORE_DRAFT_USERNAME = username;
                    }
                    else
                    {
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET REJECT_STORE_DRAFT = NULL, REJECT_STORE_DRAFT_TIME = NULL, REJECT_STORE_DRAFT_LOGINNAME = NULL, REJECT_STORE_DRAFT_USERNAME = NULL, MODIFIER = :param1  WHERE ID = :param2", loginname, raw.ID))
                        {
                            throw new Exception("Update HisTreatment that bai");
                        }
                        raw.REJECT_STORE_DRAFT = null;
                        raw.REJECT_STORE_DRAFT_TIME = null;
                        raw.REJECT_STORE_DRAFT_LOGINNAME = null;
                        raw.REJECT_STORE_DRAFT_USERNAME = null;
                    }
                    raw.MODIFIER = loginname;
                    resultData = raw;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        private bool HasNoDataStoreId(HIS_TREATMENT raw)
        {
            if (raw.DATA_STORE_ID.HasValue)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_HoSoDaLuuKhoKhongTheLuuTamNoiDungKhongDat);
                return false;
            }
            return true;
        }
    }
}
