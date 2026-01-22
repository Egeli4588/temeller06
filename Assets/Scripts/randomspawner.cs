using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class randomspawner : MonoBehaviour
{
    [Header("Referanslar")]
    public GameObject prefab;
    public Transform plane;

    [Header("Spawn Ayarlarý")]
    public int spawnCount = 20;
    public float yOffset = 0f;

    [Header("Silme Ayarlarý")]
    public float destroyInterval = 2f;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void Start()
    {
        SpawnPrefabs();
        StartCoroutine(RandomDestroyCoroutine());
    }

    void SpawnPrefabs()
    {
        float planeWidth = plane.localScale.x * 10f;
        float planeLength = plane.localScale.z * 10f;

        for (int i = 0; i < spawnCount; i++)
        {
            float randomX = Random.Range(-planeWidth / 2, planeWidth / 2);
            float randomZ = Random.Range(-planeLength / 2, planeLength / 2);

            Vector3 spawnPosition = new Vector3(
                plane.position.x + randomX,
                plane.position.y + yOffset,
                plane.position.z + randomZ
            );

            GameObject obj = Instantiate(prefab, spawnPosition, Quaternion.identity);
            spawnedObjects.Add(obj);
        }
    }

    IEnumerator RandomDestroyCoroutine()
    {
        while (spawnedObjects.Count > 0)
        {
            yield return new WaitForSeconds(destroyInterval);

            int randomIndex = Random.Range(0, spawnedObjects.Count);

            GameObject objToDestroy = spawnedObjects[randomIndex];
            spawnedObjects.RemoveAt(randomIndex);

            Destroy(objToDestroy);
        }
    }
}
