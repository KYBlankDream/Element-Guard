using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class interlude : MonoBehaviour
{
    Color color = Color.white;
    RawImage rawImage;
    VideoPlayer videoPlayer;
    void Start()
    {


        this.transform.SetParent(UIMgr.Instance().other,false);

        rawImage = this.GetComponent<RawImage>();
        videoPlayer = this.GetComponent<VideoPlayer>();
        videoPlayer.Play();
    }

    public void Hide()
    {
        StartCoroutine(YieldHide());
    }

    IEnumerator YieldHide()
    {
        while (rawImage.color.a > 0)
        {
            yield return null;

            color.a -= 0.01f;
            rawImage.color = color;
        }
        Destroy(this.gameObject);
    }
}
