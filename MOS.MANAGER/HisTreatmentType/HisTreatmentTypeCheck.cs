using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServPttt;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentType
{
    /// <summary>
    /// Nguyen tac xay dung lop Checker: chu dong va doc lap
    /// 1. Chu dong: phai dung o goc do Checker la nguoi chu dong dua ra API check cho nguoi khac su dung tu khi ho con chua co nhu cau. Viec check cai gi, y nghia ra sao can duoc phan tich suy nghi khong le thuoc vao tinh huong cu the de tranh API bi han che ve mat tam nhin.
    /// 2. Doc lap: 1 ham check chi xu ly 1 va chi dung 1 viec. Tuyet doi tranh ham check nay lai phai lo ho nhiem vu cua 1 ham check khac. Nhu y tren, viec cua Checker la dua ra ham check & viec cua nguoi su dung la phai hieu ro ve cac ham check de su dung ket hop chung theo dung thu tu. Tu duy nay neu duoc trien khai tot se giup cac ham check khong bi phu thuoc vao nhau, co duoc su don gian, de tai su dung.
    /// </summary>
    partial class HisTreatmentTypeCheck : BusinessBase
    {
        private const int MAX_BYTE__TREATMENT_TYPE_CODE = 2;    //HIS_TREATMENT_TYPE.TREATMENT_TYPE_CODE VARCHAR2(2 BYTE)
        private const int MAX_BYTE__TREATMENT_TYPE_NAME = 100;  //HIS_TREATMENT_TYPE.TREATMENT_TYPE_NAME VARCHAR2(100 BYTE)

        internal HisTreatmentTypeCheck()
            : base()
        {

        }

        internal HisTreatmentTypeCheck(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        internal bool VerifyRequireField(HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra su ton tai cua id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyId(long id)
        {
            bool valid = true;
            try
            {
                if (new HisTreatmentTypeGet().GetById(id) == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("Id invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra su ton tai cua id dong thoi lay ve du lieu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyId(long id, ref HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                data = new HisTreatmentTypeGet().GetById(id);
                if (data == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("Id invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra su ton tai cua danh sach cac id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyIds(List<long> listId)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisTreatmentTypeFilterQuery filter = new HisTreatmentTypeFilterQuery();
                    filter.IDs = listId;
                    List<HIS_TREATMENT_TYPE> listData = new HisTreatmentTypeGet().Get(filter);
                    if (listData == null || listId.Count != listData.Count)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        Logging("ListId invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listData), listData) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listId), listId), LogType.Error);
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra su ton tai cua danh sach cac id dong thoi lay ve du lieu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyIds(List<long> listId, List<HIS_TREATMENT_TYPE> listObject)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisTreatmentTypeFilterQuery filter = new HisTreatmentTypeFilterQuery();
                    filter.IDs = listId;
                    List<HIS_TREATMENT_TYPE> listData = new HisTreatmentTypeGet().Get(filter);
                    if (listData == null || listId.Count != listData.Count)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        Logging("ListId invalid." + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listData), listData) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => listId), listId), LogType.Error);
                        valid = false;
                    }
                    else
                    {
                        listObject.AddRange(listData);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung doi tuong)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE)
                {
                    valid = false;
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung id)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(long id)
        {
            bool valid = true;
            try
            {
                if (!DAOWorker.HisTreatmentTypeDAO.IsUnLock(id))
                {
                    valid = false;
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung danh sach id)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(List<long> listId)
        {
            bool valid = true;
            try
            {
                if (listId != null && listId.Count > 0)
                {
                    HisTreatmentTypeFilterQuery filter = new HisTreatmentTypeFilterQuery();
                    filter.IDs = listId;
                    List<HIS_TREATMENT_TYPE> listData = new HisTreatmentTypeGet().Get(filter);
                    if (listData != null && listData.Count > 0)
                    {
                        foreach (var data in listData)
                        {
                            if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE)
                            {
                                valid = false;
                                break;
                            }
                        }
                        if (!valid)
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra du lieu co o trang thai unlock (su dung danh sach data)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool IsUnLock(List<HIS_TREATMENT_TYPE> listData)
        {
            bool valid = true;
            try
            {
                if (listData != null && listData.Count > 0)
                {
                    foreach (var data in listData)
                    {
                        if (IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE != data.IS_ACTIVE) //khong duoc goi ham IsUnLock(data) vi vi pham nguyen tac doc lap
                        {
                            valid = false;
                            break;
                        }
                    }
                    if (!valid)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        
        /// <summary>
        /// Kiem tra ma da ton tai hay chua, id duoc su dung trong truong hop muon bo qua chinh ma cua minh
        /// </summary>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool ExistsCode(string code, long? id)
        {
            bool valid = true;
            try
            {
                if (DAOWorker.HisTreatmentTypeDAO.ExistsCode(code, id))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.MaDaTonTaiTrenHeThong, code);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra cac truong bat buoc phai co gia tri (chi dung khi Them moi, khong ap cho Update de tranh thay doi luong dang chay)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyRequireFieldForCreate(HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                if (String.IsNullOrWhiteSpace(data.TREATMENT_TYPE_CODE)) throw new ArgumentNullException("data.TREATMENT_TYPE_CODE");
                if (String.IsNullOrWhiteSpace(data.TREATMENT_TYPE_NAME)) throw new ArgumentNullException("data.TREATMENT_TYPE_NAME");
                if (String.IsNullOrWhiteSpace(data.HEIN_TREATMENT_TYPE_CODE)) throw new ArgumentNullException("data.HEIN_TREATMENT_TYPE_CODE");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra do dai ma/ten theo so BYTE (khong phai so ky tu) vi cot tren CSDL khai theo BYTE
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyMaxLength(HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                if (!String.IsNullOrEmpty(data.TREATMENT_TYPE_CODE)
                    && System.Text.Encoding.UTF8.GetByteCount(data.TREATMENT_TYPE_CODE) > MAX_BYTE__TREATMENT_TYPE_CODE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatmentType_MaDienDieuTriKhongDuocVuotQuaSoByte, MAX_BYTE__TREATMENT_TYPE_CODE.ToString());
                    Logging("TREATMENT_TYPE_CODE vuot qua do dai cho phep." + LogUtil.TraceData("TREATMENT_TYPE_CODE", data.TREATMENT_TYPE_CODE), LogType.Error);
                    valid = false;
                }

                if (!String.IsNullOrEmpty(data.TREATMENT_TYPE_NAME)
                    && System.Text.Encoding.UTF8.GetByteCount(data.TREATMENT_TYPE_NAME) > MAX_BYTE__TREATMENT_TYPE_NAME)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatmentType_TenDienDieuTriKhongDuocVuotQuaSoByte, MAX_BYTE__TREATMENT_TYPE_NAME.ToString());
                    Logging("TREATMENT_TYPE_NAME vuot qua do dai cho phep." + LogUtil.TraceData("TREATMENT_TYPE_NAME", data.TREATMENT_TYPE_NAME), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra phan loai BHYT (Kham/Dieu tri) co thuoc danh sach he thong khai san hay khong
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool VerifyHeinTreatmentTypeCode(HIS_TREATMENT_TYPE data)
        {
            bool valid = true;
            try
            {
                if (data.HEIN_TREATMENT_TYPE_CODE != MOS.LibraryHein.Bhyt.HeinTreatmentType.HeinTreatmentTypeCode.EXAM
                    && data.HEIN_TREATMENT_TYPE_CODE != MOS.LibraryHein.Bhyt.HeinTreatmentType.HeinTreatmentTypeCode.TREAT)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    Logging("HEIN_TREATMENT_TYPE_CODE khong thuoc danh sach hop le." + LogUtil.TraceData("HEIN_TREATMENT_TYPE_CODE", data.HEIN_TREATMENT_TYPE_CODE), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra ban ghi co phai la dien dieu tri goc cua he thong hay khong.
        /// Chi dung cho chieu KHOA, tuyet doi khong dung cho chieu MO KHOA va khong dung cho Update
        /// (man hinh Sua goi Update voi ca dien dieu tri goc).
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        internal bool IsNotSystemTreatmentType(long id)
        {
            bool valid = true;
            try
            {
                if (id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    || id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                    || id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU
                    || id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY
                    || id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__TYTXA
                    || id == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__NHANTHUOC)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatmentType_KhongDuocKhoaDienDieuTriCuaHeThong);
                    Logging("Khong cho phep khoa dien dieu tri goc cua he thong." + LogUtil.TraceData("id", id), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool CheckConstraint(long id)
        {
            bool valid = true;
            try
            {
                List<HIS_PATIENT_TYPE_ALTER> hisPatientTypeAlters = new HisPatientTypeAlterGet().GetByTreatmentTypeId(id);
                if (IsNotNullOrEmpty(hisPatientTypeAlters))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientTypeAlter_TonTaiDuLieu);
                    throw new Exception("Ton tai du lieu HIS_PATIENT_TYPE_ALTER, khong cho phep xoa" + LogUtil.TraceData("id", id));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
