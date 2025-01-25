//using Infrastructure;
//using Serilog;
//using Serilog.Debugging;
//using Serilog.Events;
//using System.Diagnostics;
//using System.IO;

//namespace WebApi
//{
//    public static class SerilogConfig
//    {
//        public static void Configuration()
//        {
//            SelfLog.Enable(msg => Debug.WriteLine(msg));

//            string currentdir = OSSetting.RootDirectory;

//            if (!Directory.Exists(currentdir + "//logs"))
//            {
//                Directory.CreateDirectory(currentdir + "//logs");
//            }

//            Log.Logger = new LoggerConfiguration()
//                    .MinimumLevel.Debug()
//                    .Enrich.FromLogContext()
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("Migration"))
//                        .WriteTo.File($"{currentdir}//logs//migrationlog.txt",
//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("ApiLog"))
//                        .WriteTo.File($"{currentdir}//logs//apilog.txt",
//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("Profiler"))
//                        .WriteTo.File($"{currentdir}//logs//profilerlog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("MongoDBQuery"))
//                        .WriteTo.File($"{currentdir}//logs//mongodblog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.MessageTemplate.Text.Contains("BackJob"))
//                        .WriteTo.File($"{currentdir}//logs//backjoblog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Information && 
//                           !e.MessageTemplate.Text.Contains("Profiler") && !e.MessageTemplate.Text.Contains("MongoDBQuery") && !e.MessageTemplate.Text.Contains("ApiLog"))
//                        .WriteTo.File($"{currentdir}//logs//infolog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Error && !e.MessageTemplate.Text.Contains("Migration") && !e.MessageTemplate.Text.Contains("BackJob"))
//                        .WriteTo.File($"{currentdir}//logs//errorlog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                        .WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Fatal)
//                        .WriteTo.File($"{currentdir}//logs//fatallog.txt",

//                    rollingInterval: RollingInterval.Day, rollOnFileSizeLimit: true, shared: true))
//                    .CreateLogger();

//        }

//    }
//}