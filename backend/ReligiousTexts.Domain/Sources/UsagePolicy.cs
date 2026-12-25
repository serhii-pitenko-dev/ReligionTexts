namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// Computes whether a use of a dataset is allowed (PROVENANCE_AND_RIGHTS §5, R-35). Deny by default: no evaluation,
/// an unknown or negative assessment, a missing, refused or revoked owner authorization, or (for reading) a denied
/// local storage all deny the use.
/// </summary>
/// <remarks>
/// Implemented subset: source exclusions, maintainer requests and the commercial deployment profile have no records
/// yet, so they are not inputs here. No dataset with such facts is imported. An <see cref="UsageAssessment.Unknown"/>
/// assessment is always denied, because no authorization basis for accepting unknown permissions is implemented.
/// </remarks>
public static class UsagePolicy
{
    public static (UsageVerdictOutcome Outcome, string Reason) Evaluate(Dataset dataset, UsageType use)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        var evaluation = dataset.CurrentRightsEvaluation;
        if (evaluation is null)
        {
            return Denied("No rights evaluation is recorded for this dataset.");
        }

        var assessment = evaluation.Decision(use).Assessment;
        switch (assessment)
        {
            case UsageAssessment.NotAllowed or UsageAssessment.Excluded:
                return Denied($"The evaluated terms do not permit this use ({assessment}).");
            case UsageAssessment.Unknown:
                return Denied("The permission for this use is unknown; an unknown permission is never granted.");
        }

        if (use is UsageType.PrivateReading or UsageType.PublicDisplay)
        {
            var storage = Evaluate(dataset, UsageType.LocalStorage);
            if (storage.Outcome != UsageVerdictOutcome.Allowed)
            {
                return Denied($"Reading requires local storage, which is denied: {storage.Reason}");
            }
        }

        var authorization = dataset.Authorizations
            .Where(a => a.Use == use && a.RightsEvaluationId == evaluation.Id)
            .OrderByDescending(a => a.DecidedAt)
            .ThenByDescending(a => a.Id)
            .FirstOrDefault();

        return authorization?.Status switch
        {
            null => Denied("No owner authorization is recorded for this use under the current evaluation."),
            UsageAuthorizationStatus.Refused => Denied($"The owner refused this use ({authorization.DecisionReference})."),
            UsageAuthorizationStatus.Revoked => Denied($"The owner authorization was revoked: {authorization.RevocationReason}"),
            // A superseded approval is never the latest while its restatement exists; if it were, nothing would approve the use.
            UsageAuthorizationStatus.Superseded => Denied("The owner authorization was superseded and no restatement of it is recorded."),
            _ => (UsageVerdictOutcome.Allowed,
                $"Assessed {assessment} under the evaluation of {evaluation.EvaluatedOn:yyyy-MM-dd}; authorized by {authorization.DecisionReference.TrimEnd('.')}."),
        };
    }

    private static (UsageVerdictOutcome, string) Denied(string reason) => (UsageVerdictOutcome.Denied, reason);
}
