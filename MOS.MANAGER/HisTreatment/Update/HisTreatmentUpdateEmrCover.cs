using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEmrCoverType;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update
{
    class HisTreatmentUpdateEmrCover : BusinessBase
    {
        internal HisTreatmentUpdateEmrCover()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentUpdateEmrCover(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(HisTreatmentEmrCoverSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && (!String.IsNullOrWhiteSpace(data.TreatmentCode) || checker.VerifyId(data.TreatmentId, ref raw));
                valid = valid && (String.IsNullOrWhiteSpace(data.TreatmentCode) || checker.IsVerifyTreatmentCode(data.TreatmentCode, ref raw));
                if (valid && data.EmrCoverTypeId <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("EmrCoverTypeId invalid");
                }
                //Loai vo phai ton tai va dang hoat dong.
                //Luu y: may tram (MediRecordProcessor) va phan mem EMR gui EMR_COVER_TYPE_TAG (gia tri LoaiBenhAnEMR) vao EmrCoverTypeId,
                //khong phai ID. Vien co the khai loai vo tuy bien co TAG khac ID va khoa dong chuan cung so.
                //=> Chap nhan neu co loai vo DANG HOAT DONG co ID hoac TAG bang gia tri gui len; chi chan khi khong co dong nao nhu vay.
                if (valid)
                {
                    HIS_EMR_COVER_TYPE coverType = new MOS.MANAGER.HisEmrCoverType.HisEmrCoverTypeGet().GetById(data.EmrCoverTypeId);
                    bool isActiveById = coverType != null && coverType.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                    if (!isActiveById)
                    {
                        MOS.MANAGER.HisEmrCoverType.HisEmrCoverTypeFilterQuery coverFilter = new MOS.MANAGER.HisEmrCoverType.HisEmrCoverTypeFilterQuery();
                        coverFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        List<HIS_EMR_COVER_TYPE> actives = new MOS.MANAGER.HisEmrCoverType.HisEmrCoverTypeGet().Get(coverFilter);
                        bool isActiveByTag = actives != null && actives.Exists(o => o.EMR_COVER_TYPE_TAG == data.EmrCoverTypeId);
                        if (!isActiveByTag)
                        {
                            if (coverType == null)
                            {
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_LoaiVoBenhAnKhongTonTai);
                                LogSystem.Warn("EmrCoverTypeId khong ton tai (theo ID va TAG): " + data.EmrCoverTypeId);
                            }
                            else
                            {
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_LoaiVoBenhAnDangBiKhoa, coverType.EMR_COVER_TYPE_NAME);
                            }
                            return false;
                        }
                    }
                }
                if (valid)
                {
                    HIS_EMR_COVER_TYPE emrCoverType = new HisEmrCoverTypeGet().GetById(data.EmrCoverTypeId);
                    if (emrCoverType == null || emrCoverType.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        HisEmrCoverTypeFilterQuery filter = new HisEmrCoverTypeFilterQuery();
                        filter.IS_ACTIVE = Constant.IS_TRUE;
                        List<HIS_EMR_COVER_TYPE> activeTypes = new HisEmrCoverTypeGet().Get(filter);
                        if (activeTypes == null || !activeTypes.Exists(o => o.EMR_COVER_TYPE_TAG == data.EmrCoverTypeId))
                        {
                            if (emrCoverType == null)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_LoaiVoBenhAnKhongTonTai);
                                LogSystem.Warn("EmrCoverTypeId khong ton tai (theo ID va TAG): " + data.EmrCoverTypeId);
                            }
                            else
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_LoaiVoBenhAnDangBiKhoa, emrCoverType.EMR_COVER_TYPE_NAME);
                            }
                            return false;
                        }
                    }
                }
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string pEmrCoverTypeId = SqlBind.AddP(sqlParams, data.EmrCoverTypeId);
                    if (raw.MEDI_RECORD_ID.HasValue)
                    {
                        string pMediRecordId = SqlBind.AddP(sqlParams, raw.MEDI_RECORD_ID.Value);
                        string sqlTreatment = String.Format("UPDATE HIS_TREATMENT SET EMR_COVER_TYPE_ID = :{0} WHERE MEDI_RECORD_ID = :{1} ", pEmrCoverTypeId, pMediRecordId);
                        string sqlMediRecord = String.Format("UPDATE HIS_MEDI_RECORD SET EMR_COVER_TYPE_ID = :{0} WHERE ID = :{1} ", pEmrCoverTypeId, pMediRecordId);
                        sqls.Add(sqlTreatment);
                        sqls.Add(sqlMediRecord);
                    }
                    else
                    {
                        string sqlTreatment = String.Format("UPDATE HIS_TREATMENT SET EMR_COVER_TYPE_ID = :{0} WHERE ID = :{1} ", pEmrCoverTypeId, SqlBind.AddP(sqlParams, raw.ID));
                        sqls.Add(sqlTreatment);
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Update EMR_COVER_TYPE_ID cho HIS_TREATMENT, MEDI_RECORD_ID that bai.");
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
