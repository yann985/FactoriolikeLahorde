#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class S_GridManager : MonoBehaviour
{
    public int Width = 10;
    public int Height = 10;
    public float CellSize = 1f;
    private ITileOccupant[,] grid;

    void Awake()
    {
        grid = new ITileOccupant[Width, Height];
    }

    public Vector3 CellToWorld(int x, int y)
    {
        return transform.position + new Vector3(x * CellSize, 0, y * CellSize);
    }

    public Vector2Int WorldToCell(Vector3 world)
    {
        Vector3 local = world - transform.position;
        int x = Mathf.FloorToInt(local.x / CellSize);
        int y = Mathf.FloorToInt(local.z / CellSize);
        return new Vector2Int(x, y);
    }

    public bool CanPlaceAt(int x, int y, Vector2Int size)
    {
        if (x < 0 || y < 0 || x + size.x > Width || y + size.y > Height)
            return false;

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                var occ = grid[x + i, y + j] as MonoBehaviour;
                if (occ == null) continue;
                if (occ.CompareTag("Resource")) continue;
                return false;
            }
        }
        return true;
    }

    public bool Place(ITileOccupant occ, int x, int y, Vector2Int size)
    {
        if (!CanPlaceAt(x, y, size)) return false;

        for (int i = 0; i < size.x; i++)
            for (int j = 0; j < size.y; j++)
                grid[x + i, y + j] = occ;
        return true;
    }

    public void Remove(ITileOccupant occ, int x, int y, Vector2Int size)
    {
        for (int i = 0; i < size.x; i++)
            for (int j = 0; j < size.y; j++)
                grid[x + i, y + j] = null;
    }

    // 👇 Cette méthode dessine la grille dans la scène
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;

        for (int x = 0; x <= Width; x++)
        {
            Vector3 from = transform.position + new Vector3(x * CellSize, 0, 0);
            Vector3 to = from + new Vector3(0, 0, Height * CellSize);
            Gizmos.DrawLine(from, to);
        }

        for (int y = 0; y <= Height; y++)
        {
            Vector3 from = transform.position + new Vector3(0, 0, y * CellSize);
            Vector3 to = from + new Vector3(Width * CellSize, 0, 0);
            Gizmos.DrawLine(from, to);
        }

        // Facultatif : dessine les cases occupées en rouge
        if (grid != null)
        {
            Gizmos.color = Color.red;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (grid[x, y] != null)
                    {
                        Vector3 pos = CellToWorld(x, y) + new Vector3(CellSize / 2f, 0, CellSize / 2f);
                        Gizmos.DrawWireCube(pos, new Vector3(CellSize, 0.01f, CellSize));
                    }
                }
            }
        }
    }
}
