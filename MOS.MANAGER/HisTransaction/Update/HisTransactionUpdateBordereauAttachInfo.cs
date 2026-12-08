using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Update
{
    /// <summary>
    /// Cap nhat trang thai dinh kem bang ke (bordereau) len VNPT cho mot hoac nhieu giao dich.
    /// Chi cap nhat cot BORDEREAU_ATTACH_STATUS, khong dung den cac truong hoa don dien tu hien co.
    /// Khong goi SOAP (SOAP dinh kem do Frontend goi).
    /// </summary>
    class HisTransactionUpdateBordereauAttachInfo : BusinessBase
    {
        internal HisTransactionUpdateBordereauAttachInfo()
            : base()
        {

        }

        internal HisTransactionUpdateBordereauAttachInfo(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTransactionBordereauAttachInfoSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_TRANSACTION> transactions = new List<HIS_TRANSACTION>();

                valid = valid && this.VerifyData(data, transactions);
                if (valid)
                {
                    string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                    //Chi cap nhat cot trang thai dinh kem; MODIFY_TIME do trigger DB tu ghi nhan
                    //Ids tu request: bind ca cau theo Dictionary (thu tu AddP/AddIn = thu tu placeholder)
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_TRANSACTION SET BORDEREAU_ATTACH_STATUS = :" + SqlBind.AddP(ps, data.BordereauAttachStatus) + ", MODIFIER = :" + SqlBind.AddP(ps, modifier) + " WHERE " + SqlBind.AddIn(ps, "ID", data.Ids);
                    if (!DAOWorker.SqlDAO.Execute(sql, ps))
                    {
                        throw new Exception("Cap nhat trang thai dinh kem bang ke cho bang HIS_TRANSACTION that bai");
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

        private bool VerifyData(HisTransactionBordereauAttachInfoSDO data, List<HIS_TRANSACTION> transactions)
        {
            try
            {
                //1. Ids khong rong
                if (data == null || !IsNotNullOrEmpty(data.Ids))
                {
                    param.Messages.Add("Danh sách giao dịch không được rỗng");
                    return false;
                }

                //2. BordereauAttachStatus phai bang 1
                if (data.BordereauAttachStatus != 1)
                {
                    param.Messages.Add("Trạng thái đính kèm không hợp lệ");
                    return false;
                }

                //3. Giao dich phai ton tai (chua bi xoa mem)
                List<long> ids = data.Ids.Distinct().ToList();
                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.IDs = ids;
                List<HIS_TRANSACTION> listData = new HisTransactionGet(param).Get(filter);
                if (listData == null || listData.Count != ids.Count)
                {
                    param.Messages.Add("Giao dịch không tồn tại");
                    return false;
                }
                transactions.AddRange(listData);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
