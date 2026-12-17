using His.Bhyt.ExportXml.XML130;
using Inventec.Common.Logging;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MOS.MANAGER.HisTreatment.Update.Finish
{
    /// <summary>
    /// vCong 64225 (PT-57) - Tu dong xuat XML thong tuyen khi ket thuc dieu tri / luu tam (o "Xuat XML thong tuyen"
    /// tai man Ket thuc dieu tri, IsExpXml4210Collinear = true), theo chuan 3176 bang bo ket xuat XML 130
    /// (CreateXmlProcessor.RunCollinearXml - che do cua nut "Xuat XML TT" tai man Xuat XML 130).
    /// Thay cho AutoExportXml4210Collinear (mau 4210). Noi luu (FSS) va cac cot COLLINEAR_XML4210_* giu nguyen
    /// de man Xuat XML 4210 van tu tai file ve nhu cu.
    /// </summary>
    public class AutoExportXml130Collinear : BusinessBase
    {
        internal const string MSG_TAO_FILE_THAT_BAI = "Không tạo được file XML thông tuyến";

        //Sinh tung ho so mot: bo doc cau hinh cua thu vien (HisConfigs) la du lieu tinh dung chung
        private static readonly object CREATE_LOCK = new object();

        public void Run(long treatmentId, string treatmentCode, string patientCode, HIS_BRANCH branch, HIS_PATIENT_TYPE_ALTER pta)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(HisTreatmentCFG.XML4210_COLLINEAR_FOLDER_PATH)
                    || pta == null || pta.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                {
                    return;
                }

                string folderPath = string.Format("{0}\\{1}", HisTreatmentCFG.XML4210_COLLINEAR_FOLDER_PATH, branch != null ? branch.HEIN_MEDI_ORG_CODE : "");
                string messageError = "";
                string fileName = "";
                MemoryStream memoryStream = this.CreateXml(treatmentId, branch != null ? (long?)branch.ID : null, ref fileName, ref messageError);

                string sql = "UPDATE HIS_TREATMENT SET COLLINEAR_XML4210_URL = :{0}, COLLINEAR_XML4210_RESULT = :{1}, COLLINEAR_XML4210_DESC= :{2} WHERE ID = :{3}";
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "";
                if (memoryStream == null)
                {
                    LogSystem.Error("Tu dong xuat XML thong tuyen (3176) that bai. TreatmentCode: " + treatmentCode);
                    query = String.Format(sql, SqlBind.AddP(sqlParams, ""), SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.COLLINEAR_XML4210_RESULT__CREATE_FILE_FAIL), SqlBind.AddP(sqlParams, Truncate(messageError)), SqlBind.AddP(sqlParams, treatmentId));
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(fileName))
                    {
                        fileName = string.Format("{0}_{1}_{2}_TT.xml", DateTime.Now.ToString("dd.MM.yyyy_HH.mm.ss"), treatmentCode, patientCode);
                    }

                    FileUploadInfo fileUploadInfo = null;
                    try
                    {
                        memoryStream.Position = 0;
                        fileUploadInfo = FileUpload.UploadFile(Constant.APPLICATION_CODE, folderPath, memoryStream, fileName, true);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }

                    if (fileUploadInfo == null)
                    {
                        LogSystem.Error("Tai file XML thong tuyen (3176) len he thong FSS that bai. TreatmentCode: " + treatmentCode);
                        query = String.Format(sql, SqlBind.AddP(sqlParams, ""), SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.COLLINEAR_XML4210_RESULT__CREATE_FILE_FAIL), SqlBind.AddP(sqlParams, MOS.MANAGER.Base.MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTreatment_UploadXml4210ThatBai, param.LanguageCode)), SqlBind.AddP(sqlParams, treatmentId));
                    }
                    else
                    {
                        //khong dung HisTreatmentUpdate do Treatment co the co is_active = 0
                        query = String.Format(sql, SqlBind.AddP(sqlParams, fileUploadInfo.Url), SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.COLLINEAR_XML4210_RESULT__CREATE_FILE_SUCCESS), SqlBind.AddP(sqlParams, ""), SqlBind.AddP(sqlParams, treatmentId));
                        LogSystem.Info("Xuat XML thong tuyen (3176) ho so dieu tri: " + treatmentCode + " thanh cong. File: " + fileName);
                    }
                }

                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Error("Cap nhat COLLINEAR_XML4210 cho HIS_TREATMENT that bai. TreatmentCode: " + treatmentCode);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Sinh file XML thong tuyen chuan 3176 cua ho so (chua tai len FSS). Tra ve null khi khong sinh duoc,
        /// ly do (thong bao cua thu vien hoac ly do nap du lieu) ghi vao messageError.
        /// </summary>
        internal MemoryStream CreateXml(long treatmentId, long? branchId, ref string fileName, ref string messageError)
        {
            MemoryStream result = null;
            try
            {
                lock (CREATE_LOCK)
                {
                    List<HIS_CONFIG> activeConfigs = (Loader.CONFIGs ?? new List<HIS_CONFIG>())
                        .Where(o => o != null && o.IS_ACTIVE == Constant.IS_TRUE).ToList();
                    Dictionary<string, HIS_CONFIG> effectiveConfigs = Xml130CollinearInputBuilder.ResolveEffectiveConfigs(activeConfigs, branchId);

                    InputADO ado = new Xml130CollinearInputBuilder().Build(treatmentId, activeConfigs, effectiveConfigs, ref messageError);
                    if (ado == null)
                    {
                        return null;
                    }

                    Xml130DesktopConfigBridge.Apply(effectiveConfigs.Values.ToList());

                    CreateXmlProcessor processor = new CreateXmlProcessor(ado);
                    string error = "";
                    result = processor.RunCollinearXml(ref error);
                    if (result == null)
                    {
                        messageError = !String.IsNullOrWhiteSpace(error) ? error : MSG_TAO_FILE_THAT_BAI;
                        LogSystem.Warn("Xml130Collinear - Ho so " + treatmentId + " khong sinh duoc file: " + messageError);
                    }
                    else
                    {
                        fileName = processor.GetFileNameCollinear();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = MSG_TAO_FILE_THAT_BAI;
                result = null;
            }
            return result;
        }

        /// <summary>COLLINEAR_XML4210_DESC la VARCHAR2(500) - cat theo so byte UTF-8 (tieng Viet 2-3 byte/ky tu)</summary>
        private static string Truncate(string s)
        {
            const int MAX_BYTES = 500;
            if (String.IsNullOrEmpty(s))
            {
                return "";
            }
            if (System.Text.Encoding.UTF8.GetByteCount(s) <= MAX_BYTES)
            {
                return s;
            }
            int length = Math.Min(s.Length, MAX_BYTES);
            while (length > 0 && System.Text.Encoding.UTF8.GetByteCount(s.Substring(0, length)) > MAX_BYTES)
            {
                length--;
            }
            return s.Substring(0, length);
        }
    }

    /// <summary>
    /// Thu vien XML130.XML2 / XML4 doc mot so khoa cau hinh truc tiep qua HisConfigs.Get (HIS.Desktop.LocalStorage.HisConfig
    /// - thu vien may tram). Tren may chu bo doc nay rong, nen nap HIS_CONFIG dang hieu luc vao tu dien tinh noi bo
    /// HisConfigs.dic (khoa = KEY, gia tri = HIS_CONFIG; ConfigUtil.GetStrConfig chi doc tu dien nay, khong goi API)
    /// de cac khoa do nhan dung gia tri nhu tren may tram.
    /// </summary>
    internal static class Xml130DesktopConfigBridge
    {
        private const string HIS_CONFIGS_TYPE = "HIS.Desktop.LocalStorage.HisConfig.HisConfigs, HIS.Desktop.LocalStorage.HisConfig";

        internal static void Apply(List<HIS_CONFIG> activeConfigs)
        {
            try
            {
                Type type = Type.GetType(HIS_CONFIGS_TYPE, false);
                if (type == null)
                {
                    LogSystem.Warn("Xml130Collinear - Khong nap duoc HIS.Desktop.LocalStorage.HisConfig.dll trong bin MOS. Cac khoa cau hinh XML2/XML4 doc qua HisConfigs se rong.");
                    return;
                }
                FieldInfo field = type.GetField("dic", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                ConcurrentDictionary<string, object> dic = field != null ? field.GetValue(null) as ConcurrentDictionary<string, object> : null;
                if (dic == null)
                {
                    LogSystem.Warn("Xml130Collinear - Khong tim thay HisConfigs.dic trong HIS.Desktop.LocalStorage.HisConfig.dll.");
                    return;
                }

                HashSet<string> keys = new HashSet<string>();
                if (activeConfigs != null)
                {
                    foreach (HIS_CONFIG config in activeConfigs)
                    {
                        if (config == null || String.IsNullOrWhiteSpace(config.KEY))
                        {
                            continue;
                        }
                        dic[config.KEY] = config;
                        keys.Add(config.KEY);
                    }
                }
                //Khoa da bi xoa / khoa lai thi bo khoi tu dien
                foreach (string key in dic.Keys.ToList())
                {
                    if (!keys.Contains(key))
                    {
                        object removed;
                        dic.TryRemove(key, out removed);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
