using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.BuildingsNavigation;
using Timberborn.Cutting;
using Timberborn.Forestry;
using Timberborn.Growing;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
  // Walks every tile in the flag's range (like LumberjackFlagStatusDeactivator)
  // and counts the trees on them.
  internal class GrownTreesInRange {

    private readonly BlockService _blockService;
    private readonly TreeCuttingArea _treeCuttingArea;

    public GrownTreesInRange(BlockService blockService, TreeCuttingArea treeCuttingArea) {
      _blockService = blockService;
      _treeCuttingArea = treeCuttingArea;
    }

    public static bool IsLumberjackFlag(BaseComponent entity) {
      return entity.GetComponent<LumberjackFlagSpec>() != null
             && entity.GetComponent<BuildingTerrainRange>() != null;
    }

    public Result Count(BaseComponent lumberjackFlag) {
      var result = new Result();
      var range = lumberjackFlag.GetComponent<BuildingTerrainRange>();
      if (range == null) {
        return result;
      }

      foreach (var coordinates in range.GetRange()) {
        var tree = _blockService.GetBottomObjectComponentAt<TreeComponent>(coordinates);
        if (tree == null) {
          continue;
        }

        var growable = tree.GetComponent<Growable>();
        var isGrown = growable != null && growable.IsGrown;
        // A cut tree stays on the map as a stump: still "grown", but with no wood left.
        // The game checks the same thing (Yielder.IsYielding) before sending a lumberjack.
        var yielder = tree.GetComponent<Cuttable>()?.Yielder;
        var hasWood = yielder != null && yielder.IsYielding;
        if (isGrown && !hasWood) {
          continue;
        }
        result.Trees++;

        if (!isGrown) {
          continue;
        }
        result.GrownTrees++;

        if (_treeCuttingArea.IsInCuttingArea(coordinates)) {
          result.GrownTreesMarkedForCutting++;
        }
      }
      return result;
    }

    public class Result {
      public int Trees;
      public int GrownTrees;
      public int GrownTreesMarkedForCutting;

      public bool AnyGrownTree => GrownTrees > 0;

      public string Describe() {
        return AnyGrownTree
            ? $"Grown trees in range: {GrownTrees} of {Trees}\nMarked for cutting: {GrownTreesMarkedForCutting}"
            : $"No grown trees in range ({Trees} still growing)";
      }
    }

  }
}
