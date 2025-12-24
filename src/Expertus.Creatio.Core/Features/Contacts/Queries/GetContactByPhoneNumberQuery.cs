using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contacts.Queries;

public sealed record GetContactByPhoneNumberQuery(string PhoneNumber) : IRequest<Guid?>;
