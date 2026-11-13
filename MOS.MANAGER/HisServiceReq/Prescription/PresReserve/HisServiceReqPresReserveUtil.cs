using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Prescription.PresReserve
{
    /// <summary>
    /// Viec 57209: giu cho kha dung nha thuoc khi ke don phong kham ngoai kho
    /// (MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3).
    /// Bean giu cho: IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID/EXP_MEST_MATERIAL_ID = NULL, SESSION_KEY = 'PRESRSV_' + SERVICE_REQ_ID
    /// </summary>
    class HisServiceReqPresReserveUtil
    {
        private const string SESSION_KEY_PREFIX = "PRESRSV_";

        internal static string GetSessionKey(long serviceReqId)
        {
            return SESSION_KEY_PREFIX + serviceReqId;
        }

        /// <summary>
        /// Kho duoc chon co phai la nha thuoc (kho nha thuoc + kinh doanh) hay khong
        /// </summary>
        internal static V_HIS_MEDI_STOCK GetDrugStore(long? mediStockId)
        {
            if (!mediStockId.HasValue)
            {
                return null;
            }
            return HisMediStockCFG.DATA
                .Where(o => o.ID == mediStockId.Value && o.IS_DRUG_STORE == Constant.IS_TRUE && o.IS_BUSINESS == Constant.IS_TRUE)
                .FirstOrDefault();
        }

        /// <summary>
        /// Lay nha thuoc theo phong xu ly cua y lenh (don ngoai kho co chon nha thuoc thi EXECUTE_ROOM_ID = phong cua nha thuoc)
        /// </summary>
        internal static V_HIS_MEDI_STOCK GetDrugStoreByRoomId(long roomId)
        {
            return HisMediStockCFG.DATA
                .Where(o => o.ROOM_ID == roomId && o.IS_DRUG_STORE == Constant.IS_TRUE && o.IS_BUSINESS == Constant.IS_TRUE)
                .FirstOrDefault();
        }

        /// <summary>
        /// Cau sql nha toan bo bean dang giu cho cua don (thuoc + vat tu): session key bind qua sqlParams (moi cau mot khoa rieng, thu tu AddP = thu tu placeholder)
        /// </summary>
        internal static List<string> SqlRelease(long serviceReqId, ref Dictionary<string, object> sqlParams)
        {
            if (sqlParams == null)
            {
                sqlParams = new Dictionary<string, object>();
            }
            string sessionKey = GetSessionKey(serviceReqId);
            List<string> sqls = new List<string>();
            sqls.Add("UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL, IS_ACTIVE = 1 WHERE SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + " AND IS_ACTIVE = 0 AND EXP_MEST_MEDICINE_ID IS NULL");
            sqls.Add("UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL, IS_ACTIVE = 1 WHERE SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + " AND IS_ACTIVE = 0 AND EXP_MEST_MATERIAL_ID IS NULL");
            return sqls;
        }

        /// <summary>
        /// Xoa phieu xuat ban theo don (ko phai xoa y lenh): sql chay TRUOC cau mo khoa bean cua phieu.
        /// Chuyen bean cua phieu sang giu cho cua don trong MOT cau lenh (bo lien ket phieu, gan session key, giu IS_ACTIVE = 0)
        /// --> cau mo khoa bean co san cua phieu ko con tac dong bean nao.
        /// Luu y: ko duoc tach thanh "gan key" roi "mo khoa" vi rang buoc HIS_MEDICINE_BEAN_CHK3/HIS_MATERIAL_BEAN
        /// (SESSION_KEY khac null thi IS_ACTIVE bat buoc = 0).
        /// </summary>
        internal static List<string> SqlMoveBeansOfExpMestToReserve(long expMestId, long prescriptionId, ref Dictionary<string, object> sqlParams)
        {
            if (sqlParams == null)
            {
                sqlParams = new Dictionary<string, object>();
            }
            string sessionKey = GetSessionKey(prescriptionId);
            List<string> sqls = new List<string>();
            sqls.Add("UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID = NULL WHERE EXP_MEST_MEDICINE_ID IN (SELECT ID FROM HIS_EXP_MEST_MEDICINE WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMestId) + ")");
            sqls.Add("UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0, EXP_MEST_MATERIAL_ID = NULL WHERE EXP_MEST_MATERIAL_ID IN (SELECT ID FROM HIS_EXP_MEST_MATERIAL WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMestId) + ")");
            return sqls;
        }

        /// <summary>
        /// Bo sung sql nha giu cho cua don khi nha thuoc tao phieu xuat ban theo don (chi khi cau hinh = 3)
        /// </summary>
        internal static void AddSqlReleaseBySale(HIS_EXP_MEST saleExpMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE
                && saleExpMest != null
                && saleExpMest.PRESCRIPTION_ID.HasValue
                && saleExpMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN)
            {
                if (sqls == null)
                {
                    sqls = new List<string>();
                }
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                sqls.AddRange(SqlRelease(saleExpMest.PRESCRIPTION_ID.Value, ref sqlParams));
            }
        }
    }
}
