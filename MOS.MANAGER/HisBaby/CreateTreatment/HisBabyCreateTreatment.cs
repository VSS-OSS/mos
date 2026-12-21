using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.Register;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisBaby.CreateTreatment
{
    /// <summary>
    /// TK-751: create the patient and the inpatient treatment of a newborn from HIS_BABY, put the baby
    /// into the bed room the mother is in (no bed), then link HIS_BABY.BABY_TREATMENT_ID.
    /// MOS has no DB transaction: every step that fails rolls back the steps before it (compensation).
    /// Side effects that cannot be rolled back (event log, CSDL 4750 check-in, EMR upload) run only at the end.
    /// </summary>
    class HisBabyCreateTreatment : BusinessBase
    {
        private HisPatientRegister hisPatientRegister;
        private HisTreatmentBedRoomCreate hisTreatmentBedRoomCreate;

        internal HisBabyCreateTreatment()
            : base()
        {
            this.Init();
        }

        internal HisBabyCreateTreatment(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisPatientRegister = new HisPatientRegister(param);
            this.hisPatientRegister.IsDeferAfterRegister = true;
            this.hisTreatmentBedRoomCreate = new HisTreatmentBedRoomCreate(param);
        }

        internal bool Run(HisBabyCreateTreatmentSDO data, ref HisBabyCreateTreatmentResultSDO resultData)
        {
            bool result = false;
            try
            {
                HIS_BABY baby = null;
                HIS_TREATMENT motherTreatment = null;
                V_HIS_ROOM requestRoom = null;
                V_HIS_BED_ROOM motherBedRoom = null;

                HisBabyCreateTreatmentCheck checker = new HisBabyCreateTreatmentCheck(param);
                HisBabyCheck babyChecker = new HisBabyCheck(param);
                bool valid = true;
                valid = valid && checker.VerifyRequireField(data, ref requestRoom);
                valid = valid && checker.HasPermission();
                valid = valid && checker.IsAllowByConfig();
                valid = valid && babyChecker.VerifyId(data.BabyId, ref baby);
                valid = valid && checker.HasNoBabyTreatment(baby);
                valid = valid && checker.IsAlive(baby);
                valid = valid && checker.HasBornTimeAndGender(baby);
                valid = valid && checker.IsValidMotherTreatment(baby, ref motherTreatment);
                valid = valid && checker.IsValidMotherBedRoom(motherTreatment, ref motherBedRoom);
                if (!valid)
                {
                    return false;
                }

                HIS_PATIENT mother = new HisPatientGet().GetById(motherTreatment.PATIENT_ID);
                //Department of the bed room the mother is in; mother not in any bed room -> department of the request room
                long departmentId = motherBedRoom != null ? motherBedRoom.DEPARTMENT_ID : requestRoom.DEPARTMENT_ID;

                HisPatientProfileSDO profile = new HisBabyProfileBuilder(param).Build(data, baby, motherTreatment, mother, departmentId, requestRoom);
                if (profile == null)
                {
                    return false;
                }

                //RegisterProfile rolls itself back when it fails
                if (!this.hisPatientRegister.RegisterProfile(profile, null, false, false))
                {
                    return false;
                }

                HIS_TREATMENT_BED_ROOM treatmentBedRoom = this.ProcessBedRoom(profile.HisTreatment, motherBedRoom);
                this.ProcessLink(baby, profile.HisTreatment);

                resultData = new HisBabyCreateTreatmentResultSDO();
                resultData.HisBaby = new HisBabyGet().GetById(baby.ID) ?? baby;
                resultData.HisPatient = profile.HisPatient;
                resultData.HisTreatment = profile.HisTreatment;
                resultData.HisPatientTypeAlter = profile.HisPatientTypeAlter;
                resultData.HisTreatmentBedRoom = treatmentBedRoom;
                result = true;

                this.RunAfterSuccess(profile, motherBedRoom);
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Put the baby into the bed room the mother is in, no bed, ADD_TIME = IN_TIME (birth time)
        /// </summary>
        private HIS_TREATMENT_BED_ROOM ProcessBedRoom(HIS_TREATMENT babyTreatment, V_HIS_BED_ROOM motherBedRoom)
        {
            if (motherBedRoom == null)
            {
                return null;
            }
            HIS_TREATMENT_BED_ROOM bedRoom = new HIS_TREATMENT_BED_ROOM();
            bedRoom.TREATMENT_ID = babyTreatment.ID;
            bedRoom.BED_ROOM_ID = motherBedRoom.ID;
            bedRoom.ADD_TIME = babyTreatment.IN_TIME;
            if (!this.hisTreatmentBedRoomCreate.Create(bedRoom))
            {
                throw new Exception("Dua tre vao buong cua me that bai. Rollback du lieu." + LogUtil.TraceData("bedRoom", bedRoom));
            }
            return bedRoom;
        }

        /// <summary>
        /// Link the baby to its treatment only while the link is still empty (compare-and-set). Two requests
        /// for the same baby at the same time (several MOS servers): only one gets the row, the other rolls back.
        /// </summary>
        private void ProcessLink(HIS_BABY baby, HIS_TREATMENT babyTreatment)
        {
            string sql = "UPDATE HIS_BABY SET BABY_TREATMENT_ID = :param1 WHERE ID = :param2 AND BABY_TREATMENT_ID IS NULL";
            int count = DAOWorker.SqlDAO.ExecuteWithCount(sql, babyTreatment.ID, baby.ID);
            if (count < 0)
            {
                throw new Exception("Cap nhat HIS_BABY.BABY_TREATMENT_ID that bai. Rollback du lieu. BABY_ID=" + baby.ID);
            }
            if (count == 0)
            {
                HIS_BABY current = new HisBabyGet().GetById(baby.ID);
                string code = current != null && current.BABY_TREATMENT_ID.HasValue
                    ? HisBabyCreateTreatmentCheck.GetTreatmentCode(current.BABY_TREATMENT_ID.Value)
                    : "";
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_TreDaCoHoSoDieuTri, code);
                throw new Exception("Tre da duoc tao ho so o yeu cau khac (BABY_TREATMENT_ID da co). Rollback du lieu. BABY_ID=" + baby.ID);
            }
            baby.BABY_TREATMENT_ID = babyTreatment.ID;
        }

        /// <summary>
        /// Everything is saved: run the side effects of RegisterProfile that were deferred, then notify when the
        /// baby has not been put into any bed room. Errors here must not roll back the saved data.
        /// </summary>
        private void RunAfterSuccess(HisPatientProfileSDO profile, V_HIS_BED_ROOM motherBedRoom)
        {
            try
            {
                this.hisPatientRegister.RunAfterRegister(profile, false);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            try
            {
                if (motherBedRoom == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_MeKhongNamBuongTreChuaVaoBuong, profile.HisTreatment.TREATMENT_CODE);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTreatmentBedRoomCreate.RollbackData();
                this.hisPatientRegister.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
