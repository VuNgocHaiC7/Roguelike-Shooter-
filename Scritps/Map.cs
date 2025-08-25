using UnityEngine;

public class Map : MonoBehaviour
{
    public Transform playerSpawnPoint;
    [SerializeField]private Transform[] _aiSpawnPoints;

    public Transform RandomAISpawnPoint
    {
        get
        {
            if(_aiSpawnPoints == null || _aiSpawnPoints.Length <= 0)
                return null;

            int randomIdx = Random.Range(0, _aiSpawnPoints.Length);
            return _aiSpawnPoints[randomIdx];
        }
    }
}
