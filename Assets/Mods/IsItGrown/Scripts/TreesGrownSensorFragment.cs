using System;
using System.Collections.Generic;
using System.Linq;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.CoreUI;
using Timberborn.DropdownSystem;
using Timberborn.EntityNaming;
using Timberborn.EntityPanelSystem;
using Timberborn.EntitySystem;
using UnityEngine.UIElements;

namespace Assets.Mods.IsItGrown.Scripts
{
    // Panel section of the Trees Grown Sensor: a dropdown to choose the watched flag, plus its tree counts.
    internal class TreesGrownSensorFragment : IEntityPanelFragment
    {
        private static readonly string SubPanelClass = "entity-sub-panel";
        private static readonly string SubBoxClass = "bg-sub-box--green";

        private readonly DropdownItemsSetter _dropdownItemsSetter;
        private readonly DropdownListDrawer _dropdownListDrawer;
        private readonly ModLog _modLog;
        private readonly FlagDropdownProvider _flagDropdownProvider = new FlagDropdownProvider();

        private VisualElement _root;
        private Dropdown _flagDropdown;
        private Label _label;
        private TreesGrownSensor _sensor;
        private string _shownFlagValue;

        public TreesGrownSensorFragment(DropdownItemsSetter dropdownItemsSetter,
                                        DropdownListDrawer dropdownListDrawer,
                                        ModLog modLog)
        {
            _dropdownItemsSetter = dropdownItemsSetter;
            _dropdownListDrawer = dropdownListDrawer;
            _modLog = modLog;
        }

        public VisualElement InitializeFragment()
        {
            _root = new NineSliceVisualElement();
            _root.AddToClassList(SubPanelClass);
            _root.AddToClassList(SubBoxClass);

            // The game's own dropdown (same as the Resource Counter's good picker).
            // It loads its look from the game's UI files; Initialize hooks up the popup list.
            _flagDropdown = new Dropdown();
            _flagDropdown.Initialize(_dropdownListDrawer);
            _root.Add(_flagDropdown);

            _label = new Label();
            _label.style.color = UnityEngine.Color.white;
            _root.Add(_label);

            _root.ToggleDisplayStyle(false);
            return _root;
        }

        public void ShowFragment(BaseComponent entity)
        {
            _sensor = entity.GetComponent<TreesGrownSensor>();
            if (_sensor == null)
            {
                return;
            }
            Run(nameof(ShowFragment), () =>
            {
                // Rebuild the list each time, so newly built or demolished flags are up to date
                _flagDropdownProvider.Refresh(_sensor);
                _dropdownItemsSetter.SetItems(_flagDropdown, _flagDropdownProvider);
                _shownFlagValue = _flagDropdownProvider.GetValue();
                UpdateFragment();
                _root.ToggleDisplayStyle(true);
            });
        }

        public void ClearFragment()
        {
            _sensor = null;
            _flagDropdownProvider.Clear();
            _root.ToggleDisplayStyle(false);
        }

        public void UpdateFragment()
        {
            if (_sensor == null)
            {
                return;
            }
            Run(nameof(UpdateFragment), () =>
            {
                // The sensor may switch flags by itself (e.g. its flag was demolished)
                var value = _flagDropdownProvider.GetValue();
                if (value != _shownFlagValue)
                {
                    _shownFlagValue = value;
                    _flagDropdown.UpdateSelectedValue();
                }

                if (_sensor.GetFlag() == null)
                {
                    _label.text = "No lumberjack flag found";
                    return;
                }
                var result = _sensor.LastResult;
                _label.text = $"Ready to cut: {result.GrownTreesMarkedForCutting} (grown {result.GrownTrees} of {result.Trees})\n"
                              + $"Signal: {(_sensor.IsOn ? "ON" : "OFF")}";
            });
        }

        private void Run(string where, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                _modLog.Error($"problem in {where}", ex);
            }
        }

        // Tells the game's dropdown which items to show and what happens when one is picked.
        private class FlagDropdownProvider : IDropdownProvider
        {
            private TreesGrownSensor _sensor;
            private List<EntityComponent> _flags = new List<EntityComponent>();
            private List<string> _items = new List<string>();

            public IReadOnlyList<string> Items => _items;

            public void Refresh(TreesGrownSensor sensor)
            {
                _sensor = sensor;
                _flags = sensor.GetAllFlags();
                _items = _flags.Select(flag =>
                {
                    var coordinates = flag.GetComponent<BlockObject>().Coordinates;
                    // Position is added so flags with the same name can still be told apart
                    return $"{GetFlagName(flag)} ({coordinates.x}, {coordinates.y})";
                }).ToList();
            }

            // The name shown in the flag's own panel (renameable by the player),
            // or the building's display name if it has no own name
            private static string GetFlagName(EntityComponent flag)
            {
                var name = flag.GetComponent<NamedEntity>()?.EntityName;
                if (!string.IsNullOrEmpty(name))
                {
                    return name;
                }
                var displayName = flag.GetComponent<LabeledEntity>()?.DisplayName;
                return string.IsNullOrEmpty(displayName) ? "Lumberjack Flag" : displayName;
            }

            public void Clear()
            {
                _sensor = null;
                _flags = new List<EntityComponent>();
                _items = new List<string>();
            }

            public string GetValue()
            {
                var index = _sensor == null ? -1 : _flags.IndexOf(_sensor.GetFlag());
                return index >= 0 ? _items[index] : "";
            }

            public void SetValue(string value)
            {
                var index = _items.IndexOf(value);
                if (_sensor != null && index >= 0)
                {
                    _sensor.SelectFlag(_flags[index]);
                }
            }
        }
    }
}
