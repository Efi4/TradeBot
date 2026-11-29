using NUnit.Framework;
using AutoFixture.NUnit3;
using TradeBot.Base.Models;
using FluentAssertions;
using System;
using System.Collections.Generic;

namespace TradeBot.UnitTests.TradeBot.Base.Models;

[TestFixture]
public class CountryDataResponseModelTests
{
    [Test]
    [AutoData]
    public void CountryDataContainerModel_PropertiesSet_SamePropertiesGet(
        string id, string country, List<string> managers, decimal money, ItemsData items,
        MarketData market, EstimatedValues estimatedValues, DateTime updatedAt, int version)
    {
        // Arrange
        // Act

        var sut = new CountryDataContainerModel
        {
            Id = id,
            Country = country,
            Managers = managers,
            Money = money,
            Items = items,
            Market = market,
            EstimatedValues = estimatedValues,
            UpdatedAt = updatedAt,
            Version = version
        };

        // Assert
        sut.Id.Should().Be(id);
        sut.Country.Should().Be(country);
        sut.Managers.Should().BeEquivalentTo(managers);
        sut.Money.Should().Be(money);
        sut.Items.Should().BeSameAs(items);
        sut.Market.Should().BeSameAs(market);
        sut.EstimatedValues.Should().BeSameAs(estimatedValues);
        sut.UpdatedAt.Should().Be(updatedAt);
        sut.Version.Should().Be(version);
    }

    [Test]
    [AutoData]
    public void ItemsData_PropertiesSet_SamePropertiesGet(
        Dictionary<string, long> basics, List<WeaponItem> weapons, List<EquipmentItem> equipments)
    {
        // Arrange
        // Act

        var sut = new ItemsData
        {
            Basics = basics,
            Weapons = weapons,
            Equipments = equipments
        };

        // Assert
        sut.Basics.Should().BeEquivalentTo(basics);
        sut.Weapons.Should().BeEquivalentTo(weapons);
        sut.Equipments.Should().BeEquivalentTo(equipments);
    }

    [Test]
    [AutoData]
    public void MarketData_PropertiesSet_SamePropertiesGet(Dictionary<string, int> basics, decimal lockedMoney)
    {
        // Arrange
        // Act

        var sut = new MarketData
        {
            Basics = basics,
            LockedMoney = lockedMoney
        };

        // Assert
        sut.Basics.Should().BeEquivalentTo(basics);
        sut.LockedMoney.Should().Be(lockedMoney);
    }

    [Test]
    [AutoData]
    public void EstimatedValues_PropertiesSet_SamePropertiesGet(
        decimal money, decimal basicItems, decimal weapons, decimal equipments, decimal total)
    {
        // Arrange
        // Act

        var sut = new EstimatedValues
        {
            Money = money,
            BasicItems = basicItems,
            Weapons = weapons,
            Equipments = equipments,
            Total = total
        };

        // Assert
        sut.Money.Should().Be(money);
        sut.BasicItems.Should().Be(basicItems);
        sut.Weapons.Should().Be(weapons);
        sut.Equipments.Should().Be(equipments);
        sut.Total.Should().Be(total);
    }

    [Test]
    [AutoData]
    public void CongressDataContainerModel_PropertiesSet_SamePropertiesGet(
        CongressDates dates, string id, string country, List<string> congressMembers,
        string president, string vicePresident, string minOfDefense,
        string minOfForeignAffairs, string minOfEconomy, int version)
    {
        // Arrange
        // Act

        var sut = new CongressDataContainerModel
        {
            Dates = dates,
            Id = id,
            Country = country,
            CongressMembers = congressMembers,
            President = president,
            VicePresident = vicePresident,
            MinOfDefense = minOfDefense,
            MinOfForeignAffairs = minOfForeignAffairs,
            MinOfEconomy = minOfEconomy,
            Version = version
        };

        // Assert
        sut.Dates.Should().BeSameAs(dates);
        sut.Id.Should().Be(id);
        sut.Country.Should().Be(country);
        sut.CongressMembers.Should().BeEquivalentTo(congressMembers);
        sut.President.Should().Be(president);
        sut.VicePresident.Should().Be(vicePresident);
        sut.MinOfDefense.Should().Be(minOfDefense);
        sut.MinOfForeignAffairs.Should().Be(minOfForeignAffairs);
        sut.MinOfEconomy.Should().Be(minOfEconomy);
        sut.Version.Should().Be(version);
    }

