using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Security.Cryptography.Xml;
using MOS.SDO;
using MOS.KskSignData;

namespace MOS.MANAGER.HisKskDriver.Sync
{
    internal class HisKskDriverSync : BusinessBase
    {
        #region vCong 62522: phan loai nguon loi khi day ho so KSK lai xe len cong du lieu y te

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.HealthPortal("cổng dữ liệu y tế - KSK lái xe");

        /// <summary>Do dai (byte) cot HIS_KSK_DRIVER.SYNC_FAILD_REASON (VARCHAR2(4000))</summary>
        private const int REASON_MAX_BYTES = 4000;

        /// <summary>Loi (da phan loai nguon) cua lan CallGateway gan nhat; null khi cong tra ve phan hoi doc duoc</summary>
        private string callError;

        #endregion

        internal HisKskDriverSync()
            : base()
        {

        }

        internal HisKskDriverSync(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<KskDriverSyncSDO> data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                if (valid)
                {
                    foreach (var item in data)
                    {
                        result = Run(item.KskDriveId, item.SyncData) || result;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal bool Run(long id, KskSyncSDO sysData)
        {
            bool result = false;
            try
            {
                V_HIS_KSK_DRIVER raw = new HisKskDriverGet().GetViewById(id);
                if (raw == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("KskDriverId is invalid");
                }

                long time = Inventec.Common.DateTime.Get.Now().Value;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() ?? raw.MODIFIER ?? "";
                KskDriverSyncInfo syncInfo = null;

                bool valid = true;
                HisKskDriverSyncCheck checker = new HisKskDriverSyncCheck(param);
                valid = valid && checker.IsHasCmnd(raw);
                valid = valid && checker.IsHasTHX(raw);
                valid = valid && checker.IsHasConfig(raw.BRANCH_CODE, ref syncInfo);

                if (valid)
                {
                    this.callError = null;
                    ResponseSyncSDO res = this.CallGateway(raw, sysData, syncInfo);
                    long resultType = IMSys.DbConfig.HIS_RS.HIS_KSK_DRIVER.SYNC_TYPE__SYNC_SUCCESSFUL;
                    string mess = "";
                    string headline = "Hồ sơ KSK lái xe " + raw.KSK_DRIVER_CODE + " đồng bộ lên cổng dữ liệu y tế thất bại";
                    if (res == null)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.CoLoiXayRa);
                        mess = param.GetBugCode();
                        resultType = IMSys.DbConfig.HIS_RS.HIS_KSK_DRIVER.SYNC_TYPE__SYNC_FAILED;
                        //vCong 62522: truoc day chi co ma loi chung (CoLoiXayRa) -> bao ro nguon loi (ket noi, chung thu tren may chu, cong tra loi...)
                        string built = !String.IsNullOrWhiteSpace(this.callError)
                            ? InsertHeadline(this.callError, headline)
                            : IntegrationErrorMessage.NoResponse(PARTNER, "đồng bộ hồ sơ KSK lái xe " + raw.KSK_DRIVER_CODE);
                        IntegrationErrorUtil.Add(param, built);
                        mess = IntegrationErrorMessage.ToShort(built, REASON_MAX_BYTES);
                    }
                    else if (res.MSG_STATE != "1")
                    {
                        //vCong 62522: cong nhan ho so nhung tu choi -> giu nguyen van MSG_TEXT cua cong, gan nguon loi
                        string built = String.IsNullOrWhiteSpace(res.MSG_TEXT) && !String.IsNullOrWhiteSpace(this.callError)
                            ? InsertHeadline(this.callError, headline)
                            : IntegrationErrorMessage.PartnerError(PARTNER, String.IsNullOrWhiteSpace(res.MSG_TEXT) ? null : "MSG_STATE " + res.MSG_STATE + ": " + res.MSG_TEXT, headline);
                        IntegrationErrorUtil.Add(param, built);
                        mess = IntegrationErrorMessage.ToShort(built, REASON_MAX_BYTES);
                        resultType = IMSys.DbConfig.HIS_RS.HIS_KSK_DRIVER.SYNC_TYPE__SYNC_FAILED;
                    }
                    else
                    {
                        result = true;

                    }

                    mess = CommonUtil.SubString(mess, 4000);
                    if (result)
                    {
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_KSK_DRIVER SET SYNC_RESULT_TYPE = :param1, SYNC_FAILD_REASON = :param2, SYNC_TIME = :param3, MODIFIER = :param4 WHERE ID = :param5", resultType, mess, time, loginname, raw.ID))
                        {
                            throw new Exception("Update SYNC_RESULT_TYPE for HIS_KSK_DRIVER faild. KskDriverId: " + raw.ID);
                        }
                    }
                    else if (raw.SYNC_RESULT_TYPE == IMSys.DbConfig.HIS_RS.HIS_KSK_DRIVER.SYNC_TYPE__NOT_SYNC)
                    {
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_KSK_DRIVER SET SYNC_RESULT_TYPE = :param1, SYNC_FAILD_REASON = :param2, SYNC_TIME = :param3, MODIFIER = :param4 WHERE ID = :param5", resultType, mess, time, loginname, raw.ID))
                        {
                            throw new Exception("Update SYNC_RESULT_TYPE for HIS_KSK_DRIVER faild. KskDriverId: " + raw.ID);
                        }
                    }
                    else
                    {
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_KSK_DRIVER SET SYNC_FAILD_REASON = :param1, SYNC_TIME = :param2, MODIFIER = :param3 WHERE ID = :param4", mess, time, loginname, raw.ID))
                        {
                            throw new Exception("Update SYNC_RESULT_TYPE for HIS_KSK_DRIVER faild. KskDriverId: " + raw.ID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private ResponseSyncSDO CallGateway(V_HIS_KSK_DRIVER raw, KskSyncSDO sysData, KskDriverSyncInfo syncInfo)
        {
            ResponseSyncSDO result = null;
            try
            {
                KskSyncSDO ado = new KskSyncSDO();
                #region syncData
                if (!IsNotNull(sysData))
                {
                    X509Certificate2 certificate = null;
                    string fileName = Path.Combine(HttpRuntime.AppDomainAppPath, syncInfo.CertificateLink);
                    if (File.Exists(fileName))
                    {
                        certificate = new X509Certificate2(fileName, syncInfo.CertificatePass);
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Error("Khong ton tai file chung thu theo duong dan: " + fileName);
                    }
                    ado = new KskDataProcess().MakeData(raw, certificate);
                }
                else
                {
                    ado = sysData;
                }
                #endregion

                try
                {
                    string address = syncInfo.Url.Substring(0, syncInfo.Url.IndexOf("/", 8) + 1);
                    string requestUri = syncInfo.Url.Replace(address, "");

                    using (HttpClient client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(address);
                        client.DefaultRequestHeaders.Add("Username", syncInfo.User);
                        client.DefaultRequestHeaders.Add("Password", syncInfo.Password);
                        HttpResponseMessage resp = client.PostAsJsonAsync(requestUri, ado).Result;
                        if (!resp.IsSuccessStatusCode)
                        {
                            LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", syncInfo.Url, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(ado, Newtonsoft.Json.Formatting.Indented)));
                            //vCong 62522: ghi lai loi HTTP (401/403 = tai khoan cau hinh, 5xx = phia cong) - van doc phan hoi nhu cu
                            this.callError = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, syncInfo.Url, resp), PARTNER, null);
                        }
                        string responseData = "";
                        try
                        {
                            responseData = resp.Content.ReadAsStringAsync().Result;
                            LogSystem.Debug("responseData: " + responseData);
                            result = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseSyncSDO>(responseData);
                        }
                        catch (Exception ex)
                        {
                            LogSystem.Error("responseData: " + responseData);
                            LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(ado, Newtonsoft.Json.Formatting.Indented));
                            if (ex is Newtonsoft.Json.JsonException && String.IsNullOrWhiteSpace(this.callError)) throw IntegrationHttpError.ParseError(PARTNER, syncInfo.Url, responseData, ex);
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    //vCong 62522: loi khi goi cong (khong ket noi duoc, het thoi gian cho, dia chi sai...) -> gan nguon loi
                    throw IntegrationHttpError.WrapCall(ex, PARTNER, syncInfo.Url);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                //vCong 62522: loi tao/ky du lieu bang chung thu tren may chu HIS, hoac loi goi cong da gan nguon o tren
                if (String.IsNullOrWhiteSpace(this.callError))
                {
                    this.callError = IntegrationErrorMessage.FromException(ex, PARTNER, null);
                }
            }
            return result;
        }

        /// <summary>vCong 62522: chen cau nghiep vu vao sau nhan "[...] " cua thong bao da dung</summary>
        private static string InsertHeadline(string built, string headline)
        {
            if (String.IsNullOrWhiteSpace(built) || String.IsNullOrWhiteSpace(headline)) return built;
            int i = built.IndexOf("] ", StringComparison.Ordinal);
            if (i < 0 || !built.StartsWith("[")) return headline + ": " + built;
            return built.Substring(0, i + 2) + headline.Trim().TrimEnd('.') + ". " + built.Substring(i + 2);
        }
    }
}
