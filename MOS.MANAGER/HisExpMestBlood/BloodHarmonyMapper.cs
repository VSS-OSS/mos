using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBloodType;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMestBlood
{
    /// <summary>
    /// Map ket qua XN hoa hop mau (muoi / anti-globulin) vao HIS_EXP_MEST_BLOOD (Tai lieu 2.2.3).
    /// Dung chung cho 2 luong viec:
    ///  - Cach 2 (dung thiet ke): THUC XUAT mau truoc -> TRA ket qua XN sau.
    ///    Goi tu HisServiceReqTestUpdate luc tra ket qua (dich vu mau + link cha-con da co san).
    ///  - Cach 1: TRA ket qua XN truoc -> THUC XUAT mau sau.
    ///    Goi tu Export/BloodProcessor luc thuc xuat (luc do ket qua XN da co san, vua tao dich vu mau).
    /// Ca 2 luong sau khi da xac dinh duoc (dich vu con, dich vu mau cha, ban ghi xuat mau, ket qua XN)
    /// thi goi <see cref="Map"/> de do du lieu - logic do giong nhau.
    /// </summary>
    internal class BloodHarmonyMapper : BusinessBase
    {
        //Combo Id moi truong (dong bo voi plugin HisCheckBeforeTransfusionBlood):
        //5 = "Am tinh", 1..4 = "1+".."4+", 6 = "0.5+", 7 = "5+", 8 = "Khac" (fallback)
        private const long ENVI_OTHER_ID = 8;
        private const string CODE_BLOOD_HARMONY_TEST_INDEX = "HIS.Desktop.Plugins.HisCheckBeforeTransfusionBlood.BloodHarmonyTestIndex";

        internal BloodHarmonyMapper()
            : base()
        {
        }

        internal BloodHarmonyMapper(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        /// <summary>
        /// Cap 2 token de fuzzy-match VALUE ket qua xet nghiem -> Id combo moi truong.
        /// Item1 = Token1 (bat buoc), Item2 = Token2, Item3 = Token2 tuy chon, Item4 = ComboId.
        /// Thu tu uu tien: cap dac trung hon len truoc (0.5 truoc 5).
        /// </summary>
        private static readonly List<Tuple<string, string, bool, long>> EnviValuePairs = new List<Tuple<string, string, bool, long>>
        {
            Tuple.Create("âm",  "tính", false, (long)5),
            Tuple.Create("0.5", "+",    true,  (long)6),
            Tuple.Create("5",   "+",    true,  (long)7),
            Tuple.Create("4",   "+",    true,  (long)4),
            Tuple.Create("3",   "+",    true,  (long)3),
            Tuple.Create("2",   "+",    true,  (long)2),
            Tuple.Create("1",   "+",    true,  (long)1),
        };

        /// <summary>
        /// Map VALUE (chuoi tu do tu Lab) sang Id combo moi truong muoi.
        /// Khong khop chuan -> "Khac" (8). Tra ve null neu VALUE rong.
        /// </summary>
        private long? MapEnviValueToComboId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            string lowered = value.Trim().ToLowerInvariant();
            foreach (var pair in EnviValuePairs)
            {
                if (lowered.IndexOf(pair.Item1.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                if (!pair.Item3 && lowered.IndexOf(pair.Item2.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                return pair.Item4;
            }
            //Lab tra ket qua khong khop option chuan -> "Khac"
            return ENVI_OTHER_ID;
        }

        /// <summary>
        /// Ma chi so HH muoi (B) va HH anti-globulin (C) doc tu cau hinh BloodHarmonyTestIndex.
        /// </summary>
        private class BloodHarmonyConfig
        {
            public List<string> SaltCodes = new List<string>();         //B - Hoa hop muoi
            public List<string> AntiGlobulinCodes = new List<string>(); //C - Hoa hop anti-globulin
            public bool HasAny { get { return SaltCodes.Count > 0 || AntiGlobulinCodes.Count > 0; } }
        }

        /// <summary>
        /// Doc cau hinh BloodHarmonyTestIndex. Format: cac bo ngan cach ';', trong moi bo 3 ma
        /// ngan cach ',' (ho tro ca '|' cho tuong thich): A = "Ma tui mau", B = "Hoa hop muoi",
        /// C = "Hoa hop anti-globulin". Tra ve danh sach ma B va C de nhan biet loai chi so.
        /// </summary>
        private BloodHarmonyConfig GetBloodHarmonyConfig()
        {
            BloodHarmonyConfig result = new BloodHarmonyConfig();
            try
            {
                string configValue = ConfigUtil.GetStrConfig(CODE_BLOOD_HARMONY_TEST_INDEX);
                if (string.IsNullOrWhiteSpace(configValue))
                {
                    return result;
                }
                foreach (string rawSet in configValue.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(rawSet))
                    {
                        continue;
                    }
                    //Ho tro ca dau ',' (format moi) va '|' (format cu)
                    string[] codes = rawSet.Split(',', '|');
                    if (codes.Length >= 2)
                    {
                        string saltCode = (codes[1] ?? "").Trim();
                        if (!string.IsNullOrWhiteSpace(saltCode) && !result.SaltCodes.Any(o => string.Equals(o, saltCode, StringComparison.OrdinalIgnoreCase)))
                        {
                            result.SaltCodes.Add(saltCode);
                        }
                    }
                    if (codes.Length >= 3)
                    {
                        string antiCode = (codes[2] ?? "").Trim();
                        if (!string.IsNullOrWhiteSpace(antiCode) && !result.AntiGlobulinCodes.Any(o => string.Equals(o, antiCode, StringComparison.OrdinalIgnoreCase)))
                        {
                            result.AntiGlobulinCodes.Add(antiCode);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Do ket qua hoa hop vao HIS_EXP_MEST_BLOOD. Cac dau vao da duoc caller phan giai san:
        ///   - childServs: dich vu XN con (da co PARENT_ID tro toi dich vu mau).
        ///   - bloodParents: dich vu mau (co BLOOD_ID).
        ///   - expMestBloods: ban ghi xuat mau (HIS_EXP_MEST_BLOOD).
        ///   - teins: ket qua XN (HIS_SERE_SERV_TEIN) cua cac dich vu con.
        ///   - testIndexes: danh muc chi so de tra TEST_INDEX_CODE.
        /// Match PER-TUI theo BLOOD_ID (giong plugin match theo ma tui). Cap nhat theo TUBE_SLOT cua loai mau:
        ///   - slot 1: HH muoi -> SALT_ENVI, anti-globulin -> ANTI_GLOBULIN_ENVI
        ///   - slot 2: HH muoi -> SALT_ENVI_TWO, anti-globulin -> ANTI_GLOBULIN_ENVI_TWO
        /// Toan bo loi deu duoc nuot (chi log) de KHONG anh huong den nghiep vu goi no.
        /// </summary>
        internal void Map(List<HIS_SERE_SERV> childServs, List<HIS_SERE_SERV> bloodParents, List<HIS_EXP_MEST_BLOOD> expMestBloods, List<HIS_SERE_SERV_TEIN> teins, List<V_HIS_TEST_INDEX> testIndexes)
        {
            try
            {
                if (!IsNotNullOrEmpty(childServs) || !IsNotNullOrEmpty(bloodParents) || !IsNotNullOrEmpty(expMestBloods)
                    || !IsNotNullOrEmpty(teins) || !IsNotNullOrEmpty(testIndexes))
                {
                    return;
                }

                //Lay danh sach ma chi so HH muoi (B) va anti-globulin (C) tu cau hinh
                BloodHarmonyConfig harmonyConfig = this.GetBloodHarmonyConfig();
                if (!harmonyConfig.HasAny)
                {
                    return;
                }

                //Map TEST_INDEX_ID -> TEST_INDEX_CODE
                Dictionary<long, string> indexCodeById = new Dictionary<long, string>();
                foreach (V_HIS_TEST_INDEX idx in testIndexes)
                {
                    if (!indexCodeById.ContainsKey(idx.ID))
                    {
                        indexCodeById[idx.ID] = idx.TEST_INDEX_CODE;
                    }
                }

                Mapper.CreateMap<HIS_EXP_MEST_BLOOD, HIS_EXP_MEST_BLOOD>();
                List<HIS_EXP_MEST_BLOOD> listToUpdate = new List<HIS_EXP_MEST_BLOOD>();
                List<HIS_EXP_MEST_BLOOD> listBefore = new List<HIS_EXP_MEST_BLOOD>();

                //Duyet cac chi so "hoa hop muoi / anti-globulin" vua tra ket qua
                foreach (HIS_SERE_SERV_TEIN tein in teins)
                {
                    if (!tein.TEST_INDEX_ID.HasValue || string.IsNullOrWhiteSpace(tein.VALUE))
                    {
                        continue;
                    }
                    string code;
                    if (!indexCodeById.TryGetValue(tein.TEST_INDEX_ID.Value, out code) || string.IsNullOrWhiteSpace(code))
                    {
                        continue;
                    }
                    code = code.Trim();
                    //Xac dinh chi so la HH muoi (B) hay anti-globulin (C)
                    bool isSalt = harmonyConfig.SaltCodes.Any(o => string.Equals(o, code, StringComparison.OrdinalIgnoreCase));
                    bool isAnti = !isSalt && harmonyConfig.AntiGlobulinCodes.Any(o => string.Equals(o, code, StringComparison.OrdinalIgnoreCase));
                    if (!isSalt && !isAnti)
                    {
                        continue;
                    }

                    //Dich vu xet nghiem mang chi so nay
                    HIS_SERE_SERV childServ = childServs.FirstOrDefault(o => o.ID == tein.SERE_SERV_ID);
                    if (childServ == null || !childServ.PARENT_ID.HasValue)
                    {
                        continue;
                    }

                    //Dich vu cha = mau (per tui qua BLOOD_ID)
                    HIS_SERE_SERV bloodParent = bloodParents.FirstOrDefault(o => o.ID == childServ.PARENT_ID.Value);
                    if (bloodParent == null || !bloodParent.BLOOD_ID.HasValue)
                    {
                        continue;
                    }

                    //Ban ghi xuat mau dung tui (theo BLOOD_ID) - giong plugin match theo ma tui
                    HIS_EXP_MEST_BLOOD expBlood = expMestBloods.FirstOrDefault(o => o.BLOOD_ID == bloodParent.BLOOD_ID.Value);
                    if (expBlood == null)
                    {
                        continue;
                    }

                    //TUBE_SLOT theo loai mau cua tui
                    HIS_BLOOD_TYPE bloodType = IsNotNullOrEmpty(HisBloodTypeCFG.DATA)
                        ? HisBloodTypeCFG.DATA.FirstOrDefault(o => o.ID == expBlood.TDL_BLOOD_TYPE_ID)
                        : null;
                    long? tubeSlot = bloodType != null ? bloodType.TUBE_SLOT : null;
                    if (tubeSlot != 1 && tubeSlot != 2)
                    {
                        LogSystem.Warn("BloodHarmonyMapper: Loai mau chua khai bao TUBE_SLOT (1/2). BloodTypeId=" + expBlood.TDL_BLOOD_TYPE_ID);
                        continue;
                    }

                    long? comboId = this.MapEnviValueToComboId(tein.VALUE);
                    if (!comboId.HasValue)
                    {
                        continue;
                    }

                    //Gom theo tung ban ghi xuat mau de update 1 lan.
                    //Lan dau cham toi tui: clear ong doi dien theo TUBE_SLOT (giong plugin - 1 tui chi dung 1 ong).
                    HIS_EXP_MEST_BLOOD target = listToUpdate.FirstOrDefault(o => o.ID == expBlood.ID);
                    if (target == null)
                    {
                        listBefore.Add(Mapper.Map<HIS_EXP_MEST_BLOOD>(expBlood));
                        target = expBlood;
                        listToUpdate.Add(target);

                        if (tubeSlot == 1)
                        {
                            target.SALT_ENVI_TWO = 0;
                            target.ANTI_GLOBULIN_ENVI_TWO = 0;
                        }
                        else
                        {
                            target.SALT_ENVI = 0;
                            target.ANTI_GLOBULIN_ENVI = 0;
                        }
                    }

                    //Do ket qua vao dung cot theo (loai chi so) x (TUBE_SLOT)
                    if (isSalt)
                    {
                        if (tubeSlot == 1) target.SALT_ENVI = comboId.Value;
                        else target.SALT_ENVI_TWO = comboId.Value;
                    }
                    else //isAnti
                    {
                        if (tubeSlot == 1) target.ANTI_GLOBULIN_ENVI = comboId.Value;
                        else target.ANTI_GLOBULIN_ENVI_TWO = comboId.Value;
                    }
                }

                if (IsNotNullOrEmpty(listToUpdate) && !new HisExpMestBloodUpdate(param).UpdateList(listToUpdate, listBefore))
                {
                    LogSystem.Warn("BloodHarmonyMapper: Cap nhat ket qua hoa hop vao HIS_EXP_MEST_BLOOD that bai");
                }
            }
            catch (Exception ex)
            {
                //Tien trinh rieng - khong duoc anh huong den nghiep vu goi no
                LogSystem.Error(ex);
            }
        }
    }
}
