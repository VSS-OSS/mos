namespace MOS.MANAGER.Config
{
    public class HisSupportRequestCFG
    {
        /// <summary>
        /// Bat luong gui yeu cau ho tro toi bo phan quan tri benh vien. 1: bat; khac 1 hoac khong khai bao: tat
        /// </summary>
        private const string ENABLE_CFG = "MOS.HIS_SUPPORT_REQUEST.ENABLE";

        private static bool? isEnable;
        public static bool IS_ENABLE
        {
            get
            {
                if (!isEnable.HasValue)
                {
                    isEnable = ConfigUtil.GetIntConfig(ENABLE_CFG) == 1;
                }
                return isEnable.Value;
            }
        }

        public static void Reload()
        {
            isEnable = ConfigUtil.GetIntConfig(ENABLE_CFG) == 1;
        }
    }
}
