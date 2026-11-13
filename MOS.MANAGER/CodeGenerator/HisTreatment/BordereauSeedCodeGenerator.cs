using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.CodeGenerator.HisTreatment
{
    public class BordereauSeedCodeGenerator
    {
        internal static string GetBordereauSeedCode(HIS_TREATMENT treatment, long? StoreBordereauTime = null)
        {
            string seedCode = null;
            try
            {
                if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_TREATMENT_TYPE)
                {
                    long dienDieuTri = 0;
                    string ngayKhoaBhyt = null;
                    if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                    {
                        dienDieuTri = 1;
                    }

                    if (treatment.HEIN_LOCK_TIME == null)
                    {
                        treatment.HEIN_LOCK_TIME = StoreBordereauTime;
                    }
                    if (treatment.HEIN_LOCK_TIME.HasValue)
                    {
                        ngayKhoaBhyt = treatment.HEIN_LOCK_TIME.ToString().Substring(0, 8);
                    }
                    else
                    {
                        ngayKhoaBhyt = DateTime.Now.ToString("yyyyMMdd");
                    }
                    if (!string.IsNullOrWhiteSpace(ngayKhoaBhyt))
                    {
                        seedCode = dienDieuTri + "_" + ngayKhoaBhyt + "_";
                    }
                }
                else if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_LOGINNAME)
                {
                    string namLuuTru = null;
                    string loginname = !String.IsNullOrWhiteSpace(Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName()) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : treatment.FEE_LOCK_LOGINNAME;
                    if (treatment.STORE_BORDEREAU_TIME == null)
                    {
                        treatment.STORE_BORDEREAU_TIME = StoreBordereauTime;
                    }
                    if (treatment.STORE_BORDEREAU_TIME.HasValue)
                    {
                        namLuuTru = treatment.STORE_BORDEREAU_TIME.ToString().Substring(0, 4);
                    }
                    else
                    {
                        namLuuTru = DateTime.Now.ToString("yyyy");
                    }
                    if (!string.IsNullOrWhiteSpace(namLuuTru) && !string.IsNullOrWhiteSpace(loginname))
                    {
                        seedCode = loginname + "/" + namLuuTru + "/";
                    }
                }
                else if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_STORAGE_ACCOUNT_DATE)
                {
                    string ngayLuuTru = null;
                    string loginname = !string.IsNullOrWhiteSpace(Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName()) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : treatment.FEE_LOCK_LOGINNAME;

                    if (treatment.STORE_BORDEREAU_TIME == null)
                    {
                        treatment.STORE_BORDEREAU_TIME = StoreBordereauTime;
                    }

                    if (treatment.STORE_BORDEREAU_TIME.HasValue)
                    {
                        var timeStr = treatment.STORE_BORDEREAU_TIME.Value.ToString();
                        ngayLuuTru = timeStr.Substring(6, 2) + timeStr.Substring(4, 2) + timeStr.Substring(0, 4); 
                    }
                    else
                    {
                        ngayLuuTru = DateTime.Now.ToString("ddMMyyyy");
                    }

                    if (!string.IsNullOrWhiteSpace(loginname) && !string.IsNullOrWhiteSpace(ngayLuuTru))
                    {
                        seedCode = loginname + "/" + ngayLuuTru + "/";
                    }
                }


            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                seedCode = null;
            }
            return seedCode;
        }
    }
}
