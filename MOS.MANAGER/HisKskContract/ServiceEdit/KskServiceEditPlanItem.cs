using MOS.EFMODEL.DataModels;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.ServiceEdit
{
    /// <summary>
    /// 58013 - 1 thao tac hop le se duoc thuc hien tren 1 ho so
    /// </summary>
    class KskServiceEditPlanItem
    {
        /// <summary>KskServiceEditAction</summary>
        public string Action { get; set; }
        /// <summary>sere_serv bi xoa / doi phong (null voi thao tac them)</summary>
        public HIS_SERE_SERV SereServ { get; set; }
        /// <summary>Phong moi (doi phong) hoac phong thuc hien (them)</summary>
        public long RoomId { get; set; }
        /// <summary>Dong nhom dich vu KSK (thao tac them)</summary>
        public HIS_KSK_SERVICE KskService { get; set; }
        /// <summary>
        /// true: doi phong ca y lenh (y lenh chi con cac dich vu nay).
        /// false: tach dich vu sang y lenh moi tai phong moi.
        /// </summary>
        public bool IsWholeServiceReqMove { get; set; }
        public KskServiceEditResultSDO Result { get; set; }
    }
}
