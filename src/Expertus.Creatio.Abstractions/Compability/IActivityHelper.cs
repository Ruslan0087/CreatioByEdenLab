using System;

namespace Expertus.Creatio.Abstractions.Compability;

// TODO: Rewrite to proper implementation. Remove this wrapper.
public interface IActivityHelper
{
    void ChangeOwnerInActivitiesBySelect(Guid[] selectedRecords, Guid newOwnerId, DateTime newDate);
    void ChangeOwnerInActivitiesByFilter(string esqSerialized, Guid newOwnerId, DateTime newDate);
}
