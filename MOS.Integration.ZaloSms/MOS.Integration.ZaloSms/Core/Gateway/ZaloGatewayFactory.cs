using System;

namespace MOS.Integration.ZaloSms.Gateway
{
    /// <summary>
    /// Factory that picks the right Zalo gateway based on ZALO_MODE (0=Off, 1=OneSMS, 2=FNS, 3=Zenify).
    /// </summary>
    public static class ZaloGatewayFactory
    {
        public const int MODE_OFF = 0;
        public const int MODE_ONESMS = 1;
        public const int MODE_FNS = 2;
        public const int MODE_ZENIFY = 3;

        /// <summary>
        /// True khi zaloMode là một nhà cung cấp đang hỗ trợ. Dùng chung cho mọi chỗ kiểm tra "Zalo có bật không",
        /// để thêm nhà cung cấp mới chỉ cần sửa ở đây.
        /// </summary>
        public static bool IsSupportedMode(int zaloMode)
        {
            return zaloMode == MODE_ONESMS || zaloMode == MODE_FNS || zaloMode == MODE_ZENIFY;
        }

        public static IZaloMessageGateway Create(int zaloMode, ZaloSmsOptions oneSmsOptions, FnsZnsOptions fnsOptions, IZaloLogger logger)
        {
            return Create(zaloMode, oneSmsOptions, fnsOptions, null, logger);
        }

        public static IZaloMessageGateway Create(int zaloMode, ZaloSmsOptions oneSmsOptions, FnsZnsOptions fnsOptions, ZenifyZnsOptions zenifyOptions, IZaloLogger logger)
        {
            switch (zaloMode)
            {
                case MODE_ONESMS:
                    if (oneSmsOptions == null) throw new ZaloConfigException("OneSMS options are required when ZALO_MODE=1");
                    return new OneSmsGateway(oneSmsOptions, logger);

                case MODE_FNS:
                    if (fnsOptions == null) throw new ZaloConfigException("FNS options are required when ZALO_MODE=2");
                    return new FnsZnsGateway(fnsOptions, logger);

                case MODE_ZENIFY:
                    if (zenifyOptions == null) throw new ZaloConfigException("Zenify options are required when ZALO_MODE=3");
                    return new ZenifyZnsGateway(zenifyOptions, logger);

                default:
                    throw new ZaloConfigException("Tính năng Zalo chưa được bật (ZALO_MODE=" + zaloMode + ")");
            }
        }
    }
}