    [Test]
    [AutoData]
    public void CongressDates_PropertiesSet_SamePropertiesGet(List<DateTime> announcementCreatedAts)
    {
        // Arrange
        // Act

        var sut = new CongressDates
        {
            AnnouncementCreatedAts = announcementCreatedAts
        };

        // Assert
        sut.AnnouncementCreatedAts.Should().BeEquivalentTo(announcementCreatedAts);
    }

    [Test]
    [AutoData]
    public void CountryLawsDataContainerModel_PropertiesSet_SamePropertiesGet(List<LawItem> items, string nextCursor)
    {
        // Arrange
        // Act

        var sut = new CountryLawsDataContainerModel
        {
            ItemsModel = items,
            NextCursor = nextCursor
        };

        // Assert
        sut.ItemsModel.Should().BeEquivalentTo(items);
        sut.NextCursor.Should().Be(nextCursor);
    }

    [Test]
    [AutoData]
    public void LawItem_PropertiesSet_SamePropertiesGet(
        VotesData votes, LawData data, string id, string country, string status,
        string user, string text, DateTime endAt, bool vicePresidentVoted,
        DateTime createdAt, DateTime updatedAt, decimal? additionalCost, int version)
    {
        // Arrange
        // Act

        var sut = new LawItem
        {
            Votes = votes,
            Data = data,
            Id = id,
            Country = country,
            Status = status,
            User = user,
            Text = text,
            EndAt = endAt,
            VicePresidentVoted = vicePresidentVoted,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt,
            AdditionalCost = additionalCost,
            Version = version
        };

        // Assert
        sut.Votes.Should().BeSameAs(votes);
        sut.Data.Should().BeSameAs(data);
        sut.Id.Should().Be(id);
        sut.Country.Should().Be(country);
        sut.Status.Should().Be(status);
        sut.User.Should().Be(user);
        sut.Text.Should().Be(text);
        sut.EndAt.Should().Be(endAt);
        sut.VicePresidentVoted.Should().Be(vicePresidentVoted);
        sut.CreatedAt.Should().Be(createdAt);
        sut.UpdatedAt.Should().Be(updatedAt);
        sut.AdditionalCost.Should().Be(additionalCost);
        sut.Version.Should().Be(version);
    }

    [Test]
    [AutoData]
    public void VotesData_PropertiesSet_SamePropertiesGet(
        List<string> accept, List<string> abstain, List<string> reject)
    {
        // Arrange
        // Act

        var sut = new VotesData
        {
            Accept = accept,
            Abstain = abstain,
            Reject = reject
        };

        // Assert
        sut.Accept.Should().BeEquivalentTo(accept);
        sut.Abstain.Should().BeEquivalentTo(abstain);
        sut.Reject.Should().BeEquivalentTo(reject);
    }

    [Test]
    [AutoData]
    public void LawData_PropertiesSet_SamePropertiesGet(
        string type, string taxType, string discordUrl,
        string targetCountry, string targetRegion, int? amount)
    {
        // Arrange
        // Act

        var sut = new LawData
        {
            Type = type,
            TaxType = taxType,
            DiscordUrl = discordUrl,
            TargetCountry = targetCountry,
            TargetRegion = targetRegion,
            Amount = amount
        };

        // Assert
        sut.Type.Should().Be(type);
        sut.TaxType.Should().Be(taxType);
        sut.DiscordUrl.Should().Be(discordUrl);
        sut.TargetCountry.Should().Be(targetCountry);
        sut.TargetRegion.Should().Be(targetRegion);
        sut.Amount.Should().Be(amount);
    }

    [Test]
    [AutoData]
    public void WeaponItem_PropertiesSet_SamePropertiesGet(string id, string type, int? quality, decimal? condition)
    {
        // Arrange
        // Act

        var sut = new WeaponItem
        {
            Id = id,
            Type = type,
            Quality = quality,
            Condition = condition
        };

        // Assert
        sut.Id.Should().Be(id);
        sut.Type.Should().Be(type);
        sut.Quality.Should().Be(quality);
        sut.Condition.Should().Be(condition);
    }

    [Test]
    [AutoData]
    public void EquipmentItem_PropertiesSet_SamePropertiesGet(string id, string type, int? quality, decimal? condition)
    {
        // Arrange
        // Act

        var sut = new EquipmentItem
        {
            Id = id,
            Type = type,
            Quality = quality,
            Condition = condition
        };

        // Assert
        sut.Id.Should().Be(id);
        sut.Type.Should().Be(type);
        sut.Quality.Should().Be(quality);
        sut.Condition.Should().Be(condition);
    }
}