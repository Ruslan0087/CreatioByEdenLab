using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Leads.Queries;

public record GetId3NewSalesQualificationLeadsQuery(
    int? Take, int? Skip, int? DaysToProcess, IEnumerable<Guid?> MainProductTypeIds) :
    IRequest<IEnumerable<Lead>>;
