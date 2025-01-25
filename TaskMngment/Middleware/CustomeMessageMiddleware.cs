//using System;
//using System.Collections.Generic;
//using System.Configuration;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Web;
//using System.Web.Http;
//using System.Web.Http.Filters;

//namespace WebApi.Filters
//{
//    public class CustomeMessageMiddleware : ActionFilterAttribute, IAuthenticationFilter
//    {
//        public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
//        {
//            if (ConfigurationManager.AppSettings["IsShowCustomError"].ToString() == "true")
//            {
//                var CustomError = ConfigurationManager.AppSettings["CustomErrorMessage"].ToString();
//                var ErrorReasonPharce = ConfigurationManager.AppSettings["ErrorReasonPharce"].ToString();
//                context.ErrorResult = new CustomErrorResult(ErrorReasonPharce, CustomError, context.Request);
//                return Task.FromResult(false);
//            }
//            else return Task.FromResult(true);
//        }

//        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
//        {
//            context.ChallengeWith("Maintainance");
//            return Task.FromResult(0);
//        }

//        public class CustomErrorResult : IHttpActionResult
//        {
//            public string ReasonPhrase { get; private set; }

//            public HttpRequestMessage Request { get; private set; }
//            public HttpContent Content { get; private set; }

//            public CustomErrorResult(string reasonPhrase,string content, HttpRequestMessage request)
//            {
//                ReasonPhrase = reasonPhrase;
//                Request = request;
//                Content = new StringContent(content);
//            }

//            public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
//            {
//                return Task.FromResult(Execute());
//            }

//            private HttpResponseMessage Execute()
//            {
//                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
//                response.RequestMessage = Request;
//                response.ReasonPhrase = ReasonPhrase;
//                response.Content = Content;
//                return response;
//            }
//        }
//    }
//}