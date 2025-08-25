
using CodeKatas.Bowling.Core.Interfaces;
using CodeKatas.Bowling.Core.Services;

namespace CodeKatas.Bowling.UnitTests.TestDataBuilders
{
    /// <summary>
    /// Example of a simple Test Data Builder for more complex scenarios.
    /// </summary>
    public class GameBuilder
    {
        private readonly BowlingGame _game = new BowlingGame();

        public GameBuilder WithGutterGame()
        {
            for (int i = 0; i < 20; i++) _game.Roll(0);
            return this;
        }

        public GameBuilder WithAllOnes()
        {
            for (int i = 0; i < 20; i++) _game.Roll(1);
            return this;
        }

        public IBowlingGame Build() => _game;
    }
}
