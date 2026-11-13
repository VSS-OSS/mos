using Inventec.Common.Logging;
using Inventec.Common.WebApiClient;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class ResetThreadData
    {
        public string TokenCode { get; set; }
        public string MosAddress { get; set; }
    }

    class ConfigReset : BusinessBase
    {
        internal ConfigReset()
            : base()
        {

        }

        internal ConfigReset(CommonParam param)
            : base(param)
        {

        }

        internal bool ResetConfig()
        {
            bool result = true;
            try
            {
                //Neu la MOS la "master" thi goi den MOS "slave"
                if (!SystemCFG.IS_SLAVE && SystemCFG.SLAVE_ADDRESSES != null && SystemCFG.SLAVE_ADDRESSES.Count > 0)
                {
                    string tokenCode = ResourceTokenManager.GetTokenCode();
                    InitThread(tokenCode);
                }

                result = result && Loader.RefreshConfig();
                if (result)
                {
                    this.ReloadAllCfg();
                    LogSystem.Info("Reset config MOS done........");
                }
                else
                {
                    LogSystem.Error("Reset config MOS: nap HisConfig that bai, giu nguyen cau hinh dang dung, khong Reload cac lop CFG.");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Goi Reload() cua moi lop *CFG trong namespace MOS.MANAGER.Config (khong goi sang MOS slave).
        /// </summary>
        internal void ReloadAllCfg()
        {
            List<Type> cfgs = GetAllCFG();
            if (cfgs != null && cfgs.Count > 0)
            {
                foreach (Type cfg in cfgs)
                {
                    try
                    {
                        MethodInfo methodInfo = cfg.GetMethod("Reload");
                        if (methodInfo != null)
                        {
                            methodInfo.Invoke(null, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                }
            }
        }

        private List<Type> GetAllCFG()
        {
            Type[] types;
            try
            {
                types = Assembly.GetExecutingAssembly().GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                //Thu muc bin thieu/lech DLL: GetTypes nem exception nhung van tra ve duoc cac type da nap.
                //Log ro tung LoaderException de biet assembly nao hong, roi tiep tuc voi phan nap duoc.
                LogSystem.Error("GetAllCFG: khong nap duoc mot so type trong MOS.MANAGER, kiem tra DLL trong thu muc bin.", ex);
                if (ex.LoaderExceptions != null)
                {
                    foreach (string message in ex.LoaderExceptions
                        .Where(e => e != null)
                        .Select(e => e.GetType().Name + ": " + e.Message)
                        .Distinct())
                    {
                        LogSystem.Error("GetAllCFG LoaderException: " + message);
                    }
                }
                types = ex.Types.Where(t => t != null).ToArray();
            }

            return types
                .Where(t => t.IsClass && !t.IsInterface
                    && !t.IsGenericTypeDefinition
                    && !t.IsAbstract
                    && t.Namespace == "MOS.MANAGER.Config"
                    && t.FullName.EndsWith("CFG"))
                .ToList();

        }

        private static void InitThread(string tokenCode)
        {
            try
            {
                if (!SystemCFG.IS_SLAVE && SystemCFG.SLAVE_ADDRESSES != null && SystemCFG.SLAVE_ADDRESSES.Count > 0)
                {
                    foreach (string address in SystemCFG.SLAVE_ADDRESSES)
                    {
                        if (!string.IsNullOrWhiteSpace(address))
                        {
                            InitThread(address, tokenCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static void InitThread(string address, string tokenCode)
        {
            try
            {
                ResetThreadData d = new ResetThreadData();
                d.MosAddress = address;
                d.TokenCode = tokenCode;

                Thread thread = new Thread(new ParameterizedThreadStart(Reset));
                thread.Priority = ThreadPriority.AboveNormal;
                thread.Start(d);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static void Reset(object threadData)
        {
            try
            {
                ResetThreadData data = (ResetThreadData)threadData;

                ApiConsumer mosConsumer = new ApiConsumer(data.MosAddress, data.TokenCode, MOS.UTILITY.Constant.CLIENT_APPLICATION_CODE);
                ApiResultObject<bool> result = mosConsumer.Post<ApiResultObject<bool>>("api/HisConfig/ResetAll", new CommonParam(), null);
                if (result == null || !result.Success)
                {
                    LogSystem.Warn("Reset MOS-slave config: " + data.MosAddress + "HisConfig/ResetAll that bai");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
