using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = Unity.Mathematics.Random;

[CreateAssetMenu(menuName = "2D/Tiles/Weighted Random Tile", fileName = "WeightedRandomTile")]
public class WeightedRandomTile : TileBase
{
    [System.Serializable]
    class Variation
    {
        public Sprite sprite;
        [Min(0)] public float weight = 1f;

        public float Weight => sprite != null && weight > 0 ? weight : 0f;
    }

    [SerializeField] Sprite defaultSprite;
    [SerializeField, Range(0, 100), Tooltip("Percentage of cells that use a variation.")]
    float variationChance = 5f;
    [SerializeField, Tooltip("Weights are relative to the other variations. Zero disables a sprite.")]
    Variation[] variations = System.Array.Empty<Variation>();
    [SerializeField, Tooltip("Rotate variations in 90 degree steps.")] bool randomRotation = true;
    [SerializeField, Tooltip("Change to reshuffle the pattern.")] int seed;

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        tileData.sprite = defaultSprite;
        tileData.color = Color.white;
        tileData.transform = Matrix4x4.identity;
        tileData.flags = TileFlags.LockTransform;
        tileData.colliderType = Tile.ColliderType.None;

        // CreateFromIndex reserves uint.MaxValue. Use a local generator per cell.
        uint index = math.hash(new int4(position.x, position.y, position.z, seed));
        var random = Random.CreateFromIndex(index % uint.MaxValue);
        if (random.NextFloat(100f) >= variationChance)
            return;

        float totalWeight = 0f;
        foreach (var variation in variations)
            totalWeight += variation.Weight;

        if (totalWeight <= 0f)
            return;

        float roll = random.NextFloat(totalWeight);
        foreach (var variation in variations)
        {
            roll -= variation.Weight;
            if (roll >= 0f)
                continue;

            tileData.sprite = variation.sprite;
            if (randomRotation)
                tileData.transform = Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90 * random.NextInt(4)));
            return;
        }
    }
}
