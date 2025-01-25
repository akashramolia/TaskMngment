//using Serilog;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Web;
//using WebApi;

//namespace WebApi.Filters
//{
//    public class LogMetadata
//    {
//        public string RequestUri { get; set; }
//        public string RequestMethod { get; set; }
//        public DateTime? RequestTimestamp { get; set; }
//        public HttpStatusCode ResponseStatusCode { get; set; }
//        public DateTime? ResponseTimestamp { get; set; }
//        public string IpAddress { get; set; }
//    }

//    public class CustomLogHandler : DelegatingHandler
//    {
//        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
//        {
//            var logMetadata = BuildRequestMetadata(request);
//            var response = await base.SendAsync(request, cancellationToken);
//            logMetadata = BuildResponseMetadata(logMetadata, response);
//            SendToLog(logMetadata);
//            return response;
//        }
//        private LogMetadata BuildRequestMetadata(HttpRequestMessage request)
//        {
//            LogMetadata log = new LogMetadata
//            {
//                RequestMethod = request.Method.Method,
//                RequestTimestamp = DateTime.Now,
//                RequestUri = request.RequestUri.ToString(),
//                IpAddress = ((HttpContextWrapper)request.Properties["MS_HttpContext"]).Request.UserHostAddress
//        };
//            return log;
//        }
//        private LogMetadata BuildResponseMetadata(LogMetadata logMetadata, HttpResponseMessage response)
//        {
//            logMetadata.ResponseStatusCode = response.StatusCode;
//            logMetadata.ResponseTimestamp = DateTime.Now;
//            return logMetadata;
//        }


//        private bool SendToLog(LogMetadata logMetadata)
//        {
//            var message = new StringBuilder();
//            if (logMetadata.IpAddress != null)
//                message.Append("IP Address : " + logMetadata.IpAddress + "|");
//            if (logMetadata.RequestMethod != null)
//                message.Append("Method: " + logMetadata.RequestMethod + " |");
//            if (logMetadata.RequestUri != null)
//                message.Append("").Append("URL: " + logMetadata.RequestUri + "|");
//            if (logMetadata.RequestTimestamp != null)
//                message.Append("Request DateTime: " + logMetadata.RequestTimestamp + " |");
//            if (logMetadata.ResponseTimestamp != null)
//                message.Append("").Append("ResponseDateTime: " + logMetadata.ResponseTimestamp + " |");
//            if (logMetadata.RequestTimestamp != null && logMetadata.ResponseTimestamp != null)
//                message.Append("").Append("Total Duration: " + logMetadata.ResponseTimestamp.Value.Subtract(logMetadata.RequestTimestamp.Value).TotalMilliseconds + " |");
//                message.Append("").Append("Status Code: " + (int)logMetadata.ResponseStatusCode + ".");
            
//            Log.Information("ApiLog: "+ message.ToString());
//            // TODO: Write code here to store the logMetadata instance to a pre-configured log store...
//            return true;
//        }
//    }
//}