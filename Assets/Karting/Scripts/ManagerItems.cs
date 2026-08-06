using UnityEngine;
using KartGame.KartSystems;

public class ManagerItems : MonoBehaviour
{
    [Header("Puntos de aparicion")]
    public Transform[] spawnPoints;

    [Header("Objetos que pueden aparecer")]
    public GameObject powerupPrefab;
    public GameObject obstaclePrefab;

    [Header("Deteccion y Reaparicion")]
    public float detectionRadius = 15f;
    public float respawnTime = 5f; // Tiempo de espera antes de generar otro orbe

    GameObject[] activeItems;
    float[] cooldownTimers; // Arreglo para llevar el tiempo de cada punto
    ArcadeKart playerKart;

    void Start()
    {
        activeItems = new GameObject[spawnPoints.Length];
        cooldownTimers = new float[spawnPoints.Length];
        playerKart = FindObjectOfType<ArcadeKart>();
    }

    void Update()
    {
        if (playerKart == null) return;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            // 1. Si el punto está en tiempo de recarga, restamos tiempo y saltamos
            if (cooldownTimers[i] > 0)
            {
                cooldownTimers[i] -= Time.deltaTime;
                continue; 
            }

            // 2. Si ya hay un objeto activo aquí, saltamos
            if (activeItems[i] != null) continue;

            // 3. Comprobamos la distancia
            float d = Vector3.Distance(
                playerKart.transform.position, spawnPoints[i].position);
        
            if (d <= detectionRadius)
                SpawnRandomItem(i);
        }
    }

    void SpawnRandomItem(int index)
    {
        GameObject chosen = Random.value < 0.5f
            ? powerupPrefab : obstaclePrefab;

        GameObject item = Instantiate(chosen,
            spawnPoints[index].position,
            spawnPoints[index].rotation);

        activeItems[index] = item;

        var powerup = item.GetComponent<ArcadeKartPowerup>();
        int captured = index;
        
        if (powerup != null)
            powerup.onPowerupActivated.AddListener(
                () => OnItemCollected(captured));
    }

    void OnItemCollected(int index)
    {
        if (activeItems[index] != null)
        {
            Destroy(activeItems[index]);
            activeItems[index] = null;
            
            // ¡La pieza clave! Reiniciamos el temporizador para este punto
            cooldownTimers[index] = respawnTime; 
        }
    }
}