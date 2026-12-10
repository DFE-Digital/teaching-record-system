# TRS Ontology

The concepts the Teaching Record System (TRS) knows about, how they relate, and the rules that hold between them.

This describes the domain as the code models it today. The [logical data model](logical-data-model.md) shows the wider business picture, including concepts owned by other services; this document only covers what TRS itself stores and reasons about. Unless stated otherwise, class names refer to `src/TeachingRecordSystem.Core/DataStore/Postgres/Models` and enums to `src/TeachingRecordSystem.Core/Models`.

## Reading this document

- **Concept** — a kind of thing TRS holds (a class).
- **Relation** — a named link between two concepts, with cardinality.
- **Value set** — a closed list of allowed values (an enum).
- **Reference data** — concepts whose instances are a managed list rather than created per person.
- **Derived** — a fact TRS computes from other facts rather than records directly.

## Overview

```mermaid
classDiagram
  direction LR

  class Person
  class Qualification {
    <<abstract>>
  }
  class RouteToProfessionalStatus
  class MandatoryQualification
  class Alert
  class PreviousName
  class Note
  class TpsEmployment
  class Establishment
  class OneLoginUser
  class TrnRequest
  class SupportTask
  class Process
  class ProcessEvent
  class UserBase {
    <<abstract>>
  }
  class User
  class ApplicationUser
  class SystemUser

  Qualification <|-- RouteToProfessionalStatus
  Qualification <|-- MandatoryQualification
  UserBase <|-- User
  UserBase <|-- ApplicationUser
  UserBase <|-- SystemUser

  Person "1" --> "0..*" Qualification : holds
  Person "1" --> "0..*" Alert : subject of
  Person "1" --> "0..*" PreviousName : formerly known as
  Person "1" --> "0..*" Note : annotated by
  Person "1" --> "0..*" TpsEmployment : employed under
  Person "0..1" --> "0..1" Person : merged with
  TpsEmployment "0..*" --> "1" Establishment : at
  OneLoginUser "0..*" --> "0..1" Person : connected to
  TrnRequest "0..*" --> "0..1" Person : resolved to
  TrnRequest "0..*" --> "1" ApplicationUser : submitted by
  SupportTask "0..*" --> "0..1" Person : concerns
  SupportTask "0..*" --> "0..1" OneLoginUser : concerns
  SupportTask "0..*" --> "0..1" TrnRequest : concerns
  SupportTask "0..*" --> "0..1" User : assigned to
  Process "1" --> "0..*" ProcessEvent : emits
  Process "0..*" --> "0..1" UserBase : raised by
  Process "0..*" --> "0..*" Person : affects
```

## The teaching record

### Person

Someone who works, has worked, or is training to work in education, and so has a teaching record. Class: `Person`.

| Property | Meaning |
| --- | --- |
| TRN | Teacher Reference Number. Exactly 7 characters, unique, never changes. Allocated from a `TrnRange`. |
| Name | First, middle and last name. Earlier names are kept as `PreviousName`s. |
| Date of birth, National Insurance number, email address, gender | Identifying details, used for matching. |
| Date of death | Recorded when known. |
| Status | `PersonStatus`: `Active` or `Deactivated`. |
| Merged with | The person this record was merged into, if any. |
| Source application | The `ApplicationUser` and request ID that caused the record to be created, if it came from a TRN request. |

A person also carries their **induction** and their **professional status summary**; see below. Neither is a separate entity.

### Qualification

Something a person has trained for or been awarded. Abstract class `Qualification`, discriminated by `QualificationType`. Every qualification belongs to exactly one person.

There are two kinds.

#### Route to professional status

One attempt by a person to gain a professional status by a particular route. Class: `RouteToProfessionalStatus`.

| Property | Meaning |
| --- | --- |
| Route type | The `RouteToProfessionalStatusType` taken, which fixes the professional status the route leads to. |
| Status | `RouteToProfessionalStatusStatus`: `InTraining`, `UnderAssessment`, `Deferred`, `DeferredForSkillsTest`, `Holds`, `Failed`, `Withdrawn`. |
| Holds from | The date the professional status was awarded. Required when the status is `Holds`. |
| Training | Start and end dates, subjects (`TrainingSubject`), age specialism (`TrainingAgeSpecialismType`, with a from/to range when the type is `Range`), country (`Country`), provider (`TrainingProvider`), degree type (`DegreeType`). |
| Exempt from induction | Whether holding this route exempts the person from induction. |
| Source application | The `ApplicationUser` and reference that supplied the route, if it came through the API. |

