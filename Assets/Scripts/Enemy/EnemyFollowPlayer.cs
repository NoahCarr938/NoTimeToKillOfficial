using UnityEngine;

public class EnemyFollowPlayer : MonoBehaviour
{

    [SerializeField] private float enemySpeed = 4.0f;

    // Reference to the player -- also serializing field in case we make the enemies chase other targets
    [SerializeField] private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        // Use Speed multiplied by Time.deltaTime to make movement framerate independent
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, enemySpeed * Time.deltaTime);
    }
}
