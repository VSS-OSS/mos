using Inventec.Common.Logging;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// Cache access_token cua PACS Carestream trong bo nho.
    /// Tien trinh gui PACS chay tren nhieu luong nen moi truy cap deu qua lock.
    /// </summary>
    internal static class CarestreamTokenStore
    {
        private static readonly object lockObj = new object();

        private static string token;
        private static DateTime expireAt;

        /// <summary>
        /// Thoi gian song cua token (giay).
        /// KHONG dung expires_in do PACS tra ve vi tai lieu tich hop chua thong nhat don vi.
        /// </summary>
        private const int TOKEN_TTL_SECONDS = 280;

        /// <summary>
        /// Bien an toan: het han truoc thoi diem thuc te de tranh dung token sap chet.
        /// </summary>
        private const int SAFETY_MARGIN_SECONDS = 30;

        /// <summary>
        /// Lay token dang con hieu luc. Neu chua co / da het han / forceRefresh thi goi /api/risAuth lay moi.
        /// Tra ve null neu khong lay duoc token.
        /// </summary>
        internal static string Get(CarestreamInfo cfg, bool forceRefresh = false)
        {
            if (cfg == null || !cfg.IsValid())
            {
                LogSystem.Warn("Cau hinh MOS.PACS.CARESTREAM_CONNECT_INFO thieu thong tin ket noi PACS");
                return null;
            }

            lock (lockObj)
            {
                if (!forceRefresh && !String.IsNullOrWhiteSpace(token) && DateTime.Now < expireAt)
                {
                    return token;
                }

                token = null;
                expireAt = DateTime.MinValue;

                string newToken = CarestreamApiClient.RequestToken(cfg);
                if (String.IsNullOrWhiteSpace(newToken))
                {
                    return null;
                }

                int ttl = TOKEN_TTL_SECONDS - SAFETY_MARGIN_SECONDS;

                token = newToken;
                expireAt = DateTime.Now.AddSeconds(ttl);
                return token;
            }
        }

        /// <summary>
        /// Xoa token dang cache. Goi khi API nghiep vu tra ve 401.
        /// </summary>
        internal static void Clear()
        {
            lock (lockObj)
            {
                token = null;
                expireAt = DateTime.MinValue;
            }
        }
    }
}
