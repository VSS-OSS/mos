using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMaterialType;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Common.Update
{
    class UpdateIdentityMaterialInformationCheck: BusinessBase
    {
        internal UpdateIdentityMaterialInformationCheck()
            : base()
        {

        }

        internal UpdateIdentityMaterialInformationCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal bool IsValidHisImpMestCheck(List<IdentityMaterialInformationSDO> datas, List<HIS_IMP_MEST_MATERIAL> impMaterials, ref List<HIS_MATERIAL> materials, ref HIS_IMP_MEST imp)
        {
            try
            {
                if (IsNotNullOrEmpty(datas) && IsNotNullOrEmpty(impMaterials))
                {
                    //Nếu các dữ liệu truyền vào không cùng 1 phiếu nhập
                    var groupImpMestIds = impMaterials.GroupBy(o => o.IMP_MEST_ID).ToList();
                    if (groupImpMestIds.Count() > 1)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                        return false;
                    }

                    List<long> impMestIds = impMaterials.Select(o => o.IMP_MEST_ID).ToList();
                    List<HIS_IMP_MEST> impMests = new HisImpMestGet().GetByIds(impMestIds);
                    if (IsNotNullOrEmpty(impMests))
                    {
                        imp = impMests.FirstOrDefault();
                        if (imp != null && imp.IMP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisImpMest_DaThucNhap, imp.IMP_MEST_CODE);
                            return false;
                        }
                    }
                    List<long> materialIds = impMaterials.Select(o => o.MATERIAL_ID).ToList();
                    materials = new HisMaterialGet().GetByIds(materialIds);
                    
                    if (IsNotNullOrEmpty(materials))
                    {
                        List<long> mateTypeIds = materials.Select(o => o.MATERIAL_TYPE_ID).ToList();

                        if (IsNotNullOrEmpty(mateTypeIds))
                        {
                            List<HIS_MATERIAL_TYPE> materialTypes = HisMaterialTypeCFG.DATA.Where(o => mateTypeIds.Contains(o.ID)).ToList();
                            if (IsNotNullOrEmpty(materialTypes))
                            {
                                List<HIS_MATERIAL_TYPE> lstMaterialType = materialTypes.Where(o => (!o.IS_REUSABLE.HasValue || o.IS_REUSABLE != MOS.UTILITY.Constant.IS_TRUE) && (!o.IS_IDENTITY_MANAGEMENT.HasValue || o.IS_IDENTITY_MANAGEMENT != MOS.UTILITY.Constant.IS_TRUE)).ToList();
                                if (IsNotNullOrEmpty(lstMaterialType))
                                {
                                    List<string> mateTypeCodes = lstMaterialType.Select(o => o.MATERIAL_TYPE_CODE).ToList();

                                    if (IsNotNullOrEmpty(mateTypeCodes))
                                    {
                                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisImpMest_VatTuKhongPhaiLaVatTuTSDHoacDichDanh, string.Join(",", mateTypeCodes));
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
