using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.SetStoreBordereauCode
{
    class HisTreatmentSetStoreBordereauCode : BusinessBase
    {
        internal HisTreatmentSetStoreBordereauCode()
            : base()
        {

        }

        internal HisTreatmentSetStoreBordereauCode(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(StoreBordereauCodeSDO data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyId(data.TreatmentId, ref raw);
                valid = valid && checker.IsLockHein(raw);
                if (!string.IsNullOrWhiteSpace(data.StoreBordereauCode))
                {
                    valid = valid && checker.VerifyRequireField1(data);
                    valid = valid && checker.IsStoreBordereauCodeUsed(data);
                }
                if (valid)
                {
                    raw.STORE_BORDEREAU_CODE = data.StoreBordereauCode;
                    raw.STORE_BORDEREAU_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    raw.STORE_BORDEREAU_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    raw.STORE_BORDEREAU_TIME = data.StoreBordereauTime;
                    string seedCode = "";
                    if (!string.IsNullOrWhiteSpace(data.StoreBordereauCode))
                    {
                        int lastSlashIndex = data.StoreBordereauCode.LastIndexOf('/') + 1;
                        seedCode = data.StoreBordereauCode.Substring(0, lastSlashIndex);
                    }
                    raw.STORE_BORDEREAU_SEED_CODE = !string.IsNullOrWhiteSpace(seedCode) && !string.Equals( data.StoreBordereauSeedCode, seedCode, StringComparison.OrdinalIgnoreCase) ? seedCode : data.StoreBordereauSeedCode;

                    if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET STORE_BORDEREAU_CODE = :param1, STORE_BORDEREAU_LOGINNAME = :param2, STORE_BORDEREAU_USERNAME = :param3, STORE_BORDEREAU_TIME = :param4, STORE_BORDEREAU_SEED_CODE = :param5 WHERE ID = :param6", raw.STORE_BORDEREAU_CODE, raw.STORE_BORDEREAU_LOGINNAME, raw.STORE_BORDEREAU_USERNAME, raw.STORE_BORDEREAU_TIME,raw.STORE_BORDEREAU_SEED_CODE, raw.ID))
                    {
                        throw new Exception("Update HisTreatment that bai");
                    }
                    resultData = raw;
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
    }
}
