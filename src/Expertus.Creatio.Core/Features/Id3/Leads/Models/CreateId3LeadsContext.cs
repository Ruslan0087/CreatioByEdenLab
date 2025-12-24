using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Leads.Models;

public record CreateId3LeadsContext
{
    public List<Job>? Jobs { get; set; }
    public List<Product>? Products { get; set; }
    public List<BtcCampaniaEventLook>? Events { get; set; }
    public List<Contact>? Contacts { get; set; }
}
