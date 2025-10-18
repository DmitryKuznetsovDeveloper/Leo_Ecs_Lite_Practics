namespace Code.Infrastructure.Signals
{
    public readonly struct UnitDeselectedSignal
    {
        public readonly int UnitUid;
        public UnitDeselectedSignal(int unitUid) => UnitUid = unitUid;
    }
}