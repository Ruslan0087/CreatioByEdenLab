using System;
using System.Threading;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Web.Common;
using Btech.Base.Log;

namespace Btech
{
	public class Btc1cIntegrationListenerManager : AppEventListenerBase
	{
		protected SystemUserConnection SystemUserConnection { get; private set; }
		private static Thread _mainThread;
		public static string CurrentStatus { get; set; } = "Stopped";


		#region Overrides methods
		public override void OnAppStart(AppEventContext context)
		{
			base.OnAppStart(context);
			SystemUserConnection = GetUserConnection(context);
			AsyncStartMainThread();
		}
		public override void OnAppEnd(AppEventContext context)
		{
			base.OnAppEnd(context);
			SystemUserConnection = GetUserConnection(context);
			StopMainThread();
		}
		public override void OnSessionStart(AppEventContext context)
		{
			base.OnSessionStart(context);
			SystemUserConnection = GetUserConnection(context);
			TryAsyncStartMainThread();
		}
		public override void OnSessionEnd(AppEventContext context)
		{
			base.OnSessionEnd(context);
			SystemUserConnection = GetUserConnection(context);
		}
		#endregion


		void TryAsyncStartMainThread()
		{
			if (_mainThread == null || _mainThread.IsAlive == false)
			{
				_mainThread = new Thread(MainProcessing);
				_mainThread.Start();
			}
		}
		void AsyncStartMainThread()
		{
			if (_mainThread != null)
			{
				_mainThread.Abort();
			}
			_mainThread = new Thread(MainProcessing);
			_mainThread.Start();
		}
		void StopMainThread()
		{
			if (_mainThread != null)
			{
				_mainThread.Abort();
				_mainThread = null;
			}
		}


		void MainProcessing()
		{
			var isEnabledLogs1C = (bool)Terrasoft.Core.Configuration.SysSettings.GetValue(SystemUserConnection, "BtcIsEnabledLogs1С");
			try
			{
				CurrentStatus = "MainProcessing";
				try
				{
					while (true)
					{
						try
						{
							if ((bool)Terrasoft.Core.Configuration.SysSettings.GetValue(SystemUserConnection, "BtcStopBackgroundIntegration1C")) break;
							if (CurrentStatus != "Running") 
							{
								if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Thread status (start)", "Former status: " + CurrentStatus, SystemUserConnection);
								CurrentStatus = "Running";
							}
							if (!(bool)Terrasoft.Core.Configuration.SysSettings.GetValue(SystemUserConnection, "BtcStopSending")) 
							{
								BtcSendingTo1CHelper.SendEntitiesTo1C(100, SystemUserConnection);
								BtcSendingTo1CHelper.ResendEntitiesTo1C(100, SystemUserConnection);
							}
							BtcHelper1C.Process1CQueueByLastSyncDate(SystemUserConnection);
							Thread.Sleep((int)Terrasoft.Core.Configuration.SysSettings.GetValue(SystemUserConnection, "BtcBacgroundIntegrationPeriod1C") * 1000);
						}
						catch (ThreadAbortException)
						{
							break;
						}
						catch (Exception ex)
						{
							if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Thread exception", ex, SystemUserConnection);
						}
					}
				}
				catch (ThreadAbortException)
				{
					_mainThread = null;
				}
				_mainThread = null;
				if (CurrentStatus != "Stopped")
				{
					if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Thread status (stop)", SystemUserConnection);
					CurrentStatus = "Stopped";
				}
			}
			catch
			{

			}
		}
		
		protected SystemUserConnection GetUserConnection(AppEventContext context)
		{
			if (!(context.Application["AppConnection"] is AppConnection appConnection))
			{
				throw new ArgumentNullOrEmptyException("AppConnection");
			}
			
			var currentAppConnection = (AppConnection)context.Application["AppConnection"];
			var systemUserConnection = (SystemUserConnection)currentAppConnection.SystemUserConnection;
			return systemUserConnection;
		}
	}
}
