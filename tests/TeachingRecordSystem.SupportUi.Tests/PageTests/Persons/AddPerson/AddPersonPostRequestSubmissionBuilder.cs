using TeachingRecordSystem.Core.Services.Persons;
using TeachingRecordSystem.SupportUi.Pages.Persons.PersonDetail.SetStatus;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.AddPerson;

public class AddPersonPostRequestSubmissionBuilder : PostRequestSubmissionBuilder
{
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? EmailAddress { get; set; }
    public string? NationalInsuranceNumber { get; set; }
    public Gender? Gender { get; set; }
    public PersonCreateReason? Reason { get; set; }
    public string? ReasonDetail { get; set; }
    public TestEvidenceUploadModel Evidence { get; set; } = new();

    public string? AdditionalInformation { get; set; }
    public ProvideMoreInformationOption? ProvideAdditionalInformation { get; set; }

    public AddPersonPostRequestSubmissionBuilder WithFirstName(string? firstName)
    {
        FirstName = firstName;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithMiddleName(string? middleName)
    {
        MiddleName = middleName;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithAdditionalInformation(ProvideMoreInformationOption? provideAdditionalInformation, string? additionalInformation = null)
    {
        ProvideAdditionalInformation = provideAdditionalInformation;
        AdditionalInformation = additionalInformation;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithLastName(string? lastName)
    {
        LastName = lastName;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithDateOfBirth(DateOnly? dateOfBirth)
    {
        DateOfBirth = dateOfBirth;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithEmailAddress(string? emailAddress)
    {
        EmailAddress = emailAddress;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithNationalInsuranceNumber(string? nationalInsuranceNumber)
    {
        NationalInsuranceNumber = nationalInsuranceNumber;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithGender(Gender? gender)
    {
        Gender = gender;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithReason(PersonCreateReason reason, string? detail = null)
    {
        Reason = reason;
        ReasonDetail = detail;
        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, (HttpContent content, string filename)? evidenceFile = null)
    {
        Evidence.UploadEvidence = uploadEvidence;
        Evidence.EvidenceFile = evidenceFile;

        return this;
    }

    public AddPersonPostRequestSubmissionBuilder WithUploadEvidence(bool uploadEvidence, Guid? evidenceFileId, string? evidenceFileName, string? evidenceFileSizeDescription)
    {
        Evidence.UploadEvidence = uploadEvidence;
        Evidence.UploadedEvidenceFile = evidenceFileId is not Guid id ? null : new()
        {
            FileId = id,
            FileName = evidenceFileName ?? "filename.jpg",
            FileSizeDescription = evidenceFileSizeDescription ?? "5 MB",
        };

        return this;
    }
}
