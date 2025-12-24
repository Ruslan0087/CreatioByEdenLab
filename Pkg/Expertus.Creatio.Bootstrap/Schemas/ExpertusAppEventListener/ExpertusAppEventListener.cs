using System;
using Terrasoft.Core;
using Terrasoft.Web.Common;

namespace Expertus.Creatio.Bootstrap
{
    public class ExpertusAppEventListener : AppEventListenerBase
    {
        private Type _programType;
        
        public ExpertusAppEventListener()
        {
            _programType = Type.GetType("Expertus.Creatio.Bootstrap.Files.Program, Expertus.Creatio.Bootstrap");
        }
        
        public override void OnAppStart(AppEventContext context)
        {
            var appConnection = context.Application["AppConnection"] as AppConnection;
            
            var mainMethod = _programType?.GetMethod("Main");
            mainMethod?.Invoke(null, new object[] { appConnection });
        }
        
        public override void OnAppEnd(AppEventContext context)
        {
            var mainMethod = _programType?.GetMethod("Shutdown");
            mainMethod?.Invoke(null, new object[] { });
        }
    }
} 