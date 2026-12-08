using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.MediRecord
{
    /// <summary>
    /// Danh dau ho so dieu tri la "Da kiem tra" tai man Tu benh an.
    /// Luu y: khac HisTreatmentStoreCheck - lop do la checker cho nghiep vu Luu kho (Store).
    /// Nhan danh sach de sau nay viec co yeu cau danh dau hang loat thi khong phai sua API.
    /// </summary>
    class HisTreatmentCheckStore : BusinessBase
    {
        internal HisTreatmentCheckStore()
            : base()
        {

        }

        internal HisTreatmentCheckStore(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<long> datas, ref List<HIS_TREATMENT> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_TREATMENT> listRaw = new List<HIS_TREATMENT>();
                bool valid = true;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);

                if (!IsNotNullOrEmpty(datas))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    return false;
                }

                valid = valid && checker.VerifyIds(datas, listRaw);
                //Da chot duyet benh an, chua luu kho, chua duoc danh dau kiem tra.
                //Bat ky ho so nao khong thoa thi dung toan bo, khong ghi nhan ho so nao.
                valid = valid && checker.IsApprovalStore(listRaw);
                valid = valid && checker.HasNoDataStoreId(listRaw);
                valid = valid && checker.IsNotStoreChecked(listRaw);

                if (valid)
                {
                    string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    long time = (Inventec.Common.DateTime.Get.Now() ?? 0);

                    this.UpdateStoreCheckInfo(listRaw, loginname, username, time);

                    result = true;
                    resultData = listRaw;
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

        //Chi ghi 3 cot STORE_CHECK_* (+ MODIFIER) de khong de len cac thay doi khac tren HIS_TREATMENT
        private void UpdateStoreCheckInfo(List<HIS_TREATMENT> datas, string loginname, string username, long time)
        {
            if (!IsNotNullOrEmpty(datas)) return;

            datas.ForEach(o =>
            {
                o.STORE_CHECK_TIME = time;
                o.STORE_CHECK_LOGINNAME = loginname;
                o.STORE_CHECK_USERNAME = username;
            });

            //bind ca cau theo Dictionary (thu tu AddP/AddIn = thu tu placeholder)
            Dictionary<string, object> ps = new Dictionary<string, object>();
            string sql = "UPDATE HIS_TREATMENT SET STORE_CHECK_TIME = :" + SqlBind.AddP(ps, time) + ", STORE_CHECK_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                + ", STORE_CHECK_USERNAME = :" + SqlBind.AddP(ps, username) + ", MODIFIER = :" + SqlBind.AddP(ps, loginname) + " WHERE " + SqlBind.AddIn(ps, "ID", datas.Select(s => s.ID).ToList());

            if (!DAOWorker.SqlDAO.Execute(sql, ps))
            {
                throw new Exception("Update HisTreatment STORE_CHECK that bai");
            }
        }
    }
}
