using Bindito.Core;
using Timberborn.Automation;
using Timberborn.BottomBarSystem;
using Timberborn.EntityPanelSystem;
using Timberborn.TemplateInstantiation;

namespace Assets.Mods.IsItGrown.Scripts
{
    [Context("Game")]
    public class IsItReadyConfigurator : Configurator
    {

        protected override void Configure()
        {
            Bind<GrownTreesToolButton>().AsSingleton();
            Bind<GrownTreesTool>().AsSingleton();
            Bind<GrownTreesInRange>().AsSingleton();
            Bind<ModLog>().AsSingleton();
            Bind<TreesGrownSensor>().AsTransient();

            MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
            MultiBind<BottomBarModule>().ToProvider<BottomBarModuleProvider>().AsSingleton();
            // in Configure():
            Bind<TreesGrownSensorFragment>().AsSingleton();
            MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
        }

        // new nested class next to BottomBarModuleProvider:
        private class EntityPanelModuleProvider : IProvider<EntityPanelModule>
        {
            private readonly TreesGrownSensorFragment _sensorFragment;

            public EntityPanelModuleProvider(TreesGrownSensorFragment sensorFragment)
            {
                _sensorFragment = sensorFragment;
            }

            public EntityPanelModule Get()
            {
                var builder = new EntityPanelModule.Builder();
                builder.AddMiddleFragment(_sensorFragment, 0);
                return builder.Build();
            }
        }

        private static TemplateModule ProvideTemplateModule()
        {
            var builder = new TemplateModule.Builder();
            builder.AddDecorator<TreesGrownSensorSpec, TreesGrownSensor>();
            // Adds the illuminator components that the game's automation panel needs (state icon color)
            builder.AddDecorator<TreesGrownSensor, AutomatorIlluminator>();
            return builder.Build();
        }

        private class BottomBarModuleProvider : IProvider<BottomBarModule>
        {

            private readonly GrownTreesToolButton _toolButton;

            public BottomBarModuleProvider(GrownTreesToolButton toolButton)
            {
                _toolButton = toolButton;
            }

            public BottomBarModule Get()
            {
                var builder = new BottomBarModule.Builder();
                // Right section is built after the building tabs, so the Automation tab exists by then
                builder.AddRightSectionElement(_toolButton);
                return builder.Build();
            }

        }

    }
}
