using System.Threading.Tasks;
using UnityEngine;


public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private Player _player;

    [Header("Prefabs")]
    [SerializeField] private LevelAsset _ground;
    [SerializeField] private EnemyArea _enemies, _boss;
    [SerializeField] private TriggerController _triggers;

    private Vector3 _currentLevelPosition = new Vector3(0.2f, -0.53f, -23f);
    private float _levelsOffset = 23;
    private LevelAsset _currentGround;
    private bool _firstObstacleSpawned;

    private void Start()
    {
        BuildAsset();
    }

    private void BuildAsset()
    {
        _currentGround = Instantiate(_ground, _currentLevelPosition, _ground.transform.rotation, transform);

        _currentGround.CheckpointReached += () =>
        {
            _currentGround.CheckpointReached -= BuildAsset;
            BuildAsset();
            Destroy(_currentGround.gameObject, 60);
        };

        int randomObstaclesAmount = Random.Range(2, 5);

        SpawnObstacles(randomObstaclesAmount, _currentGround.transform);

        _currentLevelPosition.z += _levelsOffset;
    }

    private void SpawnObstacles(int amount, Transform parent)
    {
        float obstacleOffset = 20 / amount;
        float currentZ = _currentLevelPosition.z;

        for (int i = 0; i < amount; i++)
        {
            SpawnRandomObstacle(parent, currentZ);

            currentZ += obstacleOffset;
        }
    }

    private void SpawnRandomObstacle(Transform parent, float currentZ)
    {
        if (!_firstObstacleSpawned)
        {
            TriggerController trigger = SpawnObstacle(_triggers, parent, currentZ);
            trigger.Initialize(_player.UnitsCount, TriggerController.Type.Positive);

            _firstObstacleSpawned = true;

            return;
        }

        int randomObstacle = Random.Range(0, 10);

        switch (randomObstacle)
        {
            case < 1:
                TriggerController trigger = SpawnObstacle(_triggers, parent, currentZ);
                trigger.Initialize(_player.UnitsCount, TriggerController.Type.Positive);
                break;
            case < 5:
                TriggerController trigger2 = SpawnObstacle(_triggers, parent, currentZ);
                trigger2.Initialize(_player.UnitsCount, TriggerController.Type.Negative);
                break;
            case < 9:
                EnemyArea enemy = SpawnObstacle(_enemies, parent, currentZ);
                enemy.Initialize((int)Random.Range(_player.UnitsCount * 0.2f, _player.UnitsCount * 0.51f));
                break;
            default:
                EnemyArea boss = SpawnObstacle(_boss, parent, currentZ);
                boss.Initialize((int)Random.Range(_player.UnitsCount * 0.5f, _player.UnitsCount * 1f));
                break;
        }
    }

    private T SpawnObstacle<T>(T obstacle, Transform parent, float currentZ) where T : MonoBehaviour
    { 
        Vector3 position = new Vector3(obstacle.transform.position.x, obstacle.transform.position.y, currentZ);

        return Instantiate(obstacle.gameObject, position, obstacle.transform.rotation, parent).GetComponent<T>();
    }
}
