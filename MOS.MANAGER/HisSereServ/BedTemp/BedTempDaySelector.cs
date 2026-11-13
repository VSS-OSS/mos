using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Thong tin mot khoa tham gia trong mot ngay lich, phuc vu buoc 4
    /// </summary>
    class BedDayDepartment
    {
        internal long DepartmentId { get; set; }
        internal string DepartmentName { get; set; }

        /// <summary>
        /// Tong gio nam cua khoa trong ngay dang xet
        /// </summary>
        internal decimal HoursInDay { get; set; }

        /// <summary>
        /// Gia giuong cua khoa trong ngay (don gia cua doan giuong dai dien, chon theo buoc 5)
        /// </summary>
        internal decimal Price { get; set; }

        /// <summary>
        /// Thu tu vao khoa trong ngay - dung de uu tien khoa vao truoc khi hoa
        /// </summary>
        internal int Order { get; set; }

        /// <summary>
        /// Cac dong giuong cua khoa trong ngay nay
        /// </summary>
        internal List<BedLine> Lines { get; set; }

        /// <summary>
        /// Phan ngay khoa nhan: 0, 0.5 hoac 1
        /// </summary>
        internal decimal Portion { get; set; }

        internal bool IsLongStay
        {
            get { return (double)this.HoursInDay >= BedTempCalculator.HOURS_THRESHOLD; }
        }
    }

    /// <summary>
    /// Buoc 4 (chon khoa duoc tinh trong ngay) va buoc 5 (chon loai giuong trong khoa)
    /// theo muc B.3.0.6 va B.3.0.7
    /// </summary>
    class BedTempDaySelector
    {
        /// <summary>
        /// Buoc 4 - Gan phan ngay (P) cho tung khoa tham gia trong ngay.
        /// Tra ve danh sach canh bao phat sinh
        /// </summary>
        internal static List<string> AssignDepartmentPortions(List<BedDayDepartment> departments, decimal quota, long instructionDate)
        {
            List<string> warnings = new List<string>();

            if (departments == null || departments.Count == 0)
            {
                return warnings;
            }

            //Mac dinh moi khoa khong nhan gi
            departments.ForEach(o => o.Portion = 0);

            if (quota <= 0)
            {
                return warnings;
            }

            int n = departments.Count;

            //n = 1: khoa do nhan tron quy
            if (n == 1)
            {
                departments[0].Portion = quota;
                return warnings;
            }

            //n = 2: chia doi
            if (n == 2)
            {
                departments[0].Portion = quota / 2m;
                departments[1].Portion = quota / 2m;
                return warnings;
            }

            //n >= 3 va Q = 1 -> chon dung 2 khoa, moi khoa 1/2
            List<BedDayDepartment> selected = SelectTwoDepartments(departments);
            if (selected != null)
            {
                foreach (BedDayDepartment d in selected)
                {
                    d.Portion = quota / 2m;
                }
            }

            return warnings;
        }

        /// <summary>
        /// Ma tran chon 2 khoa khi n >= 3 va Q = 1 (bang trong muc B.3.0.6)
        /// </summary>
        private static List<BedDayDepartment> SelectTwoDepartments(List<BedDayDepartment> departments)
        {
            //G = tap khoa co gio nam trong ngay >= 4 gio
            List<BedDayDepartment> longStay = departments.Where(o => o.IsLongStay).ToList();
            List<BedDayDepartment> shortStay = departments.Where(o => !o.IsLongStay).ToList();

            //(a) Tat ca khoa deu >= 4 gio
            if (longStay.Count == departments.Count)
            {
                return SelectByRuleA(departments);
            }

            //(b) Dung 2 khoa >= 4 gio -> hai khoa do
            if (longStay.Count == 2)
            {
                return longStay;
            }

            //(c) Dung 1 khoa >= 4 gio
            if (longStay.Count == 1)
            {
                BedDayDepartment first = longStay[0];
                BedDayDepartment second;

                if (HasDifferentPrice(shortStay))
                {
                    //Cac khoa < 4 gio chenh gia -> khoa gia thap nhat trong nhom < 4 gio
                    second = shortStay.OrderBy(o => o.Price).ThenBy(o => o.Order).FirstOrDefault();
                }
                else
                {
                    //Cac khoa < 4 gio bang gia -> khoa nam dai nhat trong nhom < 4 gio.
                    //DIEM BIEN BAN KHONG NEU - cho vien xac nhan (muc B.3.0.6 dong c)
                    second = shortStay.OrderByDescending(o => o.HoursInDay).ThenBy(o => o.Order).FirstOrDefault();
                }

                return second != null
                    ? new List<BedDayDepartment>() { first, second }
                    : new List<BedDayDepartment>() { first };
            }

            //(d) Tu 3 khoa tro len >= 4 gio nhung chua phai tat ca -> ap dung quy tac (a) tren tap G.
            //DIEM BIEN BAN KHONG NEU - cho vien xac nhan (muc B.3.0.6 dong d)
            if (longStay.Count >= 3)
            {
                return SelectByRuleA(longStay);
            }

            //(e) Khong khoa nao >= 4 gio
            if (HasDifferentPrice(departments))
            {
                //Chenh lech -> khoa gia cao nhat + khoa gia thap nhat
                BedDayDepartment maxPrice = departments.OrderByDescending(o => o.Price).ThenBy(o => o.Order).First();
                BedDayDepartment minPrice = departments.Where(o => o.DepartmentId != maxPrice.DepartmentId || o.Order != maxPrice.Order)
                    .OrderBy(o => o.Price).ThenBy(o => o.Order).FirstOrDefault();
                return minPrice != null
                    ? new List<BedDayDepartment>() { maxPrice, minPrice }
                    : new List<BedDayDepartment>() { maxPrice };
            }

            //Bang nhau -> khoa dau tien + khoa cuoi cung
            return SelectFirstAndLast(departments);
        }

        /// <summary>
        /// Quy tac (a): bang gia -> khoa dau tien + khoa cuoi cung;
        /// chenh gia -> khoa nam dai nhat + khoa nam ngan nhat
        /// </summary>
        private static List<BedDayDepartment> SelectByRuleA(List<BedDayDepartment> departments)
        {
            if (departments.Count <= 2)
            {
                return departments.ToList();
            }

            if (!HasDifferentPrice(departments))
            {
                return SelectFirstAndLast(departments);
            }

            //Hoa nhau ve gio nam -> uu tien khoa vao truoc
            BedDayDepartment longest = departments.OrderByDescending(o => o.HoursInDay).ThenBy(o => o.Order).First();
            BedDayDepartment shortest = departments.Where(o => o.Order != longest.Order)
                .OrderBy(o => o.HoursInDay).ThenBy(o => o.Order).FirstOrDefault();

            return shortest != null
                ? new List<BedDayDepartment>() { longest, shortest }
                : new List<BedDayDepartment>() { longest };
        }

        private static List<BedDayDepartment> SelectFirstAndLast(List<BedDayDepartment> departments)
        {
            List<BedDayDepartment> ordered = departments.OrderBy(o => o.Order).ToList();
            return new List<BedDayDepartment>() { ordered.First(), ordered.Last() };
        }

        private static bool HasDifferentPrice(List<BedDayDepartment> departments)
        {
            if (departments == null || departments.Count <= 1)
            {
                return false;
            }
            decimal first = departments[0].Price;
            return departments.Any(o => o.Price != first);
        }

        /// <summary>
        /// Buoc 5 - Chon loai giuong trong khoa (muc B.3.0.7).
        /// Cac doan giuong cung mot dich vu giuong duoc gop thanh mot loai;
        /// phan ngay ghi vao dong cua doan som nhat, cac dong con lai = 0
        /// </summary>
        internal static void AssignBedTypeAmounts(BedDayDepartment department)
        {
            if (department == null || department.Lines == null || department.Lines.Count == 0)
            {
                return;
            }

            //Mac dinh moi dong = 0
            department.Lines.ForEach(o => o.ProposedAmount = 0);

            if (department.Portion <= 0)
            {
                return;
            }

            //Gop cac doan giuong theo dich vu giuong
            List<BedTypeGroup> groups = department.Lines
                .GroupBy(o => o.CurrentServiceId)
                .Select(g => new BedTypeGroup()
                {
                    ServiceId = g.Key,
                    HoursInDay = g.Sum(o => o.HoursInDay),
                    Price = g.Max(o => o.Price),
                    //Phan ngay ghi vao dong cua doan som nhat
                    RepresentativeLine = g.OrderBy(o => o.StartTime ?? long.MaxValue).First()
                })
                .ToList();

            if (department.Portion == 1m)
            {
                AssignForFullDay(groups);
            }
            else
            {
                //P = 1/2 -> chon mot loai: loai nam lau nhat trong ngay (hoa -> gia cao hon)
                BedTypeGroup chosen = groups
                    .OrderByDescending(o => o.HoursInDay)
                    .ThenByDescending(o => o.Price)
                    .First();
                chosen.RepresentativeLine.ProposedAmount = department.Portion;
            }
        }

        /// <summary>
        /// P = 1: xet cac loai giuong co thoi gian nam > 4 gio trong ngay.
        /// Tu 2 loai -> gia cao nhat 1/2 + gia thap nhat 1/2;
        /// dung 1 loai -> loai do nhan 1;
        /// khong loai nao > 4 gio -> loai nam lau nhat nhan 1 (hoa -> gia cao hon)
        /// </summary>
        private static void AssignForFullDay(List<BedTypeGroup> groups)
        {
            List<BedTypeGroup> longGroups = groups
                .Where(o => (double)o.HoursInDay > BedTempCalculator.HOURS_THRESHOLD)
                .ToList();

            if (longGroups.Count >= 2)
            {
                BedTypeGroup maxPrice = longGroups.OrderByDescending(o => o.Price).ThenByDescending(o => o.HoursInDay).First();
                BedTypeGroup minPrice = longGroups.Where(o => o.ServiceId != maxPrice.ServiceId)
                    .OrderBy(o => o.Price).ThenByDescending(o => o.HoursInDay).FirstOrDefault();

                maxPrice.RepresentativeLine.ProposedAmount = 0.5m;
                if (minPrice != null)
                {
                    minPrice.RepresentativeLine.ProposedAmount = 0.5m;
                }
                else
                {
                    //Chi con mot loai thuc su -> nhan tron 1
                    maxPrice.RepresentativeLine.ProposedAmount = 1m;
                }
                return;
            }

            if (longGroups.Count == 1)
            {
                longGroups[0].RepresentativeLine.ProposedAmount = 1m;
                return;
            }

            //Khong loai nao > 4 gio -> loai nam lau nhat nhan 1
            BedTypeGroup longest = groups
                .OrderByDescending(o => o.HoursInDay)
                .ThenByDescending(o => o.Price)
                .First();
            longest.RepresentativeLine.ProposedAmount = 1m;
        }

        /// <summary>
        /// Mot loai giuong trong ngay = cac doan giuong cung mot dich vu giuong
        /// </summary>
        private class BedTypeGroup
        {
            internal long ServiceId { get; set; }
            internal decimal HoursInDay { get; set; }
            internal decimal Price { get; set; }
            internal BedLine RepresentativeLine { get; set; }
        }
    }
}
