using UnityEngine;
using UnityEngine.EventSystems;
public class Birdscript : MonoBehaviour
{
    public Rigidbody2D myridgidbody;
    public float flapstrength;
    public locigic_script logic;
    public bool bird_state=true;

    void Start()
    {
        logic=GameObject.FindGameObjectWithTag("logic").GetComponent<locigic_script>();
    }
    void Update()
    {
        if (logic != null && (logic.is_paused || !logic.bird_state)) return;
    if (Time.timeScale == 0f) return;
    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (Input.GetMouseButtonDown(0) && bird_state)
        {
            myridgidbody.linearVelocity = Vector2.up*flapstrength;
        }
        if (transform.position.y<=-21 || transform.position.y >= 21)
        {
            bird_state=false;
            logic.game_over();
        }  
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        bird_state=false;
        logic.game_over();
    }
}
