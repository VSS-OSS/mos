using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMaterialBean;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisDispense.Packing.Confirm
{
    class ImpMestProcessor : BusinessBase
    {
        private HisImpMestUpdate hisImpMestUpdate;

        private HisMaterialUpdate hisMaterialUpdate;
        private HisMaterialBeanCreate hisMaterialBeanCreate;

        internal ImpMestProcessor()
            : base()
        {
            this.Init();
        }

        internal ImpMestProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisImpMestUpdate = new HisImpMestUpdate(param);
            this.hisMaterialBeanCreate = new HisMaterialBeanCreate(param);
            this.hisMaterialUpdate = new HisMaterialUpdate(param);
        }

        internal bool Run(HIS_DISPENSE dispense, HIS_IMP_MEST impMest, string loginname, string username, ref HIS_MATERIAL material, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                HIS_MATERIAL material2 = null;
                ProcessHisImpMest(dispense, impMest, loginname, username);
                ProcessMaterial(impMest, ref material2);
                ProcessMaterialBean(impMest, material2, ref sqls, sqlParams);
                material = material2;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private void ProcessHisImpMest(HIS_DISPENSE dispense, HIS_IMP_MEST impMest, string loginname, string username)
        {
            Mapper.CreateMap<HIS_IMP_MEST, HIS_IMP_MEST>();
            HIS_IMP_MEST before = Mapper.Map<HIS_IMP_MEST>(impMest);
            impMest.IMP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT;
            impMest.APPROVAL_LOGINNAME = loginname;
            impMest.APPROVAL_USERNAME = username;
            impMest.APPROVAL_TIME = dispense.DISPENSE_TIME;
            impMest.IMP_LOGINNAME = loginname;
            impMest.IMP_USERNAME = username;
            impMest.IMP_TIME = dispense.DISPENSE_TIME;
            if (!this.hisImpMestUpdate.Update(impMest, before))
            {
                throw new Exception("hisImpMestUpdate. ket thuc nghiep vu");
            }
        }

        private void ProcessMaterial(HIS_IMP_MEST impMest, ref HIS_MATERIAL material)
        {
            List<HIS_IMP_MEST_MATERIAL> impMestMaterials = new HisImpMestMaterialGet().GetByImpMestId(impMest.ID);
            if (impMestMaterials == null || impMestMaterials.Count != 1)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                throw new Exception("So luong HIS_IMP_MEST_MATERIAL theo ImpMestId khac 1");
            }
            HIS_IMP_MEST_MATERIAL impMestMaterial = impMestMaterials[0];
            HIS_MATERIAL hisMaterial = new HisMaterialGet().GetById(impMestMaterial.MATERIAL_ID);
            Mapper.CreateMap<HIS_MATERIAL, HIS_MATERIAL>();
            HIS_MATERIAL before = Mapper.Map<HIS_MATERIAL>(hisMaterial);
            hisMaterial.IS_PREGNANT = null;
            hisMaterial.IMP_TIME = impMest.IMP_TIME;
            if (!this.hisMaterialUpdate.Update(hisMaterial, before))
            {
                throw new Exception("hisMaterialUpdate. Ket thuc nghiep vu");
            }
            material = hisMaterial;
        }

        private void ProcessMaterialBean(HIS_IMP_MEST impMest, HIS_MATERIAL material, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            HIS_MATERIAL_BEAN hIS_MATERIAL_BEAN = new HIS_MATERIAL_BEAN();
            hIS_MATERIAL_BEAN.MATERIAL_ID = material.ID;
            hIS_MATERIAL_BEAN.MEDI_STOCK_ID = impMest.MEDI_STOCK_ID;
            hIS_MATERIAL_BEAN.AMOUNT = material.AMOUNT;
            hIS_MATERIAL_BEAN.IS_ACTIVE = 0;
            HisMaterialBeanUtil.SetTdl(hIS_MATERIAL_BEAN, material);
            if (!hisMaterialBeanCreate.Create(hIS_MATERIAL_BEAN))
            {
                throw new Exception("hisMaterialBeanCreate. Ket thuc nghiep vu");
            }
            if (sqls == null)
            {
                sqls = new List<string>();
            }
            sqls.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1 WHERE ID = :" + SqlBind.AddP(sqlParams, hIS_MATERIAL_BEAN.ID));
        }

        internal void RollbackData()
        {
            try
            {
                this.hisMaterialBeanCreate.RollbackData();
                this.hisMaterialUpdate.RollbackData();
                this.hisImpMestUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
