using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServExt;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Khoi phuc trang thai tam tinh cua cac dong giuong va xu ly cong kham tu ke
    /// khi mo lai ho so da ket thuc (muc B.3.1.5).
    ///
    /// Khong bo sung dieu kien chan moi - thieu du lieu chi sinh canh bao
    /// </summary>
    class BedTempUnfinishProcessor : BusinessBase
    {
        private HisSereServExtUpdate hisSereServExtUpdate;

        internal BedTempUnfinishProcessor()
            : base()
        {
            this.Init();
        }

        internal BedTempUnfinishProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServExtUpdate = new HisSereServExtUpdate(param);
        }

        /// <summary>
        /// Chay buoc khoi phuc. Tra ve danh sach canh bao (khong bao gio null).
        /// Khong lam that bai nghiep vu mo lai ho so
        /// </summary>
        internal List<string> Run(HIS_TREATMENT treatment)
        {
            List<string> warnings = new List<string>();
            try
            {
                if (!BedTempAllocator.CanRun(treatment))
                {
                    return warnings;
                }

                //Cac dong giuong cua dot
                HisSereServView16FilterQuery filter = new HisSereServView16FilterQuery();
                filter.TREATMENT_ID = treatment.ID;
                filter.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;
                filter.HAS_BED_LOG_ID = true;

                List<V_HIS_SERE_SERV_16> bedLines = new HisSereServGet(param).GetView16(filter);

                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                if (IsNotNullOrEmpty(bedLines))
                {
                    foreach (V_HIS_SERE_SERV_16 line in bedLines)
                    {
                        //Dong da thanh toan / da co hoa don: giu nguyen hoan toan
                        if (line.INVOICE_ID.HasValue)
                        {
                            warnings.Add(string.Format(
                                "Dong giuong {0} da thanh toan - phan nay se khong duoc tinh lai",
                                line.TDL_SERVICE_REQ_CODE));
                            continue;
                        }

                        //Dong chua thanh toan: khoi phuc so luong tam tinh = so luong chinh thuc,
                        //so luong chinh thuc = 0, go dau da chot tam tinh.
                        //Giu nguyen dau sua tay va dien giai
                        sqls.Add(string.Format(
                            "UPDATE HIS_SERE_SERV SET AMOUNT_TEMP = :{0}, AMOUNT = 0, IS_TEMP_BED_PROCESSED = NULL WHERE ID = :{1}",
                            SqlBind.AddP(sqlParams, line.AMOUNT),
                            SqlBind.AddP(sqlParams, line.ID)));
                    }
                }

                //Xu ly cong kham do he thong tu ke
                this.ProcessAutoExamService(treatment, sqls, sqlParams, warnings);

                //Ghi mot lan
                if (sqls.Count > 0 && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    warnings.Add("Khoi phuc trang thai tam tinh cua dong giuong that bai");
                    LogSystem.Warn("Khoi phuc trang thai tam tinh khi mo lai ho so that bai"
                        + LogUtil.TraceData("treatmentId", treatment.ID));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                warnings.Add("Khong khoi phuc duoc trang thai tam tinh cua dong giuong");
            }
            return warnings;
        }

        /// <summary>
        /// Cong kham do he thong tu ke (co dau IS_AUTO_BED_FEE_EXAM):
        /// chua thanh toan -> xoa mem; da thanh toan -> giu, ghi canh bao
        /// </summary>
        private void ProcessAutoExamService(HIS_TREATMENT treatment, List<string> sqls,
            Dictionary<string, object> sqlParams, List<string> warnings)
        {
            List<HIS_SERE_SERV_EXT> exts = new HisSereServExtGet(param).GetByTreatmentId(treatment.ID);
            if (!IsNotNullOrEmpty(exts))
            {
                return;
            }

            List<HIS_SERE_SERV_EXT> autoExams = exts
                .Where(o => o.IS_AUTO_BED_FEE_EXAM == Constant.IS_TRUE && o.IS_DELETE != Constant.IS_TRUE)
                .ToList();

            if (autoExams.Count == 0)
            {
                return;
            }

            foreach (HIS_SERE_SERV_EXT ext in autoExams)
            {
                HIS_SERE_SERV sereServ = new HisSereServGet(param).GetById(ext.SERE_SERV_ID);
                if (sereServ == null)
                {
                    continue;
                }

                if (sereServ.INVOICE_ID.HasValue)
                {
                    //Da thanh toan -> giu lai
                    warnings.Add("Cong kham do he thong ke thay tien giuong da thanh toan - can ra lai khi ket thuc lai");
                    continue;
                }

                //Chua thanh toan -> xoa mem theo nguyen tac xoa mem cua he thong
                sqls.Add(string.Format(
                    "UPDATE HIS_SERE_SERV SET IS_DELETE = 1, SERVICE_REQ_ID = NULL WHERE ID = :{0}",
                    SqlBind.AddP(sqlParams, sereServ.ID)));

                if (sereServ.SERVICE_REQ_ID.HasValue)
                {
                    sqls.Add(string.Format(
                        "UPDATE HIS_SERVICE_REQ SET IS_DELETE = 1 WHERE ID = :{0}",
                        SqlBind.AddP(sqlParams, sereServ.SERVICE_REQ_ID.Value)));
                }

                sqls.Add(string.Format(
                    "UPDATE HIS_SERE_SERV_EXT SET IS_DELETE = 1 WHERE ID = :{0}",
                    SqlBind.AddP(sqlParams, ext.ID)));
            }
        }
    }
}
