
using CodeKatas.Bowling.Core.Interfaces;
using CodeKatas.Bowling.Core.Services;
using FluentAssertions;
using Xunit;

namespace CodeKatas.Bowling.UnitTests
{
    public class BowlingGameTests
    {
        private IBowlingGame CreateGame() => new BowlingGame();

        [Fact]
        public void GutterGame_ShouldScoreZero()
        {
            // Arrange
            var game = CreateGame();

            // Act
            RollMany(game, 20, 0);

            // Assert
            game.GetScore().Should().Be(0);
        }

        [Fact]
        public void AllOnes_ShouldScoreTwenty()
        {
            var game = CreateGame();
            RollMany(game, 20, 1);
            game.GetScore().Should().Be(20);
        }

        [Fact]
        public void OneSpare_ShouldAddNextRollBonus()
        {
            var game = CreateGame();
            RollSpare(game);
            game.Roll(3);
            RollMany(game, 17, 0);
            game.GetScore().Should().Be(16);
        }

        [Fact]
        public void OneStrike_ShouldAddNextTwoRollsBonus()
        {
            var game = CreateGame();
            game.Roll(10);
            game.Roll(3);
            game.Roll(4);
            RollMany(game, 16, 0);
            game.GetScore().Should().Be(24);
        }

        [Fact]
        public void PerfectGame_ShouldScore300()
        {
            var game = CreateGame();
            RollMany(game, 12, 10);
            game.GetScore().Should().Be(300);
        }

        private static void RollMany(IBowlingGame game, int rolls, int pins)
        {
            for (int i = 0; i < rolls; i++)
            {
                game.Roll(pins);
            }
        }

        private static void RollSpare(IBowlingGame game)
        {
            game.Roll(5);
            game.Roll(5);
        }
    }
}
