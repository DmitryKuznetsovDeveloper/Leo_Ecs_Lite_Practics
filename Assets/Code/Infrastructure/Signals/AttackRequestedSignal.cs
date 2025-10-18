namespace Code.Infrastructure.Signals
{
    public readonly struct AttackRequestedSignal
    {
        public readonly int AttackerUid;
        public readonly int TargetUid;

        public AttackRequestedSignal(int attackerUid, int targetUid)
        {
            AttackerUid = attackerUid;
            TargetUid = targetUid;
        }
    }
}