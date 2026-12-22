using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.Automation;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.DuplicationSystem;
using Timberborn.EntitySystem;
using Timberborn.Persistence;
using Timberborn.WorldPersistence;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
    // Watches one lumberjack flag or forester (chosen by its EntityId).
    // Signal ON = that building has work:
    //  - lumberjack flag: at least one grown tree marked for cutting
    //  - forester: at least one empty spot marked for planting
    internal class TreesGrownSensor :
        BaseComponent,
        IAwakableComponent,
        IInitializableEntity,
        IPersistentEntity,
        IDuplicable<TreesGrownSensor>,
        IDuplicable,
        ISamplingTransmitter,
        ITransmitter
    {
        private static readonly ComponentKey TreesGrownSensorKey = new ComponentKey(nameof(TreesGrownSensor));
        private static readonly PropertyKey<Guid> FlagIdKey = new PropertyKey<Guid>("FlagId");
        private readonly GrownTreesInRange _treesInRange;
        private readonly ForesterSpotsInRange _foresterSpots;
        private readonly EntityRegistry _entityRegistry;
        private Automator _automator;
        private BlockObject _blockObject;
        // The watched building: a lumberjack flag or a forester (name kept from the first version)
        private Guid _flagId;
        private EntityComponent _flag;

        public GrownTreesInRange.Result LastResult { get; private set; } = new GrownTreesInRange.Result();
        public ForesterSpotsInRange.Result LastForesterResult { get; private set; } = new ForesterSpotsInRange.Result();
        public bool IsOn { get; private set; }

        public TreesGrownSensor(GrownTreesInRange treesInRange,
                                ForesterSpotsInRange foresterSpots,
                                EntityRegistry entityRegistry)
        {
            _treesInRange = treesInRange;
            _foresterSpots = foresterSpots;
            _entityRegistry = entityRegistry;
        }

        public void Awake()
        {
            _automator = GetComponent<Automator>();
            _blockObject = GetComponent<BlockObject>();
        }

        public void InitializeEntity()
        {
        }

        // Called regularly by the game's automation system
        public void Sample()
        {
            UpdateOutputState();
        }

        public static bool IsWatchable(BaseComponent entity)
        {
            return GrownTreesInRange.IsLumberjackFlag(entity) || ForesterSpotsInRange.IsForester(entity);
        }

        public bool WatchesForester
        {
            get
            {
                var flag = GetFlag();
                return flag != null && ForesterSpotsInRange.IsForester(flag);
            }
        }

        // Text for the sensor's panel
        public string DescribeState()
        {
            var signal = $"Signal: {(IsOn ? "ON" : "OFF")}";
            if (WatchesForester)
            {
                var result = LastForesterResult;
                var planting = result.BeingPlanted > 0 ? $", {result.BeingPlanted} being planted" : "";
                return $"Spots to plant: {result.FreeSpots} (of {result.MarkedSpots} marked{planting})\n{signal}";
            }
            return $"Ready to cut: {LastResult.GrownTreesMarkedForCutting} (grown {LastResult.GrownTrees} of {LastResult.Trees})\n{signal}";
        }

        public EntityComponent GetFlag()
        {
            if (_flag != null && !_flag.Deleted)
            {
                return _flag;
            }
            _flag = null;
            if (_flagId != Guid.Empty)
            {
                _flag = _entityRegistry.Entities.FirstOrDefault(entity => entity.EntityId == _flagId);
                if (_flag == null || _flag.Deleted)
                {
                    // The chosen building was demolished
                    _flag = null;
                    _flagId = Guid.Empty;
                }
            }
            return _flag;
        }

        public void SelectFlag(EntityComponent flag)
        {
            _flag = flag;
            _flagId = flag.EntityId;
            UpdateOutputState();
        }

        // All lumberjack flags and foresters on the map, in a stable order for the dropdown
        public List<EntityComponent> GetAllFlags()
        {
            return _entityRegistry.Entities
                .Where(IsWatchable)
                .OrderBy(flag => flag.GetComponent<BlockObject>().Coordinates.x)
                .ThenBy(flag => flag.GetComponent<BlockObject>().Coordinates.y)
                .ThenBy(flag => flag.GetComponent<BlockObject>().Coordinates.z)
                .ToList();
        }

        public void Save(IEntitySaver entitySaver)
        {
            if (_flagId != Guid.Empty)
            {
                entitySaver.GetComponent(TreesGrownSensorKey).Set(FlagIdKey, _flagId);
            }
        }

        public void Load(IEntityLoader entityLoader)
        {
            if (entityLoader.TryGetComponent(TreesGrownSensorKey, out var component)
                && component.Has(FlagIdKey))
            {
                _flagId = component.Get(FlagIdKey);
            }
        }

        public void DuplicateFrom(TreesGrownSensor source)
        {
            _flagId = source._flagId;
            _flag = source._flag;
            UpdateOutputState();
        }

        private void UpdateOutputState()
        {
            var flag = GetFlag() ?? SelectNearestFlag();
            if (flag == null)
            {
                IsOn = false;
            }
            else if (ForesterSpotsInRange.IsForester(flag))
            {
                LastForesterResult = _foresterSpots.Count(flag);
                IsOn = LastForesterResult.HasWork;
            }
            else
            {
                LastResult = _treesInRange.Count(flag);
                IsOn = LastResult.GrownTreesMarkedForCutting > 0;
            }
            _automator.SetState(IsOn);
        }

        private EntityComponent SelectNearestFlag()
        {
            var position = _blockObject.Coordinates;
            var nearest = GetAllFlags()
                .OrderBy(flag => (flag.GetComponent<BlockObject>().Coordinates - position).sqrMagnitude)
                .FirstOrDefault();
            if (nearest != null)
            {
                _flag = nearest;
                _flagId = nearest.EntityId;
            }
            return nearest;
        }
    }
}
