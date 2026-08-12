using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinSetting : MonoBehaviour
{
    

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            Screen.fullScreen = true;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;//È«ÆÁ;
            Screen.fullScreenMode = FullScreenMode.Windowed;//´°¿Ú;
            Screen.SetResolution(1920, 1080, false);
        }
    }
}
