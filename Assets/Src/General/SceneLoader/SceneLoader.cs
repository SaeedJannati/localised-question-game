namespace GreenTomato.General
{
    public class SceneLoader
    {
        public void ReloadCurrentScene()
        {
            var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene.name);
        }
    }
}