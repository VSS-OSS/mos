using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.Sql;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.OracleUDT;
using MOS.UTILITY;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisService
{
    class ServiceResultHolder
    {
        public bool IsSuccess { get; set; }
        public THisService[] DataService { get; set; }
    }

    class HisServiceCreateSql : BusinessBase
    {
        private List<HIS_SERVICE> recentHisServiceDTOs = new List<HIS_SERVICE>();
        private Dictionary<string, int> generatedCodeCounters = new Dictionary<string, int>();

        internal HisServiceCreateSql()
            : base()
        {

        }

        internal HisServiceCreateSql(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Run(List<HIS_SERVICE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(listData);
                HisServiceCheck checker = new HisServiceCheck(param);
                List<HIS_SERVICE> listParent = new List<HIS_SERVICE>();
                
                // Reset bộ đếm cho batch mới
                this.generatedCodeCounters.Clear();
                
                foreach (HIS_SERVICE data in listData)
                {
                    //TK-609: bed amount group only applies to bed services
                    HisServiceUtil.NormalizeBedAmountGroup(data);
                    // Nếu cấu hình SERVICE_CODE_OPTION = 1, tự động sinh mã dịch vụ
                    if (HisServiceCFG.SERVICE_CODE_OPTION == 1)
                    {
                        // Tự động sinh mã nếu chưa có
                        if (string.IsNullOrWhiteSpace(data.SERVICE_CODE))
                        {
                            string generatedCode = this.GenerateServiceCode(data.SERVICE_NAME, listData);
                            if (string.IsNullOrWhiteSpace(generatedCode))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                                LogSystem.Error("Khong the sinh ma dich vu tu dong. SERVICE_NAME: " + data.SERVICE_NAME);
                                valid = false;
                                break;
                            }
                            data.SERVICE_CODE = generatedCode;
                        }
                        
                        // Kiểm tra mã có tồn tại chưa (ExistsCode trả về true nếu mã chưa tồn tại)
                        valid = valid && checker.ExistsCode(data.SERVICE_CODE, data.ID);
                        if (!valid)
                        {
                            break;
                        }
                    }
                    
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.IsValidData(data);
                }

                if (valid && this.ProcessSave(listData))
                {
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

        /// <summary>
        /// Tự động sinh mã dịch vụ theo quy tắc: 3 chữ cái đầu + số thứ tự tăng dần (0001, 0002,...)
        /// </summary>
        private string GenerateServiceCode(string serviceName, List<HIS_SERVICE> currentBatch)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(serviceName))
                {
                    return null;
                }

                // Lấy 3 ký tự đầu tiên từ tên dịch vụ, loại bỏ dấu và khoảng trắng
                string prefix = GetServiceCodePrefix(serviceName);
                
                // Lấy danh sách các mã dịch vụ hiện có với cùng prefix từ database
                List<HIS_SERVICE> existingServices = new HisServiceGet().GetByCodePrefix(prefix);
                
                // Tìm số thứ tự tiếp theo
                int nextNumber = 1;
                
                // Kiểm tra các mã đã tồn tại trong database
                if (IsNotNullOrEmpty(existingServices))
                {
                    foreach (HIS_SERVICE service in existingServices)
                    {
                        if (!string.IsNullOrWhiteSpace(service.SERVICE_CODE) && service.SERVICE_CODE.Length >= 7)
                        {
                            string numberPart = service.SERVICE_CODE.Substring(3);
                            int currentNumber;
                            if (int.TryParse(numberPart, out currentNumber))
                            {
                                if (currentNumber >= nextNumber)
                                {
                                    nextNumber = currentNumber + 1;
                                }
                            }
                        }
                    }
                }
                
                // Kiểm tra các mã đã được sinh trong batch hiện tại
                if (IsNotNullOrEmpty(currentBatch))
                {
                    foreach (HIS_SERVICE service in currentBatch)
                    {
                        if (!string.IsNullOrWhiteSpace(service.SERVICE_CODE) && 
                            service.SERVICE_CODE.StartsWith(prefix) && 
                            service.SERVICE_CODE.Length >= 7)
                        {
                            string numberPart = service.SERVICE_CODE.Substring(3);
                            int currentNumber;
                            if (int.TryParse(numberPart, out currentNumber))
                            {
                                if (currentNumber >= nextNumber)
                                {
                                    nextNumber = currentNumber + 1;
                                }
                            }
                        }
                    }
                }
                
                // Sử dụng bộ đếm trong bộ nhớ để đảm bảo không trùng trong cùng batch
                if (this.generatedCodeCounters.ContainsKey(prefix))
                {
                    if (this.generatedCodeCounters[prefix] >= nextNumber)
                    {
                        nextNumber = this.generatedCodeCounters[prefix] + 1;
                    }
                }
                
                // Cập nhật bộ đếm
                this.generatedCodeCounters[prefix] = nextNumber;
                
                // Tạo mã mới
                return prefix + nextNumber.ToString("0000");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Lấy 3 ký tự đầu từ tên dịch vụ để làm prefix cho mã
        /// </summary>
        private string GetServiceCodePrefix(string serviceName)
        {
            try
            {
                // Loại bỏ dấu tiếng Việt
                string normalized = RemoveVietnameseTone(serviceName);
                
                // Loại bỏ khoảng trắng và ký tự đặc biệt, chỉ giữ chữ và số
                string cleanText = "";
                foreach (char c in normalized)
                {
                    if (char.IsLetterOrDigit(c))
                    {
                        cleanText += c;
                    }
                }
                
                // Lấy 3 ký tự đầu tiên
                string prefix = "";
                if (cleanText.Length >= 3)
                {
                    prefix = cleanText.Substring(0, 3);
                }
                else if (cleanText.Length > 0)
                {
                    prefix = cleanText;
                    // Đảm bảo luôn có 3 ký tự
                    while (prefix.Length < 3)
                    {
                        prefix += "X";
                    }
                }
                else
                {
                    prefix = "XXX";
                }
                
                return prefix.ToUpper();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "XXX";
            }
        }

        /// <summary>
        /// Loại bỏ dấu tiếng Việt
        /// </summary>
        private string RemoveVietnameseTone(string text)
        {
            try
            {
                string[] vietnameseSigns = new string[]
                {
                    "aAeEoOuUiIdDyY",
                    "áàạảãâấầậẨẫăắằặẳẵ",
                    "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                    "éèẹẻẽêếềệểễ",
                    "ÉÈẸẺẼÊẾỀỆỂỄ",
                    "óòọỏõôốồộổỗơớờợởỡ",
                    "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỬ",
                    "úùụủũưứừựửữ",
                    "ÚÙỤỦŨƯỨỪỰỬỮ",
                    "íìịỉĩ",
                    "ÍÌỊỈĨ",
                    "đ",
                    "Đ",
                    "ýỳỵỷỹ",
                    "ÝỲỴỶỸ"
                };

                for (int i = 1; i < vietnameseSigns.Length; i++)
                {
                    for (int j = 0; j < vietnameseSigns[i].Length; j++)
                    {
                        text = text.Replace(vietnameseSigns[i][j], vietnameseSigns[0][i - 1]);
                    }
                }
                
                return text;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return text;
            }
        }

        private bool ProcessSave(List<HIS_SERVICE> listService)
        {
            bool result = false;
            try
            {
                Mapper.CreateMap<HIS_SERVICE, THisService>();
                List<THisService> services = Mapper.Map<List<THisService>>(listService);

                THisService[] serviceArray = new THisService[services.Count];
                for (int i = 0; i < services.Count; i++)
                {
                    serviceArray[i] = services[i];

                    serviceArray[i].CREATOR = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    serviceArray[i].MODIFIER = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    serviceArray[i].APP_CREATOR = Constant.APPLICATION_CODE;
                    serviceArray[i].APP_MODIFIER = Constant.APPLICATION_CODE;
                }

                TService tService = new TService();
                tService.ServiceArray = serviceArray;

                string storedSql = "PKG_INSERT_SERVICE.PRO_EXECUTE";

                OracleParameter param1 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TService>("P_SERVICE", "HIS_RS.T_SERVICE", tService, ParameterDirection.InputOutput);
                OracleParameter param2 = new OracleParameter("P_RESULT", OracleDbType.Int32, ParameterDirection.Output);

                object resultHolder = null;

                if (!DAOWorker.SqlDAO.ExecuteStoredUnmanaged(OutputHandler, ref resultHolder, storedSql, param1, param2))
                {
                    throw new Exception("Insert service that bai" + LogUtil.TraceData("services", services));
                }

                if (resultHolder != null)
                {
                    Mapper.CreateMap<THisService, HIS_SERVICE>();

                    ServiceResultHolder rs = (ServiceResultHolder)resultHolder;
                    result = rs.IsSuccess;
                    listService = rs.DataService != null ? Mapper.Map<List<HIS_SERVICE>>(rs.DataService.ToList()) : null;
                    if (result)
                    {
                        this.recentHisServiceDTOs.AddRange(listService);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        //Xu ly ket qua tra ve khi goi procedure
        private void OutputHandler(ref object resultHolder, OracleDataReader dataReader, params OracleParameter[] parameters)
        {
            try
            {
                ServiceResultHolder rs = new ServiceResultHolder();
                if (parameters[1] != null && parameters[1].Value != null && parameters[1].Value != DBNull.Value)
                {
                    rs.IsSuccess = Int32.Parse(parameters[1].Value.ToString()) == Constant.IS_TRUE;
                }

                if (rs.IsSuccess && parameters[0] != null && parameters[0].Value != null && parameters[0].Value != DBNull.Value)
                {
                    TService service = (TService)parameters[0].Value;
                    rs.DataService = service.ServiceArray;
                }
                resultHolder = rs;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
