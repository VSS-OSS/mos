using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.PACS.Fhir
{
    /// <summary>
    /// Noi dat ghi chu chi dinh (HIS_SERE_SERV_EXT.INSTRUCTION_NOTE) trong ban tin FHIR gui sang PACS.
    /// Ben HIS cau hinh bang MOS.PACS.INSTRUCTION_NOTE.OPTION.
    /// </summary>
    public enum FhirInstructionNoteOption
    {
        /// <summary>
        /// Khong cau hinh (ConfigUtil.GetIntConfig tra 0 khi thieu key) => giu nhu cu:
        /// gui rieng o phan tu serviceRequest.note
        /// </summary>
        NOTE_ELEMENT = 0,

        /// <summary>
        /// Ghep vao cuoi serviceRequest.reasonCode[0].text, dung dau phan cach " \n " nhu chan doan phu,
        /// va KHONG gui phan tu note nua. Dung cho PACS khong doc phan tu note.
        /// </summary>
        REASON_CODE_TEXT = 1
    }

    public class FhirProcessor
    {
        string Uri;
        string Loginname;
        string Password;
        List<HIS_EMPLOYEE> ListEmployee;
        List<V_HIS_SERVICE> ListService;
        List<HIS_MACHINE> ListMachine;
        FhirInstructionNoteOption InstructionNoteOption;

        public FhirProcessor(string uri, string loginname, string password, List<HIS_EMPLOYEE> employees, List<V_HIS_SERVICE> services)
            : this(uri, loginname, password, employees, services, null)
        {
        }

        public FhirProcessor(string uri, string loginname, string password, List<HIS_EMPLOYEE> employees, List<V_HIS_SERVICE> services, List<HIS_MACHINE> machines, FhirInstructionNoteOption instructionNoteOption = FhirInstructionNoteOption.NOTE_ELEMENT)
        {
            this.Uri = uri;
            this.Loginname = loginname;
            this.Password = password;
            this.ListEmployee = employees;
            this.ListService = services;
            this.ListMachine = machines;
            this.InstructionNoteOption = instructionNoteOption;
        }

        public bool SendNewOrder(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, HIS_SERE_SERV_EXT ext, ref string studyID)
        {
            try
            {
                Hl7.Fhir.Model.Bundle dataSend = FhirUtil.MakeFhirPACS(treatment, serviceReq, room, sereServ, ext, this.ListEmployee, this.ListService, this.ListMachine, false, null, this.InstructionNoteOption);
                if (dataSend != null)
                {
                    return FhirUtil.SendFhir(this.Uri, this.Loginname, this.Password, dataSend, ref studyID);
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Warn(string.Format("Loi tao du lieu FHIR SERE_SERV_ID: {0} ", sereServ.ID));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
                return false;
            }
            return false;
        }

        public bool SendResult(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM exeRoom, HIS_SERE_SERV_EXT ext, ref string studyID)
        {
            return SendResult(treatment, serviceReq, sereServ, exeRoom, ext, null, ref studyID);
        }

        /// <summary>
        /// Gui ket qua kem file PDF ket qua (dinh kem vao Media.content.data).
        /// </summary>
        public bool SendResult(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM exeRoom, HIS_SERE_SERV_EXT ext, byte[] pdfData, ref string studyID)
        {
            try
            {
                Hl7.Fhir.Model.Bundle dataSend = FhirUtil.MakeFhirPACS(treatment, serviceReq, exeRoom, sereServ, ext, this.ListEmployee, this.ListService, this.ListMachine, true, pdfData, this.InstructionNoteOption);
                if (dataSend != null && dataSend.Entry != null && dataSend.Entry.Count > 5)
                {
                    return FhirUtil.SendFhir(this.Uri, this.Loginname, this.Password, dataSend, ref studyID);
                }
                else if (dataSend == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn(string.Format("Loi tao du lieu FHIR SERE_SERV_ID: {0} ", sereServ.ID));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return false;
        }

        public bool SendDeleteFhir(string bundleId)
        {
            return FhirUtil.SendDeleteFhir(this.Uri, this.Loginname, this.Password, bundleId);
        }

        public PacsReceivedData GetResult(long accessNumber)
        {
            string rs = "";
            Hl7.Fhir.Model.Bundle dataResult = FhirUtil.GetResult(this.Uri, this.Loginname, this.Password, accessNumber, ref rs);
            //truyen danh sach nhan vien de resolve Practitioner.id (doi tac gui ID so) ve loginname cua HIS
            PacsReceivedData result = FhirUtil.ProcessData(dataResult, null, this.ListEmployee);
            if (result != null && !String.IsNullOrWhiteSpace(result.Description))
            {
                //có kết quả mới log dữ liệu
                Inventec.Common.Logging.LogSystem.Debug("___________Bundle result: " + rs);
                Inventec.Common.Logging.LogAction.Info("___________Bundle result: " + rs);
                PacsFhirLogger.Write(accessNumber + "", "___________Bundle result: " + rs);
            }
            return result;
        }

        public string SerializeOrderToJson(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, HIS_SERE_SERV_EXT ext)
        {
            try
            {
                Hl7.Fhir.Model.Bundle dataSend = FhirUtil.MakeFhirPACS(treatment, serviceReq, room, sereServ, ext, this.ListEmployee, this.ListService, this.ListMachine, false, null, this.InstructionNoteOption);
                if (dataSend != null)
                {
                    var serializer = new Hl7.Fhir.Serialization.FhirJsonSerializer();
                    return serializer.SerializeToString(dataSend);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        public string SerializeResultToJson(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, HIS_SERE_SERV_EXT ext)
        {
            return SerializeResultToJson(treatment, serviceReq, sereServ, room, ext, null);
        }

        /// <summary>
        /// Sinh JSON bundle ket qua kem file PDF ket qua (dinh kem vao Media.content.data).
        /// </summary>
        public string SerializeResultToJson(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, HIS_SERE_SERV_EXT ext, byte[] pdfData)
        {
            try
            {
                Hl7.Fhir.Model.Bundle dataSend = FhirUtil.MakeFhirPACS(treatment, serviceReq, room, sereServ, ext, this.ListEmployee, this.ListService, this.ListMachine, true, pdfData, this.InstructionNoteOption);
                if (dataSend != null && dataSend.Entry != null && dataSend.Entry.Count > 5)
                {
                    var serializer = new Hl7.Fhir.Serialization.FhirJsonSerializer();
                    return serializer.SerializeToString(dataSend);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        public PacsReceivedData ParseResult(string jsonData)
        {
            return ParseResultFromJson(jsonData, this.ListEmployee);
        }

        public static PacsReceivedData ParseResultFromJson(string jsonData, List<HIS_EMPLOYEE> employees = null)
        {
            try
            {
                var parser = new Hl7.Fhir.Serialization.FhirJsonParser();
                Hl7.Fhir.Model.Bundle bundle = parser.Parse<Hl7.Fhir.Model.Bundle>(jsonData);
                return FhirUtil.ProcessData(bundle, null, employees);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