Which training properties are mandatory, optional or not applicable depends on both the route type and the status (`FieldRequirement`).

#### Mandatory qualification

A specialist qualification required to teach pupils with a sensory impairment. Class: `MandatoryQualification`.

| Property | Meaning |
| --- | --- |
| Specialism | `MandatoryQualificationSpecialism`: `Auditory`, `DeafEducation`, `Hearing`, `MultiSensory`, `Visual`, `NotApplicable`. |
| Status | `MandatoryQualificationStatus`: `InProgress`, `Passed`, `Deferred`, `Extended`, `Failed`, `Withdrawn`. |
| Provider | A `MandatoryQualificationProvider`. |
| Start and end date | The training period. |

### Professional status

A recognised standing as a teacher. TRS does not store a professional status as its own record: a person holds one when they have a route with status `Holds` whose route type leads to it.

`ProfessionalStatusType` has four values:

| Value | Abbreviation | Summary on `Person` |
| --- | --- | --- |
| `QualifiedTeacherStatus` | QTS | `QtsDate` |
| `EarlyYearsTeacherStatus` | EYTS | `EytsDate` |
| `PartialQualifiedTeacherStatus` | PQTS | `PqtsDate` |
| `EarlyYearsProfessionalStatus` | EYPS | `HasEyps` |

**QTLS** (Qualified Teacher Learning and Skills) is not a professional status type. It is the route type "QTLS and SET membership", which leads to QTS, and it has its own summary on the person: `QtlsStatus` (`None`, `Active`, `Expired`).

### Induction

The statutory induction period a person with QTS must complete. Held as properties on `Person`, not as a separate entity.

| Property | Meaning |
| --- | --- |
| Status | `InductionStatus`: `None`, `RequiredToComplete`, `InProgress`, `Passed`, `Failed`, `FailedInWales`, `Exempt`. |
| Status without exemption | What the status would be if no exemption applied. |
| Start date, completed date | The induction period. |
| Exemption reasons | Zero or more `InductionExemptionReason`s held directly by the person. |

### Alert

A safeguarding or misconduct fact about a person that those checking a record may need to know, such as a prohibition from teaching. Class: `Alert`.

| Property | Meaning |
| --- | --- |
| Alert type | The `AlertType`, which belongs to one `AlertCategory`. |
| Details, external link | Free text and a link to published information. |
| Start date, end date | When the alert applies. |

### Employment

A period during which a person was employed at an establishment, as reported by the Teachers' Pension Scheme (TPS). Class: `TpsEmployment`. It links one person to one `Establishment` and records start date, end date, `EmploymentType` (`FullTime`, `PartTimeRegular`, `PartTimeIrregular`, `PartTime`) and the date TPS last reported the person as employed there.

### Note

Free text, optionally with an attached file, that a support user records against a person. Class: `Note`.

## Identity and access

### One Login user

A GOV.UK One Login account. Class: `OneLoginUser`, identified by its One Login `Subject`.

| Property | Meaning |
| --- | --- |
| Verified | When and how the holder's identity was verified (`OneLoginUserVerificationRoute`: `OneLogin`, `Support`, `External`), with the verified names and dates of birth. |
| Matched | The person the account is connected to, when and how the match was made (`OneLoginUserMatchRoute`: `Automatic`, `Interactive`, `TrnToken`, `SupportUi`, `GetAnIdentityUser`, `TrnRequest`), and which `PersonMatchedAttribute`s matched. |

**Verified** and **matched** are separate facts. An account can be verified without being connected to a person.

### User

Anything that can act on TRS. Abstract class `UserBase`, discriminated by `UserType`.

| Kind | Meaning |
| --- | --- |
| `User` | A member of DfE staff who signs in to the Support UI. Has a role and may belong to a `Team`. |
| `ApplicationUser` | Another service that calls the API or uses TRS to authorise access. Has API roles, `ApiKey`s, optional OIDC client settings and `WebhookEndpoint`s. |
| `SystemUser` | TRS itself, for changes no person or application made. A single instance. |

