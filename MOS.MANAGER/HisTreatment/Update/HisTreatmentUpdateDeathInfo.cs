using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentUpdate : BusinessBase
    {

        internal bool UpdateDeathInfo(HIS_TREATMENT data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyId(data.ID, ref raw);
                if (valid)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    HIS_TREATMENT beforeUpdate = Mapper.Map<HIS_TREATMENT>(raw);
                    raw.DEATH_CAUSE_ID = data.DEATH_CAUSE_ID;
                    raw.DEATH_WITHIN_ID = data.DEATH_WITHIN_ID;
                    raw.DEATH_TIME = data.DEATH_TIME;
                    raw.IS_HAS_AUPOPSY = data.IS_HAS_AUPOPSY;
                    raw.MAIN_CAUSE = data.MAIN_CAUSE;
                    raw.SURGERY = data.SURGERY;
                    raw.DEATH_DOCUMENT_TYPE = data.DEATH_DOCUMENT_TYPE;
                    raw.DEATH_DOCUMENT_NUMBER = data.DEATH_DOCUMENT_NUMBER;
                    raw.DEATH_DOCUMENT_PLACE = data.DEATH_DOCUMENT_PLACE;
                    raw.DEATH_DOCUMENT_DATE = data.DEATH_DOCUMENT_DATE;
                    raw.DEATH_PLACE = data.DEATH_PLACE;
                    raw.TDL_PATIENT_RELATIVE_NAME = data.TDL_PATIENT_RELATIVE_NAME;
                    raw.DEATH_STATUS = data.DEATH_STATUS;
                    raw.DEATH_DOCUMENT_TYPE_CODE = data.DEATH_DOCUMENT_TYPE_CODE;
                    raw.DEATH_ISSUED_DATE = data.DEATH_ISSUED_DATE;
                    //Cac truong con lai thuoc nhom thong tin tu vong ma man hinh "Thong tin tu vong" (HIS.UC.Death) gui len
                    raw.DEATH_IDENTITY_NUMBER = data.DEATH_IDENTITY_NUMBER;
                    raw.DEATH_CERT_BOOK_ID = data.DEATH_CERT_BOOK_ID;
                    raw.DEATH_CERT_BOOK_FIRST_ID = data.DEATH_CERT_BOOK_FIRST_ID;
                    raw.DEATH_CERT_NUM_FIRST = data.DEATH_CERT_NUM_FIRST;
                    raw.DEATH_CERT_ISSUER_LOGINNAME = data.DEATH_CERT_ISSUER_LOGINNAME;
                    raw.DEATH_CERT_ISSUER_USERNAME = data.DEATH_CERT_ISSUER_USERNAME;
                    //Giay to tuy than: man tu vong chi sua DUNG 1 nhom theo thu tu CCCD -> CMND -> ho chieu (dua theo du lieu ho so),
                    //khong co nhom nao thi luu vao DEATH_DOCUMENT_* (da gan o tren). Chi nhan nhom do, khong ghi de cac nhom con lai.
                    if (!String.IsNullOrEmpty(raw.TDL_PATIENT_CCCD_NUMBER))
                    {
                        raw.TDL_PATIENT_CCCD_NUMBER = data.TDL_PATIENT_CCCD_NUMBER;
                        raw.TDL_PATIENT_CCCD_PLACE = data.TDL_PATIENT_CCCD_PLACE;
                        raw.TDL_PATIENT_CCCD_DATE = data.TDL_PATIENT_CCCD_DATE;
                    }
                    else if (!String.IsNullOrEmpty(raw.TDL_PATIENT_CMND_NUMBER))
                    {
                        raw.TDL_PATIENT_CMND_NUMBER = data.TDL_PATIENT_CMND_NUMBER;
                        raw.TDL_PATIENT_CMND_PLACE = data.TDL_PATIENT_CMND_PLACE;
                        raw.TDL_PATIENT_CMND_DATE = data.TDL_PATIENT_CMND_DATE;
                    }
                    else if (!String.IsNullOrEmpty(raw.TDL_PATIENT_PASSPORT_NUMBER))
                    {
                        raw.TDL_PATIENT_PASSPORT_NUMBER = data.TDL_PATIENT_PASSPORT_NUMBER;
                        raw.TDL_PATIENT_PASSPORT_PLACE = data.TDL_PATIENT_PASSPORT_PLACE;
                        raw.TDL_PATIENT_PASSPORT_DATE = data.TDL_PATIENT_PASSPORT_DATE;
                    }

                    if (checker.CheckDeathInfo(raw))
                    {
                        //Chi cap nhat ban ghi da gop nhom thong tin tu vong (raw), khong ghi de cac cot khac bang du lieu client gui len
                        if (!this.Update(raw, beforeUpdate))
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                            throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                        }
                        resultData = raw;
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
