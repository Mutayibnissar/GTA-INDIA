using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GTAIndia.World
{
    [Serializable]
    public class WorldCellDefinition
    {
        public string sceneName;
        public Vector3 centre;
        [Min(10f)] public float loadRadius = 180f;
        [Min(10f)] public float unloadRadius = 230f;
    }

    /// <summary>Distance-based additive district scene streamer with unload hysteresis.</summary>
    public class WorldCellStreamer : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private WorldCellDefinition[] cells = new WorldCellDefinition[0];
        [SerializeField, Min(0.1f)] private float pollInterval = 1f;
        [SerializeField] private bool useSceneNameOnly = true;
        private readonly HashSet<string> loading = new HashSet<string>();
        private readonly HashSet<string> unloading = new HashSet<string>();
        private readonly HashSet<string> loadedByStreamer = new HashSet<string>();
        private float pollTimer;

        private void Update()
        {
            if (player == null || cells == null) return;
            pollTimer -= Time.deltaTime;
            if (pollTimer > 0f) return;
            pollTimer = Mathf.Max(0.1f, pollInterval);
            foreach (WorldCellDefinition cell in cells)
            {
                if (cell == null || string.IsNullOrWhiteSpace(cell.sceneName)) continue;
                float distance = Vector3.Distance(player.position, cell.centre);
                bool loaded = SceneManager.GetSceneByName(cell.sceneName).isLoaded;
                if (!loaded && distance <= Mathf.Max(10f, cell.loadRadius) &&
                    !loading.Contains(cell.sceneName))
                    StartCoroutine(LoadCell(cell.sceneName));
                else if (loaded && loadedByStreamer.Contains(cell.sceneName) &&
                    distance >= Mathf.Max(cell.loadRadius, cell.unloadRadius) &&
                    !unloading.Contains(cell.sceneName))
                    StartCoroutine(UnloadCell(cell.sceneName));
            }
        }

        private IEnumerator LoadCell(string sceneName)
        {
            loading.Add(sceneName);
            LoadSceneMode mode = LoadSceneMode.Additive;
            AsyncOperation operation = useSceneNameOnly
                ? SceneManager.LoadSceneAsync(sceneName, mode)
                : SceneManager.LoadSceneAsync(sceneName, mode);
            if (operation == null)
            {
                Debug.LogError("[GTA-INDIA] Could not start loading world cell: " + sceneName, this);
                loading.Remove(sceneName);
                yield break;
            }
            while (!operation.isDone) yield return null;
            loadedByStreamer.Add(sceneName);
            loading.Remove(sceneName);
        }

        private IEnumerator UnloadCell(string sceneName)
        {
            unloading.Add(sceneName);
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (scene.IsValid() && scene.isLoaded && scene != gameObject.scene)
            {
                AsyncOperation operation = SceneManager.UnloadSceneAsync(scene);
                if (operation != null) while (!operation.isDone) yield return null;
            }
            loadedByStreamer.Remove(sceneName);
            unloading.Remove(sceneName);
        }

        public void Configure(Transform playerRoot, WorldCellDefinition[] definitions)
        {
            player = playerRoot;
            cells = definitions ?? new WorldCellDefinition[0];
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            loading.Clear();
            unloading.Clear();
        }
    }
}