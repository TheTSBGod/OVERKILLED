using UnityEngine;

public class MenuButtons : MonoBehaviour
{
    public LoadScenes ls;
    public void LoadGame()
    {
        ls.StartCoroutine("LoadPlayer");
    }
    public void ChangeMenu()
    {

    }

    public void ChangeVibrationSetting()
    {

    }
}
