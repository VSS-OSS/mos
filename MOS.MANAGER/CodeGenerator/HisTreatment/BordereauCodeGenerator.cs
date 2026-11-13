using Inventec.Core;
using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.EFMODEL.DataModels;
using MOS.UTILITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.SDO;
using MOS.MANAGER.HisTreatment.GetNextStoreBordereauCode;

namespace MOS.MANAGER.CodeGenerator.HisTreatment
{
    public class BordereauCodeGenerator
    {
        internal static bool SetEndCode(HIS_TREATMENT treatment, CommonParam param)
        {
            bool valid = false;
            try
            {
                if (treatment != null && treatment.STORE_BORDEREAU_TIME.HasValue)
                {
                    GetStoreBordereauCodeSDO sdo = new GetStoreBordereauCodeSDO();
                    sdo.TreatmentId = treatment.ID;
                    sdo.StoreBordereauTime = treatment.STORE_BORDEREAU_TIME;
                    StoreBordereauCodeResultSDO sdoResult = null;
                    bool GetNextStoreBordereauCodeCheck = new GetNextStoreBordereauCodeProcessor(param).Run(sdo, ref sdoResult);
                    if (GetNextStoreBordereauCodeCheck && sdoResult != null)
                    {
                        if (string.IsNullOrWhiteSpace(sdoResult.StoreBordereauCode))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_TuDongSinhSoRaVienThatBai);
                            return false;
                        }
                        treatment.STORE_BORDEREAU_CODE = sdoResult.StoreBordereauCode;
                        return true;
                    }
                }
                else
                {
                    LogSystem.Error("Loi khi tao ma luu tru bang ke. Khong co thong tin thoi gian khoa bao hiem va dien dieu tri");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        internal static string GetBordereauCode(string seedCode, long numOrder)
        {
            string result = null;
            try
            {
                if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_TREATMENT_TYPE)
                {
                    result = string.Format("{0}", numOrder);
                    if (numOrder.ToString().Length < 5)
                    {
                        result = string.Format("{0:00000}", numOrder);
                    }
                }
                else if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_LOGINNAME)
                {
                    result = seedCode + numOrder;
                }
                else if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_STORAGE_ACCOUNT_DATE)
                {
                    result = seedCode + numOrder;
                }
                
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        //Xu ly ket qua tra ve khi goi procedure
        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                if (parameters[0] != null && parameters[0].Value != null && parameters[0].Value != DBNull.Value)
                {
                    resultHolder = !Constant.DB_NULL_STR.Equals(parameters[0].Value.ToString()) ? parameters[0].Value.ToString() : null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
