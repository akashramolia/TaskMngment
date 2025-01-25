//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Net.Http.Headers;
//using System.Security.Claims;
//using System.Security.Principal;
//using System.Web.Http;
//using System.Web.Http.Filters;
//using System.Web.Http.Controllers;
//using System.Web.Http.Tracing;

//namespace TaskMngment
//{
//    public class JwtAuthenticationAttribute : ActionFilterAttribute, IAuthenticationFilter
//    {
//        public string Realm { get; set; }
//        public override bool AllowMultiple => false;

//        //public string TokenData;


//        //public JwtAuthenticationAttribute(IEmployeeRepository empRepo)
//        //{
//        //    _empRepo = empRepo;
//        //}

//        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
//        {
//            string tokenData = string.Empty;

//            if (actionExecutedContext.Request.Properties.ContainsKey("TokenData"))
//                tokenData = actionExecutedContext.Request.Properties["TokenData"].ToString();



//            if (string.IsNullOrEmpty(tokenData) && actionExecutedContext.Exception == null)
//            {
//                var User = actionExecutedContext.ActionContext.RequestContext.Principal;
//                var user = (ClaimsIdentity)User.Identity;
//                var claim = user.Claims.FirstOrDefault();
//                if (claim != null && string.IsNullOrEmpty(tokenData))
//                {
//                    tokenData = claim.Value;
//                }
//            }
//            if (!string.IsNullOrEmpty(tokenData) && actionExecutedContext.Response != null)
//            {
//                base.OnActionExecuted(actionExecutedContext);
//                string newtoken = JwtManager.GenerateToken(tokenData);
//                actionExecutedContext.Response.Headers.Add("token", newtoken);
//            }
//            //actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
//            //actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "*");
//            //actionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
//        }

//        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
//        {
//            if (SkipAuthorization(context.ActionContext))
//            {
//                return;
//            }

//            var request = context.Request;
//            var authorization = request.Headers.Authorization;

//            if (authorization == null || authorization.Scheme != "Bearer")
//            {
//                context.ErrorResult = new AuthenticationFailureResult("Missing Token,please login.", request);
//                return;
//            }
//            if (string.IsNullOrEmpty(authorization.Parameter))
//            {
//                context.ErrorResult = new AuthenticationFailureResult("Missing Token,please login.", request);
//                return;
//            }

//            var token = authorization.Parameter;
//            var principal = await AuthenticateJwtToken(token);
//            if (principal == null)
//                context.ErrorResult = new AuthenticationFailureResult("Session has been expired,please login.", request);
//            else context.Principal = principal;


//        }

//        private static bool SkipAuthorization(HttpActionContext actionContext)
//        {
//            if (!actionContext.ActionDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any<System.Web.Http.AllowAnonymousAttribute>())
//                return actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any<System.Web.Http.AllowAnonymousAttribute>();
//            return true;
//        }

//        private async Task<bool> CheckEmployeeStatus(string mobileNo)
//        {
//            //_empRepo = (IEmployeeRepository)UnityConfig.DependencyResolver.GetService(typeof(IEmployeeRepository));
//            //var EmpSpec = new GetEmployeeByMobileNoSpec(mobileNo);
//            //var emp = await _empRepo.FirstAsync(EmpSpec);
//            //return emp?.UserStatus == ApplicationCore.Entities.UserStatus.Inactive;
//            return true;
//            //context.ErrorResult = new AuthenticationFailureResult("Your account is Inactive,please contact your admin.", request);
//        }

//        private static bool ValidateToken(string token, out string mobileNo, out string orgId)
//        {
//            //Decryption Token
//            token = AESEncryptionDecryption.Decrypt(token);
//            //Change Over

//            mobileNo = null;
//            orgId = null;

//            var simplePrinciple = JwtManager.GetPrincipal(token);
//            var identity = simplePrinciple?.Identity as ClaimsIdentity;

