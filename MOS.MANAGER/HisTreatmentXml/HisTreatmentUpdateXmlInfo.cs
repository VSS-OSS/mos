using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatmentXml;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatmentXml
{
     public class HisTreatmentUpdateXmlInfo : BusinessBase
    {
        internal HisTreatmentUpdateXmlInfo(CommonParam param)
            : base(param)
        {
        }

        internal bool UpdateXmlInfo(List<UpdateXmlInfoSDO> data)
        {
            bool result = false;
            try
            {
                if (!IsNotNullOrEmpty(data))
                    return true;

                foreach (var item in data)
                {
                    if (!item.XmlType.HasValue)
                        continue;
                    HisTreatmentXmlFilterQuery filter = new HisTreatmentXmlFilterQuery();
                    filter.TREATMENT_ID = item.TreatmentId;
                    filter.XML_TYPE = item.XmlType;

                    HIS_TREATMENT_XML treatmentXml = new HisTreatmentXmlGet(param).Get(filter).FirstOrDefault();

                    if (treatmentXml != null)
                    {
                        // 2. UPDATE
                        treatmentXml.XML_RESULT = item.XmlResult;
                        treatmentXml.XML_DESC = item.Description;
                        treatmentXml.XML_CHECK_CODE = item.CheckCode;
                        treatmentXml.IS_EXPORTED_XML = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;

                        bool updateSuccess = new HisTreatmentXmlUpdate(param).Update(treatmentXml);
                        if (!updateSuccess)
                        {
                            param.HasException = true;
                            return false;
                        }
                    }
                    else
                    {                      
                        HIS_TREATMENT_XML newXml = new HIS_TREATMENT_XML();
                        newXml.TREATMENT_ID = item.TreatmentId;
                        newXml.XML_TYPE = item.XmlType;
                        newXml.XML_RESULT = item.XmlResult;
                        newXml.XML_DESC = item.Description;
                        newXml.XML_CHECK_CODE = item.CheckCode;
                        newXml.IS_EXPORTED_XML = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        bool createSuccess = new HisTreatmentXmlCreate(param).Create(newXml);
                        if (!createSuccess)
                        {
                            param.HasException = true;
                            return false;
                        }
                    }
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

    }
}
