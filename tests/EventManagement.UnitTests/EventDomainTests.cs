using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Domain.Exceptions;
using FluentAssertions;
using Xunit;
namespace EventManagement.UnitTests;
public sealed class EventDomainTests
{
    private static Event NewEvent() => new("Community workshop", "Learn together", EventCategory.Workshop, "Studio 4", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(10).AddHours(2), 10, "organiser-1");
    [Fact] public void New_event_starts_as_draft() => NewEvent().Status.Should().Be(EventStatus.Draft);
    [Fact] public void Publish_changes_draft_to_published() { var e = NewEvent(); e.Publish(); e.Status.Should().Be(EventStatus.Published); }
    [Fact] public void Cannot_complete_a_draft() => FluentActions.Invoking(() => NewEvent().Complete()).Should().Throw<DomainException>();
    [Fact] public void Cannot_reduce_capacity_below_confirmed_bookings() { var e = NewEvent(); FluentActions.Invoking(() => e.UpdateDetails(e.Title, e.Description, e.Category, e.Venue, e.StartDateTime, e.EndDateTime, 4, 5)).Should().Throw<DomainException>(); }
    [Fact] public void End_must_follow_start() => FluentActions.Invoking(() => new Event("Bad", "", EventCategory.Webinar, "Online", DateTime.UtcNow.AddDays(1), DateTime.UtcNow, 2, "org")).Should().Throw<DomainException>();
    [Fact] public void Cancelled_event_cannot_be_republished() { var e = NewEvent(); e.Cancel(); FluentActions.Invoking(e.Publish).Should().Throw<DomainException>(); }
}
