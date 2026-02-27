using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    #region Variables
    [SerializeField]
    private GameObject pipePrefab;
    
    [SerializeField]
    private float spawnTimer = 1.5f;
    
    private float timer = 0f;
    
    [SerializeField]
    private float heightMax = 2f;
    [SerializeField]
    private float heightMin = -2f;
    #endregion

    private void Update()
    {
        if (timer > spawnTimer)
        {
            GameObject newPipe = Instantiate(pipePrefab);

            float heightRandom = Random.Range(heightMin, heightMax);

            newPipe.transform.position = new Vector2(transform.position.x, heightRandom);

            timer = 0;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }
}
