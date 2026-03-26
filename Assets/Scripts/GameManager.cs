using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Color[] diffColors;
    private Queue<int> availableIndices = new Queue<int>();
    private Queue<int> availableIndicesCopy = new Queue<int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        for (int i = 0; i < spawnPoints.Length; i++)
            availableIndices.Enqueue(i);
        for (int i = 0; i < diffColors.Length; i++)
            availableIndicesCopy.Enqueue(i);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            // «аполн€ем очередь доступными индексами
            //for (int i = 0; i < spawnPoints.Length; i++)
            //    availableIndices.Enqueue(i);
        }
    }

    /// <summary>
    /// ¬ызываетс€ сервером дл€ получени€ следующей свободной позиции спавна
    /// </summary>
    public Vector3 GetNextSpawnPosition()
    {
        //if (!IsServer) 
        //{
        //    Debug.Log("Ќе сервер");
        //    return Vector3.zero;
        //} 

        if (availableIndices.Count == 0)
        {
            Debug.LogWarning("No free spawn points, using random.");
            return spawnPoints[Random.Range(0, spawnPoints.Length)].position;
        }
        Debug.Log("все работает");
        int index = availableIndices.Dequeue();
        return spawnPoints[index].position;
    }
    public Color changeColor() 
    {
        if (availableIndicesCopy.Count == 0)
        {
            Debug.LogWarning("No free spawn points, using random.");
            return diffColors[Random.Range(0, diffColors.Length)];
        }
        Debug.Log("все работает");
        int index = availableIndicesCopy.Dequeue();
        return diffColors[index];
    }

    /// <summary>
    /// ¬озвращает точку спавна в пул (вызывать при уничтожении игрока)
    /// </summary>
    public void ReleaseSpawnPoint(int index)
    {
        if (!IsServer) return;
        availableIndices.Enqueue(index);
    }
}