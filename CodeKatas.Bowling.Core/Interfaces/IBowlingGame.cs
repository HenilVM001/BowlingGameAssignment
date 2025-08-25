
namespace CodeKatas.Bowling.Core.Interfaces
{
    public interface IBowlingGame
    {
        void Roll(int pins);
        int GetScore();
    }
}
