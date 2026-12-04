using System;
using System.Collections;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class LevelPrefabEntry
{
    public string id;
    public GameObject prefab;
}

[Serializable]
public class LevelTileEntry
{
    public string id;
    public TileBase tile;
}

public class LevelManager : MonoBehaviour
{
    [Header("LevelReferences")]
    public Transform levelObjects;
    public Grid grid;
    public Vector3 playerSpawn;

    public Player player;
    public CamBorderController camBorder;

    [Header("LevelEditor")]
    public string newLevelName = "Level_01";
    public int selectedLevelIndex;

    [Header("Registry")]
    public LevelPrefabEntry[] prefabs;
    public LevelTileEntry[] tiles;

    [Header("Gameplay")]
    public int currentLevel = 1;
    [SerializeField] private GameObject levelCompletePopup;

    private bool isLoading = false;

    public GameObject getPrefabById(string id)
    {
        foreach (var entry in prefabs)
        {
            if (entry.id == id)
            {
                return entry.prefab;
            }
        }

        return null;
    }

    public string getIdbyTile(TileBase tile)
    {
        foreach (var entry in tiles)
        {
            if (entry.tile == tile)
            {
                return entry.id;
            }
        }

        return null;
    }

    public TileBase getTileBaseById(string id)
    {
        foreach (var entry in tiles)
        {
            if (entry.id == id)
            {
                return entry.tile;
            }
        }

        return null;
    }

    private string GetLevelPath(int lvNumber)
    {
        return Path.Combine(
            Application.dataPath,
            "_Levels",
            $"Level_{lvNumber:D2}.json"
        );
    }

    public bool HasNextLevel()
    {
        return File.Exists(GetLevelPath(currentLevel + 1));
    }

    public void NextLevel()
    {
        if (!HasNextLevel())
        {
            Debug.LogWarning("Next level does not exist!");
            return;
        }

        Invoke(nameof(NextLevelDelay), 1.3f);

        GetComponentInChildren<GameFader>().end();
    }

    private void NextLevelDelay()
    {
        LoadLevel(currentLevel + 1);
    }

    public void ReplayLevel()
    {
        LoadLevel(currentLevel);
    }

    public void LoadLevel(int lvNumber)
    {
        if (isLoading)
            return;

        StartCoroutine(loadLevelRoutine(lvNumber));
    }

    private IEnumerator loadLevelRoutine(int lvNumber)
    {
        string path = GetLevelPath(lvNumber);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"Level {lvNumber} does not exist!");
            yield break;
        }

        LevelData data = null;

        try
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<LevelData>(json);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        if (data == null)
        {
            yield break;
        }

        isLoading = true;

        try
        {
            // Clear old level objects
            LevelObject[] oldObject =
                levelObjects.GetComponentsInChildren<LevelObject>(true);

            foreach (LevelObject obj in oldObject)
            {
                Destroy(obj.gameObject);
            }

            // Clear old tilemaps
            Tilemap[] tilemaps =
                grid.GetComponentsInChildren<Tilemap>(true);

            foreach (Tilemap tilemap in tilemaps)
            {
                tilemap.ClearAllTiles();
            }

            yield return null;

            // Load level objects
            foreach (LevelObjectData obj in data.objects)
            {
                GameObject prefab = getPrefabById(obj.id);

                Transform parent =
                    levelObjects.Find(obj.parentGroup);

                GameObject instance = Instantiate(prefab, parent);

                instance.transform.position = obj.position;
                instance.transform.rotation = obj.rotation;
                instance.transform.localScale = obj.scale;

                Anchor anchor = instance.GetComponent<Anchor>();

                if (anchor != null)
                {
                    anchor.jointRadius = obj.jointRadius;
                }

                LightBall lightBall = instance.GetComponent<LightBall>();

                if (lightBall != null)
                {
                    lightBall.jointRadius = obj.jointRadius;
                    lightBall.dashForce = obj.dashForce;
                }
            }

            // Load tiles
            foreach (LevelTileData tile in data.tiles)
            {
                Tilemap target = Array.Find(
                    tilemaps,
                    x => x.name == tile.tilemapId
                );

                TileBase tileBase = getTileBaseById(tile.id);

                target.SetTile(tile.position, tileBase);

                target.SetTileFlags(
                    tile.position,
                    TileFlags.None
                );

                target.SetTransformMatrix(
                    tile.position,
                    Matrix4x4.Rotate(
                        Quaternion.Euler(0, 0, tile.rotationZ)
                    )
                );
            }

            // Reset player position
            player.transform.position = data.playerSpawn;
            player.spawnPos = data.playerSpawn;
            player.isFacingRight = true;
            player.ResetFallSFX();

            // Update current level
            newLevelName = data.levelName;
            currentLevel = lvNumber;

            // Close level complete popup
            if (levelCompletePopup != null)
            {
                levelCompletePopup.SetActive(false);
            }

            Time.timeScale = 1f;
            camBorder.updateBorder();

            Debug.Log($"Loaded Level {currentLevel:D2}");


        }
        finally
        {
            isLoading = false;
        }
    }
}