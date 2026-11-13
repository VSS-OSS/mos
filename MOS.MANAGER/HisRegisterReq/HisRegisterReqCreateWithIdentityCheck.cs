using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisRegisterGate;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegisterReq
{
    /// <summary>
    /// Kiem tra du lieu dau vao cua nghiep vu cap so thu tu tiep don co dinh danh
    /// </summary>
    class HisRegisterReqCreateWithIdentityCheck : BusinessBase
    {
        internal HisRegisterReqCreateWithIdentityCheck()
            : base()
        {

        }

        internal HisRegisterReqCreateWithIdentityCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        /// <summary>
        /// Day sinh so thu tu phai ton tai va dang hoat dong
        /// </summary>
        internal bool VerifyRegisterGate(HisRegisterReqWithIdentitySDO data)
        {
            bool valid = true;
            try
            {
                if (data == null || data.RegisterGateId <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    LogSystem.Warn("Thieu thong tin data.RegisterGateId");
                    return false;
                }

                HIS_REGISTER_GATE gate = new HisRegisterGateGet(param).GetById(data.RegisterGateId);
                if (gate == null
                    || gate.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                    || gate.IS_DELETE == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_DaySinhSoKhongTonTaiHoacNgungHoatDong);
                    LogSystem.Warn("Day sinh so thu tu tiep don khong ton tai hoac da ngung hoat dong."
                        + Inventec.Common.Logging.LogUtil.TraceData("RegisterGateId", data.RegisterGateId));
                    return false;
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
        /// Kiem tra loai dinh danh, so dinh danh va chuoi JSON theo bang validate
        /// </summary>
        internal bool VerifyIdentity(HisRegisterReqWithIdentitySDO data)
        {
            bool valid = true;
            try
            {
                //Loai dinh danh: bat buoc, thuoc CCCD / VNEID / BHYT
                if (string.IsNullOrWhiteSpace(data.IdentityType)
                    || !HisRegisterReqUtil.IsValidIdentityType(data.IdentityType))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_LoaiDinhDanhKhongHopLe);
                    LogSystem.Warn("Loai dinh danh khong hop le."
                        + Inventec.Common.Logging.LogUtil.TraceData("IdentityType", data.IdentityType));
                    return false;
                }

                //So dinh danh: bat buoc
                if (string.IsNullOrWhiteSpace(data.IdentityNumber))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_ChuaCoSoDinhDanhDeCapSo);
                    LogSystem.Warn("Chua co so dinh danh de cap so");
                    return false;
                }

                //Chuan hoa ngay tai day de moi buoc sau (validate, tra ho so, dem so luot, ghi DB)
                //deu dung cung mot gia tri; khoang trang thua tu may quet QR se lam lech phep dem
                data.IdentityNumber = data.IdentityNumber.Trim();
                data.IdentityType = data.IdentityType.Trim();

                if (HisRegisterReqUtil.IsBhytIdentity(data.IdentityType))
                {
                    //Ma the BHYT: dai 10, 15 hoac 17 ky tu
                    if (!HisRegisterReqUtil.IsValidHeinCardNumber(data.IdentityNumber))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_MaTheBhytKhongHopLe);
                        LogSystem.Warn("Ma the BHYT khong hop le."
                            + Inventec.Common.Logging.LogUtil.TraceData("IdentityNumber", data.IdentityNumber));
                        return false;
                    }
                }
                else
                {
                    //So CCCD/CMND: chi chu so, dai 9 hoac 12
                    if (!HisRegisterReqUtil.IsValidCccdNumber(data.IdentityNumber))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_SoCccdKhongHopLe);
                        LogSystem.Warn("So CCCD khong hop le."
                            + Inventec.Common.Logging.LogUtil.TraceData("IdentityNumber", data.IdentityNumber));
                        return false;
                    }
                }

                //Chuoi JSON: bat buoc, hop le, toi da 4.000 byte
                if (!this.VerifyIdentityJson(data.IdentityJson))
                {
                    return false;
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
        /// Chuoi JSON dinh danh: bat buoc, phai la JSON hop le va khong vuot qua kich thuoc cot
        /// </summary>
        private bool VerifyIdentityJson(string identityJson)
        {
            if (string.IsNullOrWhiteSpace(identityJson))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_DuLieuDinhDanhKhongHopLe);
                LogSystem.Warn("Thieu thong tin data.IdentityJson");
                return false;
            }

            //Cot IDENTITY_JSON la VARCHAR2(4000) tinh theo BYTE nen phai do bang so byte UTF-8,
            //khong dung Length (so ky tu) vi tieng Viet co dau chiem nhieu byte hon
            if (System.Text.Encoding.UTF8.GetByteCount(identityJson) > HisRegisterReqUtil.MAX_LENGTH__IDENTITY_JSON)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_DuLieuDinhDanhKhongHopLe);
                LogSystem.Warn("Chuoi IDENTITY_JSON vuot qua do dai cho phep."
                    + Inventec.Common.Logging.LogUtil.TraceData("byteCount", System.Text.Encoding.UTF8.GetByteCount(identityJson)));
                return false;
            }

            try
            {
                Newtonsoft.Json.Linq.JToken.Parse(identityJson);
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_DuLieuDinhDanhKhongHopLe);
                LogSystem.Warn("Chuoi IDENTITY_JSON khong phai JSON hop le. " + ex.Message);
                return false;
            }

            return true;
        }
    }
}
