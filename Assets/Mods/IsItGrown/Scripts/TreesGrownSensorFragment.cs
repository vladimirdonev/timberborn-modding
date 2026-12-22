using System.Threading.Tasks;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using UnityEngine.UIElements;

namespace Assets.Mods.IsItGrown.Scripts
{
    // Panel section of the Trees Grown Sensor: shows the watched flag and < > to pick another one.
    internal class TreesGrownSensorFragment : IEntityPanelFragment
    {
        private static readonly string SubPanelClass = "entity-sub-panel";
        private static readonly string SubBoxClass = "bg-sub-box--green";
        private static readonly string ButtonClass = "entity-fragment__button";

        private VisualElement _root;
        private Label _label;
        private TreesGrownSensor _sensor;
        private ModLog _modLog;

        public VisualElement InitializeFragment()
        {
            try
            {
                _root = new NineSliceVisualElement();
                _root.AddToClassList(SubPanelClass);
                _root.AddToClassList(SubBoxClass);
                _root.style.alignItems = Align.Center;

                _label = new Label();
                _label.style.color = UnityEngine.Color.white;
                _root.Add(_label);

                var buttons = new VisualElement();
                buttons.style.flexDirection = FlexDirection.Row;
                buttons.Add(CreateButton("<", -1));
                buttons.Add(CreateButton(">", 1));
                _root.Add(buttons);

                _root.ToggleDisplayStyle(false);
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(InitializeFragment)}", ex);
                Task.Delay(1000000);
            }
            return _root;
        }

        public void ShowFragment(BaseComponent entity)
        {
            try
            {
                _sensor = entity.GetComponent<TreesGrownSensor>();
                if (_sensor != null)
                {
                    UpdateFragment();
                    _root.ToggleDisplayStyle(true);
                }
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(ShowFragment)}", ex);
                Task.Delay(1000000);
            }
        }

        public void ClearFragment()
        {
            try
            {
                _sensor = null;
                _root.ToggleDisplayStyle(false);
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(ClearFragment)}", ex);
                Task.Delay(1000000);
            }
        }

        public void UpdateFragment()
        {
            try
            {
                if (_sensor == null)
                {
                    return;
                }
                var flags = _sensor.GetAllFlags();
                var flag = _sensor.GetFlag();
                if (flag == null)
                {
                    _label.text = "No lumberjack flag found";
                    return;
                }
                var coordinates = flag.GetComponent<BlockObject>().Coordinates;
                var result = _sensor.LastResult;
                _label.text = $"Watching flag {flags.IndexOf(flag) + 1} of {flags.Count} at ({coordinates.x}, {coordinates.y})\n"
                              + $"Ready to cut: {result.GrownTreesMarkedForCutting} (grown {result.GrownTrees} of {result.Trees})\n"
                              + $"Signal: {(_sensor.IsOn ? "ON" : "OFF")}";
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(UpdateFragment)}", ex);
                Task.Delay(1000000);
            }
        }

        private NineSliceButton CreateButton(string text, int step)
        {
            try
            {
                var button = new NineSliceButton { text = text };
                button.AddToClassList(ButtonClass);
                button.style.color = UnityEngine.Color.white;
                button.style.minWidth = 40;
                button.RegisterCallback<ClickEvent>(_ => SelectNext(step));
                return button;
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(CreateButton)}", ex);
                Task.Delay(1000000);
                throw;
            }
        }

        private void SelectNext(int step)
        {
            try
            {
                if (_sensor == null)
                {
                    return;
                }
                var flags = _sensor.GetAllFlags();
                if (flags.Count == 0)
                {
                    return;
                }
                var index = flags.IndexOf(_sensor.GetFlag());
                var next = ((index + step) % flags.Count + flags.Count) % flags.Count;
                _sensor.SelectFlag(flags[next]);
                UpdateFragment();
            }
            catch (System.Exception ex)
            {
                _modLog.Error($"problem in {nameof(SelectNext)}", ex);
                Task.Delay(1000000);
                throw;
            }
        }
    }
}