using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Kiem tra dieu kien tao yeu cau thanh toan cho phan thuoc/vat tu mua ngoai cua don thuoc.
    /// Moi truong hop khong du dieu kien deu tra ve false ma KHONG bao loi,
    /// vi nghiep vu nay khong duoc phep chan viec luu don.
    /// </summary>
    class HisTransReqCreateByOutStockPresCheck : BusinessBase
    {
        internal HisTransReqCreateByOutStockPresCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Cau hinh cho phep sinh yeu cau thanh toan cho don thuoc mua ngoai.
        /// </summary>
        internal bool IsEnabled()
        {
            if (!HisServiceReqCFG.QR_PAYMENT_FOR_OUT_STOCK_PRES)
            {
                Inventec.Common.Logging.LogSystem.Info("Chua bat cau hinh sinh yeu cau thanh toan cho don thuoc mua ngoai. Bo qua.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cau hinh tu dong lap phieu xuat ban ngay khi ke don PHAI dang bat.
        ///
        /// Ma QR chi lam mot viec: thu tien cho phieu xuat ban da co san. No khong tu lap phieu,
        /// vi nghiep vu lap phieu doi nguoi dung dang mo dung kho xuat - dieu ma cua ngo ngan hang
        /// (AllowAnonymous, khong co phien dang nhap) khong bao gio thoa duoc.
        ///
        /// Cau hinh tat nghia la khong co phieu de thu tien -> khong sinh ma QR, don van luu binh thuong.
        /// </summary>
        internal bool IsAutoCreateSaleExpMestEnabled()
        {
            HisServiceReqCFG.AutoCreateSaleExpMestOption option = HisServiceReqCFG.AUTO_CREATE_SALE_EXP_MEST;
            if (option != HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_1
                && option != HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_2)
            {
                Inventec.Common.Logging.LogSystem.Info(
                    "Chua bat cau hinh tu dong lap phieu xuat ban khi ke don (MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST)."
                    + " Khong co phieu xuat ban de thu tien nen khong sinh ma QR cho don thuoc mua ngoai.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ban quyen thanh toan QR cua co so.
        /// </summary>
        internal bool HasLicense(long reqRoomId)
        {
            V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == reqRoomId);
            if (room == null)
            {
                Inventec.Common.Logging.LogSystem.Warn("Khong xac dinh duoc phong yeu cau. REQ_ROOM_ID: " + reqRoomId);
                return false;
            }

            HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == room.BRANCH_ID);
            if (branch == null)
            {
                Inventec.Common.Logging.LogSystem.Warn("Khong xac dinh duoc chi nhanh cua phong yeu cau. BRANCH_ID: " + room.BRANCH_ID);
                return false;
            }

            return new VerifyLicenseCheck(param).VerifyLicense(branch.HEIN_MEDI_ORG_CODE, VerifyLicenseCheck.AppCode.QR_PAYMENT);
        }

        /// <summary>
        /// Don thuoc con hieu luc.
        /// </summary>
        internal bool IsValidServiceReq(OutStockPresTransReqSDO data, ref HIS_SERVICE_REQ serviceReq, ref HIS_TREATMENT treatment)
        {
            serviceReq = new HisServiceReqGet().GetById(data.ServiceReqId);
            if (serviceReq == null || serviceReq.IS_DELETE == Constant.IS_TRUE)
            {
                Inventec.Common.Logging.LogSystem.Warn("Khong tim thay don thuoc. SERVICE_REQ_ID: " + data.ServiceReqId);
                return false;
            }

            treatment = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
            if (treatment == null)
            {
                Inventec.Common.Logging.LogSystem.Warn("Khong tim thay ho so dieu tri cua don thuoc. TREATMENT_ID: " + serviceReq.TREATMENT_ID);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Kho duoc chon phai la kho nha thuoc kinh doanh dang hoat dong.
        /// </summary>
        internal bool IsValidDrugStore(long drugStoreId)
        {
            V_HIS_MEDI_STOCK mediStock = HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == drugStoreId);
            if (mediStock == null
                || mediStock.IS_ACTIVE != Constant.IS_TRUE
                || mediStock.IS_DRUG_STORE != Constant.IS_TRUE
                || mediStock.IS_BUSINESS != Constant.IS_TRUE)
            {
                Inventec.Common.Logging.LogSystem.Warn("Kho khong phai nha thuoc kinh doanh dang hoat dong. MEDI_STOCK_ID: " + drugStoreId);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Don da co yeu cau thanh toan con hieu luc hay chua.
        /// Con hieu luc = dang cho va chua qua han.
        /// </summary>
        internal bool HasActiveTransReq(HIS_SERVICE_REQ serviceReq, ref HIS_TRANS_REQ existed)
        {
            if (!serviceReq.TRANS_REQ_ID.HasValue)
            {
                return false;
            }

            HIS_TRANS_REQ transReq = new HisTransReqGet().GetById(serviceReq.TRANS_REQ_ID.Value);
            if (transReq == null || !HisTransReqUtil.IsOutStockPresTransReq(transReq))
            {
                return false;
            }

            if (transReq.TRANS_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST)
            {
                return false;
            }

            long now = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now) ?? 0;
            if (transReq.EXPIRED_TIME.HasValue && transReq.EXPIRED_TIME.Value <= now)
            {
                return false;
            }

            existed = transReq;
            return true;
        }

        /// <summary>
        /// So tien thu qua ma QR = tong tien cua chinh phieu xuat ban da lap san luc ke don.
        ///
        /// KHONG tinh lai tu don thuoc. Lay thang tu phieu de ba noi luon bang nhau:
        /// ma QR nguoi benh quet, bien lai ghi nhan, va phieu nha thuoc thuc xuat.
        ///
        /// Cong thuc lay y het noi lap bien lai ban hang:
        ///     thanh tien = so luong * don gia * (1 + thue GTGT) - chiet khau
        /// Voi phieu loai xuat ban, cac dong hang va don gia da duoc chot ngay luc lap phieu;
        /// buoc duyet chi cap nhat trang thai chu khong dung lai gia.
        /// </summary>
        internal bool CalculateAmount(long serviceReqId, ref HIS_EXP_MEST saleExpMest, ref decimal amount)
        {
            amount = 0;

            saleExpMest = this.GetSaleExpMest(serviceReqId);
            if (saleExpMest == null)
            {
                Inventec.Common.Logging.LogSystem.Info(
                    "Don chua co phieu xuat ban dang cho duyet nen khong sinh ma QR. SERVICE_REQ_ID: " + serviceReqId);
                return false;
            }

            string medicineSql = "SELECT * FROM HIS_EXP_MEST_MEDICINE WHERE EXP_MEST_ID = :param1 AND NVL(IS_DELETE, 0) = 0";
            List<HIS_EXP_MEST_MEDICINE> medicines = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST_MEDICINE>(medicineSql, saleExpMest.ID);
            if (IsNotNullOrEmpty(medicines))
            {
                amount += medicines.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0)) - (o.DISCOUNT ?? 0));
            }

            string materialSql = "SELECT * FROM HIS_EXP_MEST_MATERIAL WHERE EXP_MEST_ID = :param1 AND NVL(IS_DELETE, 0) = 0";
            List<HIS_EXP_MEST_MATERIAL> materials = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST_MATERIAL>(materialSql, saleExpMest.ID);
            if (IsNotNullOrEmpty(materials))
            {
                amount += materials.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0)) - (o.DISCOUNT ?? 0));
            }

            amount = HisTransReqUtil.RoundAmount(amount);

            if (amount <= 0)
            {
                Inventec.Common.Logging.LogSystem.Info(
                    "Phieu xuat ban khong phat sinh tien. EXP_MEST_ID: " + saleExpMest.ID);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Phieu xuat ban cua don, dang o trang thai yeu cau.
        /// Phieu da duyet hoac da xuat nghia la da co duong thu tien khac - khong sinh ma QR nua.
        /// </summary>
        private HIS_EXP_MEST GetSaleExpMest(long serviceReqId)
        {
            string sql = "SELECT * FROM HIS_EXP_MEST"
                + " WHERE PRESCRIPTION_ID = :param1"
                + " AND EXP_MEST_TYPE_ID = :param2"
                + " AND EXP_MEST_STT_ID = :param3"
                + " AND NVL(IS_DELETE, 0) = 0";

            List<HIS_EXP_MEST> raws = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST>(sql,
                serviceReqId,
                IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN,
                IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST);

            return IsNotNullOrEmpty(raws) ? raws.FirstOrDefault() : null;
        }
    }
}
