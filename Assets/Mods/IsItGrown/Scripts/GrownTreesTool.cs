using System.Linq;
using Timberborn.Buildings;
using Timberborn.EntitySystem;
using Timberborn.QuickNotificationSystem;
using Timberborn.ScienceSystem;
using Timberborn.ToolSystem;

namespace Assets.Mods.IsItGrown.Scripts
{
    // Shows the grown-tree count of the first lumberjack flag on the map.
    internal class GrownTreesTool : ITool
    {

        private readonly QuickNotificationService _quickNotificationService;
        private readonly EntityRegistry _entityRegistry;
        private readonly GrownTreesInRange _treesInRange;
        private readonly ScienceService _cienceService;
        private readonly BuildingService _buildingService;

        public GrownTreesTool(QuickNotificationService quickNotificationService, EntityRegistry entityRegistry, GrownTreesInRange treesInRange,ScienceService scienceService,BuildingService building)
        {
            _quickNotificationService = quickNotificationService;
            _entityRegistry = entityRegistry;
            _treesInRange = treesInRange;
            _cienceService = scienceService;
            _buildingService = building;
        }

        public void Enter()
        {
            if(_cienceService.SciencePoints < 100000)
            {
                var flag = _entityRegistry.Entities.FirstOrDefault(GrownTreesInRange.IsLumberjackFlag);
                _quickNotificationService.SendNotification(flag == null
                    ? "No lumberjack flag found"
                    : _treesInRange.Count(flag).Describe());
            }

            foreach(var building in _buildingService.Buildings)
            {

                _quickNotificationService.SendNotification(building.Blueprint.ToString());
            }

            _quickNotificationService.SendNotification("qj hyu");
        }

        public void Exit()
        {
        }

    }
}
