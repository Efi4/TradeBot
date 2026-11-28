using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class CheckPricesResultTests
{
    [Test]
    [AutoData]
    public void Ctor_PropertiesSet_SamePropertiesGet(bool success, List<string> messages, int itemsChecked, int dealsFound, DateTime checkedAt)
    {
        // Arrange
        // Act
        var sut = new CheckPricesResult()
        {
            Success = success,
            Messages = messages,
            ItemsChecked = itemsChecked,
            DealsFound = dealsFound,
            CheckedAt = checkedAt
        };
        // Assert
        sut.Success.Should().Be(success);
        sut.Messages.Should().BeEquivalentTo(messages);
        sut.ItemsChecked.Should().Be(itemsChecked);
        sut.DealsFound.Should().Be(dealsFound);
        sut.CheckedAt.Should().Be(checkedAt);
    }
}