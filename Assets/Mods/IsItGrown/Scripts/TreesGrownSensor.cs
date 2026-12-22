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
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

namespace Assets.Mods.IsItGrown.Scripts
{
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
        private GrownTreesInRange _treesInRange;
        private EntityRegistry _entityRegistry;
        private Automator _automator;
        private TreesGrownSensorSpec _treesGrownSensorSpec;
        private Guid _flagId;
        private EntityComponent _flag;

        public GrownTreesInRange.Result LastResult { get; private set; } = new GrownTreesInRange.Result();

        public bool IsOn => LastResult.GrownTreesMarkedForCutting > 0;
        private BlockObject _blockObject;

        public TreesGrownSensor(GrownTreesInRange treesInRange, EntityRegistry entityRegistry)
        {
            _treesInRange = treesInRange;
            _entityRegistry = entityRegistry;
        }

        public void Awake()
        {
            _automator = this.GetComponent<Automator>();
            _treesGrownSensorSpec = this.GetComponent<TreesGrownSensorSpec>();
            _blockObject = this.GetComponent<BlockObject>();
            this.DisableComponent();
        }
        public void Sample()
        {
            UpdateOutputState();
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
                    // The chosen flag was demolished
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

        public List<EntityComponent> GetAllFlags()
        {
            return _entityRegistry.Entities
                .Where(GrownTreesInRange.IsLumberjackFlag)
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

        public void InitializeEntity()
        {
            return;
        }

        private void UpdateOutputState()
        {
            var flag = GetFlag() ?? SelectNearestFlag();
            LastResult = flag == null ? new GrownTreesInRange.Result() : _treesInRange.Count(flag);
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
