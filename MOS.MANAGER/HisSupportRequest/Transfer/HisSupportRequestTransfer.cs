using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Chuyen viec trong nhom quan tri (api/HisSupportRequest/Transfer). Nguoi goi chi can tich "Quan tri",
    /// khong can la nguoi dang giu viec (QT17). Moi lan chuyen tu sinh 1 dong trao doi loai he thong.
    /// - "Moi tao": chi ghi nguoi duoc chi dinh, de trong nguoi nhan = tra viec ve danh sach chung
    /// - "Dang xu ly": bat buoc co nguoi nhan, ghi vao ca nguoi tiep nhan va nguoi duoc chi dinh, cap nhat thoi diem tiep nhan
    /// </summary>
    class HisSupportRequestTransfer : BusinessBase
    {
        internal HisSupportRequestTransfer()
            : base()
        {
        }

        internal HisSupportRequestTransfer(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestTransferSDO data, ref HIS_SUPPORT_REQUEST resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_SUPPORT_REQUEST raw = null;
                HIS_EMPLOYEE target = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckAdmin(loginname);
                valid = valid && HisSupportRequestUtil.VerifyRequest(param, data.Id, ref raw);
                valid = valid && this.CheckStt(raw);
                valid = valid && this.CheckReason(data);
                valid = valid && this.CheckTarget(data, raw, ref target);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    bool isNew = raw.SUPPORT_REQUEST_STT == HisSupportRequestUtil.STT__MOI_TAO;
                    string oldLoginname = isNew ? raw.ASSIGNEE_LOGINNAME : raw.RECEIVE_LOGINNAME;
                    string oldUsername = isNew ? raw.ASSIGNEE_USERNAME : raw.RECEIVE_USERNAME;
                    string newLoginname = target != null ? target.LOGINNAME : null;
                    string newUsername = target != null ? target.TDL_USERNAME : null;

                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    string sql = null;
                    if (isNew)
                    {
                        //Chua ai tiep nhan: chi ghi nguoi duoc chi dinh, khong dung toi nhom nguoi tiep nhan
                        sql = "UPDATE HIS_SUPPORT_REQUEST SET ASSIGNEE_LOGINNAME = :" + SqlBind.AddP(sqlParams, newLoginname)
                            + ", ASSIGNEE_USERNAME = :" + SqlBind.AddP(sqlParams, newUsername)
                            + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                            + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                            + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                            + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__MOI_TAO;
                        sql += String.IsNullOrWhiteSpace(oldLoginname) ? " AND ASSIGNEE_LOGINNAME IS NULL" : " AND ASSIGNEE_LOGINNAME = :" + SqlBind.AddP(sqlParams, oldLoginname);
                    }
                    else
                    {
                        //Dang xu ly: nguoi nhan moi thay nguoi tiep nhan cu, dong thoi la nguoi duoc chi dinh
                        sql = "UPDATE HIS_SUPPORT_REQUEST SET RECEIVE_LOGINNAME = :" + SqlBind.AddP(sqlParams, newLoginname)
                            + ", RECEIVE_USERNAME = :" + SqlBind.AddP(sqlParams, newUsername)
                            + ", RECEIVE_TIME = :" + SqlBind.AddP(sqlParams, now)
                            + ", ASSIGNEE_LOGINNAME = :" + SqlBind.AddP(sqlParams, newLoginname)
                            + ", ASSIGNEE_USERNAME = :" + SqlBind.AddP(sqlParams, newUsername)
                            + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                            + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                            + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                            + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__DANG_XU_LY;
                        sql += String.IsNullOrWhiteSpace(oldLoginname) ? " AND RECEIVE_LOGINNAME IS NULL" : " AND RECEIVE_LOGINNAME = :" + SqlBind.AddP(sqlParams, oldLoginname);
                    }
                    sql += " AND " + HisSupportRequestUtil.SQL__NOT_DELETED;
                    sqls.Add(sql);
                    sqls.Add(HisSupportRequestUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    //Dong trao doi he thong ghi trong cung khoi lenh: chuyen viec that bai thi khong sinh dong nay
                    string content = HisSupportRequestUtil.BuildTransferContent(loginname, username, oldLoginname, oldUsername, newLoginname, newUsername, now, HisSupportRequestUtil.TrimToNull(data.Reason));
                    sqls.Add("INSERT INTO HIS_SUPPORT_REQUEST_CMT (ID, SUPPORT_REQUEST_ID, CONTENT, CMT_TIME, CMT_LOGINNAME, CMT_USERNAME, CMT_TYPE, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE, IS_ACTIVE, IS_DELETE)"
                        + " VALUES (HIS_SUPPORT_REQUEST_CMT_SEQ.NEXTVAL"
                        + ", :" + SqlBind.AddP(sqlParams, raw.ID)
                        + ", :" + SqlBind.AddP(sqlParams, content)
                        + ", :" + SqlBind.AddP(sqlParams, now)
                        + ", :" + SqlBind.AddP(sqlParams, loginname)
                        + ", :" + SqlBind.AddP(sqlParams, username)
                        + ", " + HisSupportRequestUtil.CMT_TYPE__HE_THONG
                        + ", :" + SqlBind.AddP(sqlParams, loginname)
                        + ", :" + SqlBind.AddP(sqlParams, loginname)
                        + ", :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + ", :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + ", :" + SqlBind.AddP(sqlParams, Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode())
                        + ", 1, 0)");

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        this.SetMessageWhenFail(raw.ID, raw.SUPPORT_REQUEST_STT, oldLoginname);
                        return false;
                    }
                    resultData = new HisSupportRequestGet().GetById(raw.ID);
                    result = true;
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

        private bool CheckAdmin(string loginname)
        {
            if (!HisSupportRequestUtil.IsAdmin(loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongCoQuyenChuyenViec);
                return false;
            }
            return true;
        }

        private bool CheckStt(HIS_SUPPORT_REQUEST raw)
        {
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__MOI_TAO && raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__DANG_XU_LY)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_DaKetThucKhongChuyenViecDuoc);
                return false;
            }
            return true;
        }

        private bool CheckReason(HisSupportRequestTransferSDO data)
        {
            string reason = HisSupportRequestUtil.TrimToNull(data.Reason);
            if (reason == null || HisSupportRequestUtil.IsOverMaxByte(reason, HisSupportRequestUtil.MAX_BYTE__TRANSFER_REASON))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChuaNhapLyDoChuyenViec);
                return false;
            }
            return true;
        }

        private bool CheckTarget(HisSupportRequestTransferSDO data, HIS_SUPPORT_REQUEST raw, ref HIS_EMPLOYEE target)
        {
            string targetLoginname = HisSupportRequestUtil.TrimToNull(data.TargetLoginname);
            if (targetLoginname == null && raw.SUPPORT_REQUEST_STT == HisSupportRequestUtil.STT__DANG_XU_LY)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChuaChonNguoiNhanViec);
                return false;
            }
            if (targetLoginname != null)
            {
                target = HisSupportRequestUtil.GetActiveAdmin(targetLoginname);
                if (target == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_NguoiNhanViecKhongThuocBoPhanQuanTri);
                    LogSystem.Warn("TargetLoginname khong phai nhan vien quan tri dang hoat dong: " + targetLoginname);
                    return false;
                }
            }
            //Nguoi dang giu viec: "Moi tao" la nguoi duoc chi dinh (trong = danh sach chung), "Dang xu ly" la nguoi tiep nhan
            string holder = raw.SUPPORT_REQUEST_STT == HisSupportRequestUtil.STT__MOI_TAO ? raw.ASSIGNEE_LOGINNAME : raw.RECEIVE_LOGINNAME;
            if (HisSupportRequestUtil.IsSameHolder(holder, target != null ? target.LOGINNAME : null))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_NguoiNhanViecTrungNguoiDangXuLy);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Khoi lenh chuyen viec khong ghi duoc: doc lai de bao dung ly do.
        /// Trang thai hoac nguoi giu viec da doi (vd nguoi duoc chi dinh vua bam Tiep nhan) thi bao du lieu vua thay doi;
        /// khong doi gi thi la loi CSDL
        /// </summary>
        private void SetMessageWhenFail(long id, short oldStt, string oldLoginname)
        {
            HIS_SUPPORT_REQUEST current = new HisSupportRequestGet().GetById(id);
            if (current == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
            }
            else if (this.CheckStt(current))
            {
                string holder = current.SUPPORT_REQUEST_STT == HisSupportRequestUtil.STT__MOI_TAO ? current.ASSIGNEE_LOGINNAME : current.RECEIVE_LOGINNAME;
                if (current.SUPPORT_REQUEST_STT == oldStt && HisSupportRequestUtil.IsSameHolder(holder, oldLoginname))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
                }
                else
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_DuLieuVuaThayDoi);
                }
            }
            LogSystem.Warn("Chuyen viec HIS_SUPPORT_REQUEST that bai. ID: " + id);
        }
    }
}
