using AutoMapper;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBloodType;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBlood
{
    partial class HisBloodGet : BusinessBase
    {
        private const string BLOOD_TYPE_PREFIX = "T_";
        private const string BLOOD_PREFIX = "B_";

        internal List<HisBloodInStockSDO> GetInStockBloodWithTypeTree(HisBloodStockViewFilter filter)
        {
            try
            {
                List<HisBloodInStockSDO> inStockBloods = this.GetInStockBlood(filter);
                List<HIS_BLOOD_TYPE> bloodTypes = new HisBloodTypeGet().Get(new HisBloodTypeFilterQuery());

                List<HisBloodInStockSDO> list = this.GetBloodWithTypeTree(inStockBloods, bloodTypes);

                return list;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        private List<HisBloodInStockSDO> GetBloodWithTypeTree(List<HisBloodInStockSDO> inStockBloods, List<HIS_BLOOD_TYPE> bloodTypes)
        {
            try
            {
                List<HisBloodInStockSDO> result = null;
                if (inStockBloods != null && inStockBloods.Count > 0)
                {
                    result = new List<HisBloodInStockSDO>();
                    Mapper.CreateMap<HisBloodInStockSDO, HisBloodInStockSDO>();
                    foreach (HisBloodInStockSDO sdo in inStockBloods)
                    {
                        sdo.ParentNodeId = BLOOD_TYPE_PREFIX + sdo.BloodTypeId + "_" + sdo.BloodAboCode + "_" + sdo.BloodRhCode;
                        sdo.NodeId = BLOOD_PREFIX + sdo.Id + "_" + sdo.BloodAboCode + "_" + sdo.BloodRhCode;
                        sdo.isTypeNode = false;

                        long dateNow = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd"));
                        if (dateNow == 0)
                        {
                            dateNow = 99999999;
                        }

                        long? ExpiredDate = null;
                        if (sdo.ExpiredDate.HasValue)
                        {
                            ExpiredDate = Inventec.Common.TypeConvert.Parse.ToInt64(sdo.ExpiredDate.ToString().Substring(0, 8));
                        }
                        if (!sdo.ExpiredDate.HasValue || !ExpiredDate.HasValue || (ExpiredDate <= dateNow))
                        {
                            sdo.ExpiredDaysLeft = null;
                        }
                        else if (sdo.ExpiredDate.HasValue && ExpiredDate >= dateNow)
                        {
                            DateTime ExpiredDateD = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sdo.ExpiredDate.Value) ?? DateTime.Now;
                            DateTime NowDate = DateTime.Now;

                            var timeSpan = ExpiredDateD - NowDate;
                            long day = (int)timeSpan.TotalDays + 1;
                            sdo.ExpiredDaysLeft = day;
                        }
                        result.Add(sdo);
                    }

                    var resultTmp = new List<HisBloodInStockSDO>();
                    foreach (var sdo in result)
                    {
                        HIS_BLOOD_TYPE type = bloodTypes.FirstOrDefault(o => o.ID == sdo.BloodTypeId);
                        string bloodTypeNodeId = BLOOD_TYPE_PREFIX + sdo.BloodTypeId;
                        //neu node nay chua duoc add vao danh sach
                        HisBloodInStockSDO bloodTypeParentNode = null;
                        if (!resultTmp.Exists(o => o.NodeId == bloodTypeNodeId))
                        {
                            if (type != null)
                            {
                                // Xây dựng dữ liệu cho loại máu
                                bloodTypeParentNode = new HisBloodInStockSDO();
                                bloodTypeParentNode.BloodTypeId = type.ID;
                                bloodTypeParentNode.BloodTypeCode = type.BLOOD_TYPE_CODE;
                                bloodTypeParentNode.BloodTypeName = type.BLOOD_TYPE_NAME;
                                bloodTypeParentNode.ParentNodeId = type.PARENT_ID.HasValue ? BLOOD_TYPE_PREFIX + type.PARENT_ID : null;
                                bloodTypeParentNode.NodeId = BLOOD_TYPE_PREFIX + type.ID;
                                bloodTypeParentNode.Amount = inStockBloods.Where(o => o.BloodTypeId == type.ID).Sum(o => o.Amount ?? 0);
                                bloodTypeParentNode.isTypeNode = true;
                                bloodTypeParentNode.MediStockId = null;//set null tranh bi set sai du lieu khi dung mapper (vi trong HIS_MATERIAL_TYPE ko co MEDI_STOCK_ID)

                                resultTmp.Add(bloodTypeParentNode);
                            }
                        }
                        //neu node nay chua duoc add vao danh sach
                        HisBloodInStockSDO bloodTypeNode = null;
                        if (!resultTmp.Exists(o => o.NodeId == sdo.ParentNodeId))
                        {
                            if (type != null)
                            {
                                // Xây dựng dữ liệu cho nhóm máu
                                bloodTypeNode = new HisBloodInStockSDO();
                                bloodTypeNode.BloodTypeId = type.ID;
                                bloodTypeNode.BloodTypeCode = type.BLOOD_TYPE_CODE;
                                bloodTypeNode.BloodTypeName = type.BLOOD_TYPE_NAME;
                                bloodTypeNode.BloodAboCode = sdo.BloodAboCode;
                                bloodTypeNode.BloodRhCode = sdo.BloodRhCode;
                                bloodTypeNode.ParentNodeId = BLOOD_TYPE_PREFIX + type.ID;
                                bloodTypeNode.NodeId = BLOOD_TYPE_PREFIX + type.ID + "_" + sdo.BloodAboCode + "_" + sdo.BloodRhCode;
                                bloodTypeNode.Amount = result.Where(o => o.ParentNodeId == bloodTypeNode.NodeId).Sum(o => o.Amount ?? 0);
                                bloodTypeNode.isTypeNode = true;
                                bloodTypeNode.MediStockId = null;//set null tranh bi set sai du lieu khi dung mapper (vi trong HIS_MATERIAL_TYPE ko co MEDI_STOCK_ID)

                                resultTmp.Add(bloodTypeNode);
                            }
                        }
                    }
                    result.AddRange(resultTmp);
                    if (IsNotNullOrEmpty(result))
                    {
                        result = result.OrderBy(item => item.ExpiredDate ?? 999999999999).ToList();
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        private List<HisBloodInStockSDO> GetInStockBlood(HisBloodStockViewFilter filter)
        {
            List<HisBloodInStockSDO> result = null;
            HisBloodViewFilterQuery bloodViewFilter = new HisBloodViewFilterQuery();
            bloodViewFilter.ORDER_FIELD = "BLOOD_CODE";
            bloodViewFilter.ORDER_DIRECTION = "ASC";
            bloodViewFilter.MEDI_STOCK_IDs = filter.MEDI_STOCK_IDs;
            bloodViewFilter.IS_ACTIVE = filter.IS_ACTIVE;
            bloodViewFilter.BLOOD_TYPE_ID = filter.BLOOD_TYPE_ID;
            bloodViewFilter.IDs = filter.IDs;
            bloodViewFilter.EXPIRED_DATE_FROM = filter.EXPIRED_DATE_FROM;
            bloodViewFilter.EXPIRED_DATE_TO = filter.EXPIRED_DATE_TO;

            List<V_HIS_BLOOD> vBloods = new HisBloodGet(param).GetView(bloodViewFilter);
            if (IsNotNullOrEmpty(vBloods))
            {
                result = new List<HisBloodInStockSDO>();

                foreach (V_HIS_BLOOD blood in vBloods)
                {
                    HisBloodInStockSDO sdo = new HisBloodInStockSDO();
                    sdo.Id = blood.ID;
                    sdo.BloodTypeId = blood.BLOOD_TYPE_ID;
                    sdo.BloodTypeCode = blood.BLOOD_TYPE_CODE;
                    sdo.BloodTypeName = blood.BLOOD_TYPE_NAME;
                    sdo.MediStockId = blood.MEDI_STOCK_ID;
                    sdo.ParentId = blood.PARENT_ID;
                    sdo.ServiceId = blood.SERVICE_ID;
                    sdo.Volume = blood.VOLUME;
                    sdo.Amount = 1;
                    sdo.BloodCode = blood.BLOOD_CODE;
                    sdo.Volume = blood.VOLUME;
                    sdo.ExpiredDate = blood.EXPIRED_DATE;
                    sdo.PackageNumber = blood.PACKAGE_NUMBER;
                    sdo.SupplierName = blood.SUPPLIER_NAME;
                    sdo.BloodAboCode = blood.BLOOD_ABO_CODE;
                    sdo.BloodRhCode = blood.BLOOD_RH_CODE;
                    sdo.PackingTime = blood.PACKING_TIME;
                    result.Add(sdo);
                }

                //Thuc hien phan trang lai theo du lieu param tu client (do du lieu ko duoc phan trang duoi tang DAO)
                int start = param.Start.HasValue ? param.Start.Value : 0;
                int limit = param.Limit.HasValue ? param.Limit.Value : Int32.MaxValue;
                param.Count = result.Count;
                return result.Skip(start).Take(limit).ToList();
            }
            return result;
        }
    }
}
