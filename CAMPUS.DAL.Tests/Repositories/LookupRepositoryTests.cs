using CAMPUS.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DAL.Tests.Repositories
{
    public class LookupRepositoryTests
    {
        [Fact]
        public async Task GetCampusesAsync_ReturnsSevenOrderedByName()
        {
            // Arrange
            using var db = new SqliteDatabase();
            var repository = new LookupRepository(db.Context);

            // Act
            var campuses = await repository.GetCampusesAsync();

            // Assert
            Assert.Equal(
                ["Amstelveen", "Amsterdam", "Arnhem", "Eindhoven", "Groningen", "Maastricht", "Rotterdam"],
                campuses.Select(c => c.Name));
        }

        [Fact]
        public async Task GetCategoriesAsync_ReturnsEightWithOtherLast()
        {
            // Arrange
            using var db = new SqliteDatabase();
            var repository = new LookupRepository(db.Context);

            // Act
            var categories = await repository.GetCategoriesAsync();

            // Assert
            Assert.Equal(8, categories.Count);
            Assert.Equal("Plumbing", categories.First().Name);
            Assert.Equal("Other", categories.Last().Name);
        }

        [Fact]
        public async Task GetTeamsAsync_ReturnsFiveOrderedByName()
        {
            // Arrange
            using var db = new SqliteDatabase();
            var repository = new LookupRepository(db.Context);

            // Act
            var teams = await repository.GetTeamsAsync();

            // Assert
            Assert.Equal(
                ["Climate", "Electrical", "IT", "Plumbing", "Technical"],
                teams.Select(t => t.Name));
        }

        [Fact]
        public async Task GetTeamAsync_UnknownId_ReturnsNull()
        {
            // Arrange
            using var db = new SqliteDatabase();
            var repository = new LookupRepository(db.Context);

            // Act
            var team = await repository.GetTeamAsync(999);

            // Assert
            Assert.Null(team);
        }
    }
}
