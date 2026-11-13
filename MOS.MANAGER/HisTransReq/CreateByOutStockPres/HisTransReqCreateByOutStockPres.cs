using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Tao yeu cau thanh toan cho phan thuoc/vat tu mua ngoai cua mot don thuoc,
    /// lam co so cap ma QR in len don.
    ///
    /// Nghiep vu nay KHONG duoc phep chan viec luu don: moi truong hop khong du dieu kien
    /// deu tra ve null va ghi nhat ky, khong bao loi ra nguoi dung.
    /// </summary>
    class HisTransReqCreateByOutStockPres : BusinessBase
    {
        private HisTransReqCreate hisTransReqCreate;

        internal HisTransReqCreateByOutStockPres(CommonParam param)
            : base(param)
        {
            this.hisTransReqCreate = new HisTransReqCreate(param);
        }

        internal HIS_TRANS_REQ Run(OutStockPresTransReqSDO data)
        {
            HIS_TRANS_REQ result = null;
            try
            {
                if (data == null)
                {
                    return null;
                }

                HisTransReqCreateByOutStockPresCheck checker = new HisTransReqCreateByOutStockPresCheck(param);

                if (!checker.IsEnabled())
                {
                    return null;
                }

                if (!checker.IsAutoCreateSaleExpMestEnabled())
                {
                    return null;
                }

                if (!checker.IsValidDrugStore(data.DrugStoreId))
                {
                    return null;
                }

                HIS_SERVICE_REQ serviceReq = null;
                HIS_TREATMENT treatment = null;
                if (!checker.IsValidServiceReq(data, ref serviceReq, ref treatment))
                {
                    return null;
                }

                //Da co yeu cau con hieu luc thi dung lai, khong tao them
                HIS_TRANS_REQ existed = null;
                if (checker.HasActiveTransReq(serviceReq, ref existed))
                {
                    Inventec.Common.Logging.LogSystem.Info("Don da co yeu cau thanh toan con hieu luc. TRANS_REQ_CODE: " + existed.TRANS_REQ_CODE);
                    return existed;
                }

                if (!checker.HasLicense(data.ReqRoomId))
                {
                    return null;
                }

                decimal amount = 0;
                HIS_EXP_MEST saleExpMest = null;
                if (!checker.CalculateAmount(serviceReq.ID, ref saleExpMest, ref amount))
                {
                    return null;
                }

                HIS_TRANS_REQ transReq = this.MakeTransReq(data, serviceReq, treatment, amount);
                if (!this.hisTransReqCreate.Create(transReq))
                {
                    throw new Exception("Tao yeu cau thanh toan cho don thuoc mua ngoai that bai.");
                }

                this.ProcessServiceReq(serviceReq, transReq);

                //Dang ky ma QR voi ngan hang. Khong dang ky duoc thi huy luon yeu cau thanh toan:
                //ngan hang hoi hoa don truoc khi thu tien, khong dang ky thi no tu choi - ma QR in ra
                //nguoi benh quet vao se khong tra duoc, te hon la khong in ma nao.
                if (!new OutStockPresQrGenerator(param).Run(transReq, data.ReqRoomId))
                {
                    throw new Exception("Dang ky ma QR voi ngan hang that bai.");
                }

                this.WriteEventLog(treatment, serviceReq, transReq);

                result = transReq;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(OutStockPresTransReqSDO data, HIS_SERVICE_REQ serviceReq, HIS_TREATMENT treatment, decimal amount)
        {
            HIS_TRANS_REQ transReq = new HIS_TRANS_REQ();
            transReq.TREATMENT_ID = treatment.ID;
            transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
            transReq.TRANS_REQ_TYPE = HisTransReqUtil.TRANS_REQ_TYPE__BY_OUT_STOCK_PRES;
            transReq.REQUEST_ROOM_ID = data.ReqRoomId;
            transReq.AMOUNT = amount;
            transReq.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
            transReq.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
            transReq.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
            transReq.REQUEST_LOGINNAME = serviceReq.REQUEST_LOGINNAME;
            transReq.REQUEST_USERNAME = serviceReq.REQUEST_USERNAME;
            transReq.EXPIRED_TIME = this.GetExpiredTime();
            return transReq;
        }

        /// <summary>
        /// Thoi han ma QR, tinh bang ngay, lay theo cau hinh rieng cua tinh nang.
        ///
        /// MAC DINH KHONG DAT THOI HAN. Ly do: to don da in dang nam trong tay nguoi benh,
        /// no khong biet minh het han. Neu dat han ma lenh huy khong toi duoc ngan hang thi
        /// ngan hang van thu tien roi goi ve, luc do he thong tu choi -> nguoi benh mat tien
        /// ma don van treo. Ma chi mat hieu luc khi da thanh toan, hoac khi quay thu ngan
        /// thu tien mat va huy ma - deu la hanh dong co that.
        ///
        /// Vien nao van muon co han thi khai cau hinh; khi do nho bat them tien trinh nen
        /// huy ma qua han de lenh huy toi duoc ngan hang.
        /// </summary>
        private long? GetExpiredTime()
        {
            try
            {
                long days = HisServiceReqCFG.QR_PAYMENT_OUT_STOCK_PRES_EXPIRE_BY_DAY;
                if (days <= 0)
                {
                    return null;
                }
                return Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.AddDays(days));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Gan lien ket giua don thuoc va yeu cau thanh toan.
        /// </summary>
        private void ProcessServiceReq(HIS_SERVICE_REQ serviceReq, HIS_TRANS_REQ transReq)
        {
            string sql = "UPDATE HIS_SERVICE_REQ SET TRANS_REQ_ID = :param1 WHERE ID = :param2";
            if (!DAOWorker.SqlDAO.Execute(sql, transReq.ID, serviceReq.ID))
            {
                throw new Exception("Cap nhat lien ket yeu cau thanh toan cho don thuoc that bai.");
            }
        }

        private void WriteEventLog(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_TRANS_REQ transReq)
        {
            try
            {
                new EventLogGenerator(EventLog.Enum.HisTransReq_TaoYeuCauThanhToan,
                        transReq.TRANS_REQ_CODE,
                        "Don thuoc mua ngoai",
                        transReq.AMOUNT,
                        String.Format("SERVICE_REQ_CODE: {0}.", serviceReq.SERVICE_REQ_CODE))
                    .TreatmentCode(treatment.TREATMENT_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
