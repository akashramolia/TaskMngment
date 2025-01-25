using System;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Tracing;


namespace WebApi.Filters
{
    //public class LoggingMiddleware : ActionFilterAttribute
    //{
    //    public override void OnActionExecuting(HttpActionContext filterContext)
    //    {
    //        //GlobalConfiguration.Configuration.Services.Replace(typeof(ITraceWriter), new ApiLogger());

    //        var trace = GlobalConfiguration.Configuration.Services.GetTraceWriter();
    //        //filterContext.Request.Properties.Add("RequestDateTime", DateTime.UtcNow.ToString());
    //        trace.Info(filterContext.Request, "Controller : " + filterContext.ControllerContext.ControllerDescriptor.ControllerType.FullName + Environment.NewLine + "Action : " + filterContext.ActionDescriptor.ActionName, "JSON", filterContext.ActionArguments);
    //    }

    //    //public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
    //    //{
    //    //    var responseDateTime = DateTime.UtcNow;
    //    //    var requestDateTime = DateTime.Parse(actionExecutedContext.Request.Properties["RequestDateTime"].ToString());
    //    //    var executionTime = responseDateTime.Subtract(requestDateTime).TotalMilliseconds;
    //    //    base.OnActionExecuted(actionExecutedContext);
    //    //}
    //}
}