An `ApplicationUser` has a `RecordMatchingPolicy` (`Required` or `Deferred`) that says whether its One Login users must be matched to a person during sign-in.

## Requests and casework

### TRN request

A request from an application for a TRN for a named individual. Class: `TrnRequestMetadata`, identified by the application user and that application's request ID.

It carries the details supplied about the individual and a `TrnRequestStatus`: `Pending`, `Completed`, `Rejected`, `Dormant`. Once resolved it points at the person it was resolved to, which is either an existing record or a newly created one.

### Support task

A piece of casework that needs a support user's decision. Class: `SupportTask`, identified by a `SupportTaskReference`.

| Property | Meaning |
| --- | --- |
| Type | `SupportTaskType`; see below. Fixes the shape of the task's data. |
| Status | `SupportTaskStatus`: `Open`, `InProgress`, `Closed`. |
| Outcome | `SupportTaskOutcome`, set when the task is completed. The allowed outcomes depend on the type. |
| Subject | The person, One Login user or TRN request the task concerns. |
| Assigned to, completed by | Support users. |
| Notes | `SupportTaskNote`s added while working the task. |

| `SupportTaskType` | `SupportTaskCategory` | Raised when |
| --- | --- | --- |
| `OneLoginUserIdVerification` | `OneLogin` | A One Login user's identity needs verifying by support. |
| `OneLoginUserRecordMatching` | `OneLogin` | A verified One Login user could not be matched to a person automatically. |
| `ChangeNameRequest` | `ChangeRequests` | A person asks to change their name. |
| `ChangeDateOfBirthRequest` | `ChangeRequests` | A person asks to change their date of birth. |
| `TrnRequest` | `TrnRequests` | A TRN request may duplicate an existing person. |
| `TrnRequestManualChecksNeeded` | `TrnRequests` | A TRN request resolved to a person who needs further manual checks. |
| `NpqTrnRequest` | `TrnRequests` | Legacy: a TRN request from the NPQ service. |
| `TeacherPensionsPotentialDuplicate` | `TeacherPensions` | A record from Teachers' Pensions may duplicate an existing person. |

## Audit and integration

### Process and event

A **process** is one business operation, such as deactivating a person or resolving a TRN request. Class: `Process`. It has a `ProcessType`, the user who ran it, an optional change reason, and the people, One Login users and support tasks it touched.

A **process event** is one fact that became true during a process, such as `PersonDeactivatedEvent`. Class: `ProcessEvent`. Its payload is an `IEvent` from `src/TeachingRecordSystem.Core/Events`.

Together these form the change history of every record. [process-type-events.md](process-type-events.md) lists which events each process type can emit. The older `Event` class is the predecessor of this model.

### Webhook

A `WebhookEndpoint` is an address an application user has registered to be told about changes, with the API version and the event types it wants. A `WebhookMessage` is one notification for one endpoint, with its delivery attempts.

### Integration transaction

One file exchanged with an external body. Class: `IntegrationTransaction`, with one `IntegrationTransactionRecord` per row. `IntegrationTransactionInterfaceType` names the exchange: `EwcWales`, `CapitaExportNew`, `CapitaExportAmend`, `CapitaImport`.

### Email

A message TRS sends through GOV.UK Notify. Class: `Email`.

## Reference data

| Concept | Meaning | Related to |
| --- | --- | --- |
| `RouteToProfessionalStatusType` | A way of gaining a professional status, such as an assessment-only route or recognition of an overseas qualification. | Leads to one `ProfessionalStatusType`. May imply one `InductionExemptionReason`. Sets the field requirements for its routes. |
| `InductionExemptionReason` | A reason a person need not complete induction. | Held by persons directly, or implied by a route type. |
| `AlertCategory` | A grouping of alert types. | Has many `AlertType`s. |
| `AlertType` | A kind of alert. May be internal-only. | Belongs to one `AlertCategory`. |
| `TrainingProvider` | An organisation that delivers teacher training, identified by UKPRN where known. | Referenced by routes. |
| `TrainingSubject` | A subject a person trained to teach. | Referenced by routes. |
| `DegreeType` | The type of degree attached to a route. | Referenced by routes. |
| `Country` | A country or territory. | Referenced by routes as the training country. |
| `MandatoryQualificationProvider` | An organisation that delivers mandatory qualifications. | Referenced by mandatory qualifications. |
| `Establishment` | A school or other educational establishment, identified by URN or by local authority code and establishment number. | Comes from one `EstablishmentSource`. Referenced by employments. |

