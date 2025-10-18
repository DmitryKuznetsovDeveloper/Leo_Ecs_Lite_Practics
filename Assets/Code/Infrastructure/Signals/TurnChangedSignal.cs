namespace Code.Infrastructure.Signals
{
    public sealed class TurnChangedSignal
    {
        public TurnChangedSignal(bool nowPlayerTurn)
        {
            NowPlayerTurn = nowPlayerTurn;
        }
        
        public bool NowPlayerTurn { get; }
    }
}