using Vintagestory.API.Common;
using Vintagestory.API.Client;
using Vintagestory.Common;
using SkiaSharp;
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

        var originalAsset = api.Assets.TryGet(
    new AssetLocation(
        "bricklayers:textures/block/glass/normal/green.png"
    )
);

        if (originalAsset != null)
        {
            using var image = new SKBitmap(
                new SKImageInfo(
                    bitmap.Width,
                    bitmap.Height,
                    SKColorType.Bgra8888,
                    SKAlphaType.Unpremul
                )
            );

            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    image.SetPixel(x, y, bitmap.GetPixel(x, y));
                }
            }

            using var png = image.Encode(SKEncodedImageFormat.Png, 100);

            if (png != null)
            {
                api.Logger.Notification(
                    "Gusto: PNG encoded. Bytes: " + png.Size
                );
                var generatedPath = new AssetLocation(
    "bricklayers:textures/block/glass/milky/green.png"
);

                var generatedOrigin = new GeneratedTextureOrigin(
                    generatedPath,
                    png.ToArray()
                );

                var generatedAsset = generatedOrigin.Texture;

                if (!api.Assets.Exists(generatedPath))
                {
                    api.Assets.Add(generatedPath, generatedAsset);
                }

                var registeredAsset = api.Assets.TryGet(generatedPath);

                api.Logger.Notification(
                    "Gusto: Generated asset exists: " + (registeredAsset != null)
                );

                if (registeredAsset != null)
                {
                    using var decodedBitmap = registeredAsset.ToBitmap(api);

                    api.Logger.Notification(
                        "Gusto: Registered texture dimensions: "
                        + decodedBitmap.Width + " x " + decodedBitmap.Height
                    );
                }

            }
        }

        api.Logger.Notification(
            "Gusto: Bitmap class is " + bitmap.GetType()
        );

        if (bitmap is System.IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
