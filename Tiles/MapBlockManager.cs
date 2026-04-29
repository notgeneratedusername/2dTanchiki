using UnityEngine;
using UnityEngine.Tilemaps;

public class MapBlockManager : MonoBehaviour
{
    public Tilemap brickTilemap;
    public Tilemap steelTilemap;
    public Tilemap waterTilemap;
    public Tilemap bushTilemap;
    public Tilemap iceTilemap;

    public bool HandleBulletHit(Vector3 hitWorldPosition)
    {
        Vector3Int brickCell = brickTilemap.WorldToCell(hitWorldPosition);
        Vector3Int steelCell = steelTilemap.WorldToCell(hitWorldPosition);

        if (brickTilemap.HasTile(brickCell))
        {
            brickTilemap.SetTile(brickCell, null);
            return true;
        }

        if (steelTilemap.HasTile(steelCell))
        {
            return true;
        }

        return false;
    }

    public bool IsOnIce(Vector3 worldPosition)
    {
        Vector3Int iceCell = iceTilemap.WorldToCell(worldPosition);
        return iceTilemap.HasTile(iceCell);
    }

    public bool IsInBush(Vector3 worldPosition)
    {
        Vector3Int bushCell = bushTilemap.WorldToCell(worldPosition);
        return bushTilemap.HasTile(bushCell);
    }

    public bool IsInWater(Vector3 worldPosition)
    {
        Vector3Int waterCell = waterTilemap.WorldToCell(worldPosition);
        return waterTilemap.HasTile(waterCell);
    }
}