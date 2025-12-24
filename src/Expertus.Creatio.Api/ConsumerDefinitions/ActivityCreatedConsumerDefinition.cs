using Expertus.Creatio.Api.Consumers.Events.Activities;
using GreenPipes;
using MassTransit;
using MassTransit.ConsumeConfigurators;
using MassTransit.Definition;
using System;

namespace Expertus.Creatio.Api.ConsumerDefinitions;

public class ActivityCreatedConsumerDefinition : ConsumerDefinition<ActivityCreatedConsumer>
{
    protected override void ConfigureConsumer(
        IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ActivityCreatedConsumer> consumerConfigurator)
    {
        endpointConfigurator.UseMessageRetry(r => r.Incremental(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5)));
    }
}
