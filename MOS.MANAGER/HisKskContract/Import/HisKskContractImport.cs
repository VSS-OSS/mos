using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.Import
{
    class HisKskContractImport : BusinessBase
    {
        private List<HisKskContractImportDetail> importDetails = new List<HisKskContractImportDetail>();
        private List<HisKskContractImportDetail> successImportDetails = new List<HisKskContractImportDetail>();
        private List<HisKskContractImportDetail> failedImportDetails = new List<HisKskContractImportDetail>();

        internal HisKskContractImport()
            : base()
        {

        }

        internal HisKskContractImport(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisKskContractSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<PrepareData> prepareData = new List<PrepareData>();
                WorkPlaceSDO workPlace = null;
                HisKskContractImportPrepare preparer = new HisKskContractImportPrepare(param);
                HisKskContractCheck commonChecker = new HisKskContractCheck(param);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && preparer.Prepare(data, workPlace, ref prepareData);
                if (valid)
                {
                    Mapper.CreateMap<CommonParam, CommonParam>();
                    foreach (PrepareData pd in prepareData)
                    {
                        string desc = null;
                        CommonParam commonParam = Mapper.Map<CommonParam>(param);
                        HisKskContractImportDetail importDetail = new HisKskContractImportDetail(commonParam);
                        this.importDetails.Add(importDetail);
                        
                        if (!importDetail.Run(pd, workPlace, data.Loginname, data.Username, ref desc))
                        {
                            importDetail.Rollback();
                            this.failedImportDetails.Add(importDetail);
                            LogSystem.Warn("Import benh nhan that bai: " + desc);
                        }
                        else
                        {
                            this.successImportDetails.Add(importDetail);
                        }
                    }
                    
                    if (IsNotNullOrEmpty(this.successImportDetails))
                    {
                        result = true;
                    }
                    else
                    {
                        param.HasException = true;
                    }
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            // 57616 - luon tra ve ket qua tong hop de nguoi dung doi chieu sau khi import,
            // ke ca khi import that bai.
            this.BuildSummary(data);

            return result;
        }

        /// <summary>
        /// 57616 - tong hop ket qua import phuc vu man hinh doi chieu (muc 3.3).
        /// </summary>
        private void BuildSummary(HisKskContractSDO data)
        {
            try
            {
                if (data == null) return;

                KskImportSummarySDO summary = new KskImportSummarySDO();
                if (IsNotNullOrEmpty(data.KskPatients))
                {
                    summary.TotalRow = data.KskPatients.Count;

                    foreach (HisKskPatientSDO sdo in data.KskPatients)
                    {
                        if (sdo == null) continue;

                        bool hasError = sdo.IsError || (sdo.Descriptions != null && sdo.Descriptions.Count > 0);
                        if (sdo.Warnings != null && sdo.Warnings.Count > 0)
                        {
                            summary.WarningRow++;
                        }

                        if (sdo.IsDuplicatedInFile)
                        {
                            summary.DuplicatedInFileRow++;
                            continue;
                        }

                        if (hasError)
                        {
                            summary.ErrorRow++;
                            continue;
                        }

                        if (sdo.MatchedPatientId.HasValue)
                        {
                            summary.MergedPatientRow++;
                            if (!String.IsNullOrWhiteSpace(sdo.MatchedPatientCode)
                                && !summary.MergedPatientCodes.Contains(sdo.MatchedPatientCode))
                            {
                                summary.MergedPatientCodes.Add(sdo.MatchedPatientCode);
                            }
                        }
                        else
                        {
                            summary.NewPatientRow++;
                        }
                    }
                }

                data.ImportSummary = summary;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void Rollback()
        {
            if (IsNotNullOrEmpty(this.importDetails))
            {
                foreach(HisKskContractImportDetail d in this.importDetails)
                {
                    d.Rollback();
                }
            }
        }
    }
}
