using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Cac api nghiep vu don dat hang (quy trinh cung ung)
    /// </summary>
    public partial class HisSupplyOrderManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<HisSupplyOrderBalanceSDO>> GetBalance(HisSupplyOrderBalanceFilter filter)
        {
            ApiResultObject<List<HisSupplyOrderBalanceSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                if (valid && filter.MediStockId <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.StockByWarehouse_ChuaChonKho);
                    valid = false;
                }
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, filter.MediStockId);
                List<HisSupplyOrderBalanceSDO> resultData = null;
                if (valid)
                {
                    resultData = HisSupplyOrderUtil.GetBalance(filter.MediStockId, filter.MedicineTypeIds, filter.MaterialTypeIds).Values.ToList();
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<List<HisSupplyOrderResultSDO>> SaveDraft(HisSupplyOrderSaveDraftSDO data)
        {
            ApiResultObject<List<HisSupplyOrderResultSDO>> result = new ApiResultObject<List<HisSupplyOrderResultSDO>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HisSupplyOrderResultSDO> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderSaveDraft(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Co dong dat vuot ma chua xac nhan canh bao: Success = false, Data.OverWarnings la danh sach canh bao, khong luu
        /// </summary>
        [Logger]
        public ApiResultObject<HisSupplyOrderConfirmResultSDO> Confirm(HisSupplyOrderConfirmSDO data)
        {
            ApiResultObject<HisSupplyOrderConfirmResultSDO> result = new ApiResultObject<HisSupplyOrderConfirmResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderConfirmResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderConfirm(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisSupplyOrderResultSDO> Cancel(HisSupplyOrderCancelSDO data)
        {
            ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderCancel(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> DeleteDraft(HisSupplyOrderVersionSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisSupplyOrderDeleteDraft(param).Run(data);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisSupplyOrderResultSDO> SendMail(HisSupplyOrderSendMailSDO data)
        {
            ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderSendMail(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            finally
            {
                //[Logger] ghi toan bo tham so vao log khi ket qua khong thanh cong, gom ca tep dinh kem
                if (data != null)
                {
                    data.AttachmentBase64 = null;
                }
            }
            return result;
        }

        /// <summary>
        /// Toan bo mat hang cua kho kem ton, dinh muc, xuat, du tru, F/O/R/N, thau va NCC theo hop dong. Mot lan goi cho ca luoi
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisSupplyOrderItemOfStockSDO>> GetItemOfStock(HisSupplyOrderItemOfStockFilter filter)
        {
            ApiResultObject<List<HisSupplyOrderItemOfStockSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HisSupplyOrderItemOfStockSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisSupplyOrderItemOfStock(param).Run(filter);
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Thay doi don da dat. Co dong dat vuot ma chua xac nhan canh bao: Success = false, Data.OverWarnings la danh sach canh bao, khong luu
        /// </summary>
        [Logger]
        public ApiResultObject<HisSupplyOrderConfirmResultSDO> Change(HisSupplyOrderChangeSDO data)
        {
            ApiResultObject<HisSupplyOrderConfirmResultSDO> result = new ApiResultObject<HisSupplyOrderConfirmResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisSupplyOrderConfirmResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupplyOrderChange(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Hop thu gui di cua vien, chi de man gui thu hien thi. Khong tra may chu thu, cong hay mat khau ve may tram
        /// </summary>
        [Logger]
        public ApiResultObject<HisSupplyOrderMailSenderSDO> GetMailSender()
        {
            ApiResultObject<HisSupplyOrderMailSenderSDO> result = new ApiResultObject<HisSupplyOrderMailSenderSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__SEND_MAIL, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenGuiThu);
                HisSupplyOrderMailSenderSDO resultData = null;
                if (valid)
                {
                    resultData = new HisSupplyOrderMailSenderSDO();
                    resultData.IsConfigured = SupplyOrderMailConfig.IsConfigured;
                    resultData.SenderEmail = SupplyOrderMailConfig.IsConfigured ? SupplyOrderMailConfig.SmtpUserName : null;
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Nhat ky gui thu cua 1 don, moi nhat truoc
        /// </summary>
        [Logger]
        public ApiResultObject<List<HIS_SUPPLY_ORDER_MAIL>> GetMailLog(HisSupplyOrderMailLogFilter filter)
        {
            ApiResultObject<List<HIS_SUPPLY_ORDER_MAIL>> result = new ApiResultObject<List<HIS_SUPPLY_ORDER_MAIL>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SUPPLY_ORDER_MAIL> resultData = null;
                if (valid)
                {
                    HIS_SUPPLY_ORDER raw = new HisSupplyOrderGet().GetById(filter.OrderId);
                    if (raw == null)
            {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                        return this.PackResult(resultData, false);
            }
                    if (!HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.MEDI_STOCK_ID))
            {
                        return this.PackResult(resultData, false);
            }
                    resultData = DAOWorker.SqlDAO.GetSql<HIS_SUPPLY_ORDER_MAIL>(
                        "SELECT * FROM HIS_SUPPLY_ORDER_MAIL WHERE SUPPLY_ORDER_ID = :param1 ORDER BY SEND_TIME DESC, ID DESC", filter.OrderId);
                    if (resultData == null)
            {
                        //GetSql tra null la cau SQL loi
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupplyOrder_CapNhatThatBai);
                        Inventec.Common.Logging.LogSystem.Warn("Doc nhat ky gui thu don dat hang that bai. ID: " + filter.OrderId);
                        return this.PackResult(resultData, false);
            }
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
