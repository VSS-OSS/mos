using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMediOrg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisMediOrgCFG
    {
        private static readonly object reloadByCodeLock = new object();

        //Luu y: DAO tra ve danh sach rong khi loi DB, nen chi thay danh sach khi nap duoc du lieu
        private static List<HIS_MEDI_ORG> data;
        public static List<HIS_MEDI_ORG> DATA
        {
            get
            {
                List<HIS_MEDI_ORG> result = data;
                if (result == null || result.Count == 0)
                {
                    result = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                    if (result != null && result.Count > 0)
                    {
                        data = result;
                    }
                }
                return result;
            }
        }

        public static void Reload()
        {
            //Dung chung khoa voi ReloadIfExistsInDb de ban nap cu hon khong ghi de ban nap moi hon
            lock (reloadByCodeLock)
            {
                var datas = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                if (datas != null && datas.Count > 0)
                {
                    data = datas;
                }
                else
                {
                    LogSystem.Warn("HisMediOrgCFG.Reload: khong nap duoc danh sach noi DKKCB BD (loi DB?), giu danh sach dang dung.");
                }
            }
        }

        /// <summary>
        /// Tim noi DKKCB BD theo ma trong danh sach tren RAM.
        /// Danh sach chi nap khi khoi dong MOS, Reset cau hinh hoac khi them/sua/khoa/xoa qua MOS nay,
        /// nen ma vua khai bao (qua MOS khac trong cum, hoac truoc khi co ban sua nay) co the chua co:
        /// khi do kiem tra lai DB theo ma, DB co thi nap lai danh sach, khong bat phai khoi dong lai MOS.
        /// </summary>
        internal static HIS_MEDI_ORG GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }
            List<HIS_MEDI_ORG> mediOrgs = DATA;
            HIS_MEDI_ORG result = mediOrgs != null ? mediOrgs.FirstOrDefault(o => o.MEDI_ORG_CODE == code) : null;
            if (result == null)
            {
                result = ReloadIfExistsInDb(code);
            }
            return result;
        }

        /// <summary>
        /// Danh sach dua vao thu vien xuat XML check-in: thu vien lay cap (LEVEL_CODE) cua noi DKKCB BD theo ma
        /// ma khong kiem tra null, nen dam bao danh sach tren RAM co ma nay truoc (DB co thi nap lai).
        /// </summary>
        internal static List<HIS_MEDI_ORG> GetDataContainingCode(string code)
        {
            GetByCode(code);
            return DATA;
        }

        /// <summary>
        /// Ma khong co trong danh sach tren RAM: kiem tra DB theo ma, DB co thi nap lai danh sach va tra ve ban ghi trong DB.
        /// Khong dat ten "Reload" vi ConfigReset goi "Reload" bang reflection (trung ten se loi AmbiguousMatch).
        /// </summary>
        private static HIS_MEDI_ORG ReloadIfExistsInDb(string code)
        {
            HIS_MEDI_ORG mediOrg = new HisMediOrgGet().GetByCode(code);
            if (mediOrg != null)
            {
                lock (reloadByCodeLock)
                {
                    //Nhieu request cung ma moi den cung luc thi chi request dau nap lai
                    List<HIS_MEDI_ORG> current = data;
                    if (current == null || !current.Exists(o => o.MEDI_ORG_CODE == code))
                    {
                        List<HIS_MEDI_ORG> datas = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                        if (datas != null && datas.Count > 0)
                        {
                            data = datas;
                            LogSystem.Info("HisMediOrgCFG: ma noi DKKCB BD " + code + " chua co trong danh sach tren RAM nhung co trong DB, da nap lai danh sach (" + datas.Count + " dong).");
                        }
                        else if (current != null && current.Count > 0)
                        {
                            //Nap ca danh sach loi thi bo sung rieng ban ghi vua tim thay, tranh request sau lai nap lai
                            List<HIS_MEDI_ORG> copy = new List<HIS_MEDI_ORG>(current);
                            copy.Add(mediOrg);
                            data = copy;
                            LogSystem.Warn("HisMediOrgCFG: ma noi DKKCB BD " + code + " co trong DB nhung nap lai danh sach that bai, chi bo sung rieng ma nay.");
                        }
                    }
                }
            }
            return mediOrg;
        }
    }
}
