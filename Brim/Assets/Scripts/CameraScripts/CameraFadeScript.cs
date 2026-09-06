using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
public class CameraFadeScript : MonoBehaviour
{
    public float fadeTime;
    public Rigidbody2D charRigid;
    private Image fadeImage;
    public CharacterLoadScene load;
    void Awake()
    {

        fadeImage = GetComponent<Image>();
    }

    public void StartFade(Boolean fadeIn)
    {
        StartCoroutine(FadeCoroutine(fadeIn));
    }

    private IEnumerator FadeCoroutine(Boolean fadeIn)
    {
        
        float elapsed = 0f;
        if (fadeIn)
        {
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeTime;
                fadeImage.color = Color.Lerp(Color.clear, Color.black, t);
                yield return null;
            }

        }else if (!fadeIn)
        {
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeTime;
                fadeImage.color = Color.Lerp(Color.black, Color.clear, t);
                yield return null;
            }
            string uncollide = "UnCollide";
            load.StartCoroutine(uncollide);
        }

    }
}
