using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisServiceReq;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.Config;
using MOS.UTILITY;

namespace MOS.MANAGER.HisTreatment
{
    class IcdInfo
    {
        public long SERVICE_REQ_ID {get;set;}
        public string ICD_CODE { get; set; }
        public string ICD_NAME { get; set; }
        public string ICD_SUB_CODE { get; set; }
        public string ICD_TEXT { get; set; }

        public string TRADITIONAL_ICD_CODE { get; set; }
        public string TRADITIONAL_ICD_NAME { get; set; }
        public string TRADITIONAL_ICD_SUB_CODE { get; set; }
        public string TRADITIONAL_ICD_TEXT { get; set; }
    }

    partial class HisTreatmentUpdate : BusinessBase
    {
        /// <summary>
        /// Bo sung thong tin ICD vao treatment (nhung ko update DB)
        /// </summary>
        /// <param name="newServiceReq"></param>
        /// <param name="oldServiceReq"></param>
        /// <param name="treatment"></param>
        /// <returns></returns>
        internal static bool SetIcd(HIS_SERVICE_REQ newServiceReq, HIS_SERVICE_REQ oldServiceReq, HIS_TREATMENT treatment)
        {
            Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
            HIS_TREATMENT old = Mapper.Map<HIS_TREATMENT>(treatment);

            if (newServiceReq.IS_MAIN_EXAM == Constant.IS_TRUE)
            {
                treatment.ICD_NAME = newServiceReq.ICD_NAME;
                treatment.ICD_CODE = CommonUtil.ToUpper(newServiceReq.ICD_CODE);
                treatment.ICD_CAUSE_CODE = CommonUtil.ToUpper(newServiceReq.ICD_CAUSE_CODE);
                treatment.ICD_CAUSE_NAME = newServiceReq.ICD_CAUSE_NAME;

                treatment.TRADITIONAL_ICD_CODE = CommonUtil.ToUpper(newServiceReq.TRADITIONAL_ICD_CODE);
                treatment.TRADITIONAL_ICD_NAME = newServiceReq.TRADITIONAL_ICD_NAME;
            }
            
            treatment.ICD_CODE = !string.IsNullOrWhiteSpace(treatment.ICD_CODE) ? treatment.ICD_CODE.ToUpper().Replace(";", "") : null;
            treatment.ICD_NAME = !string.IsNullOrWhiteSpace(treatment.ICD_NAME) ? treatment.ICD_NAME.Replace(";", "") : null;

            treatment.TRADITIONAL_ICD_CODE = !string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_CODE) ? treatment.TRADITIONAL_ICD_CODE.ToUpper().Replace(";", "") : null;
            treatment.TRADITIONAL_ICD_NAME = !string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_NAME) ? treatment.TRADITIONAL_ICD_NAME.Replace(";", "") : null;

            //Xu ly de update lai benh phu
            List<IcdInfo> icds = HisTreatmentUpdate.GetAllIcd(newServiceReq.TREATMENT_ID, newServiceReq.ID);

            if (icds == null)
            {
                icds = new List<IcdInfo>();
            }

            IcdInfo icd = new IcdInfo();
            icd.ICD_CODE = newServiceReq.ICD_CODE;
            icd.ICD_NAME = newServiceReq.ICD_NAME;
            icd.ICD_TEXT = newServiceReq.ICD_TEXT;
            icd.ICD_SUB_CODE = newServiceReq.ICD_SUB_CODE;
            icd.ICD_TEXT = newServiceReq.ICD_TEXT;

            //Chan doan YHCT
            icd.TRADITIONAL_ICD_CODE = newServiceReq.TRADITIONAL_ICD_CODE;
            icd.TRADITIONAL_ICD_NAME = newServiceReq.TRADITIONAL_ICD_NAME;
            icd.TRADITIONAL_ICD_SUB_CODE = newServiceReq.TRADITIONAL_ICD_SUB_CODE;
            icd.TRADITIONAL_ICD_TEXT = newServiceReq.TRADITIONAL_ICD_TEXT;

            icds.Add(icd);

            List<string> allIcdSubCodes = new List<string>();
            List<string> allIcdTexts = new List<string>();

            List<string> allTraditionalIcdSubCodes = new List<string>();
            List<string> allTraditionalIcdTexts = new List<string>();

