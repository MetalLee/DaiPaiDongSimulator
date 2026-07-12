using NightHongKong.Core.Events;
using NightHongKong.Core.Identifiers;
using NightHongKong.Core.Randomness;
using NightHongKong.Core.Time;
using Xunit;

namespace NightHongKong.Core.Tests;

public sealed class EventStreamTests
{
    [Fact]
    public void Publish_NotifiesMatchingSubscribersInRegistrationOrder()
    {
        var stream = new EventStream();
        var calls = new List<string>();

        using var first = stream.Subscribe<TestEvent>(message => calls.Add($"first:{message.Value}"));
        using var unrelated = stream.Subscribe<OtherEvent>(_ => calls.Add("wrong-type"));
        using var second = stream.Subscribe<TestEvent>(message => calls.Add($"second:{message.Value}"));

        stream.Publish(new TestEvent(7));

        Assert.Equal(["first:7", "second:7"], calls);
    }

    [Fact]
    public void Dispose_IsIdempotentAndInterruptsFutureDelivery()
    {
        var stream = new EventStream();
        var deliveries = 0;
        var subscription = stream.Subscribe<TestEvent>(_ => deliveries++);

        stream.Publish(new TestEvent(1));
        subscription.Dispose();
        subscription.Dispose();
        stream.Publish(new TestEvent(2));

        Assert.Equal(1, deliveries);
    }

    [Fact]
    public void Publish_WhenSubscriberThrows_NotifiesRemainingSubscribersAndAggregatesFailure()
    {
        var stream = new EventStream();
        var laterSubscriberCalled = false;
        using var failing = stream.Subscribe<TestEvent>(_ => throw new InvalidOperationException("subscriber failed"));
        using var later = stream.Subscribe<TestEvent>(_ => laterSubscriberCalled = true);

        var exception = Assert.Throws<AggregateException>(() => stream.Publish(new TestEvent(1)));

        Assert.True(laterSubscriberCalled);
        Assert.Single(exception.InnerExceptions);
        Assert.IsType<InvalidOperationException>(exception.InnerExceptions[0]);
    }

    private readonly record struct TestEvent(int Value);
    private readonly record struct OtherEvent;
}

public sealed class GameClockTests
{
    [Theory]
    [InlineData(GameSpeed.OneX, 1)]
    [InlineData(GameSpeed.TwoX, 2)]
    [InlineData(GameSpeed.FourX, 4)]
    public void Advance_UsesElapsedTimeAndSelectedSpeed(GameSpeed speed, int expectedMinutes)
    {
        var events = new EventStream();
        var elapsedMinutes = new List<long>();
        using var subscription = events.Subscribe<GameMinuteElapsed>(message => elapsedMinutes.Add(message.Minute));
        var clock = new GameClock(events);

        clock.SetSpeed(speed);
        clock.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal(expectedMinutes, clock.ElapsedWholeMinutes);
        Assert.Equal(Enumerable.Range(1, expectedMinutes).Select(value => (long)value), elapsedMinutes);
    }

    [Fact]
    public void Advance_WhenPaused_DoesNotAdvanceOrPublish()
    {
        var events = new EventStream();
        var deliveries = 0;
        using var subscription = events.Subscribe<GameMinuteElapsed>(_ => deliveries++);
        var clock = new GameClock(events);

        clock.Advance(TimeSpan.FromHours(1));

        Assert.Equal(TimeSpan.Zero, clock.ElapsedGameTime);
        Assert.Equal(0, deliveries);
    }

    [Fact]
    public void Advance_PublishesOnlyAfterCrossingWholeMinuteBoundary()
    {
        var events = new EventStream();
        var deliveries = 0;
        using var subscription = events.Subscribe<GameMinuteElapsed>(_ => deliveries++);
        var clock = new GameClock(events);
        clock.SetSpeed(GameSpeed.OneX);

        clock.Advance(TimeSpan.FromMilliseconds(999));
        Assert.Equal(0, deliveries);

        clock.Advance(TimeSpan.FromMilliseconds(1));
        Assert.Equal(1, deliveries);
        Assert.Equal(1, clock.ElapsedWholeMinutes);
    }

    [Fact]
    public void Advance_WithNegativeElapsedTime_IsRejectedWithoutChangingState()
    {
        var clock = new GameClock(new EventStream());
        clock.SetSpeed(GameSpeed.FourX);

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(TimeSpan.FromTicks(-1)));
        Assert.Equal(TimeSpan.Zero, clock.ElapsedGameTime);
    }

    [Fact]
    public void SetSpeed_WithUnsupportedValue_IsRejected()
    {
        var clock = new GameClock(new EventStream());

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.SetSpeed((GameSpeed)3));
        Assert.Equal(GameSpeed.Paused, clock.Speed);
    }
}

public sealed class SeededRandomSourceTests
{
    [Fact]
    public void SameSeed_ProducesSameSequence()
    {
        var first = new SeededRandomSource(20260712);
        var second = new SeededRandomSource(20260712);

        var firstSequence = Enumerable.Range(0, 20).Select(_ => first.NextInt(-50, 75)).ToArray();
        var secondSequence = Enumerable.Range(0, 20).Select(_ => second.NextInt(-50, 75)).ToArray();

        Assert.Equal(firstSequence, secondSequence);
        Assert.Equal(first.NextUnitDouble(), second.NextUnitDouble());
    }

    [Fact]
    public void NextInt_StaysWithinExclusiveBoundsIncludingFullIntegerRange()
    {
        var random = new SeededRandomSource(1);

        var values = Enumerable.Range(0, 100).Select(_ => random.NextInt(int.MinValue, int.MaxValue));

        Assert.All(values, value => Assert.InRange(value, int.MinValue, int.MaxValue - 1));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    public void NextInt_WithEmptyOrReversedRange_IsRejected(int minimum, int maximum)
    {
        var random = new SeededRandomSource(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(minimum, maximum));
    }
}

public sealed class StableIdTests
{
    [Fact]
    public void GeneratedIds_AreNonEmptyUniqueAndRoundTripAsText()
    {
        IStableIdGenerator generator = new GuidStableIdGenerator();

        var first = generator.Next();
        var second = generator.Next();
        var parsed = StableId.Parse(first.ToString());

        Assert.False(first.IsEmpty);
        Assert.NotEqual(first, second);
        Assert.Equal(first, parsed);
    }

    [Fact]
    public void EmptyOrMalformedIds_AreRejected()
    {
        Assert.Throws<ArgumentException>(() => new StableId(Guid.Empty));
        Assert.Throws<FormatException>(() => StableId.Parse("not-an-id"));
        Assert.False(StableId.TryParse(null, out _));
        Assert.False(StableId.TryParse(Guid.Empty.ToString(), out _));
    }
}

public sealed class ModuleBoundaryTests
{
    [Fact]
    public void CoreAssembly_DoesNotReferenceGodot()
    {
        var references = typeof(ProjectMetadata).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, reference => reference.Name?.StartsWith("Godot", StringComparison.Ordinal) == true);
    }
}
