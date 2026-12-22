using Timberborn.AssetSystem;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.EntitySystem;
using UnityEngine;

namespace Assets.Mods.TreesGrownSensor.Scripts
{
    // Puts the tree picture on the Science Counter model, like the game's BuildingDetailTexture.
    // The game's version asks for a "Texture", which only loads from asset bundles. This one asks
    // for a "Texture2D", which also loads from the mod's Data folder, so no asset bundle is needed.
    internal class TreesGrownSensorDetailTexture :
        BaseComponent,
        IInitializablePreview,
        IInitializableEntity
    {
        // Data/Buildings/Automation/TreesGrownSensor/TreesGrownDetail.png
        private static readonly string TexturePath = "Buildings/Automation/TreesGrownSensor/TreesGrownDetail";
        // Same material properties and color the game uses for the Science Counter's symbol
        private static readonly int TextureProperty = Shader.PropertyToID("_DetailAlbedoMap2");
        private static readonly int ColorProperty = Shader.PropertyToID("_DetailAlbedoUV2Color");
        private static readonly Color DetailColor = new Color(0.329411775f, 0.329411775f, 0.329411775f, 0f);

        private readonly IAssetLoader _assetLoader;

        public TreesGrownSensorDetailTexture(IAssetLoader assetLoader)
        {
            _assetLoader = assetLoader;
        }

        // While placing the building
        public void InitializePreview()
        {
            Apply();
        }

        public void InitializeEntity()
        {
            Apply();
        }

        private void Apply()
        {
            var model = GetComponent<BuildingModel>().FinishedModel;
            if (model == null)
            {
                return;
            }
            var texture = _assetLoader.Load<Texture2D>(TexturePath);
            foreach (var meshRenderer in model.GetComponentsInChildren<MeshRenderer>())
            {
                foreach (var material in meshRenderer.materials)
                {
                    material.SetTexture(TextureProperty, texture);
                    material.SetColor(ColorProperty, DetailColor);
                }
            }
        }
    }
}
