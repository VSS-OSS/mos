using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.EmrIntegrate
{
    /// <summary>
    /// Doi URL van ban EMR ma HIS dang luu ban sao, KHONG dong vao trang thai ky (EMR_DOCUMENT_STT_ID).
    ///
    /// Boi canh: EMR chuyen file tu o dia FSS sang MongoDB, URL trong EMR doi tu dang \Upload2\EMR\...
    /// sang ObjectId. HIS_TRACKING / HIS_INFUSION van giu URL cu nen phai doi theo, neu khong khi file
    /// tren o dia bi xoa thi HIS se khong mo duoc van ban.
    ///
    /// Nguyen tac:
    /// - Chi doi dong co EMR_DOCUMENT_CODE va EMR_DOCUMENT_URL khop chinh xac gia tri cu, nen goi lai nhieu lan
    ///   khong sai, va khong ghi de neu van ban vua duoc ky lai (URL da doi theo luong binh thuong).
    /// - Moi cap URL xu ly doc lap; cap nay loi khong anh huong cap khac.
    /// </summary>
    class DocumentUrlUpdate : BusinessBase
    {
        private const int MAX_URL_LENGTH = 4000;

        private const string SQL_TRACKING = "UPDATE HIS_TRACKING SET EMR_DOCUMENT_URL = :param1 WHERE EMR_DOCUMENT_CODE = :param2 AND EMR_DOCUMENT_URL = :param3";
        private const string SQL_INFUSION = "UPDATE HIS_INFUSION SET EMR_DOCUMENT_URL = :param1 WHERE EMR_DOCUMENT_CODE = :param2 AND EMR_DOCUMENT_URL = :param3";

        internal DocumentUrlUpdate()
            : base()
        {
        }

        internal DocumentUrlUpdate(CommonParam param)
            : base(param)
        {
        }

        internal List<EmrDocumentUrlChangeResultSDO> Run(List<EmrDocumentUrlChangeSDO> data)
        {
            List<EmrDocumentUrlChangeResultSDO> results = new List<EmrDocumentUrlChangeResultSDO>();
            if (data == null || data.Count == 0)
            {
                param.Messages.Add("Khong co du lieu URL can doi.");
                return results;
            }

            foreach (EmrDocumentUrlChangeSDO item in data)
            {
                results.Add(this.ProcessOne(item));
            }

            return results;
        }

        private EmrDocumentUrlChangeResultSDO ProcessOne(EmrDocumentUrlChangeSDO item)
        {
            EmrDocumentUrlChangeResultSDO result = new EmrDocumentUrlChangeResultSDO();
            try
            {
                if (item == null)
                {
                    result.Message = "Du lieu rong.";
                    return result;
                }

                result.DocumentCode = item.DocumentCode;
                result.OldUrl = item.OldUrl;
                result.NewUrl = item.NewUrl;

                string error = Validate(item);
                if (error != null)
                {
                    result.Message = error;
                    LogSystem.Warn("DocumentUrlUpdate bo qua: " + error + LogUtil.TraceData(" item", item));
                    return result;
                }

                int tracking = DAOWorker.SqlDAO.ExecuteWithCount(SQL_TRACKING, item.NewUrl, item.DocumentCode, item.OldUrl);
                int infusion = DAOWorker.SqlDAO.ExecuteWithCount(SQL_INFUSION, item.NewUrl, item.DocumentCode, item.OldUrl);

                if (tracking < 0 || infusion < 0)
                {
                    result.TrackingCount = Math.Max(tracking, 0);
                    result.InfusionCount = Math.Max(infusion, 0);
                    result.Message = "Loi khi cap nhat CSDL, xem log MOS.";
                    LogSystem.Error(String.Format("DocumentUrlUpdate that bai. DocumentCode={0}; OldUrl={1}; NewUrl={2}; tracking={3}; infusion={4}",
                        item.DocumentCode, item.OldUrl, item.NewUrl, tracking, infusion));
                    return result;
                }

                result.TrackingCount = tracking;
                result.InfusionCount = infusion;
                result.Success = true;
                result.Message = (tracking + infusion) > 0 ? "Da doi URL." : "Khong co dong nao dang giu URL cu.";

                LogSystem.Info(String.Format("DocumentUrlUpdate. DocumentCode={0}; OldUrl={1}; NewUrl={2}; HIS_TRACKING={3}; HIS_INFUSION={4}",
                    item.DocumentCode, item.OldUrl, item.NewUrl, tracking, infusion));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result.Success = false;
                result.Message = "Loi: " + ex.Message;
            }
            return result;
        }

        private static string Validate(EmrDocumentUrlChangeSDO item)
        {
            if (String.IsNullOrWhiteSpace(item.DocumentCode))
            {
                return "Thieu DocumentCode.";
            }
            if (String.IsNullOrWhiteSpace(item.OldUrl) || String.IsNullOrWhiteSpace(item.NewUrl))
            {
                return "Thieu OldUrl hoac NewUrl.";
            }
            if (item.OldUrl == item.NewUrl)
            {
                return "OldUrl trung NewUrl.";
            }
            if (item.OldUrl.Length > MAX_URL_LENGTH || item.NewUrl.Length > MAX_URL_LENGTH)
            {
                return "URL qua dai.";
            }
            return null;
        }
    }
}
