using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BlockObjectTools;
using Timberborn.BottomBarSystem;
using Timberborn.ToolButtonSystem;
using Timberborn.ToolSystem;

namespace Assets.Mods.IsItGrown.Scripts
{
  // Puts GrownTreesTool inside the Automation tab of the bottom bar.
  // Registered in the right section, which is built after the building tabs,
  // so the Automation tab already exists when GetElements() runs.
  internal class GrownTreesToolButton : IBottomBarElementsProvider {

    // Sprites/BottomBar/HelloWorldTool.png
    private static readonly string ToolImageKey = "HelloWorldTool";
    private static readonly string ToolGroupIdPrefix = "BlockObjectToolGroupSpec.";
    private static readonly string TargetGroupName = "Automation";

    private readonly GrownTreesTool _grownTreesTool;
    private readonly ToolButtonFactory _toolButtonFactory;
    private readonly ToolButtonService _toolButtonService;
    private readonly ToolGroupService _toolGroupService;
    private readonly BlockObjectToolGroupSpecService _blockObjectToolGroupSpecService;

    public GrownTreesToolButton(GrownTreesTool grownTreesTool,
                            ToolButtonFactory toolButtonFactory,
                            ToolButtonService toolButtonService,
                            ToolGroupService toolGroupService,
                            BlockObjectToolGroupSpecService blockObjectToolGroupSpecService) {
      _grownTreesTool = grownTreesTool;
      _toolButtonFactory = toolButtonFactory;
      _toolButtonService = toolButtonService;
      _toolGroupService = toolGroupService;
      _blockObjectToolGroupSpecService = blockObjectToolGroupSpecService;
    }

    public IEnumerable<BottomBarElement> GetElements() {
      if (TryAddToAutomationTab()) {
        yield break;
      }
      // Automation tab not found: fall back to a standalone button
      var button = _toolButtonFactory.CreateGrouplessRed(_grownTreesTool, ToolImageKey);
      yield return BottomBarElement.CreateSingleLevel(button.Root);
    }

    private bool TryAddToAutomationTab() {
      var groupSpec = _blockObjectToolGroupSpecService.AllSpecs
          .FirstOrDefault(spec => spec.Id.IndexOf(TargetGroupName, StringComparison.OrdinalIgnoreCase) >= 0);
      var toolGroup = groupSpec == null ? null : _toolGroupService.GetGroup(ToolGroupIdPrefix + groupSpec.Id);
      if (toolGroup == null) {
        return false;
      }

      // The tab's button is found through a tool that is already in that tab
      var buttonInGroup = _toolButtonService.ToolButtons
          .FirstOrDefault(button => _toolGroupService.IsAssignedToGroup(button.Tool, toolGroup));
      if (buttonInGroup == null) {
        return false;
      }
      var groupButton = _toolButtonService.GetToolGroupButton(buttonInGroup);

      // Same calls the game makes for each building in a tab
      var toolButton = _toolButtonFactory.Create(_grownTreesTool, ToolImageKey,
                                                 groupButton.ToolButtonsElement);
      _toolGroupService.AssignToGroup(toolGroup, _grownTreesTool);
      groupButton.AddTool(toolButton);
      return true;
    }

  }
}
