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
            bool result = false;
            try
            {
                //Chinh sach BB 2885 = 1: thay buoc tinh tam tinh hien tai bang bo phan bo (muc B.3.1.1).
                //Khac 1 -> chay tiep cong thuc hien tai ben duoi
                if (MOS.MANAGER.HisSereServ.BedTemp.BedTempAllocator.CanRun(treatment))
                {
                    return this.RunAllocator(data, treatment);
                }

                if (treatment != null && treatment.CLINICAL_IN_TIME.HasValue
                    && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU
                    && treatment.IS_OLD_TEMP_BED != Constant.IS_TRUE //chi ap dung voi cac ban ghi moi (cac ban ghi cu truoc day van ap dung co che nhu cu)
                    && HisSereServCFG.IS_USING_BED_TEMP)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    string sqlUpdateFinishTime = "UPDATE HIS_BED_LOG B SET B.FINISH_TIME = :" + SqlBind.AddP(sqlParams, data.Time)
                        + " WHERE B.FINISH_TIME IS NULL AND EXISTS (SELECT 1 FROM HIS_SERVICE_REQ REQ WHERE REQ.BED_LOG_ID = B.ID AND REQ.REQUEST_DEPARTMENT_ID = :" + SqlBind.AddP(sqlParams, workPlace.DepartmentId) + ")";
                    sqls.Add(sqlUpdateFinishTime);

                    //Lay ra cac ban ghi chi dinh giuong chua duoc xu ly cua khoa nay
                    HisSereServView16FilterQuery filter = new HisSereServView16FilterQuery();
                    filter.TREATMENT_ID = treatment.ID;
                    filter.SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;
                    filter.AMOUNT_TEMP = 0;
                    filter.HAS_AMOUNT_TEMP = true;
                    filter.HAS_BED_LOG_ID = true;
                    filter.REQUEST_DEPARTMENT_ID = workPlace.DepartmentId;

                    List<V_HIS_SERE_SERV_16> sereServs = new HisSereServGet().GetView16(filter);
                    //TK-609: no AMOUNT_TEMP for bed services having bed amount group
                    if (IsNotNullOrEmpty(sereServs))
                    {
                        sereServs = sereServs.Where(o => !MOS.MANAGER.HisBedLog.HisBedLogUtil.IsBedAmountGroupService(o.SERVICE_ID)).ToList();
                    }

                    if (IsNotNullOrEmpty(sereServs))
                    {
                        //Ngay nhap vien
                        long dateN = Inventec.Common.DateTime.Get.StartDay(treatment.CLINICAL_IN_TIME.Value).Value;
                        //Ngay chuyen khoa
                        long dateH = Inventec.Common.DateTime.Get.StartDay(data.Time).Value;

                        foreach (V_HIS_SERE_SERV_16 s in sereServs)
                        {
                            long finishDateInstructionTime = Inventec.Common.DateTime.Get.EndDay(s.INTRUCTION_TIME).Value;
                            
                            //So sanh cuoi ngay cua thoi gian chi dinh va thoi gian hien tai, thoi gian nao nho hon thi lay thoi gian do de tinh toan
                            //Chi lay den don vi phut, ko lay don vi giay (vì BHYT ko lay giay)
                            long tmp = finishDateInstructionTime > data.Time ? (data.Time - data.Time%100) : finishDateInstructionTime;
                            DateTime x = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(tmp).Value;
                            
                            //Ngay vao giuong
                            long dateG = Inventec.Common.DateTime.Get.StartDay(s.START_TIME.Value).Value;

                            long itmp = s.INTRUCTION_TIME - s.INTRUCTION_TIME % 100; //Chi lay den don vi phut, ko lay don vi giay (vì BHYT ko lay giay)
                            DateTime i = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(itmp).Value;

                            //Neu ngay nam giuong = ngay nhap vien
                            if (dateG == dateN && dateG == dateH)
                            {
                                if ((x - i).TotalHours < BhytConstant.CLINICAL_TIME_FOR_EMERGENCY)
                                {
                                    s.AMOUNT_TEMP = 0;
                                }
                                else
                                {
                                    s.AMOUNT_TEMP = 0.5m;
                                }
                            }
                            else if ((dateG == dateN && dateG < dateH) || (dateG > dateN))
                            {
                                //Neu khoa chi dinh ko phai la khoa cap cuu
                                if (s.IS_EMERGENCY != Constant.IS_TRUE)
                                {
                                    if ((x - i).TotalHours < 24)
                                    {
                                        s.AMOUNT_TEMP = 0.5m;
                                    }
                                    else
                                    {
                                        s.AMOUNT_TEMP = 1m;
                                    }
                                }
                                else
                                {
                                    if ((x - i).TotalHours < BhytConstant.CLINICAL_TIME_FOR_EMERGENCY)
                                    {
                                        s.AMOUNT_TEMP = 0;
                                    }
                                    else if ((x - i).TotalHours < 24 && (x - i).TotalHours >= BhytConstant.CLINICAL_TIME_FOR_EMERGENCY)
                                    {
                                        s.AMOUNT_TEMP = 0.5m;
                                    }
                                    else
                                    {
                                        s.AMOUNT_TEMP = 1;
                                    }
                                }
                            }

                            //Neu co thay doi so luong thi tao sql de cap nhat lai vao DB
                            if (s.AMOUNT_TEMP > 0)
                            {
                                string sql = "UPDATE HIS_SERE_SERV SET AMOUNT_TEMP = :" + SqlBind.AddP(sqlParams, s.AMOUNT_TEMP.Value) + " WHERE ID = :" + SqlBind.AddP(sqlParams, s.ID);
                                sqls.Add(sql);
                            }
                        }
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Cap nhat lai thoi gian ket thuc giuong + so luong giuong tam that bai");
                    }
                }

                //Thanh cong, ke ca truong hop khong thoa dieu kien xu ly (khong co gi de lam)
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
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
