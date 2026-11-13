using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMachine
{
    public class HisMachineFilterQuery : HisMachineFilter
    {
        public HisMachineFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_MACHINE, bool>>> listHisMachineExpression = new List<System.Linq.Expressions.Expression<Func<HIS_MACHINE, bool>>>();

        

        internal HisMachineSO Query()
        {
            HisMachineSO search = new HisMachineSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisMachineExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisMachineExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisMachineExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisMachineExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisMachineExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisMachineExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisMachineExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisMachineExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisMachineExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisMachineExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                if (this.IDs != null)
                {
                    listHisMachineExpression.Add(o => this.IDs.Contains(o.ID));
                }
                #endregion

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    var searchPredicate = PredicateBuilder.Create<HIS_MACHINE>(o =>
                        o.CREATOR.ToLower().Contains(this.KEY_WORD) ||
                        o.MODIFIER.ToLower().Contains(this.KEY_WORD) ||
                        o.MACHINE_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.MACHINE_GROUP_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.MACHINE_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.SERIAL_NUMBER.ToLower().Contains(this.KEY_WORD) ||
                        o.SOURCE_CODE.ToLower().Contains(this.KEY_WORD)
                        );

                    //Khop them ten khoa va ten phong cua may
                    List<long> departmentIds = this.GetDepartmentIdsByKeyWord();
                    if (departmentIds.Count > 0)
                    {
                        searchPredicate = searchPredicate.Or(o => o.DEPARTMENT_ID.HasValue && departmentIds.Contains(o.DEPARTMENT_ID.Value));
                    }
                    List<long> machineIds = this.GetMachineIdsByRoomKeyWord();
                    if (machineIds.Count > 0)
                    {
                        searchPredicate = searchPredicate.Or(o => machineIds.Contains(o.ID));
                    }
                    listHisMachineExpression.Add(searchPredicate);
                }

                search.listHisMachineExpression.AddRange(listHisMachineExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisMachineExpression.Clear();
                search.listHisMachineExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }

        private List<long> GetDepartmentIdsByKeyWord()
        {
            if (HisDepartmentCFG.DATA == null)
            {
                return new List<long>();
            }
            return HisDepartmentCFG.DATA
                .Where(o => o.DEPARTMENT_NAME != null && o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD))
                .Select(o => o.ID).ToList();
        }

        /// <summary>
        /// ROOM_IDS luu dang chuoi "id1,id2,..." nen khong loc truc tiep bang IN duoc.
        /// Doc lai ROOM_IDS tu DB (cache may khong tu nap lai khi sua may) roi so khop tron ma phong de ma 12 khong khop nham 123
        /// </summary>
        private List<long> GetMachineIdsByRoomKeyWord()
        {
            List<long> result = new List<long>();
            if (HisRoomCFG.DATA == null)
            {
                return result;
            }
            HashSet<string> roomIds = new HashSet<string>(HisRoomCFG.DATA
                .Where(o => o.ROOM_NAME != null && o.ROOM_NAME.ToLower().Contains(this.KEY_WORD))
                .Select(o => o.ID.ToString()));
            if (roomIds.Count == 0)
            {
                return result;
            }

            HisMachineSO machineSearch = new HisMachineSO();
            machineSearch.listHisMachineExpression.Add(o => o.ROOM_IDS != null);
            List<HIS_MACHINE> machines = DAOWorker.HisMachineDAO.Get(machineSearch, new CommonParam());
            if (machines != null)
            {
                result = machines
                    .Where(o => o.ROOM_IDS.Split(',').Any(r => roomIds.Contains(r.Trim())))
                    .Select(o => o.ID).ToList();
            }
            return result;
        }
    }
}
