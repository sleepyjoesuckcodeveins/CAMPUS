using CAMPUS.PL.Helpers;

namespace CAMPUS.Tests.Frontend;

public class DisplayExtensionsTests
{
    private static readonly DateTime Now = new(2026, 10, 10, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ToTimeAgo_30Seconds_ReturnsJustNow()
    {
        // Arrange
        var date = Now.AddSeconds(-30);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("just now", result);
    }

    [Fact]
    public void ToTimeAgo_12Minutes_Returns12MinAgo()
    {
        // Arrange
        var date = Now.AddMinutes(-12);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("12 min ago", result);
    }

    [Fact]
    public void ToTimeAgo_3Hours_Returns3HAgo()
    {
        // Arrange
        var date = Now.AddHours(-3);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("3 h ago", result);
    }

    [Fact]
    public void ToTimeAgo_30Hours_ReturnsYesterday()
    {
        // Arrange
        var date = Now.AddHours(-30);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("yesterday", result);
    }

    [Fact]
    public void ToTimeAgo_5Days_Returns5DaysAgo()
    {
        // Arrange
        var date = Now.AddDays(-5);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("5 days ago", result);
    }

    [Fact]
    public void ToTimeAgo_40Days_ReturnsDate()
    {
        // Arrange
        var date = Now.AddDays(-40);

        // Act
        var result = date.ToTimeAgo(Now);

        // Assert
        Assert.Equal("31 Aug 2026", result);
    }

    [Fact]
    public void ToDisplayDate_SummerTime_AddsTwoHours()
    {
        // Arrange
        var date = new DateTime(2026, 10, 6, 12, 5, 0, DateTimeKind.Utc);

        // Act
        var result = date.ToDisplayDate();

        // Assert
        Assert.Equal("6 Oct 2026, 14:05", result);
    }

    [Fact]
    public void ToDisplayDate_WinterTime_AddsOneHour()
    {
        // Arrange
        var date = new DateTime(2026, 11, 2, 12, 5, 0, DateTimeKind.Utc);

        // Act
        var result = date.ToDisplayDate();

        // Assert
        Assert.Equal("2 Nov 2026, 13:05", result);
    }

    [Fact]
    public void ToDisplayDate_Null_ReturnsDash()
    {
        // Arrange
        DateTime? date = null;

        // Act
        var result = date.ToDisplayDate();

        // Assert
        Assert.Equal("—", result);
    }

    [Fact]
    public void Initials_TwoWordName_ReturnsTwoLetters()
    {
        // Arrange
        var name = "Alex Morgan";

        // Act
        var result = name.Initials();

        // Assert
        Assert.Equal("AM", result);
    }

    [Fact]
    public void Initials_ThreeWordName_ReturnsFirstAndLast()
    {
        // Arrange
        var name = "Emma de Vries";

        // Act
        var result = name.Initials();

        // Assert
        Assert.Equal("EV", result);
    }

    [Fact]
    public void Initials_OneWord_ReturnsOneLetter()
    {
        // Arrange
        var name = "Nora";

        // Act
        var result = name.Initials();

        // Assert
        Assert.Equal("N", result);
    }

    [Fact]
    public void OrDash_Empty_ReturnsDash()
    {
        // Arrange
        var value = "";

        // Act
        var result = value.OrDash();

        // Assert
        Assert.Equal("—", result);
    }
}
