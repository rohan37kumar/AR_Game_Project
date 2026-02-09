using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private float spawnYOffset = 0.05f;

    private GameObject spawnedObject;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    public void TrySpawnObject()
    {        
        if (arRaycastManager == null)
            return;

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        if (arRaycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinBounds | TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            Vector3 spawnPos = hitPose.position + Vector3.up * spawnYOffset;
            
            if (spawnedObject != null)
                Destroy(spawnedObject);

            spawnedObject = Instantiate(spawnPrefab, spawnPos, hitPose.rotation);
            uiManager.Log($"Spawned at {spawnPos}");
            uiManager.ShowConfirmationUI();
        }
        else
        {
            uiManager.Log($"No plane. Hits: {hits.Count}");
        }
    }

    public void RemoveSpawnedObject()
    {
        if (spawnedObject != null)
        {
            Destroy(spawnedObject);
            spawnedObject = null;
        }
        uiManager.ShowSpawnUI();
    }

    public void ConfirmPlacement()
    {
        StartGame();
    }

    private void StartGame()
    {
        // Game logic starts here
        uiManager.ShowGameUI();
    }
}
