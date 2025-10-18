using System.Collections.Generic;
using System.Linq;
using Code.Gameplay.Units.Common;

namespace Code.Infrastructure.Services
{
    public sealed class UnitRegistry
    {
        public IReadOnlyList<UnitFacade> All => _units.Values.ToList();
        
        private readonly Dictionary<int, UnitFacade> _units = new();
        
        public int Register(UnitFacade unit)
        {
            var id = _units.Count + 1;
            _units[id] = unit;
            return id;
        }

        public void Unregister(int id)
        {
            _units.Remove(id);
        }

        public bool TryGet(int id, out UnitFacade unit)
        {
            return _units.TryGetValue(id, out unit);
        }
    }
}