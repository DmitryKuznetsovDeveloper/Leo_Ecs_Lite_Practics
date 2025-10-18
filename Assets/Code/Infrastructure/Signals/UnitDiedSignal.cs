namespace Code.Infrastructure.Signals
{
    public readonly struct UnitDiedSignal
    {
        public readonly int UnitUid;
        public UnitDiedSignal(int unitUid) => UnitUid = unitUid;
    }
}