using Vintagestory.API.Common;
using Vintagestory.API.Client;
namespace GlasswareWithGusto;

public class GlasswareWithGustoModSystem : ModSystem
{
   public override void StartClientSide(ICoreClientAPI api)
    {
        base.StartClientSide(api); 
        api.Event.BlockTexturesLoaded += () => InspectGlassTexture(api);
    }
    private void InspectGlassTexture(ICoreClientAPI api)
    {
        var block = api.World.GetBlock(
            new AssetLocation("bricklayers:glasscolored-milky-green")
        );

        if (block == null)
        {
            api.Logger.Warning("Gusto: Could not find milky green glass.");
            return;
        }

        api.Logger.Notification("Gusto: Found block " + block.Code);
        if (!block.Textures.TryGetValue("material", out var texture))
        {
            api.Logger.Warning("Gusto: Could not find material texture.");
            return;
        }
        if (texture.Baked == null)
        {
            api.Logger.Warning("Gusto: Texture has not been baked.");
            return;
        }

        var bakedName = texture.Baked.BakedName;

        api.Logger.Notification("Gusto: Baked texture is " + bakedName);
        var assetPath = bakedName.Clone()
         .WithPathPrefixOnce("textures/")
         .WithPathAppendixOnce(".png");

        var asset = api.Assets.TryGet(assetPath);

        api.Logger.Notification("Gusto: Baked asset exists: " + (asset != null));

        var source = new AssetLocationAndSource(bakedName);

        var bitmap = api.BlockTextureAtlas.LoadCompositeBitmap(source);

        if (bitmap == null)
        {
            api.Logger.Warning("Gusto: Composite bitmap could not be loaded.");
            return;
        }

        api.Logger.Notification("Gusto: Composite bitmap loaded. Dimensions: "
            + bitmap.Width + " x " + bitmap.Height);

        if (bitmap is System.IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
