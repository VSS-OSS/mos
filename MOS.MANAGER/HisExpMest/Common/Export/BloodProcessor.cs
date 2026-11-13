using AutoMapper;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestBlood;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.MANAGER.HisBlood;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServTein;
using Inventec.Core;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using System.Threading;
using MOS.MANAGER.HisServiceReq.Common;

namespace MOS.MANAGER.HisExpMest.Common.Export
{
    partial class BloodProcessor : BusinessBase
    {
        private List<long> recentBloodIds;
        private long recentMediStockId;

        private HisExpMestBloodUpdate hisExpMestBloodUpdate;
        private HisSereServCreate hisSereServCreate;
        private HisSereServUpdate hisSereServUpdate;
        private HisSereServUpdateHein hisSereServUpdateHein;

        internal BloodProcessor()
            : base()
        {
            this.Init();
        }

        internal BloodProcessor(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestBloodUpdate = new HisExpMestBloodUpdate(param);
            this.hisSereServCreate = new HisSereServCreate(param);
            this.hisSereServUpdate = new HisSereServUpdate(param);
        }

        internal bool Run(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, HIS_EXP_MEST expMest, HIS_TREATMENT treatment, string loginName, string userName, long? expTime)
        {
            try
            {
                this.recentMediStockId = expMest.MEDI_STOCK_ID;
                this.ProcessBlood(hisExpMestBloods, expMest.MEDI_STOCK_ID);
                this.ProcessExpMestBlood(hisExpMestBloods, loginName, userName, expTime);
                this.ProcessSereServ(hisExpMestBloods, expMest, treatment);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Cap nhat his_blood_bean
        /// </summary>
        /// <param name="hisExpMestBloods"></param>
        internal void ProcessBlood(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, long mediStockId)
        {
            if (IsNotNullOrEmpty(hisExpMestBloods))
            {
                List<long> bloodIds = hisExpMestBloods.Select(o => o.BLOOD_ID).ToList();

                //Lay ra danh sach blood tuong ung voi phieu xuat
                List<HIS_BLOOD> bloods = new HisBloodGet().GetByIds(bloodIds);

                if (IsNotNullOrEmpty(bloods))
                {
                    //Kiem tra xem co blood_bean nao ko thuoc kho hoac chua khoa hay khong
                    List<HIS_BLOOD> invalidBloods = bloods.Where(o => o.MEDI_STOCK_ID != mediStockId || o.IS_ACTIVE == MOS.UTILITY.Constant.IS_TRUE).ToList();

                    if (IsNotNullOrEmpty(invalidBloods))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        throw new Exception("Ton tai blood chua duoc khoa hoac ko thuoc kho can xuat. " + LogUtil.TraceData("invalidBloods", invalidBloods));
                    }

                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string query = "UPDATE HIS_BLOOD SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL WHERE " + SqlBind.AddIn(sqlParams, "ID", bloodIds);
                    
                    if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                    {
                        throw new Exception("Update de thuc xuat blood that bai. Rollback du lieu. Ket thuc nghiep vu");
                    }

                    this.recentBloodIds = bloodIds; //phuc vu rollback
                }
            }
        }

        private void ProcessExpMestBlood(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, string loginName, string userName, long? expTime)
        {
            if (IsNotNullOrEmpty(hisExpMestBloods))
            {
                Mapper.CreateMap<HIS_EXP_MEST_BLOOD, HIS_EXP_MEST_BLOOD>();
                List<HIS_EXP_MEST_BLOOD> befores = Mapper.Map<List<HIS_EXP_MEST_BLOOD>>(hisExpMestBloods);

                hisExpMestBloods.ForEach(o =>
                {
                    o.IS_EXPORT = MOS.UTILITY.Constant.IS_TRUE;
                    o.EXP_LOGINNAME = loginName;
                    o.EXP_USERNAME = userName;
                    o.EXP_TIME = expTime;
                });

                if (!this.hisExpMestBloodUpdate.UpdateList(hisExpMestBloods, befores))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Trong truong hop don mau thi sere_serv duoc tao luc thuc xuat
        /// </summary>
        private void ProcessSereServ(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, HIS_EXP_MEST expMest, HIS_TREATMENT treatment)
        {
            if (IsNotNullOrEmpty(hisExpMestBloods) && expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DM)
            {
                if (!expMest.SERVICE_REQ_ID.HasValue)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Don mau khong co SERVICE_REQ_ID" + LogUtil.TraceData("expMest", expMest));
                }
                HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(expMest.SERVICE_REQ_ID.Value);

                HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);

                List<HIS_SERE_SERV> existedSereServs = new HisSereServGet().GetByTreatmentId(expMest.TDL_TREATMENT_ID.Value);
                long maxExistedSereServId = IsNotNullOrEmpty(existedSereServs) ? existedSereServs.Max(o => o.ID) : 0;
                List<HIS_SERE_SERV> newSereServs = new List<HIS_SERE_SERV>();
                List<HIS_SERE_SERV> toUpdateData = new List<HIS_SERE_SERV>();
                long countSereServId = maxExistedSereServId;
                foreach (HIS_EXP_MEST_BLOOD blood in hisExpMestBloods)
                {
                    HIS_BLOOD_TYPE bloodType = HisBloodTypeCFG.DATA.Where(o => o.ID == blood.TDL_BLOOD_TYPE_ID).FirstOrDefault();
                    HIS_SERE_SERV ss = new HIS_SERE_SERV();
                    ss.SERVICE_REQ_ID = expMest.SERVICE_REQ_ID;
                    ss.SERVICE_ID = bloodType.SERVICE_ID;
                    ss.AMOUNT = 1; //so luong luon la 1
                    ss.PATIENT_TYPE_ID = blood.PATIENT_TYPE_ID.Value;
                    ss.PRICE = blood.PRICE.HasValue ? blood.PRICE.Value : 0;
                    ss.VAT_RATIO = blood.VAT_RATIO.HasValue ? blood.VAT_RATIO.Value : 0;
                    ss.ORIGINAL_PRICE = ss.PRICE;
                    ss.PRIMARY_PRICE = ss.PRICE;
                    ss.BLOOD_ID = blood.BLOOD_ID;
                    ss.PARENT_ID = blood.SERE_SERV_PARENT_ID;
                    ss.IS_OUT_PARENT_FEE = blood.IS_OUT_PARENT_FEE;
                    ss.ID = -(++countSereServId);
                    HisSereServUtil.SetTdl(ss, serviceReq);
                    priceAdder.AddPriceForNonService(ss, serviceReq.INTRUCTION_TIME, serviceReq.ICD_CODE, serviceReq.ICD_SUB_CODE);
                    newSereServs.Add(ss);
                }
                if (IsNotNullOrEmpty(newSereServs))
                {
                    toUpdateData.AddRange(newSereServs);
                }
                if (IsNotNullOrEmpty(existedSereServs))
                {
                    toUpdateData.AddRange(existedSereServs);
                }

                List<HIS_SERE_SERV> changeRecords = null;
                List<HIS_SERE_SERV> oldOfChangeRecords = null;
                this.hisSereServUpdateHein = new HisSereServUpdateHein(param, treatment, false);
                //Xu ly de set thong tin ti le chi tra, doi tuong va lay thong tin thay doi
                if (!this.hisSereServUpdateHein.Update(existedSereServs, toUpdateData, ref changeRecords, ref oldOfChangeRecords))
                {
                    throw new Exception("Rollback du lieu");
                }

                //Cap nhat lai cac sere_serv bi thay doi thong tin

                List<HIS_SERE_SERV> toUpdates = IsNotNullOrEmpty(changeRecords) ? changeRecords.Where(o => o.ID <= maxExistedSereServId && o.ID > 0).ToList() : null;

                if (!this.hisSereServCreate.CreateList(newSereServs, serviceReq, false))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                //2.2.2: sau khi tao xong dich vu mau (HIS_SERE_SERV), gan PARENT_ID cho cac dich vu XN con
                //(ID da luu o HIS_EXP_MEST_BLOOD.ATTACH_SERE_SERV_IDS luc duyet) = dich vu mau vua tao tuong ung tung tui.
                this.ProcessAttachTestSereServ(hisExpMestBloods, newSereServs);

                //2.2.3 - CACH 1 (tra ket qua XN truoc -> thuc xuat sau): luc nay ket qua XN da co san,
                //nen do luon ket qua hoa hop vao HIS_EXP_MEST_BLOOD ngay tai buoc thuc xuat.
                this.ProcessMapHarmonyAtExport(hisExpMestBloods, newSereServs);

                if (IsNotNullOrEmpty(toUpdates))
                {
                    //tao thread moi de update sere_serv cu~
                    Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessUpdateSereServ));
                    UpdateSereServThreadData threadData = new UpdateSereServThreadData();
                    threadData.SereServs = toUpdates;
                    thread.Start(threadData);
                }
            }
        }

