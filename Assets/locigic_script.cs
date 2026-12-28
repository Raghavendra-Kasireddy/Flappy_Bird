using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class locigic_script : MonoBehaviour
{
    public int player_score;
    public Text score_text;
    public GameObject gameover_screen;
    public bool bird_state = true;

    [Header("Global Pipe Speed")]
    public float base_speed = 5f;
    public float max_speed = 15f;
    public float speed_increase_per_second = 0.05f;
    public float current_pipe_speed;

    [ContextMenu("increase THE score")]
    public void Start()
    {
        bird_state = true;
        current_pipe_speed = base_speed;
    }

    public void Update()
    {
        if (!bird_state)
        {
            current_pipe_speed = 0f;
            return;
        }

        // Smoothly increase speed for ALL pipes at once
        current_pipe_speed = Mathf.Min(
            current_pipe_speed + speed_increase_per_second * Time.deltaTime,
            max_speed
        );
        Debug.Log($"Speed: {current_pipe_speed:F2}");  
    }

    public void add_score()
    {
        player_score += 1;
        score_text.text = player_score.ToString();
    }

    public void restart_game()
    {
        bird_state = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void game_over()
    {
        bird_state = false;
        gameover_screen.SetActive(true);
    }
}