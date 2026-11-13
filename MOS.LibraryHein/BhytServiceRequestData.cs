
using Inventec.Common.Logging;
using Newtonsoft.Json;
using System;
using MOS.LibraryHein.Common;

namespace MOS.LibraryHein.Bhyt
{
    public enum ServiceTypeEnum
    {
        MATERIAL,
        MEDICINE,
        OTHER
    }

    public class BhytServiceRequestData : RequestServiceData
    {
        public BhytPatientTypeData PatientTypeData { get; set; }
        public string HeinRatioTypeCode { get; set; }
        public bool IsHighService { get; set; }
        public ServiceTypeEnum ServiceType { get; set; }
        public bool IsStent { get; set; } //co phai stent hay khong
        public long? StentOrder { get; set; }
        public long InstructionTime { get; set; }
        public long RequestRoomId { get; set; }
        public long ExecuteRoomId { get; set; }
        public decimal? MaxTotalPackage { get; set; }
        public decimal VatRatio { get; set; } //ty le VAT cua vat tu, dung de cap stent #2/#3/#4 theo gia da VAT
        public long? Point { get; set; }
        public string FacilityClassCode { get; set; }
        public string FormerLevelCode { get; set; }

        public BhytServiceRequestData()
        {
        }

        public BhytServiceRequestData(long id, long? parentId, decimal price, decimal? limitPrice, decimal amount, string jsonPatientTypeData, string heinRatioTypeCode, bool isStent, long? stentOrder, decimal originalPrice, long instructionTime, bool isHighService, ServiceTypeEnum serviceType, long requestRoomId, long executeRoomId, decimal? maxTotalPackage)
            : this(id, parentId, price, limitPrice, amount, jsonPatientTypeData, heinRatioTypeCode, isStent, stentOrder, originalPrice, instructionTime, isHighService, serviceType, requestRoomId, executeRoomId, maxTotalPackage, 0m)
        {
        }

        public BhytServiceRequestData(long id, long? parentId, decimal price, decimal? limitPrice, decimal amount, string jsonPatientTypeData, string heinRatioTypeCode, bool isStent, long? stentOrder, decimal originalPrice, long instructionTime, bool isHighService, ServiceTypeEnum serviceType, long requestRoomId, long executeRoomId, decimal? maxTotalPackage, decimal vatRatio)
            : base(id, parentId, price, limitPrice, amount, jsonPatientTypeData, originalPrice)
        {
            try
            {
                this.IsHighService = isHighService;
                this.ServiceType = serviceType;
                this.RequestRoomId = requestRoomId;
                this.ExecuteRoomId = executeRoomId;
                this.PatientTypeData = JsonConvert.DeserializeObject<BhytPatientTypeData>(jsonPatientTypeData);
                this.HeinRatioTypeCode = heinRatioTypeCode;
                this.IsStent = isStent;
                this.StentOrder = stentOrder;
                this.InstructionTime = instructionTime;
                this.MaxTotalPackage = maxTotalPackage;
                this.VatRatio = vatRatio;
                if (PatientTypeData!=null)
                {
                    this.FacilityClassCode = PatientTypeData.FACILITY_CLASS;
                    this.FormerLevelCode = PatientTypeData.FORMER_LEVEL_CODE;
                    this.Point = PatientTypeData.CLASSIFY_POINT;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw ex;
            }
        }

        public BhytServiceRequestData(long id, long? parentId, decimal price, decimal? limitPrice, decimal amount, string jsonPatientTypeData, string heinRatioTypeCode, bool isStent, long? stentOrder, decimal originalPrice, long instructionTime, bool isHighService, ServiceTypeEnum serviceType, long requestRoomId, long executeRoomId, decimal? maxTotalPackage, decimal vatRatio, string facilityClassCode, long? point, string formerLevelCode)
            : base(id, parentId, price, limitPrice, amount, jsonPatientTypeData, originalPrice)
        {
            try
            {
                this.IsHighService = isHighService;
                this.ServiceType = serviceType;
                this.RequestRoomId = requestRoomId;
                this.ExecuteRoomId = executeRoomId;
                this.PatientTypeData = JsonConvert.DeserializeObject<BhytPatientTypeData>(jsonPatientTypeData);
                this.HeinRatioTypeCode = heinRatioTypeCode;
                this.IsStent = isStent;
                this.StentOrder = stentOrder;
                this.InstructionTime = instructionTime;
                this.MaxTotalPackage = maxTotalPackage;
                this.VatRatio = vatRatio;
                this.FacilityClassCode = facilityClassCode;
                this.FormerLevelCode = formerLevelCode;
                this.Point = point;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw ex;
            }
        }

        public BhytServiceRequestData(string jsonPatientTypeData, string heinRatioTypeCode)
            : base(jsonPatientTypeData)
        {
            try
            {
                this.PatientTypeData = JsonConvert.DeserializeObject<BhytPatientTypeData>(jsonPatientTypeData);
                this.HeinRatioTypeCode = heinRatioTypeCode;
                if (PatientTypeData != null)
                {
                    this.FacilityClassCode = PatientTypeData.FACILITY_CLASS;
                    this.FormerLevelCode = PatientTypeData.FORMER_LEVEL_CODE;
                    this.Point = PatientTypeData.CLASSIFY_POINT;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw ex;
            }
        }

        public BhytServiceRequestData(BhytPatientTypeData patientTypeData, string heinRatioTypeCode)
        {
            try
            {
                this.PatientTypeData = patientTypeData;
                this.HeinRatioTypeCode = heinRatioTypeCode;
                if (PatientTypeData != null)
                {
                    this.FacilityClassCode = PatientTypeData.FACILITY_CLASS;
                    this.FormerLevelCode = PatientTypeData.FORMER_LEVEL_CODE;
                    this.Point = PatientTypeData.CLASSIFY_POINT;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw ex;
            }
        }
    }
}
