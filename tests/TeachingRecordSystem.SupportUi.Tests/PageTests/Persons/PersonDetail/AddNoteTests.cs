using NoteCreatedEvent = TeachingRecordSystem.Core.Events.NoteCreatedEvent;

namespace TeachingRecordSystem.SupportUi.Tests.PageTests.Persons.PersonDetail;

public class AddNoteTests(HostFixture hostFixture) : TestBase(hostFixture)
{
    [Fact]
    public async Task Post_ContentIsEmpty_ReturnsError()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var request = new FormSubmission($"/persons/{person.PersonId}/notes/add")
        {
            { "Content", "" }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        var doc = await Assert.HtmlResponseAsync(response, 400);
        Assert.FieldHasError(doc, "Content", "Enter text for the note");
    }

    [Fact]
    public async Task Post_ContentWithoutFile_CreatesNoteAndEventAndRedirects()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var content = Faker.Lorem.Paragraph();

        var request = new FormSubmission($"/persons/{person.PersonId}/notes/add")
        {
            { "Content", content }
        }.ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}/notes");

        var note = await WithDbContextAsync(dbContext => dbContext.Notes.SingleOrDefaultAsync(n => n.PersonId == person.PersonId));
        Assert.NotNull(note);
        Assert.Equal(content, note.Content);
        Assert.Null(note.FileId);

        Events.AssertProcessesCreated(x =>
        {
            Assert.Equal(ProcessType.NoteCreating, x.ProcessContext.ProcessType);
            Assert.Collection(x.Events, e => Assert.IsType<NoteCreatedEvent>(e));
        });
    }

    [Fact]
    public async Task Post_ContentWithFile_CreatesNoteAndEventAndRedirects()
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();

        var content = Faker.Lorem.Paragraph();

        var request = new FormSubmission($"/persons/{person.PersonId}/notes/add")
        {
            { "Content", content }
        }.AddFile("File", CreateEvidenceFileBinaryContent(), "Attachment.jpeg").ToRequest();

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.RedirectsTo(response, $"/persons/{person.PersonId}/notes");

        var note = await WithDbContextAsync(dbContext => dbContext.Notes.SingleOrDefaultAsync(n => n.PersonId == person.PersonId));
        Assert.NotNull(note);
        Assert.Equal(content, note.Content);
        Assert.NotNull(note.FileId);

        Events.AssertProcessesCreated(x =>
        {
            Assert.Equal(ProcessType.NoteCreating, x.ProcessContext.ProcessType);
            Assert.Collection(x.Events, e => Assert.IsType<NoteCreatedEvent>(e));
        });
    }

    [Theory]
    [HttpMethods(TestHttpMethods.GetAndPost)]
    public async Task PersonIsDeactivated_ReturnsBadRequest(HttpMethod httpMethod)
    {
        // Arrange
        var person = await TestData.CreatePersonAsync();
        await WithDbContextAsync(async dbContext =>
        {
            dbContext.Attach(person);
            person.Status = PersonStatus.Deactivated;
            await dbContext.SaveChangesAsync();
        });

        var request = new HttpRequestMessage(httpMethod, $"/persons/{person.PersonId}/notes/add");
        if (httpMethod == HttpMethod.Post)
        {
            request.Content = new FormSubmission(request.RequestUri!.ToString())
            {
                { "Content", Faker.Lorem.Paragraph() }
            }.ToContent();
        }

        // Act
        var response = await HttpClient.SendAsync(request);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, (int)response.StatusCode);
    }
}
