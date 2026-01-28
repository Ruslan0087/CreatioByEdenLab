using Common.Logging;
using System;
using Terrasoft.Core;
using Terrasoft.Web.Common;

namespace Expertus.Creatio.Bootstrap
{
	public class ExpertusAppEventListener : AppEventListenerBase
    {
        private static bool _isSentryInitialized = false;
        private static readonly object _lockObject = new object();
        private static readonly ILog _log = LogManager.GetLogger("Expertus"); 
		
        public override void OnAppStart(AppEventContext context)
        {
            _log.Info("=== ExpertusAppEventListener.OnAppStart ===");

            InitSentry();
        }

		private static void InitSentry()
		{
			lock (_lockObject)
            {
                if (!_isSentryInitialized)
                {
                    Sentry.SentrySdk.Init(o =>
                    {
                        // Tells which project in Sentry to send events to:
                        o.Dsn = "https://50a316bd2514d8c73453c93235a9e4f0@sentry.exp.com.ua/22";
                        // When configuring for the first time, to see what the SDK is doing:
                        o.Debug = true;
                    });

                    _isSentryInitialized = true;

                    _log.Info("=== ExpertusAppEventListener.OnAppStart SentrySdk.Init called ===");
                }
            }

            Sentry.SentrySdk.CaptureMessage("Hello Sentry from ExpertusAppEventListener.InitSentry60");
		}
        
    }
} 