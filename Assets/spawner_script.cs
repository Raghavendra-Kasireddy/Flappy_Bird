using UnityEngine;

public class spawner_script : MonoBehaviour
{
    public GameObject pipe;
    public float Target_distance = 10f;
public float offset = 10f;
public int tilt_start_score = 30;
public int tilt_full_score = 100;
public float min_tilt_chance = 0.05f;
public float max_tilt_chance = 0.50f;
public float max_tilt_angle = 12f;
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

        float tilt_z = 0f;
        if (logic != null && logic.player_score > tilt_start_score){
            float progress = Mathf.InverseLerp(tilt_start_score, tilt_full_score, logic.player_score);
            float tilt_chance = Mathf.Lerp(min_tilt_chance, max_tilt_chance, progress);
            if (Random.value < tilt_chance)
            {
                tilt_z = Random.Range(-max_tilt_angle, max_tilt_angle);
            }
        }

        GameObject spawned = Instantiate(
            pipe,
            new Vector3(transform.position.x,Random.Range(lowest_point, highest_point), 0f),
            Quaternion.Euler(0f, 0f, tilt_z)
        );
        last_pipe = spawned.transform;
        last_pipe = spawned.transform;
    }
}