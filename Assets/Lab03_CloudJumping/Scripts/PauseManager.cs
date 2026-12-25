
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab03
{
    public class PauseManager : MonoBehaviour
    {
        [Header("Pause UI")]
        [SerializeField] private GameObject _pausePanel;

        private bool _isPaused;

        private void Start()
        {
            _pausePanel.SetActive(false);
            _isPaused = false;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_isPaused)
                    ResumeGame();
                else
                    PauseGame();
            }
        }

        public void PauseGame()
        {
            if (_isPaused) return;

            _isPaused = true;
            _pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            if (!_isPaused) return;

            _isPaused = false;
            _pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        public void QuitGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