//            if (identity == null)
//                return false;

//            if (!identity.IsAuthenticated)
//                return false;

//            var dataClaim = identity.FindFirst(ClaimTypes.UserData);
//            string userData = dataClaim?.Value;

//            mobileNo = userData.Split('|')?[0];
//            orgId = userData.Split('|')?[1];

//            if (string.IsNullOrEmpty(mobileNo) || string.IsNullOrEmpty(orgId))
//                return false;

//            return true;
//        }

//        protected async Task<IPrincipal> AuthenticateJwtToken(string token)
//        {
//            string mobileNo;
//            string orgId;

//            if (ValidateToken(token, out mobileNo, out orgId))
//            {
//                //TokenData = username;

//                // based on username to get more information from database in order to build local identity
//                if (await CheckEmployeeStatus(mobileNo))
//                    throw new InactiveStatusException();


//                var claims = new List<Claim>
//                {
//                    new Claim(ClaimTypes.UserData, mobileNo+"|"+orgId)                    
//                    // Add more claims if needed: Roles, ...
//                };

//                var identity = new ClaimsIdentity(claims, "Jwt");
//                IPrincipal user = new ClaimsPrincipal(identity);

//                return user;
//            }

//            return null;
//        }

//        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
//        {
//            Challenge(context);
//            return Task.FromResult(0);
//        }

//        private void Challenge(HttpAuthenticationChallengeContext context)
//        {
//            string parameter = null;

//            if (!string.IsNullOrEmpty(Realm))
//                parameter = "realm=\"" + Realm + "\"";

//            context.ChallengeWith("Bearer", parameter);
//        }

//    }



//    public static class HttpAuthenticationChallengeContextExtensions
//    {
//        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, string scheme)
//        {
//            ChallengeWith(context, new AuthenticationHeaderValue(scheme));
//        }

//        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, string scheme, string parameter)
//        {
//            ChallengeWith(context, new AuthenticationHeaderValue(scheme, parameter));
//        }

//        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, AuthenticationHeaderValue challenge)
//        {
//            if (context == null)
//            {
//                throw new ArgumentNullException("context");
//            }

//            context.Result = new AddChallengeOnUnauthorizedResult(challenge, context.Result);
//        }
//    }

//    public class AddChallengeOnUnauthorizedResult : IHttpActionResult
//    {
//        public AddChallengeOnUnauthorizedResult(AuthenticationHeaderValue challenge, IHttpActionResult innerResult)
//        {
//            Challenge = challenge;
//            InnerResult = innerResult;
//        }

//        public AuthenticationHeaderValue Challenge { get; private set; }

//        public IHttpActionResult InnerResult { get; private set; }

//        public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
//        {

//            HttpResponseMessage response = await InnerResult.ExecuteAsync(cancellationToken);

//            if (response.StatusCode == HttpStatusCode.Unauthorized)
//            {
//                // Only add one challenge per authentication scheme.
//                if (!response.Headers.WwwAuthenticate.Any((h) => h.Scheme == Challenge.Scheme))
//                {
//                    response.Headers.WwwAuthenticate.Add(Challenge);
//                }
//            }

//            return response;
//        }
//    }

//    public class AuthenticationFailureResult : IHttpActionResult
//    {
//        public AuthenticationFailureResult(string reasonPhrase, HttpRequestMessage request)
//        {
//            ReasonPhrase = reasonPhrase;
//            Request = request;
//            Content = new StringContent(reasonPhrase);
//        }

//        public string ReasonPhrase { get; private set; }

//        public HttpRequestMessage Request { get; private set; }
//        public HttpContent Content { get; private set; }

//        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
//        {
//            return Task.FromResult(Execute());
//        }

//        private HttpResponseMessage Execute()
//        {
//            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
//            response.RequestMessage = Request;
//            response.ReasonPhrase = ReasonPhrase;
//            response.Content = Content;
//            return response;
//        }
//    }
//}
