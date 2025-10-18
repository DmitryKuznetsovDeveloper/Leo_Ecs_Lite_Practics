namespace Code.Infrastructure.Signals
{
    public readonly struct AttackCompletedSignal
    {
        public readonly int AttackerUid;
        public readonly int TargetUid;

        public AttackCompletedSignal(int attackerUid, int targetUid)
        {
            AttackerUid = attackerUid;
            TargetUid = targetUid;
        }
    }
}