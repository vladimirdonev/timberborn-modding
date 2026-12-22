using Timberborn.BaseComponentSystem;
using Timberborn.BuildingsNavigation;
using Timberborn.Forestry;
using Timberborn.NaturalResources;
using Timberborn.Planting;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
    // Walks every tile in the forester's range (like the game's PlanterBuildingStatusUpdater)
    // and counts the spots marked for planting that still need work.
    internal class ForesterSpotsInRange
    {
        private readonly PlantingService _plantingService;
        private readonly SpawnValidationService _spawnValidationService;

        public ForesterSpotsInRange(PlantingService plantingService,
                                    SpawnValidationService spawnValidationService)
        {
            _plantingService = plantingService;
            _spawnValidationService = spawnValidationService;
        }

        public static bool IsForester(BaseComponent entity)
        {
            return entity.GetComponent<ForesterSpec>() != null
                   && entity.GetComponent<PlanterBuilding>() != null
                   && entity.GetComponent<BuildingTerrainRange>() != null;
        }

        public Result Count(BaseComponent forester)
        {
            var result = new Result();
            var range = forester.GetComponent<BuildingTerrainRange>();
            var planter = forester.GetComponent<PlanterBuilding>();
            if (range == null || planter == null)
            {
                return result;
            }

            foreach (var coordinates in range.GetRange())
            {
                // What the player marked to be planted on this tile (nothing if not marked)
                var resource = _plantingService.GetResourceAt(coordinates);
                if (string.IsNullOrEmpty(resource) || !planter.CanPlant(resource))
                {
                    continue;
                }
                result.MarkedSpots++;

                // While a beaver is planting a tile, the game reserves it and removes it
                // from its planting spots. Count it as work, otherwise the sensor would switch
                // OFF in the middle of planting and the beaver could never finish.
                if (!_plantingService.GetSpotAt(coordinates).HasValue)
                {
                    result.BeingPlanted++;
                    continue;
                }

                // Empty = nothing (e.g. a growing tree) stands there; same check the game's
                // PlantingSpotFinder uses before planting
                if (_spawnValidationService.IsUnobstructed(coordinates, resource))
                {
                    result.FreeSpots++;
                }
            }
            return result;
        }

        public class Result
        {
            public int MarkedSpots;
            public int FreeSpots;
            public int BeingPlanted;

            public bool HasWork => FreeSpots + BeingPlanted > 0;
        }
    }
}
