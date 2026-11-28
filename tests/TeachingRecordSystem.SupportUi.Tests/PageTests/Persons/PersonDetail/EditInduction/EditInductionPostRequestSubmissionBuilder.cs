using TeachingRecordSystem.Core.Services.Persons;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail.EditInduction;

public class EditInductionPostRequestSubmissionBuilder : PostRequestSubmissionBuilder
{
    public DateOnly? StartDate { get; set; }
    public DateOnly? CompletedDate { get; set; }
    public InductionStatus? InductionStatus { get; set; }
    public Guid[]? ExemptionReasonIds { get; set; }
    public PersonInductionChangeReason? ChangeReason { get; set; }
    public bool? ProvideAdditionalInformation { get; set; }
    public string? AdditionalInformation { get; set; }
    public string? ChangeReasonDetail { get; set; }
    public TestEvidenceUploadModel Evidence { get; set; } = new();

    public EditInductionPostRequestSubmissionBuilder WithStartDate(DateOnly date)
    {
        StartDate = date;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithCompletedDate(DateOnly date)
    {
        CompletedDate = date;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithInductionStatus(InductionStatus status)
    {
        InductionStatus = status;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithExemptionReasonIds(Guid[] exemptionReasons)
    {
        ExemptionReasonIds = exemptionReasons;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithChangeReason(PersonInductionChangeReason changeReason, string? changeReasonDetail = null)
    {
        this.ChangeReason = changeReason;
        ChangeReasonDetail = changeReasonDetail;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithProvideAdditionalInformation(bool? provideAdditionalInformation, string? additionalInformation = null)
    {
        ProvideAdditionalInformation = provideAdditionalInformation;
        AdditionalInformation = additionalInformation;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, (HttpContent content, string filename)? evidenceFile = null)
    {
        Evidence.UploadEvidence = uploadEvidence;
        Evidence.EvidenceFile = evidenceFile;
        return this;
    }

    public EditInductionPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, Guid? evidenceFileId, string? evidenceFileName, string? evidenceFileSizeDescription)
    {
        Evidence.UploadEvidence = uploadEvidence;
        Evidence.UploadedEvidenceFile = evidenceFileId is not Guid id ? null : new()
        {
            FileId = id,
            FileName = evidenceFileName ?? "filename.jpg",
            FileSizeDescription = evidenceFileSizeDescription ?? "5 MB"
        };
        return this;
    }
}
