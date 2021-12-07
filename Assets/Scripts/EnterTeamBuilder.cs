using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterTeamBuilder : MonoBehaviour
{
    public void LoadTeamBuilder()
    {
        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }
}
