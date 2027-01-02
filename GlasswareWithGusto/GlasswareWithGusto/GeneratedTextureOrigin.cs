using System;
using System.Collections.Generic;
using Vintagestory.API.Common;
using Vintagestory.Common;

namespace GlasswareWithGusto;

public class GeneratedTextureOrigin : IAssetOrigin
{
    private readonly byte[] pngData;

    public IAsset Texture { get; }

    public string OriginPath => "glasswarewithgusto-generated";

    public GeneratedTextureOrigin(
        AssetLocation location, byte[] data)
    {
        pngData = data;
        Texture = new Asset(data, location, this);
    }

    public bool TryLoadAsset(IAsset asset)
    {
        if (!asset.Location.Equals(Texture.Location))
        {
            return false;
        }

        asset.Data = pngData;
        return true;
    }

    public void LoadAsset(IAsset asset)
    {
        if (!TryLoadAsset(asset))
        {
            throw new InvalidOperationException(
                "Requested generated texture does not exist."
            );
        }
    }

    public List<IAsset> GetAssets(
        AssetCategory category, bool shouldLoad = true)
    {
        if (category != Texture.Location.Category)
        {
            return new List<IAsset>();
        }

        return GetTexture(shouldLoad);
    }

    public List<IAsset> GetAssets(
        AssetLocation location, bool shouldLoad = true)
    {
        if (Texture.Location.Domain != location.Domain ||
            !Texture.Location.Path.StartsWith(
                location.Path, StringComparison.Ordinal))
        {
            return new List<IAsset>();
        }

        return GetTexture(shouldLoad);
    }

    private List<IAsset> GetTexture(bool shouldLoad)
    {
        if (shouldLoad)
        {
            TryLoadAsset(Texture);
        }

        return new List<IAsset> { Texture };
    }

    public bool IsAllowedToAffectGameplay()
    {
        return false;
    }
}