            if (icds != null && icds.Count > 0)
            {
                //Duyet toan bo ICD cua tat ca cac y lenh de bo sung vao treatment
                for (int i = 0; i < icds.Count; i++)
                {
                    string icdCode = !string.IsNullOrWhiteSpace(icds[i].ICD_CODE) ? icds[i].ICD_CODE.ToUpper().Replace(";", "") : null;
                    string icdName = !string.IsNullOrWhiteSpace(icds[i].ICD_NAME) ? icds[i].ICD_NAME.Replace(";", "") : null;
                    string[] icdSubCodes = !string.IsNullOrWhiteSpace(icds[i].ICD_SUB_CODE) ? icds[i].ICD_SUB_CODE.ToUpper().Replace(";;", ";").Split(';') : null;
                    string[] icdTexts = !string.IsNullOrWhiteSpace(icds[i].ICD_TEXT) ? icds[i].ICD_TEXT.Replace(";;", ";").Split(';') : null;

                    //Chan doan YHCT
                    string traditionalIcdCode = !string.IsNullOrWhiteSpace(icds[i].TRADITIONAL_ICD_CODE) ? icds[i].TRADITIONAL_ICD_CODE.ToUpper().Replace(";", "") : null;
                    string traditionalIcdName = !string.IsNullOrWhiteSpace(icds[i].TRADITIONAL_ICD_NAME) ? icds[i].TRADITIONAL_ICD_NAME.Replace(";", "") : null;
                    string[] traditionalIcdSubCodes = !string.IsNullOrWhiteSpace(icds[i].TRADITIONAL_ICD_SUB_CODE) ? icds[i].TRADITIONAL_ICD_SUB_CODE.ToUpper().Replace(";;", ";").Split(';') : null;
                    string[] traditionalIcdTexts = !string.IsNullOrWhiteSpace(icds[i].TRADITIONAL_ICD_TEXT) ? icds[i].TRADITIONAL_ICD_TEXT.Replace(";;", ";").Split(';') : null;

                    //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                    if (!string.IsNullOrWhiteSpace(icdCode) && treatment.ICD_CODE != icdCode 
                        && ((allIcdSubCodes == null) || !allIcdSubCodes.Contains(icdCode)))
                    {
                        allIcdSubCodes.Add(icdCode);
                    }
                        //chan doan YHCT
                    if (!string.IsNullOrWhiteSpace(traditionalIcdCode) && treatment.TRADITIONAL_ICD_CODE != traditionalIcdCode 
                        && (((allTraditionalIcdSubCodes == null)) ||!allTraditionalIcdSubCodes.Contains(traditionalIcdCode)))
                    {
                        allTraditionalIcdSubCodes.Add(traditionalIcdCode);
                    }

                    //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                    if (!string.IsNullOrWhiteSpace(icdName) && icdName != treatment.ICD_NAME && !allIcdTexts.Contains(icdName))
                    {
                        allIcdTexts.Add(icdName);
                    }
                    //chan doan YHCT
                    if (!string.IsNullOrWhiteSpace(traditionalIcdName) && traditionalIcdName != treatment.TRADITIONAL_ICD_NAME && !allTraditionalIcdTexts.Contains(traditionalIcdName))
                    {
                        allTraditionalIcdTexts.Add(traditionalIcdName);
                    }

                    if (icdSubCodes != null && icdSubCodes.Length > 0)
                    {
                        for (int j = 0; j < icdSubCodes.Length; j++)
                        {
                            //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                            if (!string.IsNullOrWhiteSpace(icdSubCodes[j]) && treatment.ICD_CODE != icdSubCodes[j] && !allIcdSubCodes.Contains(icdSubCodes[j]))
                            {
                                allIcdSubCodes.Add(icdSubCodes[j]);
                            }
                        }
                    }

                    if (icdTexts != null && icdTexts.Length > 0)
                    {
                        for (int j = 0; j < icdTexts.Length; j++)
                        {
                            //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                            if (!string.IsNullOrWhiteSpace(icdTexts[j]) && treatment.ICD_NAME != icdTexts[j] && !allIcdTexts.Contains(icdTexts[j]))
                            {
                                allIcdTexts.Add(icdTexts[j]);
                            }
                        }
                    }

                    //chan doan YHCT
                    if (traditionalIcdSubCodes != null && traditionalIcdSubCodes.Length > 0)
                    {
                        for (int j = 0; j < traditionalIcdSubCodes.Length; j++)
                        {
                            //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                            if (!string.IsNullOrWhiteSpace(traditionalIcdSubCodes[j]) && treatment.TRADITIONAL_ICD_CODE != traditionalIcdSubCodes[j] && !allTraditionalIcdSubCodes.Contains(traditionalIcdSubCodes[j]))
                            {
                                allTraditionalIcdSubCodes.Add(traditionalIcdSubCodes[j]);
                            }
                        }
                    }

                    if (traditionalIcdTexts != null && traditionalIcdTexts.Length > 0)
                    {
                        for (int j = 0; j < traditionalIcdTexts.Length; j++)
                        {
                            //Neu ko nam trong benh chinh hoac chua duoc add vao truoc do thi thuc hien add vao
                            if (!string.IsNullOrWhiteSpace(traditionalIcdTexts[j]) && treatment.TRADITIONAL_ICD_NAME != traditionalIcdTexts[j] && !allTraditionalIcdTexts.Contains(traditionalIcdTexts[j]))
                            {
                                allTraditionalIcdTexts.Add(traditionalIcdTexts[j]);
                            }
                        }
                    }
                }
            }

            if (allIcdSubCodes.Count > 0)
            {
                treatment.ICD_SUB_CODE = string.Join(";", allIcdSubCodes);
            }

            if (allIcdTexts.Count > 0)
            {
                treatment.ICD_TEXT = string.Join(";", allIcdTexts);
            }

            if (allTraditionalIcdSubCodes.Count > 0)
            {
                treatment.TRADITIONAL_ICD_SUB_CODE = string.Join(";", allTraditionalIcdSubCodes);
            }

            if (allTraditionalIcdTexts.Count > 0)
            {
                treatment.TRADITIONAL_ICD_TEXT = string.Join(";", allTraditionalIcdTexts);
            }

            return Inventec.Common.ObjectChecker.ValueChecker.IsPrimitiveDiff<HIS_TREATMENT>(old, treatment);
        }


        private static List<IcdInfo> GetAllIcd(long treatmentId, long currentServiceReqId)
        {
            string sql = "SELECT ICD_NAME, ICD_CODE, ICD_SUB_CODE, ICD_TEXT, TRADITIONAL_ICD_CODE, TRADITIONAL_ICD_NAME, TRADITIONAL_ICD_SUB_CODE, TRADITIONAL_ICD_TEXT FROM HIS_SERVICE_REQ REQ WHERE IS_DELETE = 0 AND REQ.TREATMENT_ID = :param1 AND REQ.ID <> :param2";
            List<IcdInfo> rs = DAOWorker.SqlDAO.GetSql<IcdInfo>(sql, treatmentId, currentServiceReqId);
            return rs;
        }

        public static bool AddIcd(HIS_TREATMENT raw, string icdSubCode, string icdText)
        {
            bool result = false;

            try
            {
                icdSubCode = HisIcdUtil.RemoveDuplicateIcd(icdSubCode);
                icdText = HisIcdUtil.RemoveDuplicateIcd(icdText);

                if (raw != null && (!string.IsNullOrWhiteSpace(icdSubCode) || !string.IsNullOrWhiteSpace(icdText)))
                {
                    HIS_ICD icd = HisIcdCFG.DATA.Where(o => o.ICD_CODE == raw.ICD_CODE).FirstOrDefault();
                    string icdCode = icd != null ? icd.ICD_CODE.ToLower() : null;
                    string icdName = raw.ICD_NAME != null ? raw.ICD_NAME.ToLower() : null;

                    if (!string.IsNullOrWhiteSpace(icdSubCode))
                    {
                        string[] icdSubCodes = icdSubCode.Split(';');
                        if (icdSubCodes != null && icdSubCodes.Length > 0)
                        {
                            foreach (string code in icdSubCodes)
                            {
                                if (!string.IsNullOrWhiteSpace(code))
                                {
                                    if (raw.ICD_SUB_CODE != null && raw.ICD_SUB_CODE.ToLower().Contains(code.ToLower()))
                                    {
                                        continue;
                                    }
                                    else if (icdCode != null && icdCode == code.ToLower())
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        raw.ICD_SUB_CODE = string.Format("{0};{1}", (raw.ICD_SUB_CODE == null ? "" : raw.ICD_SUB_CODE), code);
                                        result = true;
                                    }
                                }
                            }
                            raw.ICD_SUB_CODE = raw.ICD_SUB_CODE != null ? raw.ICD_SUB_CODE.Replace(";;", ";") : null;
                            raw.ICD_SUB_CODE = HisIcdUtil.RemoveDuplicateIcd(raw.ICD_SUB_CODE);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(icdText))
                    {
                        string[] icdTexts = icdText.Split(';');
                        if (icdTexts != null && icdTexts.Length > 0)
                        {
                            foreach (string text in icdTexts)
                            {
                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    if (raw.ICD_TEXT != null && raw.ICD_TEXT.ToLower().Contains(text.ToLower()))
                                    {
                                        continue;
                                    }
                                    else if (icdName != null && icdName.ToLower().Contains(text.ToLower()))
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        raw.ICD_TEXT = string.Format("{0};{1}", (raw.ICD_TEXT == null ? "" : raw.ICD_TEXT), text);
                                        result = true;
                                    }
                                }
                            }
                            raw.ICD_TEXT = raw.ICD_TEXT != null ? raw.ICD_TEXT.Replace(";;", ";") : null;
                            raw.ICD_TEXT = HisIcdUtil.RemoveDuplicateIcd(raw.ICD_TEXT);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        public static bool AddTraditionalIcd(HIS_TREATMENT raw, string tranditionalIcdSubCode, string tranditionalIcdText)
        {
            bool result = false;

            try
            {
                tranditionalIcdSubCode = HisIcdUtil.RemoveDuplicateIcd(tranditionalIcdSubCode);
                tranditionalIcdText = HisIcdUtil.RemoveDuplicateIcd(tranditionalIcdText);

                if (raw != null && (!string.IsNullOrWhiteSpace(tranditionalIcdSubCode) || !string.IsNullOrWhiteSpace(tranditionalIcdText)))
                {
                    HIS_ICD icd = HisIcdCFG.DATA.Where(o => o.ICD_CODE == raw.TRADITIONAL_ICD_CODE).FirstOrDefault();
                    string icdCode = icd != null ? icd.ICD_CODE.ToLower() : null;
                    string icdName = raw.ICD_NAME != null ? raw.ICD_NAME.ToLower() : null;

                    if (!string.IsNullOrWhiteSpace(tranditionalIcdSubCode))
                    {
                        string[] tranditionalIcdSubCodes = tranditionalIcdSubCode.Split(';');
                        if (tranditionalIcdSubCodes != null && tranditionalIcdSubCodes.Length > 0)
                        {
                            foreach (string code in tranditionalIcdSubCodes)
                            {
                                if (!string.IsNullOrWhiteSpace(code))
                                {
                                    if (raw.TRADITIONAL_ICD_SUB_CODE != null && raw.TRADITIONAL_ICD_SUB_CODE.ToLower().Contains(code.ToLower()))
                                    {
                                        continue;
                                    }
                                    else if (icdCode != null && icdCode == code.ToLower())
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        raw.TRADITIONAL_ICD_SUB_CODE = string.Format("{0};{1}", (raw.TRADITIONAL_ICD_SUB_CODE == null ? "" : raw.TRADITIONAL_ICD_SUB_CODE), code);
                                        result = true;
                                    }
                                }
                            }
                            raw.TRADITIONAL_ICD_SUB_CODE = raw.TRADITIONAL_ICD_SUB_CODE != null ? raw.TRADITIONAL_ICD_SUB_CODE.Replace(";;", ";") : null;
                            raw.TRADITIONAL_ICD_SUB_CODE = HisIcdUtil.RemoveDuplicateIcd(raw.TRADITIONAL_ICD_SUB_CODE);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(tranditionalIcdText))
                    {
                        string[] icdTexts = tranditionalIcdText.Split(';');
                        if (icdTexts != null && icdTexts.Length > 0)
                        {
                            foreach (string text in icdTexts)
                            {
                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    if (raw.TRADITIONAL_ICD_TEXT != null && raw.TRADITIONAL_ICD_TEXT.ToLower().Contains(text.ToLower()))
                                    {
                                        continue;
                                    }
                                    else if (icdName != null && icdName.ToLower().Contains(text.ToLower()))
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        raw.TRADITIONAL_ICD_TEXT = string.Format("{0};{1}", (raw.TRADITIONAL_ICD_TEXT == null ? "" : raw.TRADITIONAL_ICD_TEXT), text);
                                        result = true;
                                    }
                                }
                            }
                            raw.TRADITIONAL_ICD_TEXT = raw.TRADITIONAL_ICD_TEXT != null ? raw.TRADITIONAL_ICD_TEXT.Replace(";;", ";") : null;
                            raw.TRADITIONAL_ICD_TEXT = HisIcdUtil.RemoveDuplicateIcd(raw.TRADITIONAL_ICD_TEXT);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

    }
}
