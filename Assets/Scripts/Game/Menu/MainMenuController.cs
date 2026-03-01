using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Menu
{
    public class MainMenuController : MonoBehaviour
    {
        public void OnStartClick()
        {
            SceneManager.LoadScene("GameScene");
        }

        public void OnExitClick()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            
            Application.Quit();
        }
    }
}