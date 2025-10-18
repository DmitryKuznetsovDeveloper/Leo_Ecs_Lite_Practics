using System;

namespace Code.Infrastructure.Services
{
    public interface IInputService
    {
        event Action<int> OnUnitClicked;
        void ReportUnitClick(int unitUid);
    }
}