using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.CodeGenerator.HisMediRecord;
using MOS.MANAGER.HisPatientTypeAlter;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisTreatment.MediRecord
{
    public class StoreCodeGeneratorFactory : BusinessBase
    {
        internal StoreCodeGeneratorFactory()
            : base()
        {

        }

        internal StoreCodeGeneratorFactory(CommonParam param)
            : base(param)
        {

        }

        internal StoreCodeGeneratorFactory(CommonParam param, List<string> keepedStoreCodes)
            : base(param)
        {
            MediRecordStoreCodeGenerator.AddKeepedStoreCode(keepedStoreCodes);
        }

        public string GenerateStoreCode(long storeTime, long? dataStoreId, HIS_TREATMENT treatment, ref long? seedTime, ref List<string> storeCodes)
        {
            string result = null;
            if (!String.IsNullOrWhiteSpace(treatment.STORE_CODE))
            {
                result = treatment.STORE_CODE;
            }
            else
            {
                seedTime = storeTime;
                
                if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == (int)HisTreatmentCFG.StoreCodeSeedTimeOption.BY_OUT_TIME)
                {
                    if (!treatment.OUT_TIME.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoChuaKetThucDieuTri);
                        throw new Exception("StoreCode Generate by out_time but treatment is not finish");
                    }
                    seedTime = treatment.OUT_TIME.Value;
                }
                else if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == (int)HisTreatmentCFG.StoreCodeSeedTimeOption.BY_IN_TIME)
                {
                    if (!IsGreaterThanZero(treatment.IN_TIME))
                    {
                        throw new Exception("StoreCode Generate by in_time <= 0");
                    }
                    seedTime = treatment.IN_TIME;
                }

                if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION1)
                {
                    result = MediRecordStoreCodeGenerator.GetNextOption1(seedTime.Value);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION2)
                {
                    HIS_PATIENT_TYPE_ALTER lastPatientTypeAlter = new HisPatientTypeAlterGet().GetLastByTreatmentId(treatment.ID);

                    if (lastPatientTypeAlter != null)
                    {
                        HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.Where(o => o.ID == lastPatientTypeAlter.PATIENT_TYPE_ID).FirstOrDefault();
                        result = MediRecordStoreCodeGenerator.GetNextOption2(patientType.PATIENT_TYPE_CODE, seedTime.Value);
                    }
                    else
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinDienDoiTuong);
                        throw new Exception("Generate StoreCode by PatientTypeCode but not exits PatientTypeAlter");
                    }
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION3)
                {
                    if (!treatment.END_DEPARTMENT_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                        throw new Exception("Generate StoreCode by EndDepartmentId but EndDepartmentId is null");
                    }
                    HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == treatment.END_DEPARTMENT_ID.Value).FirstOrDefault();
                    if (endDepartment == null)
                    {
                        throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + treatment.END_DEPARTMENT_ID.Value);
                    }

                    result = MediRecordStoreCodeGenerator.GetNextOption3(endDepartment.DEPARTMENT_CODE, seedTime.Value);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION4)
                {
                    if (!dataStoreId.HasValue)
                    {
                        throw new Exception("Chua co thong tin tu luu tru (data_store_id)");
                    }
                    result = MediRecordStoreCodeGenerator.GetNextOption4(dataStoreId.Value, seedTime.Value);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION5)
                {
                    if (!dataStoreId.HasValue)
                    {
                        throw new Exception("Chua co thong tin tu luu tru (data_store_id)");
                    }
                    result = MediRecordStoreCodeGenerator.GetNextOption5(dataStoreId.Value, seedTime.Value);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION7)
                {
                    if (!dataStoreId.HasValue)
                    {
                        throw new Exception("Chua co thong tin tu luu tru (data_store_id)");
                    }
                    result = MediRecordStoreCodeGenerator.GetNextOption7(dataStoreId.Value, seedTime.Value);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION6
                    || HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION1)
                {
                    //ko xu ly j vi sinh theo trigger trong DB
                    return result;
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION8)
                {
                    if (!treatment.END_DEPARTMENT_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                        throw new Exception("Generate StoreCode by EndDepartmentId but EndDepartmentId is null");
                    }
                    HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == treatment.END_DEPARTMENT_ID.Value).FirstOrDefault();
                    if (endDepartment == null)
                    {
                        throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + treatment.END_DEPARTMENT_ID.Value);
                    }

                    result = MediRecordStoreCodeGenerator.GetNextOption8(endDepartment.DEPARTMENT_CODE, seedTime.Value, treatment.ID);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION9)
                {

                    HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == treatment.END_DEPARTMENT_ID.Value).FirstOrDefault();
                    if (endDepartment == null)
                    {
                        throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + treatment.END_DEPARTMENT_ID.Value);
                    }
                    string seedCode = endDepartment.DEPARTMENT_CODE;
                    DateTime? seedDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime.Value);
                    result = MOS.MANAGER.CodeGenerator.HisTreatment.StoreCodeGenerator.GetStoreCode(seedCode, seedDateTime.Value, HisTreatmentCFG.STORE_CODE_OPTION);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION10)
                {
                    if (!treatment.END_DEPARTMENT_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                        throw new Exception("Generate StoreCode by EndDepartmentId but EndDepartmentId is null");
                    }
                    HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == treatment.END_DEPARTMENT_ID.Value).FirstOrDefault();
                    if (endDepartment == null)
                    {
                        throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + treatment.END_DEPARTMENT_ID.Value);
                    }
                    HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatment.TDL_TREATMENT_TYPE_ID).FirstOrDefault();
                    if (treatmentType == null)
                    {
                        throw new Exception("Ko co thong tin treatmentType");
                    }
                    string seedCode;
                    if (treatment.IS_CAPD == MOS.UTILITY.Constant.IS_TRUE)
                    {
                        seedCode = string.Format("{0}/{1}/CAPD", endDepartment.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE);
                    }
                    else
                    {
                        seedCode = string.Format("{0}/{1}", endDepartment.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE);
                    }
                    DateTime seedDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime.Value).Value;
                    result = MOS.MANAGER.CodeGenerator.HisTreatment.StoreCodeGenerator.GetStoreCode(seedCode, seedDateTime, HisTreatmentCFG.STORE_CODE_OPTION);
                    storeCodes.Add(result);
                }
                else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION11)
                {
                    string optionDetail = HisTreatmentCFG.STORE_CODE_OPTION_DETAIL;
                    if (string.IsNullOrWhiteSpace(optionDetail) || !optionDetail.Contains("|"))
                    {
                        throw new Exception("Cấu hình STORE_CODE_OPTION_DETAIL không hợp lệ (phải có dạng: <Loại sinh số>|<Định dạng sinh số>)");
                    }
                    var optionParts = optionDetail.Split('|');
                    string soLoai = optionParts[0]; // <Loại sinh số> - BẮT BUỘC
                    string dinhDang = optionParts.Length > 1 ? optionParts[1] : string.Empty; // <Định dạng sinh số lưu trữ>

                    if (string.IsNullOrWhiteSpace(soLoai))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_LoaiSinhSo);
                        throw new Exception("Cấu hình STORE_CODE_OPTION_DETAIL thiếu <Loại sinh số>");
                    }
                    if (string.IsNullOrWhiteSpace(dinhDang))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DinhDangSinhSo);
                        throw new Exception("Cấu hình STORE_CODE_OPTION_DETAIL thiếu <Định dạng sinh số>");
                    }

                    string departmentCode = null;
                    string patientTypeCode = null;
                    string treatmentTypeCode = null;
                    string storeCodeCode = null;
                    long? dataStoreIdVal = dataStoreId;

                    if (dinhDang.Contains("<#DEPARTMENT_CODE;>"))
                    {
                        if (!treatment.END_DEPARTMENT_ID.HasValue)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                            throw new Exception("Generate StoreCode by EndDepartmentId but EndDepartmentId is null");
                        }
                        HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == treatment.END_DEPARTMENT_ID.Value);
                        if (endDepartment == null)
                        {
                            throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + treatment.END_DEPARTMENT_ID.Value);
                        }
                        departmentCode = endDepartment.DEPARTMENT_CODE;
                    }

                    if (dinhDang.Contains("<#PATIENT_TYPE_CODE;>"))
                    {
                        HIS_PATIENT_TYPE_ALTER lastPatientTypeAlter = new HisPatientTypeAlterGet().GetLastByTreatmentId(treatment.ID);
                        if (lastPatientTypeAlter != null)
                        {
                            HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == lastPatientTypeAlter.PATIENT_TYPE_ID);
                            if (patientType != null)
                            {
                                patientTypeCode = patientType.PATIENT_TYPE_CODE;
                            }
                        }
                    }


                    if (dinhDang.Contains("<#TREATMENT_TYPE_CODE;>"))
                    {
                        HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.FirstOrDefault(o => o.ID == treatment.TDL_TREATMENT_TYPE_ID);
                        if (treatmentType != null)
                        {
                            treatmentTypeCode = treatmentType.TREATMENT_TYPE_CODE;
                        }
                    }

                    if (dinhDang.Contains("<#STORE_CODE;>"))
                    {
                        if (dataStoreIdVal.HasValue)
                        {
                            var dataStore = HisDataStoreCFG.DATA.FirstOrDefault(o => o.ID == dataStoreIdVal.Value);
                            if (dataStore != null)
                            {
                                storeCodeCode = dataStore.DATA_STORE_CODE;
                            }
                        }
                    }

                    string seedFormat = dinhDang;
                    if (!string.IsNullOrEmpty(departmentCode))
                        seedFormat = seedFormat.Replace("<#DEPARTMENT_CODE;>", departmentCode);
                    if (!string.IsNullOrEmpty(patientTypeCode))
                        seedFormat = seedFormat.Replace("<#PATIENT_TYPE_CODE;>", patientTypeCode);
                    if (!string.IsNullOrEmpty(treatmentTypeCode))
                        seedFormat = seedFormat.Replace("<#TREATMENT_TYPE_CODE;>", treatmentTypeCode);
                    if (!string.IsNullOrEmpty(storeCodeCode))
                        seedFormat = seedFormat.Replace("<#STORE_CODE;>", storeCodeCode);

                    DateTime dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime.Value).Value;
                    seedFormat = seedFormat.Replace("<#STORE_MONTH;>", dt.Month.ToString("00"));
                    seedFormat = seedFormat.Replace("<#STORE_YEAR;>", dt.Year.ToString().Substring(dt.Year.ToString().Length - 2));

                    if (soLoai == "1")
                    {
                        result = GenerateContinuousStoreNumber(dinhDang,dataStoreId,patientTypeCode,seedTime.Value,treatment.ID,departmentCode,treatmentTypeCode);
                        storeCodes.Add(result);
                    }
                    else if (soLoai == "2")
                    {
                        if (string.IsNullOrWhiteSpace(dinhDang) || !dinhDang.Contains("<#NUM_ORDER;>"))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SeedCodePhaiChuaNumOder);
                            throw new ArgumentException("seedCode phải chứa <#NUM_ORDER;>");
                        }
                        string seedCode = seedFormat.Replace("<#NUM_ORDER;>", "0");
                        string storeCodeResult = MOS.MANAGER.CodeGenerator.HisTreatment.StoreCodeGenerator.GetStoreCode(seedCode, dt, 11);
                        if (!string.IsNullOrEmpty(storeCodeResult))
                        {
                            result = seedFormat.Replace("<#NUM_ORDER;>", storeCodeResult);
                        }
                        storeCodes.Add(result);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Sinh số lưu trữ liên tục, tái sử dụng số thứ tự bị bỏ trống nếu có
        /// </summary>
        /// <param name="seedCode">Định dạng sinh số, phải chứa <#NUM_ORDER;></param>
        /// <param name="dataStoreId">Mã kho lưu trữ</param>
        /// <param name="patientTypeCode">Mã đối tượng bệnh nhân</param>
        /// <param name="seedTime">Thời gian lưu trữ</param>
        /// <param name="treatmentId">ID hồ sơ</param>
        /// <param name="departmentCode">Mã khoa</param>
        /// <param name="treatmentTypeCode">Mã diện điều trị</param>
        /// <returns>StoreCode</returns>
        public string GenerateContinuousStoreNumber(string seedCode, long? dataStoreId, string patientTypeCode, long seedTime, long treatmentId, string departmentCode, string treatmentTypeCode)
        {
            if (string.IsNullOrWhiteSpace(seedCode) || !seedCode.Contains("<#NUM_ORDER;>"))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SeedCodePhaiChuaNumOder);
                throw new ArgumentException("seedCode phải chứa <#NUM_ORDER;>");
            }

            string beforeNumOrder = seedCode.Substring(0, seedCode.IndexOf("<#NUM_ORDER;>"));
            string afterNumOrder = seedCode.Substring(seedCode.IndexOf("<#NUM_ORDER;>") + "<#NUM_ORDER;>".Length);

            DateTime dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime).Value;
            string storeMonth = dt.Month.ToString("00");
            string storeYear = dt.Year.ToString().Substring(dt.Year.ToString().Length - 2);

            string storeCodeCode = null;
            if (dataStoreId.HasValue)
            {
                var dataStore = HisDataStoreCFG.DATA.FirstOrDefault(o => o.ID == dataStoreId.Value);
                if (dataStore != null)
                {
                    storeCodeCode = dataStore.DATA_STORE_CODE;
                }
            }

            // Thay thế các key trong seedCode để tạo mẫu so sánh
            string compareStart = beforeNumOrder
                .Replace("<#DEPARTMENT_CODE;>", departmentCode ?? "")
                .Replace("<#STORE_MONTH;>", storeMonth)
                .Replace("<#STORE_YEAR;>", storeYear)
                .Replace("<#STORE_CODE;>", storeCodeCode ?? string.Empty)
                .Replace("<#PATIENT_TYPE_CODE;>", patientTypeCode ?? "")
                .Replace("<#TREATMENT_TYPE_CODE;>", treatmentTypeCode ?? "");
            string compareEnd = afterNumOrder
                .Replace("<#DEPARTMENT_CODE;>", departmentCode ?? "")
                .Replace("<#STORE_MONTH;>", storeMonth)
                .Replace("<#STORE_YEAR;>", storeYear)
                .Replace("<#STORE_CODE;>", storeCodeCode ?? string.Empty)
                .Replace("<#PATIENT_TYPE_CODE;>", patientTypeCode ?? "")
                .Replace("<#TREATMENT_TYPE_CODE;>", treatmentTypeCode ?? "");

            List<int> usedNumbers = new List<int>();
            List<int> keepingNumbers = new List<int>();

            lock (_storeCodeLock)
            {
                // Bước 1: Lấy danh sách số lưu trữ đã dùng (B)
                var mediRecordFilter = new MOS.MANAGER.HisMediRecord.HisMediRecordFilterQuery();
                if (!string.IsNullOrEmpty(compareStart)) mediRecordFilter.STORE_CODE__START_WITH = compareStart;
                if (!string.IsNullOrEmpty(compareEnd)) mediRecordFilter.STORE_CODE__END_WITH = compareEnd;
                if (dataStoreId.HasValue && seedCode.Contains("<#STORE_CODE;>")) 
                    mediRecordFilter.DATA_STORE_ID = dataStoreId;
                
                // Chỉ filter VIR_SEED_CODE_YEAR nếu template KHÔNG có <#STORE_YEAR;> hoặc <#STORE_MONTH;>
                if (!seedCode.Contains("<#STORE_YEAR;>") && !seedCode.Contains("<#STORE_MONTH;>"))
                {
                    mediRecordFilter.VIR_SEED_CODE_YEAR__EQUAL = dt.Year;
                }
                
                var mediRecords = new MOS.MANAGER.HisMediRecord.HisMediRecordGet().Get(mediRecordFilter);
                if (mediRecords != null)
                {
                    foreach (var code in mediRecords.Select(x => x.STORE_CODE))
                    {
                        int num = ExtractNumOrder(code, compareStart, compareEnd);
                        if (num > 0) usedNumbers.Add(num);
                    }
                }
                usedNumbers = usedNumbers.Distinct().OrderBy(x => x).ToList();

                // Thêm số đã sinh trong bộ nhớ tạm (chưa commit vào DB)
                List<int> tempGeneratedNumbers = new List<int>();
                var tempCodes = _generatedStoreCodes.Where(c => (!string.IsNullOrEmpty(compareStart) ? c.StartsWith(compareStart) : true) && (!string.IsNullOrEmpty(compareEnd) ? c.EndsWith(compareEnd) : true)).ToList();
                
                foreach (var code in tempCodes)
                {
                    int num = ExtractNumOrder(code, compareStart, compareEnd);
                    if (num > 0) tempGeneratedNumbers.Add(num);
                }
                tempGeneratedNumbers = tempGeneratedNumbers.Distinct().ToList();
                
                // Bước 4: Nếu IS_KEEPING_STORE_CODE = 1, lấy danh sách số đang giữ chỗ (D)
                if (HisTreatmentCFG.IS_KEEPING_STORE_CODE)
                {
                    var treatmentFilter = new MOS.MANAGER.HisTreatment.HisTreatmentFilterQuery();
                    treatmentFilter.HAS_STORE_CODE = true;
                    treatmentFilter.ID__NOT_EQUAL = treatmentId;
                    
                    // Chỉ thêm filter START_WITH nếu có key trước NUM_ORDER
                    if (!string.IsNullOrEmpty(beforeNumOrder) && !string.IsNullOrEmpty(compareStart))
                    {
                        treatmentFilter.STORE_CODE__START_WITH = compareStart;
                    }
                    
                    // Chỉ thêm filter END_WITH nếu có key sau NUM_ORDER
                    if (!string.IsNullOrEmpty(afterNumOrder) && !string.IsNullOrEmpty(compareEnd))
                    {
                        treatmentFilter.STORE_CODE__END_WITH = compareEnd;
                    }
                    
                    // Chỉ thêm filter DATA_STORE_ID nếu template có key STORE_CODE
                    if (seedCode.Contains("<#STORE_CODE;>") && dataStoreId.HasValue)
                    {
                        treatmentFilter.DATA_STORE_ID = dataStoreId.Value;
                    }
                    
                    var keepingTreatments = new MOS.MANAGER.HisTreatment.HisTreatmentGet().Get(treatmentFilter);
                    if (keepingTreatments != null)
                    {
                        foreach (var code in keepingTreatments.Select(x => x.STORE_CODE))
                        {
                            int num = ExtractNumOrder(code, compareStart, compareEnd);
                            if (num > 0) keepingNumbers.Add(num);
                        }
                    }
                }
                keepingNumbers = keepingNumbers.Distinct().OrderBy(x => x).ToList();

                // Bước 6: Gộp danh sách, loại trùng (bao gồm cả số đã sinh tạm)
                var allNumbers = usedNumbers.Union(keepingNumbers).Union(tempGeneratedNumbers).OrderBy(x => x).ToList();

                // Bước 7: Tìm số thứ tự còn trống hoặc lớn nhất + 1
                int nextNum = 1; // Mặc định bắt đầu từ 1 nếu chưa có số nào
                if (allNumbers.Count > 0)
                {
                    // Tìm khoảng trống trong dãy số
                    for (int i = 0; i < allNumbers.Count; i++)
                    {
                        // Nếu số đầu tiên > 1, lấy số 1
                        if (i == 0 && allNumbers[0] > 1)
                        {
                            nextNum = 1;
                            break;
                        }
                        // Nếu có khoảng trống giữa 2 số liên tiếp, lấy số tiếp theo sau số hiện tại
                        if (i < allNumbers.Count - 1 && allNumbers[i + 1] - allNumbers[i] > 1)
                        {
                            nextNum = allNumbers[i] + 1;
                            break;
                        }
                        // Nếu đã đến số cuối cùng mà không có khoảng trống, lấy số lớn nhất + 1
                        if (i == allNumbers.Count - 1)
                        {
                            nextNum = allNumbers[i] + 1;
                        }
                    }
                }
                
                // Bước 8: Trả về StoreCode
                string numOrderStr = nextNum.ToString().PadLeft(5, '0');
                string result = seedCode.Replace("<#NUM_ORDER;>", numOrderStr)
                    .Replace("<#DEPARTMENT_CODE;>", departmentCode ?? "")
                    .Replace("<#STORE_MONTH;>", storeMonth)
                    .Replace("<#STORE_YEAR;>", storeYear)
                    .Replace("<#STORE_CODE;>", storeCodeCode ?? string.Empty)
                    .Replace("<#PATIENT_TYPE_CODE;>", patientTypeCode ?? "")
                    .Replace("<#TREATMENT_TYPE_CODE;>", treatmentTypeCode ?? "");
                
                // Lưu vào cache tạm
                _generatedStoreCodes.Add(result);
                
                return result;
            }
        }
        // Hàm phụ: tách số thứ tự từ StoreCode
        private int ExtractNumOrder(string storeCode, string start, string end)
        {
            if (string.IsNullOrEmpty(storeCode)) return 0;
            int startIdx = !string.IsNullOrEmpty(start) ? storeCode.IndexOf(start) + start.Length : 0;
            int endIdx = !string.IsNullOrEmpty(end) ? storeCode.LastIndexOf(end) : storeCode.Length;
            if (startIdx < 0 || endIdx < 0 || endIdx <= startIdx) return 0;
            string numStr = storeCode.Substring(startIdx, endIdx - startIdx).Trim('/');
            int num;
            if (int.TryParse(numStr, out num)) return num;
            return 0;
        }

        public void FinishUpdateDB(List<string> storeCodes)
        {
            if (!MediRecordStoreCodeGenerator.FinishUpdateDB(storeCodes))
            {
                LogSystem.Warn("MediRecordStoreCodeGenerator.FinishUpdateDB that bai");
            }
            
            // Xóa các STORE_CODE đã commit khỏi cache
            lock (_storeCodeLock)
            {
                if (storeCodes != null && storeCodes.Count > 0)
                {
                    foreach (var code in storeCodes)
                    {
                        _generatedStoreCodes.Remove(code);
                    }
                }
            }
        }

        private static readonly object _storeCodeLock = new object();
        private static readonly List<string> _generatedStoreCodes = new List<string>();
    }
}
