using Hl7.Fhir.Model;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.PACS.Fhir
{
    class FhirUtil
    {
        static string bundleCFG = ConfigurationManager.AppSettings["MOS.PACS.Fhir.Bundle"] ?? "/Bundle";
        //mac dinh bat: cat phan mo ta bi trung voi ket luan do doi tac gui lap
        static bool removeDuplicateConcludeCFG = (ConfigurationManager.AppSettings["MOS.PACS.Fhir.RemoveDuplicateConclude"] ?? "1") != "0";
        //nhan danh dau diem bat dau phan mo ta that su, phan dung truoc bi cat bo.
        //nhieu nhan cach nhau bang dau |. De trong hoac dat = 0 de tat.
        static string descriptionStartMarkerCFG = ConfigurationManager.AppSettings["MOS.PACS.Fhir.DescriptionStartMarker"] ?? "Mô tả hình ảnh";

        internal static PacsReceivedData ProcessData(Hl7.Fhir.Model.Bundle dataResult, string bundleId = null, List<HIS_EMPLOYEE> employees = null)
        {
            PacsReceivedData result = null;
            try
            {
                if (dataResult != null && dataResult.Entry != null && dataResult.Entry.Count > 0)
                {
                    //lay Bundle Collection
                    if (dataResult.Type == Bundle.BundleType.Searchset)
                    {
                        //trao doi voi doi tac ngay 22/07/2025 thi ket qua moi nhat tren dau
                        //sua lai thu tu doc ket qua
                        for (int i = 0; i <= dataResult.Entry.Count - 1; i++)
                        {
                            if (dataResult.Entry[i].Resource.ResourceType == ResourceType.Bundle)
                            {
                                var bundle = (Hl7.Fhir.Model.Bundle)dataResult.Entry[i].Resource;
                                if (bundle.Type == Bundle.BundleType.Collection)
                                {
                                    return ProcessData(bundle, dataResult.Id, employees);
                                }
                            }
                        }
                    }

                    long sereServId = Convert.ToInt64(dataResult.Identifier.Value);
                    if (sereServId <= 0)
                    {
                        Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataResult), dataResult));
                        Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataResult), dataResult));
                        PacsFhirLogger.Write(dataResult.Identifier.Value, Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataResult), dataResult));
                        throw new Exception("khong co thong tin Accession number/ sereServId");
                    }

                    string studyID = dataResult.Id ?? bundleId;
                    string captureUsername = "";
                    string resultUsername = "";
                    string resultLoginname = "";
                    DateTime beginTime = DateTime.Now;
                    DateTime endTime = DateTime.Now;
                    DateTime finishTime = DateTime.Now;
                    long? numberOfFilm = null;
                    string conclude = "";
                    string description = "";

                    bool hasResult = false;
                    byte[] data = null;
                    bool isCancel = false;
                    bool isUpdatePdf = false;
                    //danh dau tung moc thoi gian da doc duoc that su, thay cho cach so sanh voi DateTime.Now
                    bool hasEndTime = false;
                    bool hasFinishTime = false;
                    DateTime? issuedTime = null;
                    string resultCchn = null;

                    foreach (var component in dataResult.Entry)
                    {
                        if (component.Resource.ResourceType == Hl7.Fhir.Model.ResourceType.ImagingStudy)
                        {
                            try
                            {
                                Hl7.Fhir.Model.ImagingStudy imagingStudy = (Hl7.Fhir.Model.ImagingStudy)component.Resource;
                                if (imagingStudy != null && imagingStudy.Series != null && imagingStudy.Series.Count > 0)
                                {
                                    numberOfFilm = imagingStudy.Series.First().NumberOfInstances;
                                    if (imagingStudy.Series.First().Performer != null && imagingStudy.Series.First().Performer.Count > 0 && imagingStudy.Series.First().Performer.First().Actor != null)
                                    {
                                        captureUsername = imagingStudy.Series.First().Performer.First().Actor.Display;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                                Inventec.Common.Logging.LogAction.Error(ex);
                            }
                        }
                        else if (component.Resource.ResourceType == Hl7.Fhir.Model.ResourceType.DiagnosticReport)
                        {
                            try
                            {
                                Hl7.Fhir.Model.DiagnosticReport diagnosticReport = (Hl7.Fhir.Model.DiagnosticReport)component.Resource;
                                if (diagnosticReport != null)
                                {
                                    conclude = diagnosticReport.Conclusion;
                                    if (diagnosticReport.Performer != null && diagnosticReport.Performer.Count > 0)
                                    {
                                        ResourceReference reportPerformer = diagnosticReport.Performer.First();
                                        resultUsername = reportPerformer.Display;
                                        if (reportPerformer.Identifier != null && !String.IsNullOrWhiteSpace(reportPerformer.Identifier.Value))
                                        {
                                            resultCchn = reportPerformer.Identifier.Value;
                                        }
                                    }

                                    if (diagnosticReport.Result != null && diagnosticReport.Result.Count > 0)
                                    {
                                        description = diagnosticReport.Result.First().Display;
                                    }

                                    if (diagnosticReport.Effective != null)
                                    {
                                        if (diagnosticReport.Effective is Hl7.Fhir.Model.Period)
                                        {
                                            var ftime = (Hl7.Fhir.Model.Period)diagnosticReport.Effective;
                                            if (!String.IsNullOrWhiteSpace(ftime.Start))
                                            {
                                                beginTime = DateTime.Parse(ftime.Start);
                                            }

                                            if (!String.IsNullOrWhiteSpace(ftime.End))
                                            {
                                                endTime = DateTime.Parse(ftime.End);
                                                hasEndTime = true;
                                            }
                                        }
                                        else if (diagnosticReport.Effective is Hl7.Fhir.Model.FhirDateTime)
                                        {
                                            var ftime = (Hl7.Fhir.Model.FhirDateTime)diagnosticReport.Effective;
                                            finishTime = DateTime.Parse(ftime.Value);
                                            hasFinishTime = true;
                                        }
                                    }

                                    //issued phai doc ca khi da co effective.
                                    //truoc day no nam trong nhanh else nen doi tac gui effectivePeriod thi
                                    //finishTime khong bao gio duoc gan => bi ket lai o DateTime.Now
                                    if (diagnosticReport.Issued.HasValue)
                                    {
                                        issuedTime = diagnosticReport.Issued.Value.LocalDateTime;
                                    }

                                    if (diagnosticReport.Status == Hl7.Fhir.Model.DiagnosticReport.DiagnosticReportStatus.Cancelled)
                                    {
                                        isCancel = true;
                                    }
                                    else if (diagnosticReport.Status == Hl7.Fhir.Model.DiagnosticReport.DiagnosticReportStatus.Final
                                        || diagnosticReport.Status == Hl7.Fhir.Model.DiagnosticReport.DiagnosticReportStatus.Corrected
                                        || diagnosticReport.Status == Hl7.Fhir.Model.DiagnosticReport.DiagnosticReportStatus.Amended
                                        || diagnosticReport.Status == Hl7.Fhir.Model.DiagnosticReport.DiagnosticReportStatus.Appended)
                                    {
                                        isUpdatePdf = true;
                                    }

                                    if (!String.IsNullOrWhiteSpace(conclude) || !String.IsNullOrWhiteSpace(description) ||
                                        hasEndTime || hasFinishTime || issuedTime.HasValue)
                                    {
                                        hasResult = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                                Inventec.Common.Logging.LogAction.Error(ex);
                            }
                        }
                        else if (component.Resource.ResourceType == Hl7.Fhir.Model.ResourceType.Practitioner)
                        {
                            try
                            {
                                Hl7.Fhir.Model.Practitioner practitioner = (Hl7.Fhir.Model.Practitioner)component.Resource;
                                if (practitioner != null)
                                {
                                    string practitionerCchn = resultCchn;
                                    string practitionerKey = practitioner.Id;
                                    if (practitioner.Identifier != null && practitioner.Identifier.Count > 0)
                                    {
                                        Identifier cchnIdentifier = practitioner.Identifier.FirstOrDefault(o => o.System == "CCHN");
                                        if (cchnIdentifier == null)
                                        {
                                            cchnIdentifier = practitioner.Identifier.First();
                                        }
                                        if (!String.IsNullOrWhiteSpace(cchnIdentifier.Value))
                                        {
                                            practitionerCchn = cchnIdentifier.Value;
                                        }

                                        //loginname do chinh HIS gui kem, uu tien dung truoc khi phai tra cuu
                                        Identifier loginnameIdentifier = practitioner.Identifier.FirstOrDefault(o => o.System == "HIS_LOGINNAME");
                                        if (loginnameIdentifier != null && !String.IsNullOrWhiteSpace(loginnameIdentifier.Value))
                                        {
                                            practitionerKey = loginnameIdentifier.Value;
                                        }
                                    }

                                    //doi tac dat Practitioner.id la ID so cua nhan vien (vd 1828) chu khong phai loginname.
                                    //resolve nguoc ve loginname de HIS con map duoc, neu khong duoc thi giu nguyen gia tri goc.
                                    resultLoginname = ResolveEmployeeLoginname(employees, practitionerKey, practitionerCchn);

                                    HumanName name = null;
                                    if (practitioner.Name != null && practitioner.Name.Count > 0)
                                    {
                                        name = practitioner.Name.First();
                                    }

                                    if (name != null && !String.IsNullOrWhiteSpace(name.Text))
                                    {
                                        resultUsername = name.Text;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                                Inventec.Common.Logging.LogAction.Error(ex);
                            }
                        }
                        else if (component.Resource.ResourceType == Hl7.Fhir.Model.ResourceType.Media)
                        {
                            try
                            {
                                Hl7.Fhir.Model.Media media = (Hl7.Fhir.Model.Media)component.Resource;
                                if (media != null && media.Content != null && media.Content.Data != null)
                                {
                                    data = media.Content.Data;
                                }
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(ex);
                                Inventec.Common.Logging.LogAction.Error(ex);
                            }
                        }
                    }

                    //uu tien lay thoi diem tra ket qua: effectiveDateTime > effectivePeriod.end > issued > hien tai
                    if (!hasFinishTime && hasEndTime)
                    {
                        finishTime = endTime;
                        hasFinishTime = true;
                    }
                    if (!hasFinishTime && issuedTime.HasValue)
                    {
                        finishTime = issuedTime.Value;
                        hasFinishTime = true;
                    }

                    //doi tac co the ghep ca khoi thong tin hanh chinh vao dau mo ta => cat bo, giu tu nhan mo ta tro di
                    description = RemoveDescriptionHeader(description);

                    //doi tac co the copy nguyen phan mo ta sang conclusion => neu de nguyen se in lap 2 lan tren phieu
                    description = RemoveDuplicatedConclude(description, conclude);

                    if (hasResult)
                    {
                        result = new PacsReceivedData();
                        result.SereServId = sereServId;
                        result.BeginTime = beginTime < finishTime ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(beginTime) : Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(finishTime);
                        result.Conclude = conclude;
                        result.Description = description;
                        result.EndTime = endTime < finishTime ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(endTime) : Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(finishTime);
                        result.FinishTime = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(finishTime);
                        result.NumberOfFilm = numberOfFilm;
                        if (!String.IsNullOrWhiteSpace(resultUsername))
                        {
                            result.SubclinicalResultUsername = resultUsername.Split('|').Last();
                        }
                        else if (!String.IsNullOrWhiteSpace(captureUsername))
                        {
                            result.SubclinicalResultUsername = captureUsername.Split('|').Last();
                        }

                        result.SubclinicalResultLoginname = resultLoginname;

                        result.studyID = studyID;
                        result.IsCancel = isCancel;
                        result.PdfData = data;
                        result.IsUpdatePdf = isUpdatePdf;
                    }
                    else
                    {
                        Inventec.Common.Logging.LogAction.Error("Khong co ket qua");
                        Inventec.Common.Logging.LogAction.Info("studyID:" + studyID);
                        Inventec.Common.Logging.LogAction.Info("captureUsername:" + captureUsername);
                        Inventec.Common.Logging.LogAction.Info("resultUsername:" + resultUsername);
                        Inventec.Common.Logging.LogAction.Info("resultLoginname:" + resultLoginname);
                        Inventec.Common.Logging.LogAction.Info("conclude:" + conclude);
                        Inventec.Common.Logging.LogAction.Info("description:" + description);
                        try
                        {
                            Inventec.Common.Logging.LogAction.Info("endTime:" + endTime.ToString("yyyyMMddHHmmss"));
                            Inventec.Common.Logging.LogAction.Info("finishTime:" + finishTime.ToString("yyyyMMddHHmmss"));
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        internal static Bundle MakeFhirPACS(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, V_HIS_ROOM exeRoom, HIS_SERE_SERV data, HIS_SERE_SERV_EXT ext, List<HIS_EMPLOYEE> employees, List<V_HIS_SERVICE> services, List<HIS_MACHINE> listMachine, bool isSendResult = false, byte[] pdfData = null, FhirInstructionNoteOption instructionNoteOption = FhirInstructionNoteOption.NOTE_ELEMENT)
        {
            Bundle result = null;
            try
            {
                result = new Bundle();
                result.Type = Bundle.BundleType.Collection;
                result.Entry = new List<Bundle.EntryComponent>();

                if (ext != null && !String.IsNullOrWhiteSpace(ext.JSON_PRINT_ID))
                {
                    result.Id = ext.JSON_PRINT_ID.Replace("studyID:", "");
                }

                result.Identifier = new Identifier("Accession-number", data.ID + "");

                #region patient
                Patient patient = new Patient();
                patient.Id = treatment.TDL_PATIENT_CODE;
                patient.Name = new List<HumanName>();
                if (isSendResult)
                {
                    //bundle ket qua: doi tac doc ho ten tu name.text (khong tach family/given)
                    string patientName = !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_NAME)
                        ? treatment.TDL_PATIENT_NAME
                        : JoinName(treatment.TDL_PATIENT_LAST_NAME, treatment.TDL_PATIENT_FIRST_NAME);
                    patient.Text = MakeGeneratedNarrative();
                    patient.Name.Add(new HumanName { Use = HumanName.NameUse.Official, Text = patientName });
                }
                else
                {
                    HumanName name = HumanName.ForFamily(treatment.TDL_PATIENT_LAST_NAME).WithGiven(treatment.TDL_PATIENT_FIRST_NAME);
                    name.Use = HumanName.NameUse.Official;
                    patient.Name.Add(name);
                }

                if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE)
                {
                    patient.Gender = AdministrativeGender.Female;
                }
                else if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE)
                {
                    patient.Gender = AdministrativeGender.Male;
                }
                else if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__UNKNOWN)
                {
                    patient.Gender = AdministrativeGender.Unknown;
                }
                else
                {
                    patient.Gender = AdministrativeGender.Other;
                }

                DateTime dob = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.TDL_PATIENT_DOB) ?? DateTime.MinValue;
                if (dob != DateTime.MinValue)
                {
                    patient.BirthDate = dob.ToString("yyyy-MM-dd");
                }

                patient.Identifier = new List<Identifier>();
                patient.Identifier.Add(new Identifier("MA_BN", treatment.TDL_PATIENT_CODE));

                if (!String.IsNullOrWhiteSpace(treatment.TDL_HEIN_CARD_NUMBER))
                {
                    patient.Identifier.Add(new Identifier("BHYT", treatment.TDL_HEIN_CARD_NUMBER));
                }

                Patient.ContactComponent contactComponent = new Patient.ContactComponent();
                if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_FATHER_NAME))
                {
                    contactComponent.Name = HumanName.ForFamily(treatment.TDL_PATIENT_FATHER_NAME);
                    contactComponent.Relationship = new List<CodeableConcept> { new CodeableConcept(".", "N", "Cha") };
                }
                else if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_MOTHER_NAME))
                {
                    contactComponent.Name = HumanName.ForFamily(treatment.TDL_PATIENT_MOTHER_NAME);
                    contactComponent.Relationship = new List<CodeableConcept> { new CodeableConcept(".", "N", "Mẹ") };
                }
                else if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_RELATIVE_NAME))
                {
                    contactComponent.Name = HumanName.ForFamily(treatment.TDL_PATIENT_RELATIVE_NAME);
                    contactComponent.Relationship = new List<CodeableConcept> { new CodeableConcept(".", "N", treatment.TDL_PATIENT_RELATIVE_TYPE) };
                }

                if (isSendResult)
                {
                    //bundle ket qua: khong sinh "contact":[{}] rong (vi pham rang buoc pat-1 cua R4)
                    if (contactComponent.Name != null)
                    {
                        //bundle mau chi co coding, khong co text mo ta quan he
                        if (contactComponent.Relationship != null)
                        {
                            foreach (CodeableConcept relationship in contactComponent.Relationship)
                            {
                                relationship.Text = null;
                            }
                        }

                        string contactPhone = FirstNotBlank(treatment.TDL_PATIENT_RELATIVE_MOBILE, treatment.TDL_PATIENT_RELATIVE_PHONE, treatment.TDL_PATIENT_PHONE);
                        if (!String.IsNullOrWhiteSpace(contactPhone))
                        {
                            contactComponent.Telecom = new List<ContactPoint> { new ContactPoint { System = ContactPoint.ContactPointSystem.Phone, Value = contactPhone } };
                        }

                        patient.Contact = new List<Patient.ContactComponent> { contactComponent };
                    }
                }
                else
                {
                    patient.Contact = new List<Patient.ContactComponent> { contactComponent };
                }

                List<string> address = new List<string>();
                if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_ADDRESS))
                {
                    address.Add(treatment.TDL_PATIENT_ADDRESS);
                }
                else if (!String.IsNullOrWhiteSpace(serviceReq.TDL_PATIENT_ADDRESS))
                {
                    address.Add(serviceReq.TDL_PATIENT_ADDRESS);
                }

                patient.Deceased = new FhirBoolean(false);

                if (isSendResult)
                {
                    //bundle ket qua: tach tinh/huyen/quoc gia thay vi don het vao text
                    Address homeAddress = new Address { Use = Address.AddressUse.Home };
                    if (address.Count > 0)
                    {
                        homeAddress.Line = address;
                    }
                    if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_DISTRICT_NAME))
                    {
                        homeAddress.District = treatment.TDL_PATIENT_DISTRICT_NAME;
                    }
                    if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_PROVINCE_NAME))
                    {
                        homeAddress.City = treatment.TDL_PATIENT_PROVINCE_NAME;
                    }
                    if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_NATIONAL_NAME))
                    {
                        homeAddress.Country = treatment.TDL_PATIENT_NATIONAL_NAME;
                    }
                    patient.Address = new List<Address> { homeAddress };

                    string workPlace = !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_WORK_PLACE_NAME) ? treatment.TDL_PATIENT_WORK_PLACE_NAME : treatment.TDL_PATIENT_WORK_PLACE;
                    if (!String.IsNullOrWhiteSpace(workPlace))
                    {
                        patient.Address.Add(new Address { Use = Address.AddressUse.Work, Line = new List<string> { workPlace } });
                    }

                    if (!String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_PHONE))
                    {
                        patient.Telecom = new List<ContactPoint> { new ContactPoint { Value = treatment.TDL_PATIENT_PHONE, System = ContactPoint.ContactPointSystem.Phone, Use = ContactPoint.ContactPointUse.Mobile } };
                    }
                }
                else
                {
                    patient.Address = new List<Address> { new Address { Text = treatment.TDL_PATIENT_ADDRESS, Use = Address.AddressUse.Home, Line = address } };
                    patient.Telecom = new List<ContactPoint> { new ContactPoint { Value = treatment.TDL_PATIENT_PHONE, System = ContactPoint.ContactPointSystem.Phone, Use = ContactPoint.ContactPointUse.Mobile } };
                }

                result.Entry.Add(new Bundle.EntryComponent { Resource = patient, FullUrl = "Patient/" + patient.Id });
                #endregion

                #region encounter
                Encounter encounter = new Encounter();
                //bundle mau: id la ID so cua ho so, identifier moi la ma ho so (vd id 349450 / identifier 179362.0.349450)
                encounter.Id = isSendResult ? treatment.ID + "" : treatment.TREATMENT_CODE;
                encounter.Identifier = new List<Identifier> { new Identifier { Value = treatment.TREATMENT_CODE } };
                //EMER : cấp cứu
                //IMP  : nội trú (inpatient)   - chuẩn v3-ActCode
                //AMB  : ngoại trú/khám (ambulatory) - chuẩn v3-ActCode
                //luong gui chi dinh giu nguyen ma cu de khong anh huong doi tac dang chay
                if (serviceReq.IS_EMERGENCY == MOS.UTILITY.Constant.IS_TRUE)
                {
                    encounter.Class = new Coding("http://terminology.hl7.org/CodeSystem/v3-ActCode", "EMER", "Cấp cứu");
                }
                else if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                {
                    encounter.Class = new Coding("http://terminology.hl7.org/CodeSystem/v3-ActCode", isSendResult ? "IMP" : "AMB", "Nội trú");
                }
                else
                {
                    encounter.Class = new Coding("http://terminology.hl7.org/CodeSystem/v3-ActCode", isSendResult ? "AMB" : "IMP", "Khám/ngoại trú");
                }

                encounter.Location = new List<Encounter.LocationComponent> { new Encounter.LocationComponent { Location = new ResourceReference() { Reference = exeRoom.ROOM_NAME } } };

                DateTime beginTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.IN_TIME) ?? DateTime.Now;
                encounter.Period = new Period { Start = isSendResult ? ToFhirDateTime(beginTime) : beginTime.ToString(FhirDateTime.FMT_FULL) };
                encounter.Status = Encounter.EncounterStatus.InProgress;

                result.Entry.Add(new Bundle.EntryComponent { Resource = encounter, FullUrl = "Encounter/" + encounter.Id });
                #endregion

                #region serviceRequest
                ServiceRequest serviceRequest = new ServiceRequest();
                serviceRequest.Id = data.ID + "";
                serviceRequest.Status = RequestStatus.Active;
                serviceRequest.Intent = RequestIntent.Order;
                serviceRequest.Priority = RequestPriority.Routine;
                if (serviceReq.PRIORITY > 0 && serviceReq.IS_EMERGENCY == MOS.UTILITY.Constant.IS_TRUE)
                {
                    serviceRequest.Priority = RequestPriority.Stat;
                }
                else if (serviceReq.PRIORITY > 0)
                {
                    serviceRequest.Priority = RequestPriority.Asap;
                }
                else if (serviceReq.IS_EMERGENCY == MOS.UTILITY.Constant.IS_TRUE)
                {
                    serviceRequest.Priority = RequestPriority.Urgent;
                }

                serviceRequest.Code = new CodeableConcept { Coding = new List<Coding> { new Coding("local", data.TDL_SERVICE_CODE) }, Text = data.TDL_SERVICE_NAME };
                serviceRequest.Subject = new ResourceReference { Reference = "Patient/" + patient.Id };
                DateTime intructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.INTRUCTION_TIME) ?? DateTime.Now;
                serviceRequest.AuthoredOn = isSendResult ? ToFhirDateTime(intructionTime) : intructionTime.ToString(FhirDateTime.FMT_FULL);
                HIS_EMPLOYEE employee = employees != null && employees.Count > 0 ? employees.FirstOrDefault(o => o.LOGINNAME == serviceReq.REQUEST_LOGINNAME) : null;
                //bundle ket qua tro toi Practitioner bang ID so cua nhan vien giong dinh dang doi tac
                string requestPractitionerId = isSendResult && employee != null ? employee.ID + "" : serviceReq.REQUEST_LOGINNAME;
                serviceRequest.Requester = new ResourceReference { Reference = "Practitioner/" + requestPractitionerId, Display = serviceReq.REQUEST_USERNAME, Identifier = new Identifier { System = "CCHN", Value = employee != null ? employee.DIPLOMA : "" } };
                string reasonText = serviceReq.ICD_NAME;
                if (!String.IsNullOrWhiteSpace(serviceReq.ICD_TEXT))
                {
                    reasonText = serviceReq.ICD_NAME + " \n " + serviceReq.ICD_TEXT;
                }
                //ghi chu thuc hien (HIS_SERE_SERV_EXT.NOTE) ghep vao cuoi phan text cua reasonCode
                //giong cach da lam voi chan doan phu (ICD_TEXT)
                if (ext != null && !String.IsNullOrWhiteSpace(ext.NOTE))
                {
                    reasonText = (reasonText ?? "") + " \n Ghi chú: " + ext.NOTE;
                }
                //ghi chu chi dinh (HIS_SERE_SERV_EXT.INSTRUCTION_NOTE): tuy cau hinh
                //MOS.PACS.INSTRUCTION_NOTE.OPTION ma ghep vao cuoi reasonCode.text (PACS khong doc phan tu note)
                //hay van gui rieng o serviceRequest.note nhu cu. Dau phan cach " \n " giong chan doan phu.
                bool hasInstructionNote = ext != null && !String.IsNullOrWhiteSpace(ext.INSTRUCTION_NOTE);
                bool putNoteInReasonCode = instructionNoteOption == FhirInstructionNoteOption.REASON_CODE_TEXT;

                if (hasInstructionNote && putNoteInReasonCode)
                {
                    reasonText = (reasonText ?? "") + " \n ghi chú: " + ext.INSTRUCTION_NOTE;
                }
                serviceRequest.ReasonCode = new List<CodeableConcept> { new CodeableConcept { Coding = new List<Coding> { new Coding("http://hl7.org/fhir/sid/icd-10", serviceReq.ICD_CODE) }, Text = RemoveUnitSeparator(reasonText) } };
                //bundle ket qua theo mau chi co code/subject/authoredOn/requester/reasonCode.
                //requisition, note, occurrencePeriod chi gui kem o goi chi dinh.
                if (!isSendResult)
                {
                    serviceRequest.Requisition = new Identifier { Value = serviceReq.SERVICE_REQ_CODE };
                }

                //INSTRUCTION_NOTE null ma van tao Annotation se sinh note:[{}] - sai chuan R4 (Annotation.text bat buoc)
                if (!isSendResult && hasInstructionNote && !putNoteInReasonCode)
                {
                    serviceRequest.Note = new List<Annotation> { new Annotation { Text = new Markdown() { Value = ext.INSTRUCTION_NOTE } } };
                }

                //thoi gian bat dau/ket thuc thuc hien -> occurrencePeriod
                //fallback ve serviceReq.START_TIME/FINISH_TIME giong khoi diagnosticReport.Effective ben duoi
                if (!isSendResult && ext != null && (ext.BEGIN_TIME.HasValue || ext.END_TIME.HasValue))
                {
                    long beginExecuteTime = ext.BEGIN_TIME.HasValue ? ext.BEGIN_TIME.Value : (serviceReq.START_TIME ?? 0);
                    long endExecuteTime = ext.END_TIME.HasValue ? ext.END_TIME.Value : (serviceReq.FINISH_TIME ?? 0);

                    Period executePeriod = new Period();
                    if (beginExecuteTime > 0)
                    {
                        DateTime beginExecute = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(beginExecuteTime) ?? DateTime.Now;
                        executePeriod.Start = beginExecute.ToString(FhirDateTime.FMT_FULL);
                    }

                    if (endExecuteTime > 0)
                    {
                        DateTime endExecute = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(endExecuteTime) ?? DateTime.Now;
                        executePeriod.End = endExecute.ToString(FhirDateTime.FMT_FULL);
                    }

                    serviceRequest.Occurrence = executePeriod;
                }

                result.Entry.Add(new Bundle.EntryComponent { Resource = serviceRequest, FullUrl = "ServiceRequest/" + serviceRequest.Id });
                #endregion

                if (ext != null && isSendResult)
                {
                    V_HIS_SERVICE service = services != null && services.Count > 0 ? services.FirstOrDefault(o => o.ID == data.SERVICE_ID) : null;
                    string serviceName = !String.IsNullOrWhiteSpace(data.TDL_SERVICE_NAME) ? data.TDL_SERVICE_NAME : (service != null ? service.SERVICE_NAME : null);
                    string serviceCode = !String.IsNullOrWhiteSpace(data.TDL_SERVICE_CODE) ? data.TDL_SERVICE_CODE : (service != null ? service.SERVICE_CODE : null);

                    HIS_MACHINE machine = null;
                    if (listMachine != null && listMachine.Count > 0 && ext.MACHINE_ID.HasValue)
                    {
                        machine = listMachine.FirstOrDefault(o => o.ID == ext.MACHINE_ID);
                    }

                    //bac si doc ket qua: uu tien nguoi tra ket qua CLS, fallback nguoi thuc hien
                    string resultLoginname = !String.IsNullOrWhiteSpace(ext.SUBCLINICAL_RESULT_LOGINNAME) ? ext.SUBCLINICAL_RESULT_LOGINNAME : serviceReq.EXECUTE_LOGINNAME;
                    string resultUsername = !String.IsNullOrWhiteSpace(ext.SUBCLINICAL_RESULT_LOGINNAME) ? ext.SUBCLINICAL_RESULT_USERNAME : serviceReq.EXECUTE_USERNAME;
                    HIS_EMPLOYEE resultEmployee = employees != null && employees.Count > 0 && !String.IsNullOrWhiteSpace(resultLoginname)
                        ? employees.FirstOrDefault(o => o.LOGINNAME == resultLoginname)
                        : null;
                    //Practitioner.id theo dinh dang doi tac: ID so cua nhan vien
                    string resultPractitionerId = resultEmployee != null ? resultEmployee.ID + "" : resultLoginname;

                    #region imagingStudy
                    ImagingStudy imagingStudy = new ImagingStudy();
                    imagingStudy.Id = data.ID + "";
                    imagingStudy.Identifier = new List<Identifier> { new Identifier("HIS", data.ID + "") };
                    //ImagingStudy.status la bat buoc trong R4
                    imagingStudy.Status = ImagingStudy.ImagingStudyStatus.Available;
                    imagingStudy.Subject = new ResourceReference { Reference = "Patient/" + patient.Id };
                    imagingStudy.NumberOfSeries = 1;
                    imagingStudy.Series = new List<ImagingStudy.SeriesComponent>();

                    //bundle mau chi khai modality o cap series, khong lap lai o cap study
                    string modalityCode = ResolveModalityCode(service);

                    ImagingStudy.SeriesComponent series = new ImagingStudy.SeriesComponent();
                    //luon set modality o cap series (ban cu bo sot khi service co PACS_TYPE_CODE)
                    series.Modality = new Coding("http://dicom.nema.org/resources/ontology/DCM", modalityCode);
                    series.Description = serviceName;
                    series.NumberOfInstances = (int)(ext.NUMBER_OF_FILM ?? 1);
                    series.Performer = new List<ImagingStudy.PerformerComponent>();

                    //nguoi doc/thuc hien la primary performer (PPRF) giong bundle mau cua doi tac
                    if (!String.IsNullOrWhiteSpace(resultLoginname) || !String.IsNullOrWhiteSpace(resultUsername))
                    {
                        //bundle mau: actor chi co display la ten nguoi doc ket qua
                        ResourceReference seriesActor = new ResourceReference { Display = !String.IsNullOrWhiteSpace(resultUsername) ? resultUsername : resultLoginname };

                        series.Performer.Add(new ImagingStudy.PerformerComponent
                        {
                            Function = new CodeableConcept("http://terminology.hl7.org/CodeSystem/v3-ParticipationType", "PPRF"),
                            Actor = seriesActor
                        });
                    }

                    if (machine != null)
                    {
                        // 1. Tạo Device resource cho máy CLS
                        Device device = new Device();
                        device.Id = "device-1";
                        device.Identifier = new List<Identifier> { new Identifier { System = "http://his.hospital.vn/device-code", Value = machine.MACHINE_CODE } };// mã máy từ HIS
                        device.DeviceName = new List<Device.DeviceNameComponent> { new Device.DeviceNameComponent { Name = machine.MACHINE_NAME, Type = DeviceNameType.UserFriendlyName } }; // tên máy từ HIS

                        // 2. Nhúng Device vào contained của ImagingStudy
                        imagingStudy.Contained = new List<Resource> { device };

                        // 3. Performer trỏ đến contained Device
                        series.Performer.Add(new ImagingStudy.PerformerComponent
                            {
                                Function = new CodeableConcept
                                {
                                    Coding = new List<Coding>
                                    {
                                        new Coding
                                        {
                                            System = "http://terminology.hl7.org/CodeSystem/v3-ParticipationType",
                                            Code = "PRF",
                                            Display = "Performer"
                                        }
                                    }
                                },
                                Actor = new ResourceReference
                                {
                                    Reference = "#device-1",      // prefix = trỏ vào contained
                                    Display = machine.MACHINE_NAME // tên máy từ HIS
                                }
                            }
                        );
                    }

                    imagingStudy.Series.Add(series);

                    //bundle type=collection khong duoc dung entry.request -> dung fullUrl
                    result.Entry.Add(new Bundle.EntryComponent { Resource = imagingStudy, FullUrl = "ImagingStudy/" + imagingStudy.Id });
                    #endregion

                    #region Media
                    Media media = new Media();
                    media.Id = data.ID + "";
                    media.Status = EventStatus.Completed;
                    media.Subject = new ResourceReference { Reference = "Patient/" + patient.Id };
                    //bundle mau tro toi Encounter.id (ID so cua ho so), khong phai ma ho so
                    media.Encounter = new ResourceReference { Identifier = new Identifier { Value = treatment.ID + "" } };
                    media.DeviceName = machine != null && !String.IsNullOrWhiteSpace(machine.MACHINE_NAME) ? machine.MACHINE_NAME : ".";

                    //bundle mau chi co contentType + data, khong co title
                    Attachment attachment = new Attachment { ContentType = "application/pdf" };
                    if (pdfData != null && pdfData.Length > 0)
                    {
                        attachment.Data = pdfData;
                    }
                    media.Content = attachment;
                    #endregion

                    #region diagnosticReport
                    DiagnosticReport diagnosticReport = new DiagnosticReport();
                    diagnosticReport.Id = data.ID + "";
                    diagnosticReport.Text = MakeGeneratedNarrative();
                    diagnosticReport.Identifier = new List<Identifier> { new Identifier("HIS", data.ID + "") };
                    diagnosticReport.Status = DiagnosticReport.DiagnosticReportStatus.Final;
                    //DiagnosticReport.code la bat buoc (1..1) trong R4 - ban cu bo sot
                    diagnosticReport.Code = new CodeableConcept { Coding = new List<Coding> { new Coding("local", serviceCode, serviceName) } };
                    diagnosticReport.Subject = new ResourceReference { Reference = "Patient/" + patient.Id };

                    long finishTime = ext.END_TIME.HasValue ? ext.END_TIME.Value : (serviceReq.FINISH_TIME ?? 0);
                    DateTime ftime = finishTime > 0 ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(finishTime) ?? DateTime.Now : DateTime.Now;

                    long beginExtTime = ext.BEGIN_TIME.HasValue ? ext.BEGIN_TIME.Value : (serviceReq.START_TIME ?? 0);
                    DateTime btime = beginExtTime > 0 ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(beginExtTime) ?? DateTime.Now : DateTime.Now;

                    Hl7.Fhir.Model.Period executeTimeExt = new Period();
                    executeTimeExt.Start = ToFhirDateTime(btime);
                    executeTimeExt.End = ToFhirDateTime(ftime);

                    diagnosticReport.Effective = executeTimeExt;
                    //thoi diem phat hanh ket qua - ban cu khong gui
                    diagnosticReport.Issued = new DateTimeOffset(ftime);

                    diagnosticReport.Performer = new List<ResourceReference>();

                    ResourceReference diagnosticReportPerformer = new ResourceReference();
                    diagnosticReportPerformer.Display = resultUsername;
                    if (!String.IsNullOrWhiteSpace(resultPractitionerId))
                    {
                        diagnosticReportPerformer.Reference = "Practitioner/" + resultPractitionerId;
                    }
                    diagnosticReportPerformer.Identifier = new Identifier("CCHN", resultEmployee != null ? resultEmployee.DIPLOMA : "");

                    diagnosticReport.Performer.Add(diagnosticReportPerformer);
                    diagnosticReport.Conclusion = RemoveUnitSeparator(ext.CONCLUDE);
                    diagnosticReport.Result = new List<ResourceReference> { new ResourceReference { Display = RemoveUnitSeparator(ext.DESCRIPTION) } };
                    diagnosticReport.ImagingStudy = new List<ResourceReference> { new ResourceReference { Reference = "ImagingStudy/" + imagingStudy.Id } };
                    //khong set Comment = "" (chuoi rong khong hop le trong FHIR)
                    diagnosticReport.Media = new List<DiagnosticReport.MediaComponent> { new DiagnosticReport.MediaComponent { Link = new ResourceReference { Reference = "Media/" + media.Id } } };

                    result.Entry.Add(new Bundle.EntryComponent { Resource = diagnosticReport, FullUrl = "DiagnosticReport/" + diagnosticReport.Id });
                    #endregion

                    //thu tu entry bam theo bundle mau: ... ImagingStudy, DiagnosticReport, Media, Practitioner
                    result.Entry.Add(new Bundle.EntryComponent { Resource = media, FullUrl = "Media/" + media.Id });
                }
                else
                {
                    #region imagingStudy
                    ImagingStudy imagingStudy = new ImagingStudy();
                    imagingStudy.Id = data.ID + "";
                    imagingStudy.Status = ImagingStudy.ImagingStudyStatus.Unknown;
                    imagingStudy.Subject = new ResourceReference { Reference = "Patient/" + patient.Id };
                    imagingStudy.BasedOn = new List<ResourceReference> { new ResourceReference { Reference = "ServiceRequest/" + serviceRequest.Id } };
                    imagingStudy.Identifier = new List<Identifier> { new Identifier("Accession-number", data.ID + "") };

                    V_HIS_SERVICE service = services != null && services.Count > 0 ? services.FirstOrDefault(o => o.ID == data.SERVICE_ID) : null;
                    if (service != null)
                    {
                        if (!String.IsNullOrWhiteSpace(service.PACS_TYPE_CODE))
                        {
                            imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", service.PACS_TYPE_CODE) };
                        }
                        else if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA)
                        {
                            imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "US") };
                        }
                        else if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA)
                        {
                            if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__CT)
                            {
                                imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "CT") };
                            }
                            else if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__MRI)
                            {
                                imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "MRI") };
                            }
                            else if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__XQ)
                            {
                                imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "DX") };
                            }
                            else
                            {
                                imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "CR") };
                            }
                        }
                        else if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS)
                        {
                            imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "ES") };
                        }
                        else
                        {
                            imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "MG") };
                        }
                    }
                    else
                    {
                        imagingStudy.Modality = new List<Coding> { new Coding("http://dicom.nema.org/resources/ontology/DCM", "MG") };
                    }

                    HIS_MACHINE machine = null;
                    if (listMachine != null && listMachine.Count > 0 && ext != null && ext.MACHINE_ID.HasValue)
                    {
                        machine = listMachine.FirstOrDefault(o => o.ID == ext.MACHINE_ID);
                    }
                    if (machine != null)
                    {
                        // 1. Tạo Device resource cho máy CLS
                        Device device = new Device();
                        device.Id = "device-1";
                        device.Identifier = new List<Identifier> { new Identifier { System = "http://his.hospital.vn/device-code", Value = machine.MACHINE_CODE } };// mã máy từ HIS
                        device.DeviceName = new List<Device.DeviceNameComponent> { new Device.DeviceNameComponent { Name = machine.MACHINE_NAME, Type = DeviceNameType.UserFriendlyName } }; // tên máy từ HIS  

                        // 2. Nhúng Device vào contained của ImagingStudy
                        imagingStudy.Contained = new List<Resource> { device };

                        // 3. Tạo series với performer trỏ đến contained Device
                        var series = new ImagingStudy.SeriesComponent();
                        series.Uid = Guid.NewGuid().ToString();
                        series.Modality = new Coding
                        {
                            System = "http://dicom.nema.org/resources/ontology/DCM",
                            Code = imagingStudy.Modality.First().Code
                        };
                        series.Performer = new List<ImagingStudy.PerformerComponent>
                        {
                            new ImagingStudy.PerformerComponent
                            {
                                Function = new CodeableConcept
                                {
                                    Coding = new List<Coding>
                                    {
                                        new Coding
                                        {
                                            System = "http://terminology.hl7.org/CodeSystem/v3-ParticipationType",
                                            Code = "PRF",
                                            Display = "Performer"
                                        }
                                    }
                                },
                                Actor = new ResourceReference
                                {
                                    Reference = "#device-1",      // prefix = trỏ vào contained
                                    Display = machine.MACHINE_NAME // tên máy từ HIS
                                }
                            }
                        };

                        imagingStudy.Series = new List<ImagingStudy.SeriesComponent> { series };
                    }

                    result.Entry.Add(new Bundle.EntryComponent { Resource = imagingStudy, FullUrl = "ImagingStudy/" + imagingStudy.Id });
                    #endregion
                }

                #region Practitioner
                string practitionerLoginname = serviceReq.REQUEST_LOGINNAME;
                string practitionerUsername = serviceReq.REQUEST_USERNAME;
                HIS_EMPLOYEE practitionerEmployee = employee;

                if (ext != null && isSendResult)
                {
                    //bundle ket qua: Practitioner la bac si DOC KET QUA (khong phai bac si chi dinh)
                    string reportLoginname = !String.IsNullOrWhiteSpace(ext.SUBCLINICAL_RESULT_LOGINNAME) ? ext.SUBCLINICAL_RESULT_LOGINNAME : serviceReq.EXECUTE_LOGINNAME;
                    string reportUsername = !String.IsNullOrWhiteSpace(ext.SUBCLINICAL_RESULT_LOGINNAME) ? ext.SUBCLINICAL_RESULT_USERNAME : serviceReq.EXECUTE_USERNAME;
                    if (!String.IsNullOrWhiteSpace(reportLoginname))
                    {
                        practitionerLoginname = reportLoginname;
                        practitionerUsername = reportUsername;
                        practitionerEmployee = employees != null && employees.Count > 0 ? employees.FirstOrDefault(o => o.LOGINNAME == reportLoginname) : null;
                    }
                }

                Practitioner practitioner = new Practitioner();
                //doi tac dat Practitioner.id la ID so cua nhan vien => bundle ket qua gui di dung cung dinh dang.
                //loginname van duoc kem theo o identifier de doc nguoc lai khong mat thong tin.
                practitioner.Id = isSendResult && practitionerEmployee != null
                    ? practitionerEmployee.ID + ""
                    : practitionerLoginname;
                practitioner.Identifier = new List<Identifier> { new Identifier { System = "CCHN", Value = practitionerEmployee != null ? practitionerEmployee.DIPLOMA : "" } };
                if (isSendResult && !String.IsNullOrWhiteSpace(practitionerLoginname))
                {
                    practitioner.Identifier.Add(new Identifier("HIS_LOGINNAME", practitionerLoginname));
                }
                practitioner.Name = new List<HumanName> { new HumanName { Use = HumanName.NameUse.Official, Text = practitionerUsername } };
                result.Entry.Add(new Bundle.EntryComponent { Resource = practitioner, FullUrl = "Practitioner/" + practitioner.Id });
                #endregion
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        internal static bool SendDeleteFhir(string uri, string loginname, string password, string bundleId)
        {
            bool result = false;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(uri);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Authorization", "Basic " + CreateAuthenString(loginname, password));

                    string extension = uri.Substring(uri.IndexOf('/', uri.IndexOf("//") + 2));
                    string url = extension + bundleCFG + "/" + bundleId;
                    string rs = "";

                    Inventec.Common.Logging.LogSystem.Info("____DeleteAsync_____url : " + url);
                    HttpResponseMessage response = null;
                    response = client.DeleteAsync(url).Result;

                    try
                    {
                        if (response == null)
                        {
                            throw new Exception(string.Format("Loi khi goi API: {0}. Du lieu tra ve null", uri));
                        }
                        else if (!response.IsSuccessStatusCode)
                        {
                            int statusCode = response.StatusCode.GetHashCode();
                            throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", uri, statusCode));
                        }
                        else
                        {
                            rs = response.Content.ReadAsStringAsync().Result;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                        Inventec.Common.Logging.LogAction.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                        PacsFhirLogger.Write(bundleId, Inventec.Common.Logging.LogUtil.TraceData("rs", rs));
                    }

                    if (!String.IsNullOrWhiteSpace(rs))
                    {
                        Inventec.Common.Logging.LogSystem.Debug("_______rs: " + rs);
                        Inventec.Common.Logging.LogAction.Info("_______rs: " + rs);
                        PacsFhirLogger.Write(bundleId, "_______rs: " + rs);
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        internal static bool SendFhir(string uri, string loginname, string password, Bundle dataSend, ref string id)
        {
            bool result = false;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(uri);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Authorization", "Basic " + CreateAuthenString(loginname, password));

                    string extension = uri.Substring(uri.IndexOf('/', uri.IndexOf("//") + 2));
                    string url = extension + bundleCFG + "";
                    string rs = "";

                    var serial = new Hl7.Fhir.Serialization.FhirJsonSerializer();
                    string sendJsonData = serial.SerializeToString(dataSend);
                    Inventec.Common.Logging.LogSystem.Debug("_____sendJsonData : " + sendJsonData);
                    Inventec.Common.Logging.LogAction.Info("_____sendJsonData : " + sendJsonData);
                    PacsFhirLogger.Write(dataSend.Identifier.Value, sendJsonData);
                    HttpResponseMessage response = null;
                    if (!string.IsNullOrWhiteSpace(dataSend.Id))
                    {
                        Inventec.Common.Logging.LogSystem.Debug("_________PutAsync");
                        Inventec.Common.Logging.LogAction.Info("_________PutAsync");
                        PacsFhirLogger.Write(dataSend.Identifier.Value, "_________PutAsync");
                        response = client.PutAsync(url + "/" + dataSend.Id, new StringContent(sendJsonData, Encoding.UTF8, "application/json")).Result;
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Debug("_______PostAsync");
                        Inventec.Common.Logging.LogAction.Info("_______PostAsync");
                        PacsFhirLogger.Write(dataSend.Identifier.Value, "_________PutAsync");
                        response = client.PostAsync(url, new StringContent(sendJsonData, Encoding.UTF8, "application/json")).Result;
                    }

                    try
                    {
                        if (response == null)
                        {
                            throw new Exception(string.Format("Loi khi goi API: {0}. Du lieu tra ve null", uri));
                        }
                        else if (!response.IsSuccessStatusCode)
                        {
                            int statusCode = response.StatusCode.GetHashCode();
                            if (statusCode == 400 && string.IsNullOrWhiteSpace(dataSend.Id))
                            {
                                //put loi thi post lai data de tao
                                HttpResponseMessage postResponse = client.PostAsync(url, new StringContent(sendJsonData, Encoding.UTF8, "application/json")).Result;
                                if (postResponse == null || !postResponse.IsSuccessStatusCode)
                                {
                                    int postStatusCode = postResponse.StatusCode.GetHashCode();
                                    throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", uri, postStatusCode));
                                }
                                else
                                {
                                    rs = postResponse.Content.ReadAsStringAsync().Result;
                                }
                            }
                        }
                        else
                        {
                            rs = response.Content.ReadAsStringAsync().Result;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                        Inventec.Common.Logging.LogAction.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                        PacsFhirLogger.Write(dataSend.Identifier.Value, Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                    }

                    if (!String.IsNullOrWhiteSpace(rs))
                    {
                        var parser = new Hl7.Fhir.Serialization.FhirJsonParser();
                        Bundle dataResult = parser.Parse<Hl7.Fhir.Model.Bundle>(rs);
                        id = dataResult.Id;
                        result = true;
                    }

                    Inventec.Common.Logging.LogSystem.Debug("_______rs: " + rs);
                    Inventec.Common.Logging.LogAction.Info("_______rs: " + rs);
                    PacsFhirLogger.Write(dataSend.Identifier.Value, "_______rs: " + rs);
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        internal static Hl7.Fhir.Model.Bundle GetResult(string uri, string loginname, string password, long sereServId, ref string rs)
        {
            Hl7.Fhir.Model.Bundle result = null;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(uri);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Add("Accept", "application/json");
                    client.DefaultRequestHeaders.Add("Authorization", "Basic " + CreateAuthenString(loginname, password));

                    string extension = uri.Substring(uri.IndexOf('/', uri.IndexOf("//") + 2));

                    string url = extension + bundleCFG + "?identifier=" + sereServId;
                    Inventec.Common.Logging.LogAction.Info("___________Bundle url: " + url);
                    HttpResponseMessage response = client.GetAsync(url).Result;
                    try
                    {
                        if (response == null || !response.IsSuccessStatusCode)
                        {
                            int statusCode = response.StatusCode.GetHashCode();
                            throw new Exception(string.Format("Loi khi goi API: {0}. StatusCode: {1}", uri, statusCode));
                        }
                        else
                        {
                            rs = response.Content.ReadAsStringAsync().Result;
                            var parser = new Hl7.Fhir.Serialization.FhirJsonParser();
                            result = parser.Parse<Hl7.Fhir.Model.Bundle>(rs);
                            //Inventec.Common.Logging.LogSystem.Debug("___________Bundle result: " + rs);
                            //Inventec.Common.Logging.LogAction.Info("___________Bundle result: " + rs);
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                        Inventec.Common.Logging.LogAction.Error(Inventec.Common.Logging.LogUtil.TraceData("rs", rs), ex);
                    }
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        private static string CreateAuthenString(string loginname, string password)
        {
            if (string.IsNullOrWhiteSpace(loginname) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("loginname, password khong duoc de trong");
            }

            string authenString = string.Format("{0}:{1}", loginname, password);

            return Convert.ToBase64String(Encoding.Default.GetBytes(authenString));
        }

        private static string RemoveUnitSeparator(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return input.Replace("\u001f", "");
        }

        /// <summary>
        /// Resolve gia tri dinh danh doi tac gui ve (co the la loginname, ID so cua nhan vien, hoac CCHN)
        /// ve dung LOGINNAME cua HIS. Khong tim duoc thi tra lai gia tri goc de khong lam mat du lieu.
        /// </summary>
        private static string ResolveEmployeeLoginname(List<HIS_EMPLOYEE> employees, string idOrLoginname, string cchn)
        {
            try
            {
                if (employees == null || employees.Count == 0)
                {
                    return idOrLoginname;
                }

                HIS_EMPLOYEE employee = null;
                if (!String.IsNullOrWhiteSpace(idOrLoginname))
                {
                    string key = idOrLoginname.Trim();
                    employee = employees.FirstOrDefault(o => o.LOGINNAME == key);
                    if (employee == null)
                    {
                        long employeeId;
                        if (long.TryParse(key, out employeeId))
                        {
                            employee = employees.FirstOrDefault(o => o.ID == employeeId);
                        }
                    }
                }

                if (employee == null && !String.IsNullOrWhiteSpace(cchn))
                {
                    string key = cchn.Trim();
                    employee = employees.FirstOrDefault(o => !String.IsNullOrWhiteSpace(o.DIPLOMA) && o.DIPLOMA.Trim() == key);
                }

                if (employee != null && !String.IsNullOrWhiteSpace(employee.LOGINNAME))
                {
                    return employee.LOGINNAME;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return idOrLoginname;
        }

        /// <summary>
        /// Doi tac co the ghep ca khoi thong tin hanh chinh (ma BN, ho ten, dia chi, bac si chi dinh...)
        /// vao dau result[].display. HIS da co san nhung thong tin nay va tu in o dau phieu,
        /// nen phai cat bo phan dau, chi giu tu nhan mo ta tro di.
        /// Cau hinh danh sach nhan bang MOS.PACS.Fhir.DescriptionStartMarker, cach nhau bang dau |.
        /// </summary>
        private static string RemoveDescriptionHeader(string description)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(description)
                    || String.IsNullOrWhiteSpace(descriptionStartMarkerCFG)
                    || descriptionStartMarkerCFG.Trim() == "0")
                {
                    return description;
                }

                //lay nhan xuat hien som nhat, va chi cat khi no khong nam ngay dau chuoi
                int cutIndex = -1;
                foreach (string marker in descriptionStartMarkerCFG.Split('|'))
                {
                    if (String.IsNullOrWhiteSpace(marker))
                    {
                        continue;
                    }

                    int idx = description.IndexOf(marker.Trim(), StringComparison.CurrentCultureIgnoreCase);
                    if (idx > 0 && (cutIndex < 0 || idx < cutIndex))
                    {
                        cutIndex = idx;
                    }
                }

                if (cutIndex <= 0)
                {
                    return description;
                }

                Inventec.Common.Logging.LogSystem.Info(string.Format("Da cat {0} ky tu thong tin hanh chinh o dau phan mo ta.", cutIndex));
                return description.Substring(cutIndex).Trim();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return description;
        }

        /// <summary>
        /// Doi tac co the gui cung mot doan van ban o ca conclusion lan result[].display.
        /// Cat phan bi trung ra khoi mo ta de phieu ket qua khong in lai hai lan.
        /// Tat bang cau hinh MOS.PACS.Fhir.RemoveDuplicateConclude = 0.
        /// </summary>
        private static string RemoveDuplicatedConclude(string description, string conclude)
        {
            try
            {
                if (!removeDuplicateConcludeCFG)
                {
                    return description;
                }

                if (String.IsNullOrWhiteSpace(description) || String.IsNullOrWhiteSpace(conclude))
                {
                    return description;
                }

                string d = description.Trim();
                string c = conclude.Trim();

                int idx = d.IndexOf(c, StringComparison.CurrentCultureIgnoreCase);
                if (idx < 0)
                {
                    //khac nhau o xuong dong/khoang trang thi chi xu ly khi trung khop hoan toan
                    if (String.Equals(NormalizeSpace(d), NormalizeSpace(c), StringComparison.CurrentCultureIgnoreCase))
                    {
                        Inventec.Common.Logging.LogSystem.Info("Mo ta trung hoan toan voi ket luan, da bo phan mo ta bi lap.");
                        return "";
                    }
                    return description;
                }

                string rs = (d.Substring(0, idx) + d.Substring(idx + c.Length)).Trim();
                Inventec.Common.Logging.LogSystem.Info(string.Format("Da cat {0} ky tu bi lap giua ket luan va mo ta.", c.Length));
                return rs;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return description;
        }

        private static string NormalizeSpace(string input)
        {
            if (String.IsNullOrEmpty(input))
            {
                return input;
            }
            return System.Text.RegularExpressions.Regex.Replace(input, "\\s+", " ").Trim();
        }

        /// <summary>
        /// Ma modality theo chuan DICOM cua dich vu.
        /// </summary>
        private static string ResolveModalityCode(V_HIS_SERVICE service)
        {
            if (service == null)
            {
                return "MG";
            }

            if (!String.IsNullOrWhiteSpace(service.PACS_TYPE_CODE))
            {
                return service.PACS_TYPE_CODE;
            }

            if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA)
            {
                return "US";
            }

            if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA)
            {
                if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__CT)
                {
                    return "CT";
                }
                if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__MRI)
                {
                    //ma modality chuan DICOM la MR (khong phai MRI)
                    return "MR";
                }
                if (service.DIIM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_DIIM_TYPE.ID__XQ)
                {
                    return "DX";
                }
                return "CR";
            }

            if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS)
            {
                return "ES";
            }

            return "MG";
        }

        /// <summary>
        /// Dinh dang thoi gian kem mui gio (+07:00) dung nhu bundle mau.
        /// FhirDateTime.FMT_FULL voi DateTime.Kind = Unspecified khong sinh mui gio,
        /// doi tac se hieu nham la gio UTC va lech 7 tieng.
        /// </summary>
        private static string ToFhirDateTime(DateTime value)
        {
            return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Local)).ToString("yyyy-MM-dd'T'HH:mm:sszzz");
        }

        /// <summary>
        /// Bundle mau cua doi tac chi co text.status, khong kem div.
        /// </summary>
        private static Narrative MakeGeneratedNarrative()
        {
            return new Narrative { Status = Narrative.NarrativeStatus.Generated };
        }

        private static string JoinName(string family, string given)
        {
            return String.Join(" ", new[] { family, given }.Where(o => !String.IsNullOrWhiteSpace(o))).Trim();
        }

        private static string FirstNotBlank(params string[] values)
        {
            if (values == null)
            {
                return null;
            }
            return values.FirstOrDefault(o => !String.IsNullOrWhiteSpace(o));
        }

        private static bool CheckDataExt(HIS_SERE_SERV_EXT ext)
        {
            try
            {
                if (ext != null && !String.IsNullOrWhiteSpace(ext.CONCLUDE))
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return false;
        }
    }
}
