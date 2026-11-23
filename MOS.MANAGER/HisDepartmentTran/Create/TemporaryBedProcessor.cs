using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using MOS.ServicePaty;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.DateTime;
using MOS.MANAGER.HisSereServ.BedTemp;

namespace MOS.MANAGER.HisDepartmentTran.Create
{
    class TemporaryBedProcessor : BusinessBase
    {
        private MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocator bedTempAllocator;

        internal TemporaryBedProcessor()
            : base()
        {
        }

        internal TemporaryBedProcessor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Tinh so luong giuong tam tinh cho khoa chuyen di khi chuyen khoa.
        /// Tra ve true neu xu ly thanh cong (ke ca truong hop khong co gi de xu ly),
        /// false neu that bai - nghiep vu goi PHAI kiem tra ket qua nay.
        /// </summary>
        public bool Run(HisDepartmentTranSDO data, HIS_TREATMENT treatment, WorkPlaceSDO workPlace)
        {
            bool flag = false;
            try
            {
                if (BedTempAllocator.CanRun(treatment))
                {
                    return RunAllocator(data, treatment);
                }
                if (treatment != null && treatment.CLINICAL_IN_TIME.HasValue && treatment.TDL_TREATMENT_TYPE_ID == 3 && treatment.IS_OLD_TEMP_BED != 1 && HisSereServCFG.IS_USING_BED_TEMP)
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string item = "UPDATE HIS_BED_LOG B SET B.FINISH_TIME = :" + SqlBind.AddP(dictionary, data.Time) + " WHERE B.FINISH_TIME IS NULL AND EXISTS (SELECT 1 FROM HIS_SERVICE_REQ REQ WHERE REQ.BED_LOG_ID = B.ID AND REQ.REQUEST_DEPARTMENT_ID = :" + SqlBind.AddP(dictionary, workPlace.DepartmentId) + ")";
                    list.Add(item);
                    HisSereServView16FilterQuery hisSereServView16FilterQuery = new HisSereServView16FilterQuery();
                    hisSereServView16FilterQuery.TREATMENT_ID = treatment.ID;
                    hisSereServView16FilterQuery.SERVICE_TYPE_ID = 8L;
                    hisSereServView16FilterQuery.AMOUNT_TEMP = 0L;
                    hisSereServView16FilterQuery.HAS_AMOUNT_TEMP = true;
                    hisSereServView16FilterQuery.HAS_BED_LOG_ID = true;
                    hisSereServView16FilterQuery.REQUEST_DEPARTMENT_ID = workPlace.DepartmentId;
                    List<V_HIS_SERE_SERV_16> view = new HisSereServGet().GetView16(hisSereServView16FilterQuery);
                    if (IsNotNullOrEmpty(view))
                    {
                        long value = Get.StartDay(treatment.CLINICAL_IN_TIME.Value).Value;
                        long value2 = Get.StartDay(data.Time).Value;
                        foreach (V_HIS_SERE_SERV_16 item3 in view)
                        {
                            long value3 = Get.EndDay(item3.INTRUCTION_TIME).Value;
                            long time = ((value3 > data.Time) ? (data.Time - data.Time % 100) : value3);
                            DateTime value4 = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time).Value;
                            long value5 = Get.StartDay(item3.START_TIME.Value).Value;
                            long time2 = item3.INTRUCTION_TIME - item3.INTRUCTION_TIME % 100;
                            DateTime value6 = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time2).Value;
                            if (value5 == value && value5 == value2)
                            {
                                if ((value4 - value6).TotalHours < 4.0)
                                {
                                    item3.AMOUNT_TEMP = 0m;
                                }
                                else
                                {
                                    item3.AMOUNT_TEMP = 0.5m;
                                }
                            }
                            else if ((value5 == value && value5 < value2) || value5 > value)
                            {
                                if (item3.IS_EMERGENCY != 1)
                                {
                                    if ((value4 - value6).TotalHours < 24.0)
                                    {
                                        item3.AMOUNT_TEMP = 0.5m;
                                    }
                                    else
                                    {
                                        item3.AMOUNT_TEMP = 1m;
                                    }
                                }
                                else if ((value4 - value6).TotalHours < 4.0)
                                {
                                    item3.AMOUNT_TEMP = 0m;
                                }
                                else if ((value4 - value6).TotalHours < 24.0 && (value4 - value6).TotalHours >= 4.0)
                                {
                                    item3.AMOUNT_TEMP = 0.5m;
                                }
                                else
                                {
                                    item3.AMOUNT_TEMP = 1;
                                }
                            }
                            decimal? aMOUNT_TEMP = item3.AMOUNT_TEMP;
                            if ((aMOUNT_TEMP.GetValueOrDefault() > 0m) & aMOUNT_TEMP.HasValue)
                            {
                                string item2 = "UPDATE HIS_SERE_SERV SET AMOUNT_TEMP = :" + SqlBind.AddP(dictionary, item3.AMOUNT_TEMP.Value) + " WHERE ID = :" + SqlBind.AddP(dictionary, item3.ID);
                                list.Add(item2);
                            }
                        }
                    }
                    if (IsNotNullOrEmpty(list) && !DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        throw new Exception("Cap nhat lai thoi gian ket thuc giuong + so luong giuong tam that bai");
                    }
                }
                flag = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                flag = false;
            }
            return flag;
        }

        /// <summary>
        /// Chay bo phan bo ngay giuong theo BB 2885 o che do tam tinh (muc B.3.1.1).
        /// Gio ra = gio chuyen khoa; ket qua / hinh thuc ket thuc = chua co (khong ap dung quy tac cong 1 ngay).
        /// Canh bao cua bo phan bo khong chan nghiep vu chuyen khoa
        /// </summary>
        private bool RunAllocator(HisDepartmentTranSDO data, HIS_TREATMENT treatment)
        {
            this.bedTempAllocator = new MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocator(param);

            MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocateParam allocateParam
                = new MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocateParam();
            allocateParam.Treatment = treatment;
            allocateParam.Mode = MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocateMode.Temporary;
            allocateParam.OutTime = data.Time;
            allocateParam.IsPreview = false;
            //Chuyen khoa duoc phep ke cong kham cho khoa cap cuu (muc B.3.1.1 buoc 5)
            allocateParam.AllowCreateExamService = true;

            MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocateResult allocateResult
                = this.bedTempAllocator.Run(allocateParam);

            if (allocateResult != null && allocateResult.Warnings != null)
            {
                allocateResult.Warnings.ForEach(o => LogSystem.Warn("Tinh tien giuong khi chuyen khoa: " + o));
            }

            return allocateResult != null && allocateResult.Success;
        }

        /// <summary>
        /// Hoan tac phan ghi cua bo phan bo (neu co)
        /// </summary>
        internal void RollbackData()
        {
            if (this.bedTempAllocator != null)
            {
                this.bedTempAllocator.RollbackData();
            }
        }
    }
}
