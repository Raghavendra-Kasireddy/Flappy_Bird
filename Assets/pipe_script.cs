using UnityEngine;

public class pipe_script : MonoBehaviour
{
    private float deadzone = -40f;
    public locigic_script logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<locigic_script>();
    }

    void Update()
    {
        if (!logic.bird_state) return;

        // Every pipe moves by the exact same shared speed this frame
        transform.position += Vector3.left * logic.current_pipe_speed * Time.deltaTime;

        if (transform.position.x < deadzone)
        {
            Destroy(gameObject);
        }
    }
}