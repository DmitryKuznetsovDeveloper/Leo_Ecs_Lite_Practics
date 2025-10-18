namespace Code.Infrastructure.Signals
{
    public readonly struct UnitHitSignal
    {
        public readonly int TargetUid;

        public UnitHitSignal(int targetUid)
        {
            TargetUid = targetUid;
        }
    }
}