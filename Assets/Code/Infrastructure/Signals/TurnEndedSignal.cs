namespace Code.Infrastructure.Signals
{
    public sealed class TurnEndedSignal
    {
        public TurnEndedSignal(bool wasPlayerTurn)
        {
            WasPlayerTurn = wasPlayerTurn;
        }

        public bool WasPlayerTurn { get; }
    }
}