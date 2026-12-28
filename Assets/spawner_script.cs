using UnityEngine;

public class spawner_script : MonoBehaviour
{
    public GameObject pipe;
    public float Target_distance = 10f;
    public float offset = 10f;
    public locigic_script logic;

    private Transform last_pipe;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<locigic_script>();
        spwan_pipes();
    }

    void Update()
    {
        if (!logic.bird_state) return;

        if (last_pipe == null)
        {
            spwan_pipes();
            return;
        }

        // Spawn when the previous pipe has moved exactly Target_distance away
        if (transform.position.x - last_pipe.position.x >= Target_distance)
        {
            spwan_pipes();
        }
    }

    void spwan_pipes()
    {
        float highest_point = transform.position.y + offset;
        float lowest_point = transform.position.y - offset + 3f;
        GameObject spawned = Instantiate(
            pipe,
            new Vector3(transform.position.x, Random.Range(lowest_point, highest_point), 0f),
            transform.rotation
        );
        last_pipe = spawned.transform;
    }
}