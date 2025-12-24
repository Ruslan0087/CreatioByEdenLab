namespace Expertus.Creatio.Data;

public static class ErrorCodes
{
    public static class Validation
    {
        public const string ContactVerificationEmailEmpty = "validation.contacts.verification_email_empty";
        public const string OrderSameVAT = "validation.order.same_vat";
    }

    public const string ActivityCallNoLead = "activity.call.no_lead";
    public const string ActivityCallLeadNoCampaign = "activity.call.no_campaign";
    public const string ActivityCallNoCallThreshold = "activity.call.nocall_threshold";
    public const string ActivityCallRecallThreshold = "activity.call.recall_threshold";
    public const string ActivityCallTimeNotWithinCampaign = "activity.call.time_not_within_campaign";
    public const string ActivityCallDateGreaterTwoWeeks = "activity.call.date_greater_two_weeks";
    public const string ActivityCallDateLessCurrentDate = "activity.call.date_less_current_date";
    public const string ActivityCallDateExceedLeadLifetime = "activity.call.date_exceed_lead_lifetime";

    public const string Id3LicenseContactEmpty = "id3.validation.license_contact_empty";
}
