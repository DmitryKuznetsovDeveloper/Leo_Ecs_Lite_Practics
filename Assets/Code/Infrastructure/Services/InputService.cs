using System;

namespace Code.Infrastructure.Services
{
    public sealed class InputService : IInputService
    {
        public event Action<int> OnUnitClicked;

        public void ReportUnitClick(int unitUid)
        {
            OnUnitClicked?.Invoke(unitUid);
        }
    }
}