        /// <summary>
        /// 2.2.2: Gan PARENT_ID cua cac dich vu XN con (da luu o HIS_EXP_MEST_BLOOD.ATTACH_SERE_SERV_IDS luc duyet)
        /// = dich vu mau vua tao (newBloodSereServs) tuong ung tung tui theo BLOOD_ID.
        /// Chay luc THUC XUAT (sau khi dich vu mau da duoc tao). Loi chi log, khong lam vo luong thuc xuat.
        /// </summary>
        private void ProcessAttachTestSereServ(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, List<HIS_SERE_SERV> newBloodSereServs)
        {
            try
            {
                if (!IsNotNullOrEmpty(hisExpMestBloods) || !IsNotNullOrEmpty(newBloodSereServs))
                {
                    return;
                }
                foreach (HIS_EXP_MEST_BLOOD blood in hisExpMestBloods)
                {
                    if (string.IsNullOrWhiteSpace(blood.ATTACH_SERE_SERV_IDS))
                    {
                        continue;
                    }
                    //Dich vu mau vua tao cho dung tui nay
                    HIS_SERE_SERV bloodSereServ = newBloodSereServs.FirstOrDefault(o => o.BLOOD_ID.HasValue && o.BLOOD_ID.Value == blood.BLOOD_ID);
                    if (bloodSereServ == null || bloodSereServ.ID <= 0)
                    {
                        LogSystem.Warn("ProcessAttachTestSereServ: khong tim thay dich vu mau vua tao cho BLOOD_ID=" + blood.BLOOD_ID);
                        continue;
                    }
                    //Parse danh sach ID dich vu con
                    List<long> attachIds = new List<long>();
                    foreach (string s in blood.ATTACH_SERE_SERV_IDS.Split(','))
                    {
                        long id;
                        if (long.TryParse((s ?? "").Trim(), out id) && id > 0)
                        {
                            attachIds.Add(id);
                        }
                    }
                    if (!IsNotNullOrEmpty(attachIds))
                    {
                        continue;
                    }
                    //Gan PARENT_ID dich vu con = dich vu mau vua tao (bind ca PARENT_ID va IN-list ID)
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_SERE_SERV SET PARENT_ID = :" + SqlBind.AddP(sqlParams, bloodSereServ.ID)
                        + " WHERE " + SqlBind.AddIn(sqlParams, "ID", attachIds);
                    bool ok = DAOWorker.SqlDAO.Execute(sql, sqlParams);
                    LogSystem.Info(string.Format("ProcessAttachTestSereServ: BLOOD_ID={0} -> dich vu mau ID={1}, gan {2} dich vu con, ok={3}. IDs: {4}",
                        blood.BLOOD_ID, bloodSereServ.ID, attachIds.Count, ok, string.Join(",", attachIds)));
                }
            }
            catch (Exception ex)
            {
                //Khong lam vo luong thuc xuat
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// 2.2.3 - CACH 1 (tra ket qua XN truoc -> thuc xuat sau): luc thuc xuat thi ket qua XN da co san,
        /// nen do luon ket qua hoa hop vao HIS_EXP_MEST_BLOOD ngay tai day (giao cho BloodHarmonyMapper - dung
        /// chung logic do voi luong tra ket qua - cach 2).
        /// Luu y: dich vu mau vua tao + PARENT_ID dich vu con vua gan deu CHUA commit, nen khong query lai qua
        /// connection moi (se khong thay). Thay vao do dung truc tiep du lieu trong bo nho:
        ///   - bloodParents = newBloodSereServs (dich vu mau vua tao, da co ID + BLOOD_ID).
        ///   - expMestBloods = hisExpMestBloods (ban ghi xuat mau trong bo nho).
        ///   - childServs: nap tu DB de lay SERVICE_ID, gan PARENT_ID trong bo nho = dich vu mau tuong ung.
        ///   - teins: ket qua XN cua dich vu con (cach 1 da tra truoc -> da commit -> query binh thuong thay duoc).
        /// Neu chua co ket qua XN (truong hop cach 2) thi teins rong -> khong lam gi.
        /// Loi chi log, khong lam vo luong thuc xuat.
        /// </summary>
        private void ProcessMapHarmonyAtExport(List<HIS_EXP_MEST_BLOOD> hisExpMestBloods, List<HIS_SERE_SERV> newBloodSereServs)
        {
            try
            {
                if (!IsNotNullOrEmpty(hisExpMestBloods) || !IsNotNullOrEmpty(newBloodSereServs))
                {
                    return;
                }

                //Thu thap quan he: dich vu con (attach) -> dich vu mau cha (theo BLOOD_ID)
                List<long> allAttachIds = new List<long>();
                Dictionary<long, long> childToParent = new Dictionary<long, long>(); //childSereServId -> bloodSereServId
                foreach (HIS_EXP_MEST_BLOOD blood in hisExpMestBloods)
                {
                    if (string.IsNullOrWhiteSpace(blood.ATTACH_SERE_SERV_IDS))
                    {
                        continue;
                    }
                    HIS_SERE_SERV bloodSereServ = newBloodSereServs.FirstOrDefault(o => o.BLOOD_ID.HasValue && o.BLOOD_ID.Value == blood.BLOOD_ID);
                    if (bloodSereServ == null || bloodSereServ.ID <= 0)
                    {
                        continue;
                    }
                    foreach (string s in blood.ATTACH_SERE_SERV_IDS.Split(','))
                    {
                        long id;
                        if (long.TryParse((s ?? "").Trim(), out id) && id > 0)
                        {
                            allAttachIds.Add(id);
                            childToParent[id] = bloodSereServ.ID;
                        }
                    }
                }
                if (!IsNotNullOrEmpty(allAttachIds))
                {
                    return;
                }

                //Ket qua XN cua cac dich vu con (cach 1 da tra truoc khi thuc xuat -> da commit)
                List<HIS_SERE_SERV_TEIN> teins = new HisSereServTeinGet().GetBySereServIds(allAttachIds);
                if (!IsNotNullOrEmpty(teins))
                {
                    //Chua co ket qua XN (truong hop cach 2 - se do luc tra ket qua) -> khong lam gi
                    return;
                }

                //Dich vu con: nap tu DB de lay SERVICE_ID, gan PARENT_ID trong bo nho = dich vu mau vua tao
                List<HIS_SERE_SERV> childServs = new HisSereServGet().GetByIds(allAttachIds);
                if (!IsNotNullOrEmpty(childServs))
                {
                    return;
                }
                foreach (HIS_SERE_SERV cs in childServs)
                {
                    long parentId;
                    if (childToParent.TryGetValue(cs.ID, out parentId))
                    {
                        cs.PARENT_ID = parentId;
                    }
                }

                //Danh muc chi so de tra TEST_INDEX_CODE (theo dich vu cua cac dich vu con)
                List<long> serviceIds = childServs.Select(o => o.SERVICE_ID).Distinct().ToList();
                List<V_HIS_TEST_INDEX> testIndexes = HisTestIndexCFG.DATA_VIEW != null
                    ? HisTestIndexCFG.DATA_VIEW.Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE && serviceIds.Contains(o.TEST_SERVICE_TYPE_ID)).ToList()
                    : null;
                if (!IsNotNullOrEmpty(testIndexes))
                {
                    return;
                }

                //Do ket qua (dung chung logic voi luong tra ket qua - cach 2)
                new BloodHarmonyMapper(param).Map(childServs, newBloodSereServs, hisExpMestBloods, teins, testIndexes);
            }
            catch (Exception ex)
            {
                //Khong lam vo luong thuc xuat
                LogSystem.Error(ex);
            }
        }

        private void ThreadProcessUpdateSereServ(object threadData)
        {
            try
            {
                UpdateSereServThreadData td = (UpdateSereServThreadData)threadData;
                List<HIS_SERE_SERV> sereServs = td.SereServs;

                if (!this.hisSereServUpdate.UpdateRaw(sereServs))
                {
                    LogSystem.Error("Cap nhat lai ti le BHYT cua sere_serv that bai");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal void Rollback()
        {
            this.hisSereServCreate.RollbackData();
            if (this.hisSereServUpdateHein != null) this.hisSereServUpdateHein.RollbackData();

            if (IsNotNullOrEmpty(this.recentBloodIds))
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_BLOOD SET IS_ACTIVE = 0, MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, this.recentMediStockId)
                    + " WHERE " + SqlBind.AddIn(sqlParams, "ID", this.recentBloodIds);
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Warn("Rollback blood_bean that bai");
                }
                this.recentBloodIds = null; //tranh truong hop goi rollback 2 lan
            }

            this.hisExpMestBloodUpdate.RollbackData();
        }
    }
}
