using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSupportRequestFile;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Tao yeu cau ho tro gui bo phan quan tri benh vien kem tep dinh kem (api/HisSupportRequest/Create).
    /// Yeu cau luon o trang thai "Moi tao", ke ca khi da chi dinh nguoi tiep nhan
    /// </summary>
    class HisSupportRequestCreateByUser : BusinessBase
    {
        private HisSupportRequestCreate hisSupportRequestCreate;
        private HisSupportRequestFileCreate hisSupportRequestFileCreate;

        internal HisSupportRequestCreateByUser()
            : base()
        {
            this.Init();
        }

        internal HisSupportRequestCreateByUser(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSupportRequestCreate = new HisSupportRequestCreate(param);
            this.hisSupportRequestFileCreate = new HisSupportRequestFileCreate(param);
        }

        internal bool Run(HisSupportRequestSDO data, ref HIS_SUPPORT_REQUEST resultData)
        {
            bool result = false;
            try
            {
                HIS_EMPLOYEE assignee = null;
                List<HIS_SUPPORT_REQUEST_FILE> files = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckData(data);
                valid = valid && this.CheckWorkPlace(data);
                valid = valid && this.CheckFiles(data, ref files);
                valid = valid && this.CheckAssignee(data, ref assignee);
                if (valid)
                {
                    HIS_SUPPORT_REQUEST supportRequest = this.MakeData(data, assignee);
                    if (!this.hisSupportRequestCreate.Create(supportRequest))
                    {
                        throw new Exception("Tao HIS_SUPPORT_REQUEST that bai. Ket thuc nghiep vu");
                    }

                    if (IsNotNullOrEmpty(files))
                    {
                        files.ForEach(o => o.SUPPORT_REQUEST_ID = supportRequest.ID);
                        if (!this.hisSupportRequestFileCreate.CreateList(files))
                        {
                            throw new Exception("Tao HIS_SUPPORT_REQUEST_FILE that bai. Rollback du lieu");
                        }
                    }

                    //SUPPORT_REQUEST_CODE do trigger HIS_SUPPORT_REQUEST_3 sinh, EF khong doc lai sau khi them nen phai lay lai ban ghi
                    HIS_SUPPORT_REQUEST created = new HisSupportRequestGet().GetById(supportRequest.ID);
                    resultData = created != null ? created : supportRequest;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckData(HisSupportRequestSDO data)
        {
            return HisSupportRequestUtil.CheckTitleAndContent(param, data.Title, data.Content)
                && HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.ContactInfo), HisSupportRequestUtil.MAX_BYTE__CONTACT_INFO, HisSupportRequestUtil.LABEL__CONTACT_INFO)
                && HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.AnydeskId), HisSupportRequestUtil.MAX_BYTE__ANYDESK_ID, HisSupportRequestUtil.LABEL__ANYDESK_ID)
                && HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.ModuleLink), HisSupportRequestUtil.MAX_BYTE__MODULE_LINK, HisSupportRequestUtil.LABEL__MODULE_LINK);
        }

        /// <summary>
        /// Khoa, phong, co so neu co truyen thi phai ton tai
        /// </summary>
        private bool CheckWorkPlace(HisSupportRequestSDO data)
        {
            bool valid = true;
            if (data.RequestDepartmentId.HasValue
                && (HisDepartmentCFG.DATA == null || !HisDepartmentCFG.DATA.Exists(o => o.ID == data.RequestDepartmentId.Value)))
            {
                LogSystem.Warn("RequestDepartmentId khong ton tai: " + data.RequestDepartmentId.Value);
                valid = false;
            }
            if (data.RequestRoomId.HasValue
                && (HisRoomCFG.DATA == null || !HisRoomCFG.DATA.Exists(o => o.ID == data.RequestRoomId.Value)))
            {
                LogSystem.Warn("RequestRoomId khong ton tai: " + data.RequestRoomId.Value);
                valid = false;
            }
            if (data.BranchId.HasValue
                && (HisBranchCFG.DATA == null || !HisBranchCFG.DATA.Exists(o => o.ID == data.BranchId.Value)))
            {
                LogSystem.Warn("BranchId khong ton tai: " + data.BranchId.Value);
                valid = false;
            }
            if (!valid)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
            }
            return valid;
        }

        /// <summary>
        /// Nguoi duoc chi dinh (neu co) phai la nhan vien dang hoat dong co tich "Quan tri"
        /// </summary>
        private bool CheckAssignee(HisSupportRequestSDO data, ref HIS_EMPLOYEE assignee)
        {
            string loginname = HisSupportRequestUtil.TrimToNull(data.AssigneeLoginname);
            if (loginname == null)
            {
                return true;
            }
            assignee = HisSupportRequestUtil.GetActiveAdmin(loginname);
            if (assignee == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_NguoiTiepNhanKhongThuocBoPhanQuanTri);
                LogSystem.Warn("AssigneeLoginname khong phai nhan vien quan tri dang hoat dong: " + loginname);
                return false;
            }
            return true;
        }

        private bool CheckFiles(HisSupportRequestSDO data, ref List<HIS_SUPPORT_REQUEST_FILE> files)
        {
            files = new List<HIS_SUPPORT_REQUEST_FILE>();
            if (data.Files == null)
            {
                return true;
            }
            foreach (HisSupportRequestFileSDO f in data.Files)
            {
                if (f == null)
                {
                    continue;
                }
                string url = HisSupportRequestUtil.TrimToNull(f.FileUrl);
                if (url == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_TepDinhKemChuaCoDuongDan);
                    return false;
                }
                string name = HisSupportRequestUtil.TrimToNull(f.FileName);
                if (name == null)
                {
                    name = HisSupportRequestUtil.GetFileNameFromUrl(url);
                }
                if (f.FileSize.HasValue && f.FileSize.Value > HisSupportRequestUtil.MAX_FILE_SIZE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_TepVuotQuaDungLuong, name);
                    return false;
                }
                if (!HisSupportRequestUtil.CheckMaxByte(param, name, HisSupportRequestUtil.MAX_BYTE__FILE_NAME, HisSupportRequestUtil.LABEL__FILE_NAME)
                    || !HisSupportRequestUtil.CheckMaxByte(param, url, HisSupportRequestUtil.MAX_BYTE__FILE_URL, HisSupportRequestUtil.LABEL__FILE_URL))
                {
                    return false;
                }
                short kind = f.FileKind.HasValue ? f.FileKind.Value : HisSupportRequestUtil.FILE_KIND__NGUOI_DUNG_DINH_KEM;
                if ((f.FileSize.HasValue && f.FileSize.Value < 0)
                    || kind < HisSupportRequestUtil.FILE_KIND__NGUOI_DUNG_DINH_KEM
                    || kind > HisSupportRequestUtil.FILE_KIND__NHAT_KY_HE_THONG)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Tep dinh kem khong hop le (FileSize am hoac FileKind ngoai 1..3)." + LogUtil.TraceData("file", f));
                    return false;
                }

                HIS_SUPPORT_REQUEST_FILE file = new HIS_SUPPORT_REQUEST_FILE();
                file.FILE_NAME = name;
                file.FILE_URL = url;
                file.FILE_SIZE = f.FileSize;
                file.FILE_KIND = kind;
                files.Add(file);
            }
            return true;
        }

        private HIS_SUPPORT_REQUEST MakeData(HisSupportRequestSDO data, HIS_EMPLOYEE assignee)
        {
            HIS_SUPPORT_REQUEST supportRequest = new HIS_SUPPORT_REQUEST();
            supportRequest.SUPPORT_REQUEST_STT = HisSupportRequestUtil.STT__MOI_TAO;
            supportRequest.TITLE = data.Title.Trim();
            supportRequest.CONTENT = data.Content.Trim();
            supportRequest.CONTACT_INFO = HisSupportRequestUtil.TrimToNull(data.ContactInfo);
            supportRequest.ANYDESK_ID = HisSupportRequestUtil.TrimToNull(data.AnydeskId);
            supportRequest.MODULE_LINK = HisSupportRequestUtil.TrimToNull(data.ModuleLink);
            supportRequest.REQUEST_DEPARTMENT_ID = data.RequestDepartmentId;
            supportRequest.REQUEST_ROOM_ID = data.RequestRoomId;
            supportRequest.BRANCH_ID = data.BranchId;
            supportRequest.REQUEST_TIME = Inventec.Common.DateTime.Get.Now().Value;
            supportRequest.REQUEST_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            supportRequest.REQUEST_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
            //Chi ghi nguoi duoc chi dinh, khong ghi nhom nguoi tiep nhan vi chua ai bam Tiep nhan
            if (assignee != null)
            {
                supportRequest.ASSIGNEE_LOGINNAME = assignee.LOGINNAME;
                supportRequest.ASSIGNEE_USERNAME = assignee.TDL_USERNAME;
            }
            return supportRequest;
        }

        private void Rollback()
        {
            try
            {
                this.hisSupportRequestFileCreate.RollbackData();
                this.hisSupportRequestCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
