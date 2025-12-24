using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Messaging.Common;

namespace Expertus.Creatio
{
    public class LiveUpdatesService : ILiveUpdatesService
    {
        private readonly IUserContext _userContext;
        private readonly ILogger<LiveUpdatesService> _logger;
        private readonly IMsgChannelManager _msgChannelManager;

        public LiveUpdatesService(
            IUserContext userContext,
            ILogger<LiveUpdatesService> logger,
            IMsgChannelManager msgChannelManager)
        {
            _userContext = userContext;
            _logger = logger;
            _msgChannelManager = msgChannelManager;
        }

        public Task Send(string sender, object message, CancellationToken cancellationToken = default)
        {
            if (!CanSendMessage())
            {
                return Task.CompletedTask;
            }

            var userChannel = _msgChannelManager.FindItemByUId(_userContext.CurrentUser.Id);
            if (userChannel != null)
            {
                var messageText = ToWebSocketBody(message);

                SendInternal(userChannel, sender, messageText);
            }
            else
            {
                _logger.LogInformation("Channel not found for user {@UserName} from {@Sender}",
                    _userContext.CurrentUser.Name, sender);
            }

            return Task.CompletedTask;
        }

        public Task Send(Guid userId, string sender, object message, CancellationToken cancellationToken = default)
        {
            if (!CanSendMessage())
            {
                return Task.CompletedTask;
            }

            var userChannel = _msgChannelManager.FindItemByUId(userId);
            if (userChannel != null)
            {
                var messageText = ToWebSocketBody(message);

                SendInternal(userChannel, sender, messageText);
            }
            else
            {
                _logger.LogWarning("Cannot find web socket channel for {@UserId}", userId);
            }

            return Task.CompletedTask;
        }

        public Task Broadcast(string sender, object message, CancellationToken cancellationToken = default)
        {
            if (!CanSendMessage())
            {
                return Task.CompletedTask;
            }

            var messageText = ToWebSocketBody(message);

            foreach (var userChannel in _msgChannelManager.Channels.Values)
            {
                SendInternal(userChannel, sender, messageText);
            }

            return Task.CompletedTask;
        }

        private bool CanSendMessage()
        {
            if (_msgChannelManager is null)
            {
                _logger.LogWarning("Cannot post web socket message when channel is not running");
                return false;
            }
            return true;
        }

        private static string ToWebSocketBody(object message)
        {
            if (!(message is string messageText))
                messageText = JsonConvert.SerializeObject(message);

            return messageText;
        }

        private static void SendInternal(IMsgChannel channel, string sender, string msg)
        {
            IMsg simpleMessage = new SimpleMessage
            {
                Id = Guid.NewGuid(),
                Body = msg
            };
            simpleMessage.Header.Sender = sender;
            channel.PostMessage(simpleMessage);
        }
    }
}
