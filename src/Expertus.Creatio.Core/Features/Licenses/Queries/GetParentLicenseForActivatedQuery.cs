using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Licenses.Queries;

public record GetParentLicenseForActivatedQuery(Guid LicenseId) : IRequest<Guid>;
