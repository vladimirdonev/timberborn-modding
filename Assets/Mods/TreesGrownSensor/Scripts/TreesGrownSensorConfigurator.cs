using Bindito.Core;
using Timberborn.Automation;
using Timberborn.EntityPanelSystem;
using Timberborn.TemplateInstantiation;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
    [Context("Game")]
    public class TreesGrownSensorConfigurator : Configurator
    {

        protected override void Configure()
        {
            Bind<GrownTreesInRange>().AsSingleton();
            Bind<ForesterSpotsInRange>().AsSingleton();
            Bind<ModLog>().AsSingleton();
            Bind<TreesGrownSensor>().AsTransient();
            Bind<TreesGrownSensorDetailTexture>().AsTransient();

            MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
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
            // Tree picture on the model, loaded from the Data folder (no asset bundle needed)
            builder.AddDecorator<TreesGrownSensor, TreesGrownSensorDetailTexture>();
            return builder.Build();
        }

    }
}
