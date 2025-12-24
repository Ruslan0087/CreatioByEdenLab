using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Activities.GetActivityRecallCount;

public record GetActivityRecallCountQuery(Guid OwnerId, DateTime NextCallDate) : IRequest<int>;
