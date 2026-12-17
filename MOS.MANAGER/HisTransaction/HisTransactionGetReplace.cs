using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction
{
    partial class HisTransactionGetReplace : GetBase
    {
        internal HisTransactionGetReplace()
            : base()
        {

        }

        internal HisTransactionGetReplace(Inventec.Core.CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TRANSACTION> Get(HisTransactionReplaceFilter filter)
        {
            try
            {
                // Bind ca danh sach ma phieu (TDL_EXP_MEST_CODEs lay tu filter request -> truoc day noi chuoi '...' khong escape = SQL injection).
                // Thu tu AddP/AddIn phai trung thu tu xuat hien placeholder (DAO bind theo vi tri).
                Dictionary<string, object> ps = new Dictionary<string, object>();
                StringBuilder sqlBuilder = new StringBuilder();
                sqlBuilder.Append("SELECT ");
                sqlBuilder.Append("* ");
                sqlBuilder.Append("FROM HIS_TRANSACTION TRAN ");
                sqlBuilder.Append("WHERE 1=1 ");
                sqlBuilder.Append("AND TRAN.TRANSACTION_TYPE_ID = :" + SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT) + " ");
                sqlBuilder.Append("AND TRAN.SALE_TYPE_ID = :" + SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP) + " ");
                sqlBuilder.Append("AND TRAN.IS_CANCEL = 1 ");//hóa đơn bị hủy
                sqlBuilder.Append("AND TRAN.INVOICE_CODE IS NOT NULL ");//đã phát hành hóa đơn điện tử
                sqlBuilder.Append("AND TRAN.EINVOICE_CANCEL_TIME IS NULL ");// hóa đơn điện tử chưa bị hủy
                sqlBuilder.Append("AND NOT EXISTS ( SELECT 1 FROM HIS_TRANSACTION WHERE ORIGINAL_TRANSACTION_ID = TRAN.ID) ");
                sqlBuilder.Append(" AND " + SqlBind.AddIn(ps, "TRAN.TDL_EXP_MEST_CODE", filter.TDL_EXP_MEST_CODEs) + " ");

                return DAOWorker.SqlDAO.GetSql<HIS_TRANSACTION>(sqlBuilder.ToString(), ps);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
