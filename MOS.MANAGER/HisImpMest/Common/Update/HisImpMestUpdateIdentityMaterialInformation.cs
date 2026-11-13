using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisMaterial;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Common.Update
{
    class HisImpMestUpdateIdentityMaterialInformation: BusinessBase
    {
        private HisImpMestMaterialUpdate hisImpMestMaterialUpdate;
        private HisMaterialUpdate hisMaterialUpdate;

        internal HisImpMestUpdateIdentityMaterialInformation()
            : base()
        {
            this.Init();
        }

        internal HisImpMestUpdateIdentityMaterialInformation(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisImpMestMaterialUpdate = new HisImpMestMaterialUpdate(param);
            this.hisMaterialUpdate = new HisMaterialUpdate(param);
        }

        internal bool Run(List<IdentityMaterialInformationSDO> datas)
        {
            bool result = false;
            try
            {
                bool valid = true;
                if (!IsNotNullOrEmpty(datas))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("List<IdentityMaterialInformationSDO> ko hop le");
                    return false;
                }
                HisImpMestMaterialCheck impMatechecker = new HisImpMestMaterialCheck(param);
                HisImpMestCheck commonChecker = new HisImpMestCheck(param);
                List<HIS_IMP_MEST_MATERIAL> impMaterials = new List<HIS_IMP_MEST_MATERIAL>();
                List<HIS_IMP_MEST_MATERIAL> oldImpMaterials = null;
                List<HIS_MATERIAL> materials = null;
                HIS_IMP_MEST impMest = null;
                List<HIS_MATERIAL> oldMaterials = null;

                List<long> impMaterialIds = datas.Select(s => s.ImpMestMaterialId).ToList();
                List<string> serialNumbers = datas.Select(s => s.SerialNumber).ToList();
                valid = valid && impMatechecker.VerifyIds(impMaterialIds, impMaterials);
                UpdateIdentityMaterialInformationCheck checker = new UpdateIdentityMaterialInformationCheck(param);
                valid = valid && checker.IsValidHisImpMestCheck(datas, impMaterials, ref materials, ref impMest);
                if (impMest != null)
                {
                    valid = valid && commonChecker.CheckDuplicateSerialNumber(serialNumbers, impMest.ID);
                }

                if (valid)
                {
                    result = true;
                    if (IsNotNullOrEmpty(impMaterials))
                    {
                        Mapper.CreateMap<HIS_IMP_MEST_MATERIAL, HIS_IMP_MEST_MATERIAL>();
                        oldImpMaterials = Mapper.Map<List<HIS_IMP_MEST_MATERIAL>>(impMaterials);

                        Mapper.CreateMap<HIS_MATERIAL, HIS_MATERIAL>();
                        oldMaterials = Mapper.Map<List<HIS_MATERIAL>>(materials);
                        List<HIS_MATERIAL> materialUpdates = new List<HIS_MATERIAL>();

                        foreach (var impMate in impMaterials)
                        {
                            IdentityMaterialInformationSDO data = datas.First(o => o.ImpMestMaterialId == impMate.ID);
                            if (IsNotNull(data))
                            {
                                impMate.SERIAL_NUMBER = data.SerialNumber;
                                impMate.SERIAL_NUMBER_GEN_SEQUENCE = data.SerialNumberGenSequence;
                                impMate.SERIAL_NUMBER_GEN_SEED_CODE = data.SerialNumberSeedCode;
                                if (IsNotNullOrEmpty(materials))
                                {
                                    HIS_MATERIAL mate = materials.FirstOrDefault(o => o.ID == impMate.MATERIAL_ID);
                                    if (mate != null)
                                    {
                                        mate.MATERIAL_SIZE = data.MaterialSize;
                                        materialUpdates.Add(mate);
                                    }
                                }
                            }
                        }
                        if (IsNotNullOrEmpty(impMaterials) && IsNotNullOrEmpty(oldImpMaterials))
                        {
                            if (!this.hisImpMestMaterialUpdate.UpdateList(impMaterials, oldImpMaterials))
                            {
                                throw new Exception("Cap nhat HIS_IMP_MEST_MATERIAL that bai.");
                            }
                        }
                        if (IsNotNullOrEmpty(materialUpdates) && IsNotNullOrEmpty(oldMaterials))
                        {
                            if (!this.hisMaterialUpdate.UpdateList(materialUpdates, oldMaterials))
                            {
                                throw new Exception("Cap nhat HIS_MATERIAL that bai.");
                            }
                        }

                        if (IsNotNullOrEmpty(impMaterials))
                        {
                            List<string> seriAlls = new List<string>();
                            foreach (var imp in impMaterials)
                            {
                                List<string> seris = impMaterials.Where(o => o.ID == imp.ID).Select(s => s.SERIAL_NUMBER).ToList();
                                if (IsNotNull(seris))
                                {
                                    seriAlls.AddRange(seris);
                                }
                            }

                            if (IsNotNullOrEmpty(seriAlls))
                            {
                                string str = IsNotNullOrEmpty(seriAlls) ? string.Join(",", seriAlls) : null;
                                List<long> impIds = impMaterials.Select(o => o.IMP_MEST_ID).ToList();
                                if (IsNotNull(impMest))
                                {
                                    new EventLogGenerator(EventLog.Enum.HisImpMest_NhapThongTinDinhDanhCuaVatTu, str)
                                       .ImpMestCode(impMest.IMP_MEST_CODE)
                                       .Run();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }


        private void Rollback()
        {
            try
            {
                this.hisImpMestMaterialUpdate.RollbackData();
                this.hisMaterialUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
