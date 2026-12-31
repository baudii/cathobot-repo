using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "2D/Tiles/Wall Rule Tile", fileName = "Wall")]
public class WallRuleTile : RuleTile
{
    [SerializeField, Tooltip("Face the stripe on thin walls outwards. Source sprites have it on the bottom and right.")]
    bool orientStripeOutwards;

    public override bool RuleMatch(int neighbor, TileBase other)
    {
        // Share connectivity, but keep the sprite rules of the tile being drawn.
        return base.RuleMatch(neighbor, other is WallRuleTile ? this : other);
    }

    static bool IsWall(ITilemap map, Vector3Int cell) => map.GetTile(cell) is WallRuleTile;

    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        base.GetTileData(position, tilemap, ref tileData);
        if (!orientStripeOutwards || !IsWall(tilemap, position))
            return;

        bool horizontal = IsWall(tilemap, position + Vector3Int.left) || IsWall(tilemap, position + Vector3Int.right);
        bool vertical = IsWall(tilemap, position + Vector3Int.up) || IsWall(tilemap, position + Vector3Int.down);
        if (horizontal == vertical)
            return; // Isolated tile, corner, junction or filled block.

        var stripe = horizontal ? Vector3Int.down : Vector3Int.right;
        var axis = horizontal ? Vector3Int.right : Vector3Int.up;
        bool inside = TraceEdge(tilemap, position, stripe);
        bool oppositeInside = TraceEdge(tilemap, position, -stripe);

        // For open walls, face away from the bends at the ends of the straight run.
        if (inside == oppositeInside)
            inside = Bend(tilemap, position, axis, stripe) + Bend(tilemap, position, -axis, stripe) > 0;

        if (inside)
        {
            // Mirror across the run so the end caps stay at the correct ends.
            var scale = horizontal ? new Vector3(1, -1, 1) : new Vector3(-1, 1, 1);
            tileData.transform = Matrix4x4.Scale(scale) * tileData.transform;
        }
    }

    int Bend(ITilemap map, Vector3Int cell, Vector3Int step, Vector3Int stripe)
    {
        for (cell += step; IsWall(map, cell); cell += step)
        {
            var towards = map.GetTile(cell + stripe);
            var away = map.GetTile(cell - stripe);
            // At a mixed T-junction prefer the branch that continues this stripe.
            if (towards is WallRuleTile && away is WallRuleTile)
                return (towards == this ? 1 : 0) - (away == this ? 1 : 0);
            if (towards is WallRuleTile)
                return 1;
            if (away is WallRuleTile)
                return -1;
        }
        return 0;
    }

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        base.RefreshTile(position, tilemap);

        // Closing or breaking a loop can flip stripes far beyond the 3x3 rule neighbourhood.
        bool placed = IsWall(tilemap, position);
        foreach (var direction in Directions)
        {
            var adjacent = position + direction;
            if (!placed)
            {
                if (IsWall(tilemap, adjacent))
                    TraceEdge(tilemap, adjacent, -direction, true);
            }
            else if (!IsWall(tilemap, adjacent))
            {
                TraceEdge(tilemap, position, direction, true);
            }
            else
            {
                // At a concave corner the exposed edge belongs to the neighbour.
                var side = new Vector3Int(-direction.y, direction.x, 0);
                if (IsWall(tilemap, position + side) && !IsWall(tilemap, adjacent + side))
                    TraceEdge(tilemap, adjacent, side, true);
            }
        }
    }

    static readonly Vector3Int[] Directions = { Vector3Int.right, Vector3Int.up, Vector3Int.left, Vector3Int.down };

    // Follow an exposed edge with the empty space on the right. A clockwise
    // loop borders an enclosed room, a counterclockwise loop borders the outside.
    static bool TraceEdge(ITilemap map, Vector3Int start, Vector3Int normal, bool refresh = false)
    {
        var cell = start;
        var side = normal;
        int turns = 0;
        do
        {
            if (refresh && map.GetTile(cell) is WallRuleTile wall && wall.orientStripeOutwards)
                map.RefreshTile(cell);

            var step = new Vector3Int(-side.y, side.x, 0);
            if (!IsWall(map, cell + step))
            {
                side = step;
                turns--;
            }
            else if (IsWall(map, cell + step + side))
            {
                cell += step + side;
                side = -step;
                turns++;
            }
            else
            {
                cell += step;
            }
        }
        while (cell != start || side != normal);

        return turns > 0;
    }
}
