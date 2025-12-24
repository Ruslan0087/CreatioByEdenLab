using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ICampaignProductsRepository
{
    Task<IEnumerable<BtcProductsInCampania>> GetByProductIdAsync(Guid productId);
}
