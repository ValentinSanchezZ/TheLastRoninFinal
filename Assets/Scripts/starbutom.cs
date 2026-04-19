using UnityEngine;
using UnityEngine.SceneManagement;

public class starbutom : MonoBehaviour
{
    [SerializeField] private string sceneName;


    public void OnClick()
    {
        SceneManager.LoadScene(sceneName);
    }
}
