//using Infrastructure;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.ServiceModel.Channels;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Web;
//using System.Web.Http;
//using System.Web.Http.Controllers;
//using System.Web.Http.Filters;

//namespace WebApi.Filters
//{
//    public class IpMiddleware : ActionFilterAttribute, IAuthenticationFilter
//    {
//        public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
//        {
//            string ip = string.Empty;

//            string allowedIp = AppSetting.AllowedIpForDev;

//            if (context.Request.Properties.ContainsKey("MS_HttpContext"))
//            {
//                ip = ((HttpContextWrapper)context.Request.Properties["MS_HttpContext"]).Request.UserHostAddress;
//            }
//            //else if (context.Request.Properties.ContainsKey(RemoteEndpointMessageProperty.Name))
//            //{
//            //    RemoteEndpointMessageProperty prop = (RemoteEndpointMessageProperty)context.Request.Properties[RemoteEndpointMessageProperty.Name];
//            //    ip = prop.Address;
//            //}
//            else if (HttpContext.Current != null)
//            {
//                ip = HttpContext.Current.Request.UserHostAddress;
//            }

//            if (!string.IsNullOrEmpty(ip))
//            {
//                string[] allowedIps = allowedIp.Split(',');

//                if (allowedIps.Any(x => x == ip))
//                {
//                    return Task.FromResult(true);
//                }
//                else
//                {
//                    context.ErrorResult = new AuthenticationFailureResult("You are not allowed to make request on current resource", context.Request);
//                    return Task.FromResult(false);
//                }
//            }
//            context.ErrorResult = new AuthenticationFailureResult("You are not allowed to make request on current resource", context.Request);
//            return Task.FromResult(false);
//        }

//        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
//        {
//            context.ChallengeWith("UnAuthorized");
//            return Task.FromResult(0);
//        }
//    }
//}