using MediatR;

namespace Expertus.Creatio.Core.Features.Licenses.Commands;

public record GenerateLicenseUcdNumberCommand : IRequest<string>;
