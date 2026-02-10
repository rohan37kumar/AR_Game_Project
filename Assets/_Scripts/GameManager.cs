using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private float spawnYOffset = 0.05f;

    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject targetHitVFXPrefab;
    [SerializeField] private int targetCount = 3;
    [SerializeField] private float targetSpawnHeight = 0.1f;
    [SerializeField] private float targetSpawnRadius = 0.15f;
    [SerializeField] private float projectileForce = 10f;
    [SerializeField] private float projectileSpawnDistance = 0.3f;
    [SerializeField] private int scorePerTarget = 10;

    private GameObject spawnedObject;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private List<GameObject> spawnedTargets = new List<GameObject>();
    private int currentScore = 0;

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
        currentScore = 0;
        uiManager.UpdateScore(currentScore);
        uiManager.ShowGameUI();
        SpawnTargets();
    }

    private void SpawnTargets()
    {
        if (spawnedObject == null || targetPrefab == null)
            return;

        ClearTargets();

        Vector3 basePosition = spawnedObject.transform.position;

        for (int i = 0; i < targetCount; i++)
        {
            float angle = (360f / targetCount) * i * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                Mathf.Cos(angle) * targetSpawnRadius,
                targetSpawnHeight,
                Mathf.Sin(angle) * targetSpawnRadius
            );

            Vector3 spawnPos = basePosition + offset;
            GameObject target = Instantiate(targetPrefab, spawnPos, Quaternion.identity, spawnedObject.transform);
            spawnedTargets.Add(target);
        }
    }

    private void ClearTargets()
    {
        foreach (var target in spawnedTargets)
        {
            if (target != null)
                Destroy(target);
        }
        spawnedTargets.Clear();
    }

    public void ShootProjectile()
    {
        if (projectilePrefab == null || arCamera == null)
            return;

        Vector3 spawnPos = arCamera.transform.position + arCamera.transform.forward * projectileSpawnDistance;
        GameObject projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(arCamera.transform.forward * projectileForce, ForceMode.Impulse);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShootSound();
    }

    public void OnTargetHit(GameObject target)
    {
        if (target == null || !spawnedTargets.Contains(target))
            return;

        if (targetHitVFXPrefab != null)
        {
            GameObject vfx = Instantiate(targetHitVFXPrefab, target.transform.position, Quaternion.identity);
            Destroy(vfx, 2f);
        }

        spawnedTargets.Remove(target);
        Destroy(target);
        currentScore += scorePerTarget;
        uiManager.UpdateScore(currentScore);

        if (spawnedTargets.Count == 0)
            StartCoroutine(GameFinishedSequence());
    }

    private IEnumerator GameFinishedSequence()
    {
        uiManager.Log("All targets cleared!");
        yield return new WaitForSeconds(1f);
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameFinishedSound();
        
        uiManager.ShowGameFinishedUI(currentScore);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
