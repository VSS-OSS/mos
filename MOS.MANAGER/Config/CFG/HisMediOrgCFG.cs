using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMediOrg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.Config
{
    class HisMediOrgCFG
    {
        private static List<HIS_MEDI_ORG> data;
        public static List<HIS_MEDI_ORG> DATA
        {
            get
            {
                List<HIS_MEDI_ORG> list = data;
                if (list == null || list.Count == 0)
                {
                    list = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                    if (list != null && list.Count > 0)
                    {
                        data = list;
                    }
                }
                return list;
            }
        }

        public static void Reload()
        {
            lock (reloadByCodeLock)
            {
                List<HIS_MEDI_ORG> list = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                if (list != null && list.Count > 0)
                {
                    data = list;
                }
                else
                {
                    LogSystem.Warn("HisMediOrgCFG.Reload: khong nap duoc danh sach noi DKKCB BD (loi DB?), giu danh sach dang dung.");
                }
            }
        }
        private static readonly object reloadByCodeLock = new object();

        internal static HIS_MEDI_ORG GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }
            HIS_MEDI_ORG hIS_MEDI_ORG = DATA?.FirstOrDefault((HIS_MEDI_ORG o) => o.MEDI_ORG_CODE == code);
            if (hIS_MEDI_ORG == null)
            {
                hIS_MEDI_ORG = ReloadIfExistsInDb(code);
            }
            return hIS_MEDI_ORG;
        }

        internal static List<HIS_MEDI_ORG> GetDataContainingCode(string code)
        {
            GetByCode(code);
            return DATA;
        }

        private static HIS_MEDI_ORG ReloadIfExistsInDb(string code)
        {
            HIS_MEDI_ORG byCode = new HisMediOrgGet().GetByCode(code);
            if (byCode != null)
            {
                lock (reloadByCodeLock)
                {
                    List<HIS_MEDI_ORG> list = data;
                    if (list == null || !list.Exists((HIS_MEDI_ORG o) => o.MEDI_ORG_CODE == code))
                    {
                        List<HIS_MEDI_ORG> list2 = new HisMediOrgGet().Get(new HisMediOrgFilterQuery());
                        if (list2 != null && list2.Count > 0)
                        {
                            data = list2;
                            LogSystem.Info("HisMediOrgCFG: ma noi DKKCB BD " + code + " chua co trong danh sach tren RAM nhung co trong DB, da nap lai danh sach (" + list2.Count + " dong).");
                        }
                        else if (list != null && list.Count > 0)
                        {
                            List<HIS_MEDI_ORG> list3 = new List<HIS_MEDI_ORG>(list);
                            list3.Add(byCode);
                            data = list3;
                            LogSystem.Warn("HisMediOrgCFG: ma noi DKKCB BD " + code + " co trong DB nhung nap lai danh sach that bai, chi bo sung rieng ma nay.");
                        }
                    }
                }
            }
            return byCode;
        }

    }
}
