using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisMediRecord;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisTreatment.MediRecord;
using MOS.MANAGER.HisTreatmentBorrow;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentUpdate : BusinessBase
    {
        internal bool UpdateDataStoreId(HIS_TREATMENT data, ref HIS_TREATMENT resultData)
        {
            List<HIS_TREATMENT> rs = null;
            if (this.UpdateListDataStoreId(new List<HIS_TREATMENT>() { data }, ref rs))
            {
                resultData = rs != null ? rs[0] : null;
                return resultData != null;
            }
            return false;
        }

        internal bool UpdateListDataStoreId(List<HIS_TREATMENT> data, ref List<HIS_TREATMENT> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                HisTreatmentBorrowCheck borrowChecker = new HisTreatmentBorrowCheck(param);
                List<long> listId = data.Select(o => o.ID).ToList();
                List<HIS_TREATMENT> listRaw = new List<HIS_TREATMENT>();
                valid = valid && checker.VerifyIds(listId, listRaw);
                if (valid)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    this.beforeUpdateHisTreatments.AddRange(Mapper.Map<List<HIS_TREATMENT>>(listRaw));

                    List<HIS_PATIENT_TYPE_ALTER> patientTypeAlters = null;
                    if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION2)
                    {
                        patientTypeAlters = new HisPatientTypeAlterGet().GetByTreatmentIds(listId);
                    }

                    List<string> storeCodes = new List<string>();

                    foreach (HIS_TREATMENT raw in listRaw)
                    {
                        HIS_TREATMENT d = data.Where(o => o.ID == raw.ID).FirstOrDefault();
                        raw.DATA_STORE_ID = d.DATA_STORE_ID;

                        if (d.DATA_STORE_ID.HasValue)
                        {
                            long storeTime = Inventec.Common.DateTime.Get.Now().Value;
                            long seedTime = Inventec.Common.DateTime.Get.Now().Value;

                            if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == (int)HisTreatmentCFG.StoreCodeSeedTimeOption.BY_STORE_TIME)
                            {
                                seedTime = storeTime;
                            }
                            else if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == (int)HisTreatmentCFG.StoreCodeSeedTimeOption.BY_OUT_TIME)
                            {
                                if (!raw.OUT_TIME.HasValue)
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoChuaKetThucDieuTri);
                                    return false;
                                }
                                seedTime = raw.OUT_TIME.Value;
                            }
                            else if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == (int)HisTreatmentCFG.StoreCodeSeedTimeOption.BY_IN_TIME)
                            {
                                if (!IsGreaterThanZero(raw.IN_TIME))
                                {
                                    LogSystem.Error("Thoi gian vao vien cua ho so dieu tri nho hon <= 0");
                                    return false;
                                }
                                seedTime = raw.IN_TIME;
                            }


                            if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION1)
                            {
                                //Neu ko co thong tin "ma luu tru" thi moi thuc hien cap lai "ma luu tru"
                                if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                {
                                    raw.STORE_CODE = StoreCodeGenerator.GetNextOption1(seedTime);
                                }
                                raw.STORE_TIME = storeTime;
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION2)
                            {
                                HIS_PATIENT_TYPE_ALTER lastPatientTypeAlter = IsNotNullOrEmpty(patientTypeAlters) ? patientTypeAlters.Where(o => o.TREATMENT_ID == raw.ID).OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).FirstOrDefault() : null;
                                if (lastPatientTypeAlter != null)
                                {
                                    HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.Where(o => o.ID == lastPatientTypeAlter.PATIENT_TYPE_ID).FirstOrDefault();
                                    //Neu ko co thong tin "ma luu tru" thi moi thuc hien cap lai "ma luu tru"
                                    if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                    {
                                        raw.STORE_CODE = StoreCodeGenerator.GetNextOption2(patientType.PATIENT_TYPE_CODE, seedTime);
                                    }
                                    raw.STORE_TIME = storeTime;
                                }
                                else
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinDienDoiTuong);
                                    return false;
                                }
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION3)
                            {
                                if (!raw.END_DEPARTMENT_ID.HasValue)
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                                    return false;
                                }
                                HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == raw.END_DEPARTMENT_ID.Value).FirstOrDefault();

                                if (endDepartment == null)
                                {
                                    throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + raw.END_DEPARTMENT_ID.Value);
                                }

                                //Neu ko co thong tin "ma luu tru" thi moi thuc hien cap lai "ma luu tru"
                                if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                {
                                    //can truyen vao storeCodes (chua cac ma luu tru duoc sinh ra nhung chua luu vao DB) de tranh sinh ra cac ma trung nhau
                                    raw.STORE_CODE = StoreCodeGenerator.GetNextOption3_4(endDepartment.DEPARTMENT_CODE, seedTime);
                                }
                                raw.STORE_TIME = storeTime;
                                storeCodes.Add(raw.STORE_CODE);
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION4)
                            {
                                V_HIS_DATA_STORE dataStore = HisDataStoreCFG.DATA.Where(o => o.ID == d.DATA_STORE_ID).FirstOrDefault();

                                if (dataStore == null)
                                {
                                    throw new Exception("Ko tim thay thong tin kho luu tru tuong ung voi ID (co the kho bi khoa) " + d.DATA_STORE_ID.Value);
                                }

                                //Neu ko co thong tin "ma luu tru" thi moi thuc hien cap lai "ma luu tru"
                                if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                {
                                    //can truyen vao storeCodes (chua cac ma luu tru duoc sinh ra nhung chua luu vao DB) 
                                    //de tranh sinh ra cac ma trung nhau
                                    raw.STORE_CODE = StoreCodeGenerator.GetNextOption3_4(dataStore.DATA_STORE_CODE, seedTime);
                                }
                                raw.STORE_TIME = storeTime;
                                storeCodes.Add(raw.STORE_CODE);
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION8)
                            {
                                if (!raw.END_DEPARTMENT_ID.HasValue)
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                                    return false;
                                }
                                HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == raw.END_DEPARTMENT_ID.Value).FirstOrDefault();

                                if (endDepartment == null)
                                {
                                    throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + raw.END_DEPARTMENT_ID.Value);
                                }

                                //Neu ko co thong tin "ma luu tru" thi moi thuc hien cap lai "ma luu tru"
                                if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                {
                                    //can truyen vao storeCodes (chua cac ma luu tru duoc sinh ra nhung chua luu vao DB) de tranh sinh ra cac ma trung nhau
                                    raw.STORE_CODE = MediRecordStoreCodeGenerator.GetNextOption8(endDepartment.DEPARTMENT_CODE, seedTime,raw.ID);
                                }
                                raw.STORE_TIME = storeTime;
                                storeCodes.Add(raw.STORE_CODE);
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION9) 
                            {
                                HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == raw.END_DEPARTMENT_ID.Value).FirstOrDefault();
                                if (endDepartment == null)
                                {
                                    throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + raw.END_DEPARTMENT_ID.Value);
                                }
                                string seedCode = endDepartment.DEPARTMENT_CODE;
                                DateTime? seedDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime);
                                string storeCode = MOS.MANAGER.CodeGenerator.HisTreatment.StoreCodeGenerator.GetStoreCode(seedCode, seedDateTime.Value, HisTreatmentCFG.STORE_CODE_OPTION);
                                raw.STORE_CODE = storeCode;
                                raw.STORE_TIME = storeTime;
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION10)
                            {
                                if (string.IsNullOrWhiteSpace(raw.STORE_CODE))
                                {
                                    raw.STORE_TIME = storeTime;
                                }
                                else
                                {
                                    if (!raw.END_DEPARTMENT_ID.HasValue)
                                    {
                                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                                        return false;
                                    }
                                    HIS_DEPARTMENT endDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == raw.END_DEPARTMENT_ID.Value).FirstOrDefault();
                                    if (endDepartment == null)
                                    {
                                        throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + raw.END_DEPARTMENT_ID.Value);
                                    }
                                    HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == raw.TDL_TREATMENT_TYPE_ID).FirstOrDefault();
                                    if (treatmentType == null)
                                    {
                                        throw new Exception("Ko co thong tin treatmentType");
                                    }
                                    string seedCode;
                                    if (raw.IS_CAPD == MOS.UTILITY.Constant.IS_TRUE)
                                    {
                                        seedCode = string.Format("{0}/{1}/CAPD", endDepartment.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE);
                                    }
                                    else
                                    {
                                        seedCode = string.Format("{0}/{1}", endDepartment.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE);
                                    }                                    
                                    DateTime? seedDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime);
                                    string storeCode = MOS.MANAGER.CodeGenerator.HisTreatment.StoreCodeGenerator.GetStoreCode(seedCode, seedDateTime.Value, HisTreatmentCFG.STORE_CODE_OPTION);

                                    raw.STORE_CODE = storeCode;
                                    raw.STORE_TIME = storeTime;
                                }
                            }
                            else if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION11)
                            {
                                // Lấy cấu hình chi tiết
                                string optionDetail = HisTreatmentCFG.STORE_CODE_OPTION_DETAIL;
                                if (string.IsNullOrWhiteSpace(optionDetail) || !optionDetail.Contains("|"))
                                {
                                    throw new Exception("Cấu hình STORE_CODE_OPTION_DETAIL không hợp lệ");
                                }
                                var optionParts = optionDetail.Split('|');
                                string soLoai = optionParts[0]; // <Loại sinh số>
                                string dinhDang = optionParts.Length > 1 ? optionParts[1] : string.Empty; // <Định dạng sinh số lưu trữ>

                                // Nếu đã có mã lưu trữ thì giữ nguyên
                                if (!IsNotNullOrEmpty(raw.STORE_CODE))
                                {
                                    raw.STORE_TIME = storeTime;
                                }
                                else
                                {
                                    // Lấy các giá trị cần thiết từ định dạng
                                    string departmentCode = null;
                                    string patientTypeCode = null;
                                    string treatmentTypeCode = null;
                                    long? dataStoreId = d.DATA_STORE_ID;
                                    seedTime = 0;

                                    // Xử lý seedTime theo cấu hình
                                    if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == 2)
                                    {
                                        if (!raw.OUT_TIME.HasValue)
                                        {
                                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoChuaKetThucDieuTri);
                                            return false;
                                        }
                                        seedTime = raw.OUT_TIME.Value;
                                    }
                                    else if (HisTreatmentCFG.STORE_CODE_SEED_TIME_OPTION == 3)
                                    {
                                        if (!IsGreaterThanZero(raw.IN_TIME))
                                        {
                                            LogSystem.Error("Thoi gian vao vien cua ho so dieu tri nho hon <= 0");
                                            return false;
                                        }
                                        seedTime = raw.IN_TIME;
                                    }
                                    else
                                    {
                                        seedTime = storeTime;
                                    }

                                    if (dinhDang.Contains("<#DEPARTMENT_CODE;>"))
                                    {
                                        if (!raw.END_DEPARTMENT_ID.HasValue)
                                        {
                                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongCoThongTinKhoaKetThucDieuTri);
                                            return false;
                                        }
                                        var endDepartment = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == raw.END_DEPARTMENT_ID.Value);
                                        if (endDepartment == null)
                                        {
                                            throw new Exception("Ko tim thay thong tin khoa tuong ung voi id (co the do khoa bi khoa): " + raw.END_DEPARTMENT_ID.Value);
                                        }
                                        departmentCode = endDepartment.DEPARTMENT_CODE;
                                    }
                                    if (dinhDang.Contains("<#PATIENT_TYPE_CODE;>"))
                                    {
                                        var list = new HisPatientTypeAlterGet()
                                            .GetByTreatmentIds(new List<long> { raw.ID });

                                        if (list != null)
                                        {
                                            var last = list.OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).FirstOrDefault();
                                            if (last != null)
                                            {
                                                var patientType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == last.PATIENT_TYPE_ID);

                                                if (patientType != null)
                                                    patientTypeCode = patientType.PATIENT_TYPE_CODE;
                                            }
                                        }
                                    }


                                    if (dinhDang.Contains("<#TREATMENT_TYPE_CODE;>"))
                                    {
                                        var treatmentType = HisTreatmentTypeCFG.DATA.FirstOrDefault(o => o.ID == raw.TDL_TREATMENT_TYPE_ID);
                                        if (treatmentType != null)
                                        {
                                            treatmentTypeCode = treatmentType.TREATMENT_TYPE_CODE;
                                        }
                                    }

                                    // Xử lý sinh số lưu trữ
                                    if (soLoai == "1")
                                    {
                                        // Dãy số liên tục
                                        var storeCodeGeneratorFactory = new StoreCodeGeneratorFactory();
                                        string storeCode = storeCodeGeneratorFactory.GenerateContinuousStoreNumber(
                                            dinhDang,
                                            dataStoreId,
                                            patientTypeCode,
                                            seedTime,
                                            raw.ID,
                                            departmentCode,
                                            treatmentTypeCode
                                        );
                                        raw.STORE_CODE = storeCode;
                                    }
                                    else if (soLoai == "2")
                                    {
                                        // Dãy số không liên tục
                                        // Tạo seedCode với <#NUM_ORDER;> = 0
                                        string seedCode = dinhDang.Replace("<#NUM_ORDER;>", "0");
                                        DateTime? seedDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(seedTime);
                                        string storeCode = StoreCodeGenerator.GetStoreCode(
                                            seedCode,
                                            seedDateTime.HasValue ? seedDateTime.Value : System.DateTime.Now,
                                            HisTreatmentCFG.STORE_CODE_OPTION
                                        );
                                        // Thay <#NUM_ORDER;> trong định dạng bằng số sinh ra
                                        raw.STORE_CODE = dinhDang.Replace("<#NUM_ORDER;>", storeCode);
                                    }
                                    raw.STORE_TIME = storeTime;
                                }
                            }
                        }
                        else
                        {
                            if (!borrowChecker.CheckHasBorrow(raw.ID))
                            {
                                return false;
                            }

                            //Neu bat cau hinh "giữ 'mã lưu trữ'" thì không clear thông tin này
                            if (!HisTreatmentCFG.IS_KEEPING_STORE_CODE)
                            {
                                raw.STORE_CODE = null;
                            }
                            raw.STORE_TIME = null;
                        }
                    }

                    if (!DAOWorker.HisTreatmentDAO.UpdateList(listRaw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                    }

                    //Thong bao da cap nhat vao DB de clear khoi du lieu trong RAM
                    StoreCodeGenerator.FinishUpdateDB(storeCodes);

                    resultData = listRaw;
                    result = true;

                    new HisTreatment.Util.HisTreatmentUploadEmr().Run(resultData);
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
