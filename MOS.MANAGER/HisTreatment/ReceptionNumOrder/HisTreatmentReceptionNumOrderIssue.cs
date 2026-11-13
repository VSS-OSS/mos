using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.ReceptionNumOrder
{
    /// <summary>
    /// Cap so thu tu (STT) tiep don theo phong tiep don.
    /// - Moi phong tiep don dung dai so rieng, cac phong cung ma dai so (NUM_ORDER_RANGE_CODE) dung chung mot dai.
    /// - Dai so dem lai tu so bat dau (NUM_ORDER_FROM, de trong la 1) moi ngay, ngay lay theo may chu CSDL (SYSDATE).
    /// - Tang bo dem (HIS_ORDINAL TYPE = 29) va ghi STT vao HIS_TREATMENT do PKG_RECEPTION_NUM_ORDER.PRO_ISSUE
    ///   thuc hien trong cung mot giao dich, loi thi thu tuc tu rollback (bo dem khong tang).
    /// Noi goi phai dat o buoc cuoi cung con rollback duoc cua nghiep vu tiep don (truoc thanh toan dien tu),
    /// cap so that bai thi rollback toan bo du lieu tiep don.
    /// </summary>
    class HisTreatmentReceptionNumOrderIssue : BusinessBase
    {
        internal HisTreatmentReceptionNumOrderIssue()
            : base()
        {

        }

        internal HisTreatmentReceptionNumOrderIssue(CommonParam paramIssue)
            : base(paramIssue)
        {

        }

        /// <summary>
        /// Cap STT tiep don cho ho so vua tiep don tai phong lam viec requestRoomId.
        /// Tra ve true neu khong thuoc dien cap so (tat cau hinh, khong co ho so, phong lam viec khong phai phong tiep don)
        /// hoac cap so thanh cong (da gan RECEPTION_NUM_ORDER, RECEPTION_ROOM_ID, RECEPTION_RANGE_CODE vao treatment).
        /// Tra ve false neu cap so that bai (da set message), noi goi phai rollback du lieu tiep don.
        /// </summary>
        /// <param name="treatment">Ho so dieu tri vua tao (chinh doi tuong tra ve client)</param>
        /// <param name="requestRoomId">Phong lam viec (HIS_ROOM.ID) khi luu tiep don</param>
        /// <returns></returns>
        internal bool Run(HIS_TREATMENT treatment, long requestRoomId)
        {
            bool result = false;
            try
            {
                if (!this.IsApplied(treatment, requestRoomId))
                {
                    return true;
                }

                long? numOrder = this.Issue(treatment.ID, requestRoomId);
                if (!numOrder.HasValue || numOrder.Value <= 0)
                {
                    LogSystem.Error("Cap so thu tu tiep don that bai. TreatmentId: " + treatment.ID + ", RequestRoomId: " + requestRoomId + ", NumOrder: " + numOrder);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CapSoThuTuTiepDonThatBai);
                    return false;
                }

                //Thu tuc da cap so va commit, chi con gan lai ket qua vao ho so tra ve client
                this.PassResult(treatment, numOrder.Value, requestRoomId);
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CapSoThuTuTiepDonThatBai);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Kiem tra co thuoc dien cap STT tiep don hay khong
        /// </summary>
        private bool IsApplied(HIS_TREATMENT treatment, long requestRoomId)
        {
            //Khong bat cau hinh thi xu ly nhu hien tai
            if (!HisTreatmentCFG.IS_ISSUE_RECEPTION_NUM_ORDER)
            {
                return false;
            }

            if (treatment == null || treatment.ID <= 0)
            {
                LogSystem.Warn("Khong co thong tin ho so dieu tri, khong cap so thu tu tiep don. RequestRoomId: " + requestRoomId);
                return false;
            }

            //Phong lam viec khong phai phong tiep don (khong co HIS_RECEPTION_ROOM co ROOM_ID = phong lam viec) thi khong cap so
            List<V_HIS_RECEPTION_ROOM> receptionRooms = HisReceptionRoomCFG.DATA;
            if (receptionRooms == null || !receptionRooms.Any(o => o.ROOM_ID == requestRoomId))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Goi PKG_RECEPTION_NUM_ORDER.PRO_ISSUE. Tra ve null neu loi
        /// </summary>
        private long? Issue(long treatmentId, long roomId)
        {
            long? result = null;
            string storedSql = "PKG_RECEPTION_NUM_ORDER.PRO_ISSUE";
            try
            {
                //Tham so duoc gan theo vi tri, thu tu phai dung thu tu khai bao cua thu tuc
                OracleParameter treatmentIdPar = new OracleParameter("P_TREATMENT_ID", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = treatmentId
                };
                OracleParameter roomIdPar = new OracleParameter("P_ROOM_ID", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = roomId
                };
                OracleParameter numOrderPar = new OracleParameter("P_NUM_ORDER", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, treatmentIdPar, roomIdPar, numOrderPar))
                {
                    result = (long?)resultHolder;
                }
                else
                {
                    LogSystem.Error("Goi " + storedSql + " that bai. TreatmentId: " + treatmentId + ", RoomId: " + roomId);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        //Xu ly ket qua tra ve khi goi procedure
        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                //P_NUM_ORDER la tham so cuoi cung
                OracleParameter outputParam = parameters != null && parameters.Length > 0 ? parameters[parameters.Length - 1] : null;
                if (outputParam != null && outputParam.Value != null && outputParam.Value != DBNull.Value)
                {
                    //Thu tuc tra NULL khi loi (gia tri null cua Oracle co ToString() la "null")
                    string raw = outputParam.Value.ToString();
                    long numOrder;
                    if (!String.IsNullOrWhiteSpace(raw) && !MOS.UTILITY.Constant.DB_NULL_STR.Equals(raw) && long.TryParse(raw, out numOrder))
                    {
                        resultHolder = numOrder;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gan STT tiep don vua cap vao ho so tra ve client (de may tram in phieu).
        /// Doc lai ho so de lay dung ma dai so tai thoi diem cap (thu tuc doc truc tiep tu HIS_RECEPTION_ROOM).
        /// So da cap thanh cong nen ham nay khong duoc nem exception
        /// </summary>
        private void PassResult(HIS_TREATMENT treatment, long numOrder, long requestRoomId)
        {
            bool isPassed = false;
            try
            {
                HIS_TREATMENT issued = new HisTreatmentGet().GetById(treatment.ID);
                if (issued != null && issued.RECEPTION_NUM_ORDER.HasValue)
                {
                    treatment.RECEPTION_NUM_ORDER = issued.RECEPTION_NUM_ORDER;
                    treatment.RECEPTION_ROOM_ID = issued.RECEPTION_ROOM_ID;
                    treatment.RECEPTION_RANGE_CODE = issued.RECEPTION_RANGE_CODE;
                    isPassed = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            //Doc lai ho so that bai thi gan theo gia tri da biet
            if (!isPassed)
            {
                LogSystem.Warn("Cap so thu tu tiep don thanh cong nhung doc lai ho so that bai. TreatmentId: " + treatment.ID + ", NumOrder: " + numOrder);
                treatment.RECEPTION_NUM_ORDER = numOrder;
                treatment.RECEPTION_ROOM_ID = requestRoomId;
            }
        }
    }
}
