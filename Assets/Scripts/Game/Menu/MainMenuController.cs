using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Game.Menu
{
    public class MainMenuController : MonoBehaviour
    {
        public void OnHostClick()
        {
            NetworkManager.singleton.StartHost();
        }

        public void OnClientClick()
        {
            string ip = "localhost";
            NetworkManager.singleton.networkAddress = ip;
            NetworkManager.singleton.StartClient();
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