using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ResourceSpawn
{
    public GameObject Prefab;    // Prefab de la ressource (minerai, arbre...)
    [Range(0f, 1f)] public float Probability; // chance d'apparition
}

public class S_ProceduralMapResources : MonoBehaviour
{
    [Header("Références")]
    public S_GridManager GridManager;

    [Header("Paramètres de carte")]
    public GameObject TilePrefab;
    public int Width = 50;
    public int Height = 50;

    [Header("Ressources et obstacles")]
    public List<ResourceSpawn> Resources; // liste des ressources possibles
    [Range(0f, 1f)] public float ObstacleChance = 0.05f;
    public GameObject[] ObstaclesPrefabs;

    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        if (GridManager == null)
        {
            Debug.LogError("❌ Aucun GridManager assigné à S_ProceduralMapResources !");
            return;
        }

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                // ✅ Position du coin inférieur gauche de la cellule
                Vector3 pos = GridManager.CellToWorld(x, y);

                // ✅ Décale au centre de la cellule
                pos.x += GridManager.CellSize / 2f;
                pos.z += GridManager.CellSize / 2f;
                //int RotationAleatoir= Random.Range(0, 4);
                //for (int i =0;i< RotationAleatoir;i++)
                //{
                //    Quaternion +=Vector3(0, 90,0);
                //}
                // ✅ Création de la tuile (au centre)
                GameObject tile = Instantiate(TilePrefab, pos, Quaternion.identity, transform);

                // ✅ Décision ressource / obstacle
                bool placedResource = TryPlaceResource(x, y, pos);
                bool placedObstacle = TryPlaceObstacle(x, y, pos);

                // Si rien placé, la tuile reste vide
            }
        }

        EnsureResourceVariety();
    }

    bool TryPlaceObstacle(int x, int y, Vector3 pos)
    {
        if (ObstaclesPrefabs.Length == 0) return false;

        if (Random.value < ObstacleChance)
        {
            GameObject prefab = ObstaclesPrefabs[Random.Range(0, ObstaclesPrefabs.Length)];

            // ✅ Placement centré dans la cellule + hauteur ajustée
            Vector3 obstaclePos = pos + Vector3.up * 0.5f;

            GameObject obstacle = Instantiate(prefab, obstaclePos, Quaternion.identity, transform);
            obstacle.tag = "Obstacle";

            GridManager.Place(null, x, y, Vector2Int.one);
            return true;
        }
        return false;
    }

    bool TryPlaceResource(int x, int y, Vector3 pos)
    {
        float roll = Random.value;
        float cumulative = 0f;

        foreach (var res in Resources)
        {
            cumulative += res.Probability;
            if (roll <= cumulative)
            {
                // ✅ Placement centré dans la cellule + hauteur ajustée
                Vector3 resPos = pos + Vector3.up * 0.5f;

                GameObject resourceObj = Instantiate(res.Prefab, resPos, Quaternion.identity, transform);
                

                GridManager.Place(null, x, y, Vector2Int.one);
                return true;
            }
        }
        return false;
    }

    void EnsureResourceVariety()
    {
        // Vérifie qu’au moins chaque type de ressource apparait au moins une fois
        foreach (var res in Resources)
        {
            GameObject[] allResources = GameObject.FindGameObjectsWithTag("Resource");
            bool exists = false;

            foreach (var obj in allResources)
            {
                if (obj.name.Contains(res.Prefab.name))
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                int rx = Random.Range(0, Width);
                int ry = Random.Range(0, Height);

                Vector3 pos = GridManager.CellToWorld(rx, ry);
                pos.x += GridManager.CellSize / 2f;
                pos.z += GridManager.CellSize / 2f;

                GameObject resourceObj = Instantiate(res.Prefab, pos + Vector3.up * 0.5f, Quaternion.identity, transform);
               

                GridManager.Place(null, rx, ry, Vector2Int.one);
            }
        }
    }
}
