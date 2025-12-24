using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Data.Integrations.Id3;

namespace Expertus.Creatio.Data.Entities;

public partial record Contact
{
    public ICollection<EdlDirectionInContact> ContactDirections { get; set; } = null!;
    public ICollection<ContactCareer> Careers { get; set; } = null!;
    public ICollection<Lead> Leads { get; set; } = null!;
    public ICollection<ContactCommunication> Communications { get; set; } = null!;

    public void VerifyEmail()
    {
        if (string.IsNullOrWhiteSpace(BtcEmailVerification))
        {
            throw new BusinessException("Verification email is empty", ErrorCodes.Validation.ContactVerificationEmailEmpty);
        }

        BtcEmailVerified = true;
        Email = BtcEmailVerification!;
        BtcEmailVerification = string.Empty;
    }

    public ContactCareer AddPrimaryCareer(Account account, Job? job, bool isActual)
    {
        if (job?.RecordInactive ?? false)
        {
            throw new BusinessException("Unable to add not active job to a contact career");
        }

        var career = new ContactCareer
        {
            Id = Guid.NewGuid(),
            Contact = this,
            Current = isActual,
            Primary = true,
            StartDate = DateTime.UtcNow,
            AccountId = account.Id,
            Job = job
        };
        if (!isActual)
        {
            career.DueDate = DateTime.UtcNow;
        }

        Careers.Add(career);

        return career;
    }

    public void UpdateId3Directions(IEnumerable<UserDirection> id3Directions)
    {
        foreach (var userDirectionFromId3 in id3Directions)
        {
            var existingDirection = ContactDirections
                .FirstOrDefault(x => x.DirectionId == userDirectionFromId3.DirectionId);
            if (existingDirection is not null)
            {
                if (existingDirection.IsSubscribedToEmailNewsletter == userDirectionFromId3.IsSubscribed)
                {
                    continue;
                }

                existingDirection.IsSubscribedToEmailNewsletter = userDirectionFromId3.IsSubscribed;
                existingDirection.SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.Id3;
            }
            else
            {
                var direction = new EdlDirectionInContact
                {
                    Contact = this,
                    DirectionId = userDirectionFromId3.DirectionId,
                    IsSubscribedToEmailNewsletter = userDirectionFromId3.IsSubscribed,
                    SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.Id3
                };
                ContactDirections.Add(direction);
            }
        }
    }

    public void ActualizeAccountCareers(Guid accountId)
    {
        foreach (var career in Careers.Where(x => x.AccountId != accountId))
        {
            career.Current = false;
            career.Primary = false;
        }
    }

    public void UpdateAccount(Account? account)
    {
        if (account is not null)
        {
            AccountId = account.Id;
        }
    }

    public void SetPinCode(string pinCode)
    {
        BtcPINCode = pinCode;
    }

    public void SetUserId(int userId)
    {
        BtcBitrixId = userId.ToString();
    }
}
