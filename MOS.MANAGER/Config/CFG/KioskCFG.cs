using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisPatientType;
using MOS.MANAGER.HisPatientTypeAllow;
using MOS.MANAGER.HisService;
using SDA.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using Inventec.Core;
using System.Linq;
using System.IO;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using System.Data;
using MOS.TDO;

namespace MOS.MANAGER.Config
{
    class KioskCFG
    {
        public class KioskInfo
        {
            public string Loginname { get; set; }
            public string Username { get; set; }
        }

        private static string KIOSKDKK_INFO_CFG = "MOS.KIOSK.REGISTERDKK.INFO";
        private static string KIOSKDKK_SERVICE_PRICE_PATH_CFG = "MOS.MANAGER.Kiosk.SerivcePrice.Path";

        private static KioskInfo KioskregisterDKKInfo;
        public static KioskInfo KIOSK_REGISTERDKK_INFO
        {
            get
            {
                if (KioskregisterDKKInfo == null || String.IsNullOrWhiteSpace(KioskregisterDKKInfo.Loginname) || String.IsNullOrWhiteSpace(KioskregisterDKKInfo.Username))
                {
                    KioskregisterDKKInfo = GetKioskInfo(ConfigurationManager.AppSettings[KIOSKDKK_INFO_CFG]);
                }
                return KioskregisterDKKInfo;
            }
        }

        private static KioskInfo GetKioskInfo(string configInfo)
        {
            KioskInfo result = new KioskInfo();
            try
            {
                if (!String.IsNullOrWhiteSpace(configInfo))
                {
                    string[] cfArrr = configInfo.Split('|');

                    if (cfArrr.Length > 1)
                    {
                        result.Loginname = cfArrr[0].Trim();
                        result.Username = cfArrr[1].Trim();
                    }

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static List<KIOSKGIADICHVU> KioskListServicePriceInfo;
        public static List<KIOSKGIADICHVU> KIOSK_LIST_SERVICE_PRICE_INFO
        {
            get
            {

                if (KioskListServicePriceInfo == null)
                {
                    KioskListServicePriceInfo = GetKioskServicePriceInfo(ConfigurationManager.AppSettings[KIOSKDKK_SERVICE_PRICE_PATH_CFG]);
                }
                return KioskListServicePriceInfo;
            }
        }

        private static List<KIOSKGIADICHVU> GetKioskServicePriceInfo(string configInfo)
        {
            List<KIOSKGIADICHVU> result = new List<KIOSKGIADICHVU>();
            try
            {
                if (String.IsNullOrWhiteSpace(configInfo) || !File.Exists(configInfo))
                {
                    return result;
                }
                else
                {
                    DataTable dataTable = new DataTable();
                    using (SpreadsheetDocument spreadSheetDocument = SpreadsheetDocument.Open(configInfo, false))
                    {
                        WorkbookPart workbookPart = spreadSheetDocument.WorkbookPart;
                        IEnumerable<Sheet> sheets = spreadSheetDocument.WorkbookPart.Workbook.GetFirstChild<Sheets>().Elements<Sheet>();
                        string relationshipId = sheets.First().Id.Value;
                        WorksheetPart worksheetPart = (WorksheetPart)spreadSheetDocument.WorkbookPart.GetPartById(relationshipId);
                        Worksheet workSheet = worksheetPart.Worksheet;
                        SheetData sheetData = workSheet.GetFirstChild<SheetData>();
                        IEnumerable<Row> rows = sheetData.Descendants<Row>();

                        foreach (Cell cell in rows.ElementAt(0))
                        {
                            dataTable.Columns.Add(GetCellValue(spreadSheetDocument, cell));
                        }

                        foreach (Row row in rows)
                        {
                            if (row.RowIndex != 1)
                            {
                                DataRow dataRow = dataTable.NewRow();
                                for (int i = 0; i < row.Descendants<Cell>().Count(); i++)
                                {
                                    dataRow[i] = GetCellValue(spreadSheetDocument, row.Descendants<Cell>().ElementAt(i));
                                }
                                KIOSKGIADICHVU data = new KIOSKGIADICHVU()
                                {
                                    MA_DICH_VU = dataRow[0].ToString(),
                                    TEN_DICH_VU = dataRow[1].ToString(),
                                    DON_GIA_BHYT = dataRow[2].ToString(),
                                    DON_GIA_PHONG_KHAM = dataRow[3].ToString()
                                };
                                result.Add(data);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            SharedStringTablePart stringTablePart = document.WorkbookPart.SharedStringTablePart;
            string value = cell != null && cell.CellValue != null ? cell.CellValue.InnerXml : "";

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return stringTablePart.SharedStringTable.ChildElements[Int32.Parse(value)].InnerText;
            }
            else
            {
                return value;
            }
        }

        public static void Reload()
        {
            KioskregisterDKKInfo = GetKioskInfo(ConfigurationManager.AppSettings[KIOSKDKK_INFO_CFG]);
            KioskListServicePriceInfo = GetKioskServicePriceInfo(ConfigurationManager.AppSettings[KIOSKDKK_SERVICE_PRICE_PATH_CFG]);
        }
    }
}
