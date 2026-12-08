using Inventec.Token;
using Inventec.Token.ResourceSystem;
using MOS.API.Base;
using System.Web.Http;
using System.Web.Mvc;

namespace MOS.API
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            //config.Formatters.RemoveAt(0);
            //config.Formatters.Insert(0, new MOS.API.Base.JilFormatter());

            config.EnableCors();

            //tich hop Napas dinh danh dien tu
            config.Routes.MapHttpRoute(
                 name: "NapasApi",
                 routeTemplate: "apg/{action}",
                 defaults: new { controller = "Napas", id = RouteParameter.Optional }
             );

            //tich hop Vietinbank dinh danh dien tu
            config.Routes.MapHttpRoute(
                 name: "VietinbankApi",
                 routeTemplate: "api/Vietinbank/v1/{action}/{id}",
                 defaults: new { controller = "Vietinbank", id = RouteParameter.Optional }
             );

            //tich hop HISPRO - dat truoc DefaultApi de uu tien path kebab dung tai lieu
            config.Routes.MapHttpRoute(
                 name: "HisproPhatThuocBenhNhan",
                 routeTemplate: "api/phat-thuoc/benh-nhan",
                 defaults: new { controller = "PhatThuoc", action = "benh-nhan" }
             );
            config.Routes.MapHttpRoute(
                 name: "HisproPhatThuocKiemTraTrangThai",
                 routeTemplate: "api/phat-thuoc/kiem-tra-trang-thai",
                 defaults: new { controller = "PhatThuoc", action = "kiem-tra-trang-thai" }
             );
            config.Routes.MapHttpRoute(
                 name: "HisproBenhNhanHanhChanh",
                 routeTemplate: "api/benh-nhan/hanh-chanh",
                 defaults: new { controller = "BenhNhan", action = "hanh-chanh" }
             );
            config.Routes.MapHttpRoute(
                 name: "HisproKhoaPhongGiuongHienDien",
                 routeTemplate: "api/khoa-phong/giuong-hiendien",
                 defaults: new { controller = "KhoaPhong", action = "giuong-hiendien" }
             );
            config.Routes.MapHttpRoute(
                 name: "HisproHsbaSoVaoVien",
                 routeTemplate: "api/hsba/sovaovien",
                 defaults: new { controller = "Hsba", action = "sovaovien" }
             );

            //tich hop PACS Carestream - dat truoc DefaultApi de uu tien path theo dung tai lieu tich hop
            config.Routes.MapHttpRoute(
                 name: "PacsCarestreamStudyCompleted",
                 routeTemplate: "api/studycompleted",
                 defaults: new { controller = "HisPacsServiceReqCarestream", action = "StudyCompleted" }
             );

            //tich hop Cong mua sam (vCong 58605) - dat truoc DefaultApi de uu tien path kebab dung tai lieu
            config.Routes.MapHttpRoute(
                 name: "CongMuaSamApi",
                 routeTemplate: "api/cong-mua-sam/{action}",
                 defaults: new { controller = "CongMuaSam" }
             );

            //tich hop BIDV Thu ho qua tai khoan dinh danh (Outbound) - path bidv/dpp/... theo dung dac ta BIDV
            //(get-payment: van tin, notify-payment: bao co). Context-root rieng (VD bidv-his) khai bao o proxy/IIS.
            config.Routes.MapHttpRoute(
                 name: "BidvDppApi",
                 routeTemplate: "bidv/dpp/{action}",
                 defaults: new { controller = "BidvDpp" }
             );

            //tich hop iHanoi dat lich kham (vCong 62017) - path web_api/... theo dung dac ta Swagger cua DLK Gateway
            config.Routes.MapHttpRoute(
                 name: "IHanoiTokenTake",
                 routeTemplate: "web_api/token/take",
                 defaults: new { controller = "IHanoi", action = "TokenTake" }
             );
            config.Routes.MapHttpRoute(
                 name: "IHanoiPing",
                 routeTemplate: "web_api/ping",
                 defaults: new { controller = "IHanoi", action = "Ping" }
             );
            config.Routes.MapHttpRoute(
                 name: "IHanoiLichHen",
                 routeTemplate: "web_api/lichhen/{action}",
                 defaults: new { controller = "IHanoi" }
             );

            config.Routes.MapHttpRoute(
                 name: "DefaultApi",
                 routeTemplate: "api/{controller}/{action}/{id}",
                 defaults: new { id = RouteParameter.Optional }
             );

            //tich hop hipo
            config.Routes.MapHttpRoute(
                 name: "HipoApi",
                 routeTemplate: "v1/{controller}/{action}/{id}",
                 defaults: new { id = RouteParameter.Optional }
             );

            //tich hop bank
            config.Routes.MapHttpRoute(
                 name: "BankApi",
                 routeTemplate: "payment-hlu/{action}",
                 defaults: new { controller = "PaymentHlu" }
             );

            //Do thoi gian xu ly cua tat ca api, ghi log rieng nhung api cham.
            //Dat truoc cac handler khac de bao trum toan bo pipeline Web API.
            config.MessageHandlers.Add(
                new ApiTimeHandler()
            );

            config.MessageHandlers.Add(
                new LogRawJsonRequestHandler()
            );

            //Gan header X-MOS-Filter-Guard cho request goi api nghiep vu ma khong co dieu kien loc.
            //Phai la message handler: luc OnActionExecuted response chua duoc tao.
            config.MessageHandlers.Add(
                new MOS.API.Base.FilterGuard.FilterGuardHeaderHandler()
            );

            config.Filters.Add(new ApiAuthenticationFilter());
            AreaRegistration.RegisterAllAreas();
        }
    }
}
