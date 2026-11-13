using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.Sql;
using MOS.MANAGER.Base;
using MOS.SDO;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqGet : GetBase
    {
        /// <summary>
        /// Lay danh sach y lenh Can lam sang (CLS) phuc vu chuc nang Dieu phoi CLS.
        /// Goi thu tuc PRO_GET_SERVICE_REQ_CLS (tra ve mot con tro ket qua - RefCursor)
        /// va anh xa sang danh sach HisServiceReqGetServiceReqCLSSDO.
        /// Sau khi lay du lieu, voi cac y lenh WARNING = 3 chua co huong giai quyet / nguoi xu ly
        /// se tao ban tin canh bao HIS_ALERT gui ve khoa xu ly (khong lam thay doi du lieu tra ve).
        /// </summary>
        internal List<HisServiceReqGetServiceReqCLSSDO> GetServiceReqCLS(HisServiceReqViewFilterQuery filter)
        {
            List<HisServiceReqGetServiceReqCLSSDO> result = new List<HisServiceReqGetServiceReqCLSSDO>();
            try
            {
                if (filter == null || !filter.INTRUCTION_DATE_FROM.HasValue || !filter.INTRUCTION_DATE_TO.HasValue || !filter.REQUEST_ROOM_ID.HasValue)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return null;
                }

                const string storedSql = "PRO_GET_SERVICE_REQ_CLS";

                //Thu tu tham so phai trung voi khai bao cua thu tuc (binding theo vi tri)
                OracleParameter fromPar = new OracleParameter("P_INTRUCTION_DATE_FROM", OracleDbType.Int64, ParameterDirection.Input);
                fromPar.Value = filter.INTRUCTION_DATE_FROM.Value;
                OracleParameter toPar = new OracleParameter("P_INTRUCTION_DATE_TO", OracleDbType.Int64, ParameterDirection.Input);
                toPar.Value = filter.INTRUCTION_DATE_TO.Value;
                OracleParameter treatmentCodePar = new OracleParameter("P_TREATMENT_CODE", OracleDbType.NVarchar2, ParameterDirection.Input);
                treatmentCodePar.Value = string.IsNullOrWhiteSpace(filter.TREATMENT_CODE) ? (object)DBNull.Value : filter.TREATMENT_CODE.Trim();
                OracleParameter patientCodePar = new OracleParameter("P_PATIENT_CODE", OracleDbType.NVarchar2, ParameterDirection.Input);
                patientCodePar.Value = string.IsNullOrWhiteSpace(filter.PATIENT_CODE) ? (object)DBNull.Value : filter.PATIENT_CODE.Trim();
                OracleParameter patientNamePar = new OracleParameter("P_PATIENT_NAME", OracleDbType.NVarchar2, ParameterDirection.Input);
                patientNamePar.Value = string.IsNullOrWhiteSpace(filter.PATIENT_NAME) ? (object)DBNull.Value : filter.PATIENT_NAME.Trim();
                OracleParameter requestRoomIdPar = new OracleParameter("P_REQUEST_ROOM_ID", OracleDbType.Int64, ParameterDirection.Input);
                requestRoomIdPar.Value = filter.REQUEST_ROOM_ID.Value;
                OracleParameter cursorPar = SqlExecuteUnmanaged.CreateCursorParameter("P_CURSOR");

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStoredUnmanagedNonQuery(this.MapServiceReqCLSCursor, ref resultHolder, storedSql,
                    fromPar, toPar, treatmentCodePar, patientCodePar, patientNamePar, requestRoomIdPar, cursorPar))
                {
                    if (resultHolder != null)
                    {
                        result = (List<HisServiceReqGetServiceReqCLSSDO>)resultHolder;
                    }
                }

                //Sap xep theo trang thai chi so xet nghiem (WARNING) tu cao toi thap (null xep thap nhat),
                //sau do theo thoi gian y lenh (INTRUCTION_DATE) giam dan
                if (result != null && result.Count > 0)
                {
                    result = result
                        .OrderByDescending(o => o.WARNING.HasValue ? o.WARNING.Value : long.MinValue)
                        .ThenByDescending(o => o.INTRUCTION_DATE.HasValue ? o.INTRUCTION_DATE.Value : long.MinValue)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Anh xa con tro ket qua (RefCursor) tra ve tu PRO_GET_SERVICE_REQ_CLS thanh danh sach SDO.
        /// Con tro la tham so cuoi cung (index 6) trong danh sach tham so truyen vao.
        /// </summary>
        private void MapServiceReqCLSCursor(ref object resultHolder, OracleDataReader dataReader, params OracleParameter[] parameters)
        {
            List<HisServiceReqGetServiceReqCLSSDO> list = new List<HisServiceReqGetServiceReqCLSSDO>();
            try
            {
                OracleParameter cursorPar = parameters[parameters.Length - 1];
                if (cursorPar != null && cursorPar.Value != null && cursorPar.Value != DBNull.Value)
                {
                    OracleRefCursor refCursor = (OracleRefCursor)cursorPar.Value;
                    using (OracleDataReader reader = refCursor.GetDataReader())
                    {
                        while (reader.Read())
                        {
                            HisServiceReqGetServiceReqCLSSDO sdo = new HisServiceReqGetServiceReqCLSSDO();
                            sdo.ID = GetInt64(reader, "ID") ?? 0;
                            sdo.TREATMENT_CODE = GetString(reader, "TREATMENT_CODE");
                            sdo.SERVICE_REQ_CODE = GetString(reader, "SERVICE_REQ_CODE");
                            sdo.INTRUCTION_DATE = GetInt64(reader, "INTRUCTION_DATE");
                            sdo.INTRUCTION_TIME = GetInt64(reader, "INTRUCTION_TIME");
                            sdo.SERVICE_NAMES = GetString(reader, "SERVICE_NAMES");
                            sdo.BED_NAME = GetString(reader, "BED_NAME");
                            sdo.PATIENT_NAME = GetString(reader, "PATIENT_NAME");
                            sdo.PATIENT_DOB = GetInt64(reader, "PATIENT_DOB");
                            sdo.PATIENT_ADDRESS = GetString(reader, "PATIENT_ADDRESS");
                            sdo.SERVICE_REQ_STT_ID = GetInt64(reader, "SERVICE_REQ_STT_ID");
                            sdo.SOLUTION_DES = GetString(reader, "SOLUTION_DES");
                            sdo.VIEW_LOGINNAME = GetString(reader, "VIEW_LOGINNAME");
                            sdo.PATIENT_GENDER_NAME = GetString(reader, "PATIENT_GENDER_NAME");
                            sdo.PATIENT_TYPE_NAME = GetString(reader, "PATIENT_TYPE_NAME");
                            sdo.WARNING = GetInt64(reader, "WARNING");
                            list.Add(sdo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            resultHolder = list;
        }

        private static string GetString(OracleDataReader reader, string column)
        {
            try
            {
                int idx = reader.GetOrdinal(column);
                return reader.IsDBNull(idx) ? null : reader.GetValue(idx).ToString();
            }
            catch
            {
                return null;
            }
        }

        private static long? GetInt64(OracleDataReader reader, string column)
        {
            try
            {
                int idx = reader.GetOrdinal(column);
                if (reader.IsDBNull(idx)) return null;
                return Convert.ToInt64(reader.GetValue(idx));
            }
            catch
            {
                return null;
            }
        }
    }
}
