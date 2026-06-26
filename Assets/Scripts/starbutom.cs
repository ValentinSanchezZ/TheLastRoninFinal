using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastRonin.UI
{
    
public class starbutom : MonoBehaviour
{
    [SerializeField] private string sceneName;


    public void OnClick()
    {
        SceneManager.LoadScene(sceneName);
    }
}
}