namespace Code.Infrastructure.Signals
{
    public readonly struct UnitSelectedSignal
    {
        public readonly int UnitUid;
        public UnitSelectedSignal(int unitUid) => UnitUid = unitUid;
    }
}