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
                bool valid = true;
                HIS_EXP_MEST raw = null;
                HisExpMestCheck checker = new HisExpMestCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyId(data.ExpMestId, ref raw);
                valid = valid && checker.HasNotBill(raw);
                valid = valid && checker.HasNoDebt(raw);
                valid = valid && checker.IsUnlock(raw);
                valid = valid && checker.IsUnNotTaken(raw);
                valid = valid && (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK || checker.HasNotInExpMestAggr(raw) );//thuoc phieu tong hop, ko cho xoa don pk van cho phep xoa
                valid = valid && checker.VerifyStatusForDelete(raw);
                valid = valid && checker.HasNoNationalCode(raw);
                valid = valid && checker.CheckPermission(raw, allowDeletePres);
                //Chi cho phep loai bu co so theo don thi goi vao api nay. Con cac loai bu co so khac thi goi vao api khac (api/HisExpMest/CompensationByBaseDelete, api/HisExpMest/BaseCompensationDelete)
                valid = valid && checker.IsCompensationPres(raw);
                valid = valid && new CongMuaSamCheck(param).CheckDelete(raw, null, null);
                if (valid)
                {
                    if (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL
                        || raw.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BL
                        || raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Phieu xuat loai la phieu linh. bu le. tong hop phong kham khong duoc thuc hien chuc nang nay" + LogUtil.TraceData("expMest", raw));
                    }
                    List<string> listExecuteSql = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    //Viec 57209 (MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3): xoa phieu xuat ban theo don (ko phai xoa y lenh)
                    //thi kha dung ko tra ve kho ma chuyen lai thanh giu cho cua y lenh
                    HIS_SERVICE_REQ reservePrescription = null;
                    bool isReserveSameStock = false;
                    this.GetPrescriptionToReserve(raw, allowDeletePres, ref reservePrescription, ref isReserveSameStock);

                    //DAO bind theo vi tri: cac cau giu cho duoc chen vao DAU khoi BEGIN...END nen phai sinh (AddP) TRUOC moi cau khac
                    List<string> reserveSqls = null;
                    if (reservePrescription != null && isReserveSameStock)
                    {
                        reserveSqls = HisServiceReqPresReserveUtil.SqlMoveBeansOfExpMestToReserve(raw.ID, reservePrescription.ID, ref sqlParams);
                    }

                    //medicine/material/vitaminA nhan them sqlParams de bind IN-list
                    if (!this.medicineProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.materialProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.bloodProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.expMestMetyReqProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.expMestMatyReqProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.expMestBltyReqProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.vitaminAProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("vitaminAProcessor. Rollback du lieu. Ket thuc nghiep vu");
                    }
                    if (!this.sereServTeinProcessor.Run(raw, ref listExecuteSql, ref sqlParams))
                    {
                        throw new Exception("sereServTeinProcessor. Rollback du lieu. Ket thuc nghiep vu");
                    }

                    //Phieu cung nha thuoc cua don: bean cua phieu chuyen sang giu cho cua don.
                    //Chay TRUOC cau mo khoa bean cua phieu (bean da bo lien ket phieu nen cau mo khoa ko tac dong)
                    if (reserveSqls != null)
                    {
                        listExecuteSql.InsertRange(0, reserveSqls);
                    }

                    //xu ly phieu xuat hoan cs va bu cs
                    this.ProcessChmsExpMest(raw, listExecuteSql, sqlParams);

                    listExecuteSql.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID));

                    if (raw.AGGR_EXP_MEST_ID.HasValue)
                    {
                        //neu khong co phieu con nao khac thuoc phieu tong hop thi sau khi xoa don se tu dong xoa phieu tong hop tuong ung
                        listExecuteSql.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, raw.AGGR_EXP_MEST_ID.Value)
                            + " AND (SELECT COUNT(*) FROM HIS_EXP_MEST WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, raw.AGGR_EXP_MEST_ID.Value) + ") = 0");
                    }

                    //Doi sang Execute(List, Dictionary): chay tung cau trong 1 transaction, bind theo ten (khoi BEGIN...END bind vi tri de lech khi nhieu IN-list bind - bay 9)
                    if (!DAOWorker.SqlDAO.Execute(listExecuteSql, sqlParams))
                    {
                        LogSystem.Warn("Xoa HIS_EXP_MEST that bai. Sql:" + string.Join(";", listExecuteSql));
                        return false;
                    }
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyPhieuXuat).ExpMestCode(raw.EXP_MEST_CODE).Run();

                    //Giu cho bo sung cho du so luong tren don (phan da tra kha dung luc lap phieu, hoac phieu khac nha thuoc cua don).
                    //Ko chan nghiep vu xoa phieu
                    if (reservePrescription != null)
                    {
                        new PresReserveProcessor(new CommonParam()).ReserveShortage(reservePrescription);
                    }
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
            if (data.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BCS)
            {
                List<HIS_EXP_MEST> hisExpBcs = new HisExpMestGet().GetByXbttExpMestId(data.ID);
                if (IsNotNullOrEmpty(hisExpBcs))
                {
                    if (!new HisExpMestCheck(param).IsUnlock(hisExpBcs))
                    {
                        throw new Exception("hisExpMestBcs dang bi khoa" + LogUtil.TraceData("hisExpBcs", hisExpBcs));
                    }
                    string updateExpMest = "UPDATE HIS_EXP_MEST SET XBTT_EXP_MEST_ID = NULL, TDL_XBTT_EXP_MEST_CODE = NULL WHERE XBTT_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, data.ID);
                    listSql.Add(updateExpMest);
                }
            }
        }
    }
}
