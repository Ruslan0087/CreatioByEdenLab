using Expertus.Creatio.Data.Entities;
using MediatR;

namespace Expertus.Creatio.Core.Features.Products.Commands;

public record FillProductBaseUnitFromDefaultsCommand(Product Product) : IRequest;
