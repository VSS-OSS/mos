using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update
{
    /// <summary>
    /// Ghi ket qua dong bo ket thuc dieu tri CSDL 4750 vao nhom cot CSDL4750_FINISH_* cua HIS_TREATMENT.
    /// CSDL4750_FINISH_TIME lay theo gio server (yyyyMMddHHmmss). Chi cap nhat CSDL4750_FINISH_URL khi co truyen len.
    /// </summary>
    class HisTreatmentUpdateCsdl4750FinishInfo : BusinessBase
    {
        internal HisTreatmentUpdateCsdl4750FinishInfo(CommonParam param)
            : base(param)
        {

        }

        internal bool UpdateCsdl4750FinishInfo(List<HisTreatmentCsdl4750FinishSDO> datas)
        {
            bool result = false;
            try
            {
                if (!IsNotNullOrEmpty(datas))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    return false;
                }

                int successCount = 0;
                int failCount = 0;

                //Best-effort: moi ho so xu ly doc lap, 1 ho so loi KHONG dung va KHONG anh huong ho so khac.
                //Dung CommonParam rieng cho tung ho so de co loi validate khong lan sang ho so khac va khong lam rollback ca lo.
                foreach (HisTreatmentCsdl4750FinishSDO data in datas)
                {
                    long treatmentId = data != null ? data.TreatmentId : 0;
                    try
                    {
                        CommonParam itemParam = new CommonParam();
                        HIS_TREATMENT treatment = null;
                        HisTreatmentCheck checker = new HisTreatmentCheck(itemParam);

                        if (!this.VerifyRequireField(data, itemParam) || !checker.VerifyId(data.TreatmentId, ref treatment))
                        {
                            failCount++;
                            LogSystem.Warn("CSDL4750_FINISH: bo qua ho so khong hop le. TreatmentId: " + treatmentId);
                            continue;
                        }

                        long now = Inventec.Common.DateTime.Get.Now().Value;
                        bool executed;
                        if (!string.IsNullOrWhiteSpace(data.FinishUrl))
                        {
                            executed = DAOWorker.SqlDAO.Execute(
                                "UPDATE HIS_TREATMENT SET CSDL4750_FINISH_RESULT = :param1, CSDL4750_FINISH_DESC = :param2, CSDL4750_FINISH_TIME = :param3, CSDL4750_FINISH_URL = :param4 WHERE ID = :param5",
                                data.FinishResult, data.Description, now, data.FinishUrl, treatment.ID);
                        }
                        else
                        {
                            executed = DAOWorker.SqlDAO.Execute(
                                "UPDATE HIS_TREATMENT SET CSDL4750_FINISH_RESULT = :param1, CSDL4750_FINISH_DESC = :param2, CSDL4750_FINISH_TIME = :param3 WHERE ID = :param4",
                                data.FinishResult, data.Description, now, treatment.ID);
                        }

                        if (!executed)
                        {
                            failCount++;
                            LogSystem.Error("CSDL4750_FINISH: update that bai. TreatmentId: " + treatment.ID);
                            continue;
                        }

                        successCount++;
                    }
                    catch (Exception exItem)
                    {
                        //Nuot loi tung ho so, KHONG set param.HasException de khong rollback/khong anh huong ho so khac
                        failCount++;
                        LogSystem.Error("CSDL4750_FINISH: loi cap nhat 1 ho so (bo qua, tiep tuc ho so khac). TreatmentId: " + treatmentId, exItem);
                    }
                }

                LogSystem.Info(string.Format("CSDL4750_FINISH: cap nhat xong. Thanh cong: {0}, That bai: {1}", successCount, failCount));
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        private bool VerifyRequireField(HisTreatmentCsdl4750FinishSDO data, CommonParam itemParam)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(itemParam, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Error(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                itemParam.HasException = true;
            }
            return valid;
        }
    }
}
