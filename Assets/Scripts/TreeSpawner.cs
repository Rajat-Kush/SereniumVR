using UnityEngine;
using System.Collections.Generic;
using Broccoli.Controller;

public class TreeSpawner : MonoBehaviour
{
    [Header("Tree Prefabs")]
    public GameObject[] treePrefabs;

    [Header("Player (XR Rig)")]
    public Transform player;

    [Header("Spawn Radius")]
    public float minRadius = 8f;
    public float maxRadius = 25f;

    [Header("Spawn Settings")]
    public int treeCount = 10;
    public float minDistanceBetweenTrees = 6f;

    [Header("Random Scale")]
    public float minScale = 0.9f;
    public float maxScale = 1.2f;

    [Header("Sakura Falling Effect")]
    public GameObject fallingSakuraPrefab; // your particle effect

    private List<Vector3> spawnedPositions = new List<Vector3>();

    void Start()
    {
        SpawnTrees();
    }

    void SpawnTrees()
    {
        for (int i = 0; i < treeCount; i++)
        {
            Vector3 pos = GetValidPosition();

            // Pick random tree prefab
            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];

            // Spawn the tree
            GameObject tree = Instantiate(prefab, pos, Quaternion.identity);

            // Random rotation
            tree.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

            // Random scale
            float scale = Random.Range(minScale, maxScale);
            tree.transform.localScale = Vector3.one * scale;

            // WIND
            ApplyBroccoWind(tree);

            // PARTICLES
            AddSakuraParticles(tree);

            spawnedPositions.Add(pos);
        }
    }

    Vector3 GetValidPosition()
    {
        Vector3 pos;
        int attempts = 0;

        do
        {
            Vector2 rand = Random.insideUnitCircle.normalized;
            float dist = Random.Range(minRadius, maxRadius);

            pos = player.position + new Vector3(rand.x, 0, rand.y) * dist;

            attempts++;
            if (attempts > 100) break;

        } while (!IsFarEnough(pos));

        return pos;
    }

    bool IsFarEnough(Vector3 pos)
    {
        foreach (var p in spawnedPositions)
        {
            if (Vector3.Distance(pos, p) < minDistanceBetweenTrees)
                return false;
        }
        return true;
    }

    void ApplyBroccoWind(GameObject tree)
    {
        var controller = tree.GetComponentInChildren<BroccoTreeController_FJG_1_10_3>();

        if (controller != null)
        {
            controller.windInstance = BroccoTreeController_FJG_1_10_3.WindInstance.Local;

            controller.SetLocalCustomWind(
                windMain: 1.2f,
                windTurbulence: 0.7f,
                windDirection: new Vector3(1f, 0.1f, 0f)
            );
        }
    }

    void AddSakuraParticles(GameObject tree)
    {
        if (fallingSakuraPrefab == null) return;

        // Instantiate particle system as a child of the tree
        GameObject vfx = Instantiate(fallingSakuraPrefab, tree.transform);

        // Place it slightly above the top of the tree
        Renderer rend = tree.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            Bounds b = rend.bounds;
            vfx.transform.position = b.center + new Vector3(0, b.extents.y * 0.8f, 0);
        }
        else
        {
            // fallback
            vfx.transform.localPosition = new Vector3(0, 3f, 0);
        }
    }
}
