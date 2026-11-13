using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    public partial class HisEcdsDiseaseCaseManager : BusinessBase
    {
        /// <summary>
        /// Lay ca benh ECDS DAY DU (cha + 2 danh sach con) theo ma ho so dieu tri (TREATMENT_CODE).
        /// Ho tro ca 1 ho so (TREATMENT_CODE) lan nhieu ho so (TREATMENT_CODES - batch).
        /// Chong N+1: 3 truy van cho N ho so (cha, thuoc sot ret, lich su di chuyen).
        /// Ho so chua tung day len ECDS -> khong xuat hien trong ket qua (danh sach rong).
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisEcdsDiseaseCaseFullSDO>> GetFull(HisEcdsDiseaseCaseViewFilterQuery filter)
        {
            ApiResultObject<List<HisEcdsDiseaseCaseFullSDO>> result = null;
            try
            {
                List<HisEcdsDiseaseCaseFullSDO> resultData = new List<HisEcdsDiseaseCaseFullSDO>();

                bool valid = IsNotNull(param) && IsNotNull(filter);
                if (valid)
                {
                    //Gom danh sach ma ho so can lay (uu tien danh sach batch)
                    List<string> codes = new List<string>();
                    if (IsNotNullOrEmpty(filter.TREATMENT_CODES))
                    {
                        codes = filter.TREATMENT_CODES.Where(o => !string.IsNullOrWhiteSpace(o)).Distinct().ToList();
                    }
                    else if (!string.IsNullOrWhiteSpace(filter.TREATMENT_CODE))
                    {
                        codes.Add(filter.TREATMENT_CODE.Trim());
                    }

                    if (IsNotNullOrEmpty(codes))
                    {
                        //1) CHA: view da join HIS_TREATMENT nen loc thang theo TREATMENT_CODE
                        HisEcdsDiseaseCaseViewFilterQuery caseFilter = new HisEcdsDiseaseCaseViewFilterQuery();
                        caseFilter.TREATMENT_CODES = codes;
                        caseFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        List<V_HIS_ECDS_DISEASE_CASE> cases = new HisEcdsDiseaseCaseGet(param).GetView(caseFilter);


                        foreach (V_HIS_ECDS_DISEASE_CASE c in cases)
                        {
                            resultData.Add(new HisEcdsDiseaseCaseFullSDO
                            {
                                DiseaseCase = c,
                            });
                        }
                    }
                }

                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
