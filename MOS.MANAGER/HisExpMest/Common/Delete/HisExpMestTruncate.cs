using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.CongMuaSam;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Prescription.PresReserve;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisExpMest.Common.Delete
{
    class HisExpMestTruncate : BusinessBase
    {
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private BloodProcessor bloodProcessor;
        private VitaminAProcessor vitaminAProcessor;
        private ExpMestMetyReqProcessor expMestMetyReqProcessor;
        private ExpMestMatyReqProcessor expMestMatyReqProcessor;
        private ExpMestBltyReqProcessor expMestBltyReqProcessor;
        private SereServTeinProcessor sereServTeinProcessor;

        internal HisExpMestTruncate()
            : base()
        {
            this.Init();
        }

        internal HisExpMestTruncate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.bloodProcessor = new BloodProcessor(param);
            this.expMestBltyReqProcessor = new ExpMestBltyReqProcessor(param);
            this.expMestMatyReqProcessor = new ExpMestMatyReqProcessor(param);
            this.expMestMetyReqProcessor = new ExpMestMetyReqProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.vitaminAProcessor = new VitaminAProcessor(param);
            this.sereServTeinProcessor = new SereServTeinProcessor(param);
        }

        internal bool Truncate(HisExpMestSDO data, bool allowDeletePres)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_EXP_MEST data2 = null;
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestCheck.VerifyId(data.ExpMestId, ref data2) && hisExpMestCheck.HasNotBill(data2) && hisExpMestCheck.HasNoDebt(data2) && hisExpMestCheck.IsUnlock(data2) && hisExpMestCheck.IsUnNotTaken(data2) && (data2.EXP_MEST_TYPE_ID == 1 || hisExpMestCheck.HasNotInExpMestAggr(data2)) && hisExpMestCheck.VerifyStatusForDelete(data2) && hisExpMestCheck.HasNoNationalCode(data2) && hisExpMestCheck.CheckPermission(data2, allowDeletePres) && hisExpMestCheck.IsCompensationPres(data2) && new CongMuaSamCheck(base.param).CheckDelete(data2, null, null))
                {
                    if (data2.EXP_MEST_TYPE_ID == 7 || data2.EXP_MEST_STT_ID == 13 || data2.EXP_MEST_TYPE_ID == 15)
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Phieu xuat loai la phieu linh. bu le. tong hop phong kham khong duoc thuc hien chuc nang nay" + LogUtil.TraceData("expMest", data2));
                    }
                    List<string> listSql = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    HIS_SERVICE_REQ prescription = null;
                    bool isSameStock = false;
                    GetPrescriptionToReserve(data2, allowDeletePres, ref prescription, ref isSameStock);
                    List<string> list = null;
                    if ((prescription != null) & isSameStock)
                    {
                        list = HisServiceReqPresReserveUtil.SqlMoveBeansOfExpMestToReserve(data2.ID, prescription.ID, ref sqlParams);
                    }
                    if (!medicineProcessor.Run(data2, ref listSql))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!materialProcessor.Run(data2, ref listSql))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!bloodProcessor.Run(data2, ref listSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!expMestMetyReqProcessor.Run(data2, ref listSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!expMestMatyReqProcessor.Run(data2, ref listSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!expMestBltyReqProcessor.Run(data2, ref listSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!vitaminAProcessor.Run(data2, ref listSql))
                    {
                        throw new Exception("vitaminAProcessor. Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!sereServTeinProcessor.Run(data2, ref listSql, ref sqlParams))
                    {
                        throw new Exception("sereServTeinProcessor. Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (list != null)
                    {
                        listSql.InsertRange(0, list);
                    }
                    ProcessChmsExpMest(data2, listSql, sqlParams);
                    listSql.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, data2.ID));
                    if (data2.AGGR_EXP_MEST_ID.HasValue)
                    {
                        listSql.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, data2.AGGR_EXP_MEST_ID.Value) + " AND (SELECT COUNT(*) FROM HIS_EXP_MEST WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, data2.AGGR_EXP_MEST_ID.Value) + ") = 0");
                    }
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.Append(string.Join(";", listSql)).Append(";");
                    string text = $"BEGIN {stringBuilder.ToString()} END;";
                    if (!DAOWorker.SqlDAO.Execute(text, sqlParams))
                    {
                        LogSystem.Warn("Xoa HIS_EXP_MEST that bai. Sql:" + text.ToString());
                        return false;
                    }
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyPhieuXuat).ExpMestCode(data2.EXP_MEST_CODE).Run();
                    if (prescription != null)
                    {
                        new PresReserveProcessor(new CommonParam()).ReserveShortage(prescription);
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                base.param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Viec 57209: xac dinh don can giu cho lai khi xoa phieu xuat ban theo don.
        /// Chi ap dung khi cau hinh = 3, xoa phieu (allowDeletePres = false, ko phai xoa y lenh), phieu ban co PRESCRIPTION_ID,
        /// don ngoai kho con ton tai va phong xu ly cua don la nha thuoc.
        /// </summary>
        private void GetPrescriptionToReserve(HIS_EXP_MEST raw, bool allowDeletePres, ref HIS_SERVICE_REQ prescription, ref bool isSameStock)
        {
            try
            {
                if (!HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE
                    || allowDeletePres
                    || raw.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN
                    || !raw.PRESCRIPTION_ID.HasValue)
                {
                    return;
                }
                HIS_SERVICE_REQ pres = new HisServiceReqGet().GetById(raw.PRESCRIPTION_ID.Value);
                if (pres == null
                    || pres.IS_DELETE == MOS.UTILITY.Constant.IS_TRUE
                    || pres.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK)
                {
                    return;
                }
                V_HIS_MEDI_STOCK drugStore = HisServiceReqPresReserveUtil.GetDrugStoreByRoomId(pres.EXECUTE_ROOM_ID);
                if (drugStore == null)
                {
                    return;
                }
                prescription = pres;
                isSameStock = drugStore.ID == raw.MEDI_STOCK_ID;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                prescription = null;
                isSameStock = false;
            }
        }

        private void ProcessChmsExpMest(HIS_EXP_MEST data, List<string> listSql, Dictionary<string, object> sqlParams)
        {
            if (data.EXP_MEST_TYPE_ID != 5)
            {
                return;
            }
            List<HIS_EXP_MEST> byXbttExpMestId = new HisExpMestGet().GetByXbttExpMestId(data.ID);
            if (IsNotNullOrEmpty(byXbttExpMestId))
            {
                if (!new HisExpMestCheck(base.param).IsUnlock(byXbttExpMestId))
                {
                    throw new Exception("hisExpMestBcs dang bi khoa" + LogUtil.TraceData("hisExpBcs", byXbttExpMestId));
                }
                string item = "UPDATE HIS_EXP_MEST SET XBTT_EXP_MEST_ID = NULL, TDL_XBTT_EXP_MEST_CODE = NULL WHERE XBTT_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, data.ID);
                listSql.Add(item);
            }
        }
    }
}