Where the lists come from is in [trs-data-sources.md](trs-data-sources.md).

## Rules

These are the constraints and derivations the code enforces. Each names where the rule lives.

### Professional status (`Person.RefreshProfessionalStatusAttributes`, `Person.RefreshQtlsStatus`)

1. A person **holds** a professional status when they have at least one non-deleted route with status `Holds` whose route type leads to that status.
2. `QtsDate`, `EytsDate` and `PqtsDate` are derived: each is the earliest `HoldsFrom` among the routes that confer that status, or empty if there are none.
3. `HasEyps` is derived: true when any route confers EYPS.
4. `QtlsStatus` is derived: `Active` while the person holds a "QTLS and SET membership" route; `Expired` once they no longer do, having previously been `Active`.

### Induction (`Person`, `InductionStatus`)

5. Induction statuses are ranked. From highest priority to lowest: `Failed`, `Passed`, `Exempt`, `InProgress`, `FailedInWales`, `RequiredToComplete`, `None`. When two sources disagree, for example on a merge, the higher priority wins.
6. Each status fixes which other properties must be present:

   | Status | Needs QTS | Start date | Completed date | Exemption reason |
   | --- | --- | --- | --- | --- |
   | `None` | No | Empty | Empty | Empty |
   | `RequiredToComplete` | Yes | Empty | Empty | Empty |
   | `InProgress` | Yes | Required | Empty | Empty |
   | `Passed`, `Failed`, `FailedInWales` | Yes | Required | Required | Empty |
   | `Exempt` | No | Empty | Empty | Required |

7. A person is **required to complete** induction when they hold QTS and none of the routes that confer it was awarded before induction existed.
8. A person's exemption reasons are the union of those held directly, those implied by held routes marked exempt from induction, and "qualified before 7 May 2000" for routes exempt because of their QTS date.
9. A person is `Exempt` when they have at least one exemption reason and no higher-priority status applies. Removing the last exemption reason returns the status to the status without exemption.
10. Passing induction in Wales adds an exemption reason rather than setting `Passed`. Failing in Wales sets `FailedInWales` unless a higher-priority status already applies.
11. A person's induction is **managed by CPD** when the CPD service has set it and it is either not completed or was completed less than seven years ago. While that holds, support users may only change the status to `Exempt` or `FailedInWales`.

### Alerts (`Alert`)

12. An alert is **open** when it has no end date, and closed otherwise.

### Persons

13. A deactivated person may point at the person they were merged with. Merging combines induction by the priority in rule 5 and unions exemption reasons.
14. Records are soft-deleted: qualifications, alerts, previous names and support tasks carry a `DeletedOn` date and are ignored by the rules above once it is set.

### Support tasks (`SupportTaskType`)

15. A support task's type determines its category, the shape of its data and its allowed outcomes.

## Glossary of abbreviations

| Term | Meaning |
| --- | --- |
| AYTQ | Access Your Teaching Qualifications, the service through which people view their own record. |
| CPD | The DfE service that manages early career teacher induction. |
| DQT | Database of Qualified Teachers, the predecessor of TRS. Properties prefixed `Dqt` are carried over from it. |
| EWC | Education Workforce Council (Wales). |
| EYPS | Early Years Professional Status. |
| EYTS | Early Years Teacher Status. |
| ITT | Initial teacher training. |
| MQ | Mandatory qualification. |
| NPQ | National Professional Qualification. |
| PQTS | Partial Qualified Teacher Status. |
| QTLS | Qualified Teacher Learning and Skills. |
| QTS | Qualified Teacher Status. |
| SET | Society for Education and Training, which awards QTLS. |
| TPS | Teachers' Pension Scheme. |
| TRN | Teacher Reference Number. |
| URN | Unique Reference Number of an establishment. |
| UKPRN | UK Provider Reference Number. |

## Out of scope

Tables that exist only to run the system are left out: job and outbox metadata, the email batch job tables, TPS CSV extract staging tables, name synonyms, person search attributes, the entity changes journal and the legacy `TrnRequest` and TRN token tables.
