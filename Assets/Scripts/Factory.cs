using UnityEngine;

public class Factory : MonoBehaviour
{
    [System.Serializable]
    public struct Stage
    {
        [Min(0.05f)] public float interval;
        [Min(0.1f)] public float speed;
        [Range(0, 1)] public float bombRate;

        public Stage(float interval, float speed, float bombRate)
        {
            this.interval = interval;
            this.speed = speed;
            this.bombRate = bombRate;
        }
    }

    public GameObject applePrefab, bombPrefab;
    public Stage level1 = new Stage(1.4f, 3f, 0.30f);
    public Stage level2 = new Stage(1f, 4f, 0.50f);
    public Stage level3 = new Stage(0.7f, 6f, 0.50f);
    public float spawnHeight = 6f;
    public const float CellSize = 3f;
    public Director director;
    private float timer;

    void Update()
    {
        if (!director.IsPlaying) return;
        Stage stage = director.Level == 1 ? level1 : director.Level == 2 ? level2 : level3;
        timer += Time.deltaTime;
        if (timer < stage.interval) return;
        timer -= stage.interval;

        Vector3 position = new Vector3(Random.Range(-1, 2) * CellSize, spawnHeight,
                                       Random.Range(-1, 2) * CellSize);
        bool bomb = stage.bombRate >= 1f || Random.value < stage.bombRate;
        GameObject item = Instantiate(bomb ? bombPrefab : applePrefab, position, Quaternion.identity);
        item.GetComponent<FallingItem>().SetSpeed(stage.speed);
    }
}
