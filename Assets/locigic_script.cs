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
        Time.timeScale = 1f;
        is_paused = false;
        is_resuming = false;
        if (pause_panel != null) pause_panel.SetActive(false);
        if (countdown_text != null) countdown_text.gameObject.SetActive(false);
        if (pause_button != null) pause_button.SetActive(true);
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
    StopAllCoroutines();
    Time.timeScale = 1f;
    is_paused = false;
    is_resuming = false;
    bird_state = true;
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
    public void pause_game()
{
    if (!bird_state || is_paused || is_resuming) return;
    is_paused = true;
    Time.timeScale = 0f;
    if (pause_panel != null) pause_panel.SetActive(true);
    if (pause_button != null) pause_button.SetActive(false);
}

public void resume_with_countdown()
{
    if (!is_paused || is_resuming) return;
    if (pause_panel != null) pause_panel.SetActive(false);
    StartCoroutine(ResumeCountdownRoutine());
}

private System.Collections.IEnumerator ResumeCountdownRoutine()
{
    is_resuming = true;
    if (countdown_text != null) countdown_text.gameObject.SetActive(true);

    float remaining = resume_delay;
    while (remaining > 0f)
    {
        if (countdown_text != null)
        {
            countdown_text.text = Mathf.CeilToInt(remaining).ToString();
        }
        yield return new WaitForSecondsRealtime(1f);
        remaining -= 1f;
    }

    if (countdown_text != null) countdown_text.gameObject.SetActive(false);
    Time.timeScale = 1f;
    is_paused = false;
    is_resuming = false;
    if (pause_button != null) pause_button.SetActive(true);
}
[Header("Pause & Countdown")]
public GameObject pause_panel;
public GameObject pause_button;
public Text countdown_text;
public float resume_delay = 3f;
public bool is_paused = false;
private bool is_resuming = false;
    public void game_over()
    {
        bird_state = false;
        gameover_screen.SetActive(true);
    }
}