using TeachingRecordSystem.Core.Services.Persons;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail.EditDetails;

public class EditDetailsPostRequestSubmissionBuilder : PostRequestSubmissionBuilder
{
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? EmailAddress { get; set; }
    public string? MobileNumber { get; set; }
    public string? NationalInsuranceNumber { get; set; }
    public Gender? Gender { get; set; }
    public object? Reason { get; set; }
    public string? ReasonDetail { get; set; }
    public TestEvidenceUploadModel Evidence { get; set; } = new();

    public EditDetailsPostRequestSubmissionBuilder WithFirstName(string? firstName)
    {
        FirstName = firstName;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithMiddleName(string? middleName)
    {
        MiddleName = middleName;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithLastName(string? lastName)
    {
        LastName = lastName;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithDateOfBirth(DateOnly? dateOfBirth)
    {
        DateOfBirth = dateOfBirth;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithEmailAddress(string? emailAddress)
    {
        EmailAddress = emailAddress;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithMobileNumber(string? mobileNumber)
    {
        MobileNumber = mobileNumber;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithNationalInsuranceNumber(string? nationalInsuranceNumber)
    {
        NationalInsuranceNumber = nationalInsuranceNumber;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithGender(Gender? gender)
    {
        Gender = gender;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithReason(PersonNameChangeReason nameChangeReason)
    {
        Reason = nameChangeReason;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithReason(PersonDetailsChangeReason otherDetailsChangeReason, string? detail = null)
    {
        Reason = otherDetailsChangeReason;
        ReasonDetail = detail;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, (HttpContent content, string filename)? evidenceFile = null)
    {
        Evidence.UploadEvidence = uploadEvidence;
        Evidence.EvidenceFile = evidenceFile;
        return this;
    }

    public EditDetailsPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, Guid? evidenceFileId, string? evidenceFileName, string? evidenceFileSizeDescription)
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
