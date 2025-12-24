  define("ClientMessageBridge", ["ConfigurationConstants"],
    function(ConfigurationConstants) {
        return {
            // Сообщения.
            messages: {
				"ReloadEntity": {
					// Тип сообщения — широковещательное, без указания конкретного подписчика.
                    "mode": Terrasoft.MessageMode.BROADCAST,
                    // Направление сообщения — публикация.
                    "direction": Terrasoft.MessageDirectionType.PUBLISH
				},
            },
            methods: {
                // Инициализация схемы.
                init: function() {
					this.callParent(arguments);
					this.addMessageConfig({
                        // Имя сообщения, получаемого по WebSocket.
                        sender: "ReloadEntity",
                        // Имя сообщения с которым оно будет разослано внутри системы.
                        messageName: "ReloadEntity"
                    });
                },                
            }
        };
    });