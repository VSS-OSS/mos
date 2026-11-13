using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceExclusive
{
    /// <summary>
    /// Luoi an toan phia backend cho "Dich vu khong duoc chi dinh dong thoi" (viec 57452 / tai lieu 3342),
    /// dung chung cho moi duong tao / thay the HIS_SERE_SERV cua dich vu ky thuat.
    /// - Chi CHAN cac cap khai muc xu ly 2 (Chan). Muc 1 (Canh bao) do Frontend hoi nguoi dung:
    ///   CommonParam khong co truong Warning nen backend khong the "canh bao nhung van cho luu".
    /// - Bat ca 2 chieu khai bao (quy tac 7); doi chieu voi dich vu con hieu luc trong dot dieu tri
    ///   va giua cac dich vu dang chi dinh cung luc (quy tac 4).
    /// - Danh muc rong / khong co cap muc Chan -> IsEnabled = false: diem goi khong truy van gi them.
    /// </summary>
    class HisServiceExclusiveBlockCheck : BusinessBase
    {
        internal HisServiceExclusiveBlockCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        /// <summary>
        /// Co it nhat 1 cap con su dung o muc Chan. Diem goi kiem tra co nay truoc khi truy van dich vu cua dot dieu tri.
        /// </summary>
        internal static bool IsEnabled
        {
            get
            {
                try
                {
                    List<HIS_SERVICE_EXCLUSIVE> data = HisServiceExclusiveCFG.DATA;
                    return data != null && data.Exists(o => o.HANDLE_TYPE_ID == HisServiceExclusiveCFG.HANDLE_TYPE_ID__BLOCK);
                }
                catch (Exception ex)
                {
                    LogSystem.Warn(ex);
                    return false;
                }
            }
        }

        /// <summary>
        /// Cac dich vu con hieu luc trong dot dieu tri: bo dong da xoa, da huy (SERVICE_REQ_ID null),
        /// da doi sang dich vu khac (IS_NO_EXECUTE = 1), dong hao phi (IS_EXPEND = 1) - quy tac 9, 10;
        /// bo them cac sere_serv sap bi xoa / thay the trong chinh giao dich dang xu ly - quy tac 11.
        /// </summary>
        internal static List<long> GetAssignedServiceIds(List<HIS_SERE_SERV> existedSereServs, List<long> excludeSereServIds)
        {
            if (existedSereServs == null || existedSereServs.Count == 0) return new List<long>();
            return existedSereServs
                .Where(o => o.IS_DELETE != Constant.IS_TRUE
                         && o.SERVICE_REQ_ID.HasValue
                         && o.IS_NO_EXECUTE != Constant.IS_TRUE
                         && o.IS_EXPEND != Constant.IS_TRUE
                         && (excludeSereServIds == null || !excludeSereServIds.Contains(o.ID)))
                .Select(o => o.SERVICE_ID)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// true = duoc phep luu. false = co cap muc Chan; message da set dung cau chu tai lieu 3342,
        /// gom theo dich vu da co va liet ke du trong 1 lan (quy tac 5).
        /// </summary>
        /// <param name="assigningServiceIds">Dich vu dang chi dinh / dang doi sang (diem goi da loai dong hao phi)</param>
        /// <param name="existedSereServs">Dich vu cua dot dieu tri (ham tu loc dong khong hieu luc)</param>
        /// <param name="excludeSereServIds">Sere_serv sap bi xoa / thay the trong chinh giao dich nay, khong tinh la "da chi dinh"</param>
        /// <param name="services">Dich vu da nap san o tang tren (neu co) de lay ten, tranh truy van</param>
        internal bool Verify(List<long> assigningServiceIds, List<HIS_SERE_SERV> existedSereServs, List<long> excludeSereServIds, List<V_HIS_SERVICE> services)
        {
            try
            {
                if (!IsNotNullOrEmpty(assigningServiceIds)) return true;

                List<HIS_SERVICE_EXCLUSIVE> blocks = HisServiceExclusiveCFG.DATA != null
                    ? HisServiceExclusiveCFG.DATA.Where(o => o.HANDLE_TYPE_ID == HisServiceExclusiveCFG.HANDLE_TYPE_ID__BLOCK).ToList()
                    : null;
                if (!IsNotNullOrEmpty(blocks)) return true;

                List<long> assigningIds = assigningServiceIds.Distinct().ToList();
                List<long> assignedIds = GetAssignedServiceIds(existedSereServs, excludeSereServIds);

                //dich vu "da co" -> cac dich vu dang chi dinh khong duoc di cung
                Dictionary<long, List<long>> violations = new Dictionary<long, List<long>>();
                foreach (long assigningId in assigningIds)
                {
                    foreach (HIS_SERVICE_EXCLUSIVE pair in blocks)
                    {
                        long otherId;
                        if (pair.SERVICE_ID == assigningId) otherId = pair.EXCLUSIVE_ID;
                        else if (pair.EXCLUSIVE_ID == assigningId) otherId = pair.SERVICE_ID;
                        else continue;

                        //da co trong dot dieu tri, hoac dang duoc chi dinh cung luc (moi cap chi ghi 1 lan)
                        bool conflict = assignedIds.Contains(otherId)
                            || (assigningIds.Contains(otherId) && otherId < assigningId);
                        if (!conflict) continue;

                        if (!violations.ContainsKey(otherId)) violations[otherId] = new List<long>();
                        if (!violations[otherId].Contains(assigningId)) violations[otherId].Add(assigningId);
                    }
                }
                if (violations.Count == 0) return true;

                Dictionary<long, string> names = this.GetServiceNames(violations, services);
                foreach (KeyValuePair<long, List<long>> item in violations)
                {
                    string assignedName = names.ContainsKey(item.Key) ? names[item.Key] : item.Key.ToString();
                    string[] assigningNames = item.Value.Select(o => names.ContainsKey(o) ? names[o] : o.ToString()).ToArray();
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_BenhNhanDaChiDinhDichVuKhongDuocPhepChiDinhDichVu,
                        assignedName, string.Join(", ", assigningNames));
                }
                Logging("Chan chi dinh dich vu khong duoc chi dinh dong thoi." + LogUtil.TraceData("violations", violations), LogType.Warn);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Chi goi khi thuc su co vi pham. Uu tien danh sach da nap o tang tren, roi cache HisServiceCFG, cuoi cung moi truy van.
        /// </summary>
        private Dictionary<long, string> GetServiceNames(Dictionary<long, List<long>> violations, List<V_HIS_SERVICE> services)
        {
            List<long> ids = new List<long>();
            foreach (KeyValuePair<long, List<long>> item in violations)
            {
                if (!ids.Contains(item.Key)) ids.Add(item.Key);
                foreach (long id in item.Value) if (!ids.Contains(id)) ids.Add(id);
            }

            Dictionary<long, string> names = new Dictionary<long, string>();
            if (IsNotNullOrEmpty(services))
            {
                foreach (V_HIS_SERVICE sv in services)
                {
                    if (ids.Contains(sv.ID) && !names.ContainsKey(sv.ID)) names[sv.ID] = sv.SERVICE_NAME;
                }
            }
            if (names.Count < ids.Count && HisServiceCFG.DATA_VIEW != null)
            {
                foreach (V_HIS_SERVICE sv in HisServiceCFG.DATA_VIEW)
                {
                    if (ids.Contains(sv.ID) && !names.ContainsKey(sv.ID)) names[sv.ID] = sv.SERVICE_NAME;
                }
            }
            List<long> missingIds = ids.Where(o => !names.ContainsKey(o)).ToList();
            if (IsNotNullOrEmpty(missingIds))
            {
                List<HIS_SERVICE> missing = new MOS.MANAGER.HisService.HisServiceGet().GetByIds(missingIds);
                if (IsNotNullOrEmpty(missing))
                {
                    foreach (HIS_SERVICE sv in missing) if (!names.ContainsKey(sv.ID)) names[sv.ID] = sv.SERVICE_NAME;
                }
            }
            return names;
        }
    }
}
