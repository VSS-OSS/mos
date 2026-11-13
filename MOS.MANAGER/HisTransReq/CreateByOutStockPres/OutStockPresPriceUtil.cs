using MOS.EFMODEL.DataModels;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Quy tac tinh tien cho phan thuoc/vat tu mua ngoai cua don thuoc.
    ///
    /// So tien phai bang dung so tien hien thi tren man ke don, va so tien do cung chinh la
    /// so ghi tren bien lai khi thanh toan thanh cong. Vi vay quy tac thue GTGT duoc tach
    /// ra day de noi tinh tien ma QR va noi dung dong hang cua phieu xuat ban khong bao gio lech nhau.
    ///
    /// Quy tac lay y het man ke don: thue di theo nhanh gia - co gia xuat gan nhat thi dung
    /// thue xuat gan nhat (thieu thi coi nhu 0), nguoc lai moi dung thue nhap.
    /// </summary>
    static class OutStockPresPriceUtil
    {
        internal static decimal GetVatRatio(V_HIS_MEDICINE_TYPE type)
        {
            if (type == null)
            {
                return 0;
            }

            return (type.LAST_EXP_PRICE.HasValue || type.LAST_EXP_VAT_RATIO.HasValue)
                ? (type.LAST_EXP_VAT_RATIO ?? 0)
                : (type.IMP_VAT_RATIO ?? 0);
        }

        internal static decimal GetVatRatio(V_HIS_MATERIAL_TYPE type)
        {
            if (type == null)
            {
                return 0;
            }

            return (type.LAST_EXP_PRICE.HasValue || type.LAST_EXP_VAT_RATIO.HasValue)
                ? (type.LAST_EXP_VAT_RATIO ?? 0)
                : (type.IMP_VAT_RATIO ?? 0);
        }
    }
}
