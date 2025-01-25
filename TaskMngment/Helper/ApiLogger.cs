//using Newtonsoft.Json;
//using Serilog;
//using System;
//using System.Linq;
//using System.Net.Http;
//using System.ServiceModel.Channels;
//using System.Text;
//using System.Web;
//using System.Web.Http.Tracing;


//namespace WebApi
//{
//    public class ApiLogger : ITraceWriter
//    {

//        private void LogRecord(TraceRecord record)
//        {
//            var message = new StringBuilder();

//            if (!string.IsNullOrWhiteSpace(record.Message))
//                message.Append("").Append(record.Message + Environment.NewLine);

//            if (record.Request != null)
//            {
//                if (record.Request.Method != null)
//                    message.Append("Method: " + record.Request.Method + Environment.NewLine);

//                if (record.Request.RequestUri != null)
//                    message.Append("").Append("URL: " + record.Request.RequestUri + Environment.NewLine);

//                if (record.Request.Headers != null && record.Request.Headers.Contains("Token") && record.Request.Headers.GetValues("Token") != null && record.Request.Headers.GetValues("Token").FirstOrDefault() != null)
//                    message.Append("").Append("Token: " + record.Request.Headers.GetValues("Token").FirstOrDefault() + Environment.NewLine);

//                if (record.Request.Headers != null && record.Request.Headers.Contains("AppVersion") && record.Request.Headers.GetValues("AppVersion") != null && record.Request.Headers.GetValues("AppVersion").FirstOrDefault() != null)
//                    message.Append("").Append("AppVersion: " + record.Request.Headers.GetValues("AppVersion").FirstOrDefault() + Environment.NewLine);

//                if (record.Request.Headers != null && record.Request.Headers.Contains("Platform") && record.Request.Headers.GetValues("Platform") != null && record.Request.Headers.GetValues("Platform").FirstOrDefault() != null)
//                    message.Append("").Append("DevicePlatform: " + record.Request.Headers.GetValues("Platform").FirstOrDefault() + Environment.NewLine);
//                if (record.Request.Properties.ContainsKey("MS_HttpContext"))
//                {
//                    message.Append("").Append("IpAddress: " + ((HttpContextWrapper)record.Request.Properties["MS_HttpContext"]).Request.UserHostAddress + Environment.NewLine);
//                }
//                else if(record.Request.Properties.ContainsKey(RemoteEndpointMessageProperty.Name))
//                {
//                    RemoteEndpointMessageProperty props = (RemoteEndpointMessageProperty)record.Request.Properties[RemoteEndpointMessageProperty.Name];
//                    message.Append("").Append("IpAddress: " + props.Address + Environment.NewLine);
//                }
//                if (record.Request.Headers != null && record.Request.Headers.Contains("Accept-Language") && record.Request.Headers.GetValues("Accept-Language") != null && record.Request.Headers.GetValues("Accept-Language").FirstOrDefault() != null)
//                    message.Append("").Append("Accept-Language: " + record.Request.Headers.GetValues("Accept-Language").FirstOrDefault() + Environment.NewLine);
                
//            }

//            if (!string.IsNullOrWhiteSpace(record.Category))
//                message.Append("").Append(record.Category);

//            if (!string.IsNullOrWhiteSpace(record.Operator))
//                message.Append(" ").Append(record.Operator).Append(" ").Append(record.Operation);

//            if (record.Exception != null && !string.IsNullOrWhiteSpace(record.Exception.GetBaseException().Message))
//            {
//                var exceptionType = record.Exception.GetType();
//                message.Append(Environment.NewLine);
//                message.Append("").Append("Error: " + exceptionType.ToString() + ":" + record.Exception.GetBaseException().Message + Environment.NewLine);
//            }

//            switch (record.Level)
//            {

//                case TraceLevel.Debug:
//                    Log.Debug(Convert.ToString(message) + Environment.NewLine);
//                    break;

//                case TraceLevel.Error:
//                    Log.Error(Convert.ToString(message) + Environment.NewLine);
//                    break;

//                case TraceLevel.Fatal:
//                    Log.Fatal(Convert.ToString(message) + Environment.NewLine);
//                    break;

//                case TraceLevel.Info:
//                    Log.Information(Convert.ToString(message) + Environment.NewLine);
//                    break;

//                case TraceLevel.Warn:
//                    Log.Warning(Convert.ToString(message) + Environment.NewLine);
//                    break;
//            }

//        }

//        public void Trace(HttpRequestMessage request, string category, TraceLevel level, Action<TraceRecord> traceAction)
//        {
//            if (level != TraceLevel.Off)
//            {
//                if (traceAction != null && traceAction.Target != null)
//                {
//                    category = category + Environment.NewLine + "Action Parameters : " + JsonConvert.SerializeObject(traceAction.Target);
//                }
//                var record = new TraceRecord(request, category, level);
//                if (traceAction != null) traceAction(record);
//                LogRecord(record);
//            }
//        }
//    }
//}