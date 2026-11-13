using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBloodType
{
    partial class HisBloodTypeCreate : BusinessBase
    {
        private HIS_BLOOD_TYPE recentHisBloodType;
        private HIS_BLOOD_TYPE recentParent;
        private List<HIS_BLOOD_TYPE> recentListHisBloodType;
        private List<HIS_BLOOD_TYPE> recentListParent;

        internal HisBloodTypeCreate()
            : base()
        {

        }

        internal HisBloodTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BLOOD_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBloodTypeCheck checker = new HisBloodTypeCheck(param);
                HisServiceCheck serviceCheck = new HisServiceCheck(param);

                if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                {
                    if (!HisBloodTypeUtil.GenerateBloodTypeCode(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                        throw new Exception("Khong the tao ma mau tu dong." + LogUtil.TraceData("data", data));
                    }
                }
                else
                {
                    valid = valid && HisBloodTypeUtil.GenerateBloodTypeCode(data);
                }

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.BLOOD_TYPE_CODE, null);
                valid = valid && serviceCheck.ExistsCode(data.BLOOD_TYPE_CODE, null);
                if (valid)
                {
                    HIS_BLOOD_TYPE parent = null;

                    data.HIS_SERVICE.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU;
                    //luu du thua du lieu
                    data.HIS_SERVICE.SERVICE_CODE = data.BLOOD_TYPE_CODE;
                    data.HIS_SERVICE.SERVICE_NAME = data.BLOOD_TYPE_NAME;
                    data.HIS_SERVICE.NUM_ORDER = data.NUM_ORDER;
                    data.HIS_SERVICE.IS_LEAF = MOS.UTILITY.Constant.IS_TRUE;
                    if (data.PARENT_ID.HasValue)
                    {
                        parent = new HisBloodTypeGet().GetById(data.PARENT_ID.Value);
                        data.HIS_SERVICE.PARENT_ID = parent.SERVICE_ID;
                    }
                    data.IS_LEAF = MOS.UTILITY.Constant.IS_TRUE; //ban ghi moi tao ra luon la "la'"
                    data.TDL_SERVICE_UNIT_ID = data.HIS_SERVICE.SERVICE_UNIT_ID;

                    if (!DAOWorker.HisBloodTypeDAO.Create(data))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisBidBloodType_ThemMoiThatBai);
                        throw new Exception("Tao moi HIS_BLOOD_TYPE That bai" + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBloodType = data; //phuc vu rollback
                    //set lai is_leaf = null cho dich vu parent
                    if (parent != null && parent.IS_LEAF == MOS.UTILITY.Constant.IS_TRUE)
                    {
                        Mapper.CreateMap<HIS_BLOOD_TYPE, HIS_BLOOD_TYPE>();
                        HIS_BLOOD_TYPE cloneParent = Mapper.Map<HIS_BLOOD_TYPE>(parent);
                        parent.IS_LEAF = null;
                        if (!DAOWorker.HisBloodTypeDAO.Update(parent))
                        {
                            throw new Exception("Cap nhat IS_LEAF du lieu parent that bai. Ket thuc xu ly. Rollback du lieu");
                        }
                        this.recentParent = cloneParent;
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        internal bool CreateList(List<HIS_BLOOD_TYPE> listData)
        {
            bool result = false;
            try
            {
                if (listData != null && listData.Count > 0)
                {
                    List<HIS_BLOOD_TYPE> listCreateData = new List<HIS_BLOOD_TYPE>();
                    List<HIS_BLOOD_TYPE> listParentData = new List<HIS_BLOOD_TYPE>();
                    bool error = true;

                    if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                    {
                        // Dictionary để theo dõi số thứ tự đã sinh cho mỗi prefix
                        Dictionary<string, int> prefixMaxNumbers = new Dictionary<string, int>();
                        
                        foreach (var data in listData)
                        {
                            if (string.IsNullOrWhiteSpace(data.BLOOD_TYPE_CODE))
                            {
                                if (string.IsNullOrWhiteSpace(data.BLOOD_TYPE_NAME))
                                {
                                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                                    throw new Exception("Khong the tao ma mau tu dong vi thieu ten." + LogUtil.TraceData("data", data));
                                }
                                
                                string bloodName = data.BLOOD_TYPE_NAME.Trim();
                                string prefix = HisBloodTypeUtil.GetFirst3LettersPrefix(bloodName);
                                                               
                                if (!prefixMaxNumbers.ContainsKey(prefix))
                                {
                                    // Kiểm tra MAX từ cả HIS_BLOOD_TYPE và HIS_SERVICE để tránh trùng lặp
                                    string sqlBloodType = String.Format(
                                        "SELECT NVL(MAX(TO_NUMBER(SUBSTR(BLOOD_TYPE_CODE,{0},length(BLOOD_TYPE_CODE)-{1}))), 0) FROM HIS_BLOOD_TYPE WHERE BLOOD_TYPE_CODE like :param1 and REGEXP_LIKE(SUBSTR(BLOOD_TYPE_CODE,{0},length(BLOOD_TYPE_CODE)-{1}), '^[[:digit:]]+$')",
                                        prefix.Length + 1, prefix.Length);

                                    string sqlService = String.Format(
                                        "SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like :param1 and REGEXP_LIKE(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}), '^[[:digit:]]+$')",
                                        prefix.Length + 1, prefix.Length);

                                    int maxBloodType = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlBloodType, prefix + "%");
                                    int maxService = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlService, prefix + "%");
                                    
                                    // Lấy số lớn nhất từ 2 bảng
                                    int max = Math.Max(maxBloodType, maxService);
                                    prefixMaxNumbers[prefix] = max;
                                }
                               
                                prefixMaxNumbers[prefix]++;
                                string numberPart = prefixMaxNumbers[prefix].ToString("0000");
                                data.BLOOD_TYPE_CODE = String.Format("{0}{1}", prefix, numberPart);
                            }
                        }
                    }

                    foreach (var data in listData)
                    {
                        bool valid = true;
                        HisBloodTypeCheck checker = new HisBloodTypeCheck(param);
                        HisServiceCheck serviceCheck = new HisServiceCheck(param);
                        
                        if (HisServiceCodeCFG.SERVICE_CODE_OPTION != 1)
                        {
                            valid = valid && HisBloodTypeUtil.GenerateBloodTypeCode(data);
                        }
                        
                        valid = valid && checker.VerifyRequireField(data);
                        valid = valid && checker.ExistsCode(data.BLOOD_TYPE_CODE, null);
                        valid = valid && serviceCheck.ExistsCode(data.BLOOD_TYPE_CODE, null);
                        if (valid)
                        {
                            HIS_BLOOD_TYPE parent = null;

                            data.HIS_SERVICE.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU;
                            //luu du thua du lieu
                            data.HIS_SERVICE.SERVICE_CODE = data.BLOOD_TYPE_CODE;
                            data.HIS_SERVICE.SERVICE_NAME = data.BLOOD_TYPE_NAME;
                            data.HIS_SERVICE.NUM_ORDER = data.NUM_ORDER;
                            data.HIS_SERVICE.IS_LEAF = MOS.UTILITY.Constant.IS_TRUE;
                            if (data.PARENT_ID.HasValue)
                            {
                                parent = new HisBloodTypeGet().GetById(data.PARENT_ID.Value);
                                data.HIS_SERVICE.PARENT_ID = parent.SERVICE_ID;
                            }
                            data.IS_LEAF = MOS.UTILITY.Constant.IS_TRUE; //ban ghi moi tao ra luon la "la'"
                            data.TDL_SERVICE_UNIT_ID = data.HIS_SERVICE.SERVICE_UNIT_ID;

                            listCreateData.Add(data);
                            if (recentListHisBloodType == null) recentListHisBloodType = new List<HIS_BLOOD_TYPE>();
                            recentListHisBloodType.Add(data); //phuc vu rollback
                            if (parent != null && parent.IS_LEAF == MOS.UTILITY.Constant.IS_TRUE && !listParentData.Exists(o => o.ID == parent.ID))
                            {
                                Mapper.CreateMap<HIS_BLOOD_TYPE, HIS_BLOOD_TYPE>();
                                HIS_BLOOD_TYPE cloneParent = Mapper.Map<HIS_BLOOD_TYPE>(parent);
                                parent.IS_LEAF = null;
                                listParentData.Add(parent);
                                if (recentListParent == null) recentListParent = new List<HIS_BLOOD_TYPE>();
                                recentListParent.Add(parent);
                            }
                            //set lai is_leaf = null cho dich vu parent
                            result = true;
                            error = false;
                        }
                        else
                        {
                            error = true;
                        }

                        if (error) break;
                    }

                    if (!error)
                    {
                        if (!IsNotNullOrEmpty(listCreateData) || !DAOWorker.HisBloodTypeDAO.CreateList(listCreateData))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisBidBloodType_ThemMoiThatBai);
                            throw new Exception("Tao moi HIS_BLOOD_TYPE That bai" + LogUtil.TraceData("listCreateData", listCreateData));
                        }

                        if (IsNotNullOrEmpty(listParentData))
                        {
                            if (!DAOWorker.HisBloodTypeDAO.UpdateList(listParentData))
                                throw new Exception("Cap nhat IS_LEAF du lieu parent that bai. Ket thuc xu ly. Rollback du lieu");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                if (this.recentParent != null)
                {
                    DAOWorker.HisBloodTypeDAO.Update(this.recentParent);
                }
                if (this.recentHisBloodType != null)
                {
                    DAOWorker.HisBloodTypeDAO.Truncate(this.recentHisBloodType);
                    new HisServiceTruncate(param).Truncate(this.recentHisBloodType.SERVICE_ID);
                }
                if (IsNotNullOrEmpty(this.recentListHisBloodType))
                {
                    DAOWorker.HisBloodTypeDAO.TruncateList(this.recentListHisBloodType);
                    new HisServiceTruncate(param).TruncateListId(this.recentListHisBloodType.Select(s => s.SERVICE_ID).ToList());
                }
                if (IsNotNullOrEmpty(this.recentListParent))
                {
                    DAOWorker.HisBloodTypeDAO.UpdateList(this.recentListParent);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
