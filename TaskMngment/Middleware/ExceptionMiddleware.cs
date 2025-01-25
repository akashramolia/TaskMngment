//using Newtonsoft.Json;
//using System.Net;
//using System.Text;
//using System.Web.Http.Filters;
//using System.Web.Http;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http;
//using System.Web;
//using System.Web.Http.Tracing;

//namespace TaskMngment.Middleware
//{
//    public class ExceptionFilter : ExceptionFilterAttribute
//    {

//        public override void OnException(HttpActionExecutedContext context)
//        {
//            //GlobalConfiguration.Configuration.Services.Replace(typeof(ITraceWriter), new ApiLogger());
//            var token = string.Empty;
//            var trace = GlobalConfiguration.Configuration.Services.GetTraceWriter();

//            trace.Error(context.Request, "Controller : " + context.ActionContext.ControllerContext.ControllerDescriptor.ControllerType.FullName + Environment.NewLine + "Action : " + context.ActionContext.ActionDescriptor.ActionName, context.Exception, "JSON", context.Exception.StackTrace);

//            var exceptionType = context.Exception.GetType();

//            if (context.Request.Properties.ContainsKey("TokenData"))
//            {
//                string tokendata = context.Request.Properties["TokenData"].ToString();

//                token = JwtManager.GenerateToken(tokendata);
//            }

//            if (exceptionType.BaseType == typeof(AppException))
//            {
//                AppException ex = (AppException)context.Exception;
//                var resp = new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent(JsonConvert.SerializeObject(ex), Encoding.UTF8, "application/json"), ReasonPhrase = string.Format(Commons.Resources.AppException.PleaseCheckYourInput) };
//                if (!string.IsNullOrEmpty(token))
//                    resp.Headers.Add("token", token);
//                throw new HttpResponseException(resp);
//            }

//            else if (exceptionType == typeof(UnauthorizedAccessException))
//            {
//                var resp = new HttpResponseMessage(HttpStatusCode.Unauthorized) { Content = new StringContent(context.Exception.Message), ReasonPhrase = string.Format(Commons.Resources.AppException.AuthenticationError), };
//                throw new HttpResponseException(resp);
//            }

//            else
//            {
//                var resp = new HttpResponseMessage(HttpStatusCode.InternalServerError) { Content = new StringContent(context.Exception.Message), ReasonPhrase = string.Format(Commons.Resources.AppException.ErrorOccurred), };
//                throw new HttpResponseException(resp);
//            }
//        }

//    }
//}
