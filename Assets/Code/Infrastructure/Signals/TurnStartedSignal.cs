namespace Code.Infrastructure.Signals
{
    public sealed class TurnStartedSignal
    {
        public TurnStartedSignal(bool isPlayerTurn)
        {
            IsPlayerTurn = isPlayerTurn;
        }

        public bool IsPlayerTurn { get; }
    }
}