using System;
using System.Globalization;
using FundApp.Domain;
using Microsoft.VisualBasic;

namespace FundApp.UnitTests;

public class FundraiserTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void Create_GoalNotAboveZero_Throws(long goalCents)
    {
        Assert.Throws<DomainException>(() =>
            new Fundraiser(Guid.NewGuid(), "Help Alice", "Her Story", goalCents)
        );
    }

    [Fact]
    public void Create_ValidGoal_KeepsGoal()
    {
        var Fundraiser = new Fundraiser(Guid.NewGuid(), "Help Alice", "Her Story", 10_000);
        Assert.Equal(10_000, Fundraiser.GoalCents);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(121)]
    public void Create_TitleWronggLength_Throws(int length)
    {
        var title = new string('a', length);
        Assert.Throws<DomainException>(() =>
            new Fundraiser(Guid.NewGuid(), title, "Her story", 10_000)
        );
    }

    [Theory]
    [InlineData(5)]
    [InlineData(120)]
    public void Create_TitleAtLimit_KeepsTitle(int length)
    {
        var title = new string('a', length);

        var fundraiser = new Fundraiser(Guid.NewGuid(), title, " Her story ", 10_000);

        Assert.Equal(title, fundraiser.Title);
    }

    [Fact]
    public void Create_TitleMostlySpaces_Throws()
    {
        Assert.Throws<DomainException>(() =>
            new Fundraiser(Guid.NewGuid(), "   abc  ", "Her story", 10_000)
        );
    }

    [Fact]
    public void Create_TitleWithOuterSpaces_StoresTrimmedTitle()
    {
        var fundraiser = new Fundraiser(Guid.NewGuid(), "  Help Alice  ", "Her story", 10_000);

        Assert.Equal("Help Alice", fundraiser.Title);
    }

    [Fact]
    public void Create_StoryOver500Word_Throws()
    {
        var story = string.Join(" ", Enumerable.Repeat("word", 501));

        Assert.Throws<DomainException>(() =>
            new Fundraiser(Guid.NewGuid(), "Help Alice", story, 10_000)
        );
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("  ")]
    [InlineData("\n")]
    public void Create_StoryOver500Word_KeepsStory(String separator)
    {
        var story = string.Join(separator, Enumerable.Repeat("word", 500));
        var fundraiser = new Fundraiser(Guid.NewGuid(), "Help Alice", story, 10_000);

        Assert.Equal(story, fundraiser.Story);
    }

   private static Fundraiser CreateDraft()
{
    var fundraiser = new Fundraiser(Guid.NewGuid(), "Help Alice", "Her story", 10_000);
    fundraiser.SetImage(1, "photo.jpg");
    return fundraiser;
}
    [Fact]
    public void Create_StartAsDraft()
    {
        Assert.Equal(FundraiserStatus.Draft, CreateDraft().Status);
    }

    [Fact]
    public void Publish_Draft_BecomesActive()
    {
        var fundraiser = CreateDraft();

        fundraiser.Publish();

        Assert.Equal(FundraiserStatus.Active, fundraiser.Status);
    }

    [Fact]
    public void Publish_AlreadyActive_Throws()
    {
        var fundraiser = CreateDraft();
        fundraiser.Publish();

        Assert.Throws<DomainException>(() => fundraiser.Publish());
    }

    [Fact]
    public void Cancel_Draft_BecomesCancelled()
    {
        var fundraiser = CreateDraft();

        fundraiser.Cancel();

        Assert.Equal(FundraiserStatus.Cancelled, fundraiser.Status);
    }

    [Fact]
    public void Cancel_Active_BecomesCancelled()
    {
        var fundraiser = CreateDraft();
        fundraiser.Publish();

        fundraiser.Cancel();

        Assert.Equal(FundraiserStatus.Cancelled, fundraiser.Status);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_Throws()
    {
        var fundraiser = CreateDraft();
        fundraiser.Cancel();

        Assert.Throws<DomainException>(() => fundraiser.Cancel());
    }

    [Fact]
    public void Publish_Cancelled_Throws()
    {
        var fundraiser = CreateDraft();
        fundraiser.Cancel();

        Assert.Throws<DomainException>(() => fundraiser.Publish());
    }

    [Fact]
    public void Close_Active_BecomesCompleted()
    {
        var fundraiser = CreateDraft();
        fundraiser.Publish();

        fundraiser.Close();

        Assert.Equal(FundraiserStatus.Completed, fundraiser.Status);
    }

    [Fact]
    public void Close_Draft_Throws()
    {
        var fundraiser = CreateDraft();

        Assert.Throws<DomainException>(() => fundraiser.Close());
    }

    [Fact]
    public void Close_Cancelled_Throws()
    {
        var fundraiser = CreateDraft();
        fundraiser.Cancel();

        Assert.Throws<DomainException>(() => fundraiser.Close());
    }

    [Fact]
    public void Cancel_Complete_Throws()
    {
        var fundraiser = CreateDraft();
        fundraiser.Publish();
        fundraiser.Close();

        Assert.Throws<DomainException>(() => fundraiser.Cancel());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void SetImage_PositionOutsideOneToThree_Throws(int position)
    {
        var fundraiser = CreateDraft();

        Assert.Throws<DomainException>(() => fundraiser.SetImage(position, "photo.jpg"));
    }

    [Fact]
    public void SetImage_SamePosition_ReplacesPicture()
    {
        var fundraiser = CreateDraft();

        fundraiser.SetImage(1, "old.jpg");
        fundraiser.SetImage(1, "new.jpg");

        var Image =Assert.Single(fundraiser.Images);
        Assert.Equal("new.jpg", Image.FileName);
    }

    [Fact]
    public void Publish_WithoutPicute_Throws()
        {
        var fundraiser = new Fundraiser(Guid.NewGuid(), "Help Alice", "Her story", 10_000);
        Assert.Throws<DomainException>(() => fundraiser.Publish());
    }
    
}
