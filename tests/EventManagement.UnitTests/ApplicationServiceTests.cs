using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using FluentAssertions;
using Moq;
using Xunit;
namespace EventManagement.UnitTests;
public sealed class ApplicationServiceTests
{
    [Fact]
    public async Task Search_clamps_page_and_page_size()
    {
        var repository = new Mock<IEventRepository>(); repository.Setup(x => x.SearchAsync(1, 100, null, null, null, null, null, false, null, It.IsAny<CancellationToken>())).ReturnsAsync(new PagedResult<EventDto>([], 1, 100, 0));
        var service = new EventService(repository.Object, Mock.Of<IUnitOfWork>());
        await service.SearchAsync(0, 500, null, null, null, null, null, false, null);
        repository.VerifyAll();
    }
    [Fact]
    public async Task Event_details_reject_another_organisers_access()
    {
        var entity = new Event("Workshop", "Details", EventCategory.Workshop, "Studio", DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(2).AddHours(2), 10, "owner");
        var repository = new Mock<IEventRepository>(); repository.Setup(x => x.GetByIdAsync(5, false, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var service = new EventService(repository.Object, Mock.Of<IUnitOfWork>());
        var action = () => service.GetAsync(5, "other", false, false);
        await action.Should().ThrowAsync<UnauthorizedAccessException>();
    }
    [Fact]
    public async Task Csv_export_checks_scope_and_quotes_fields()
    {
        var reports = new Mock<IReportRepository>();
        reports.Setup(x => x.EventInScopeAsync(5, "owner", false, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        reports.Setup(x => x.ParticipantsAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { new ParticipantDto("u", "Ada \"A\"", "ada@example.com", BookingStatus.Confirmed, DateTime.UnixEpoch, 0) });
        var csv = await new ReportService(reports.Object).ParticipantsCsvAsync(5, "owner", false);
        csv.Should().Contain("\"Ada \"\"A\"\"\"");
    }
}
