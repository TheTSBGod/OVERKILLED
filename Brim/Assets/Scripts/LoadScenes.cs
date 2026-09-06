using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadScenes : MonoBehaviour
{
    public CameraFadeScript fade;
    public GameObject cam;
    public GameObject camf;
    private Scene loadedScene;
    public GameObject plr;
    public bool collided = false;
    private void Awake()
    {
        loadedScene = SceneManager.GetActiveScene();
    }
    public IEnumerator LoadPlayer()
    {
        yield return new WaitForSeconds(0.75f);
        plr.SetActive(true);
        camf.SetActive(false);
        cam.SetActive(true);
        SceneManager.LoadScene("Area1-1", LoadSceneMode.Additive);
    }
    //do unloadScene first
    public IEnumerator UnloadScene(string collisionName)
    {
        fade.StartFade(true);
        yield return new WaitForSeconds(0.75f);
        SceneManager.UnloadSceneAsync(loadedScene);
        string loadScene = "LoadScene";
        loadedScene = SceneManager.GetSceneByName(collisionName);
        StartCoroutine(loadScene, collisionName);
    }
    public IEnumerator LoadScene(string collisionName)
    {
        yield return new WaitForSeconds(0.75f);
        SceneManager.LoadScene(collisionName, LoadSceneMode.Additive);
        loadedScene = SceneManager.GetSceneByName(collisionName);
        fade.StartFade(false);
    }
}
