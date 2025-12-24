 define("BaseDataView", [],function() {
        return {
            // Сообщения.
            messages: {
				"BtcUniversalNotifications": {
                    // Тип сообщения — широковещательное, без указания конкретного подписчика.
                    "mode": Terrasoft.MessageMode.BROADCAST,
                    // Направление сообщения — публикация.
                    "direction": Terrasoft.MessageDirectionType.SUBSCRIBE
                },
            },
            methods: {
                // Инициализация схемы.
                init: function() {
                    // Вызов родительского метода.
                    this.callParent(arguments);
					this.sandbox.subscribe("BtcUniversalNotifications", this.onBtcUniversalNotifications, this);
                },
				onBtcUniversalNotifications: function(messageJson) {
					if(messageJson.userId == Terrasoft.SysValue.CURRENT_USER.value)
					this.Terrasoft.showInformation(messageJson.message);
				},
            }
        };
    });