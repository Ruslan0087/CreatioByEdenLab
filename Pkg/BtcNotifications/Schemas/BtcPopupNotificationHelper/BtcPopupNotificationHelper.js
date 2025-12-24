define("BtcPopupNotificationHelper", [], function() {
	function sendPopupNotification(message) {
		var processName = "BtcPopupNotification";
		var args = {
			sysProcessName: processName,
			parameters: {
				"BtcTextMessage": message,
				"BtcUser": Terrasoft.SysValue.CURRENT_USER.value
			},
			callback: function (){

			},
			scope: this
		};
		Terrasoft.ProcessModuleUtilities.executeProcess(args);
	}
	return {
		sendPopupNotification: sendPopupNotification
	};
});
