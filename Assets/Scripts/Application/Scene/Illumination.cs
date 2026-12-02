using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Illumination : MonoBehaviour
{
    Light sceneLight;
    Transform sun;
    Transform moon;

    float morningLight = 0.4f;//日出初始亮度

    int maxIntensity = 2;
    readonly List<LocalEmissiveLight> localLights = new List<LocalEmissiveLight>();

    public bool isStartScene;//是否是开始场景

    int nowHour;

    void Start()
    {
        sceneLight = GetComponentInChildren<Light>();
        localLights.Clear();
        localLights.AddRange(FindObjectsOfType<LocalEmissiveLight>(true));

        sun = this.transform.Find("Sun");
        moon = this.transform.Find("Moon");

        switch (GameMgr.Instance().dayOrNight)
        {
            case E_GameDayAndNight.Day:

                SetSunMoonShowHide(true, false);
                this.transform.rotation = Quaternion.AngleAxis(90, Vector3.forward);
                sceneLight.intensity = maxIntensity;
                UpdateLocalLights(maxIntensity);

                break;
            case E_GameDayAndNight.DayAndNightCycle:
                sceneLight.intensity = morningLight;
                UpdateLocalLights(morningLight);
                break;
            case E_GameDayAndNight.Night:

                UpdateLocalLights(sceneLight.intensity);
                SetSunMoonShowHide(false, true);
                this.transform.rotation = Quaternion.AngleAxis(-90, Vector3.forward);
                sceneLight.intensity = 0f;
                UpdateLocalLights(0f);

                break;
        }

        if (isStartScene)
        {
            SetRotationByNowHour();
            return;
        }


        if (GameMgr.Instance().dayOrNight == E_GameDayAndNight.DayAndNightCycle)
        {
            StartCoroutine(DelayRotate());
        }
    }

    public void SetDay()
    {
        nowHour = 0;
        sceneLight.intensity = 1;
        UpdateLocalLights(1f);
        this.transform.rotation = Quaternion.AngleAxis(130, Vector3.forward);
    }
    public void SetRotationByNowHour()
    {
        if (nowHour == DateTime.Now.Hour)
            return;

        nowHour = DateTime.Now.Hour;
        float angle = nowHour * 15 - 105;
        this.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        if (nowHour > 18 || nowHour <= 6)
            sceneLight.intensity = 0;
        else if (nowHour >= 15 && nowHour <= 18)
            sceneLight.intensity = 0.4f;
        else
            sceneLight.intensity = 1;

        UpdateLocalLights(sceneLight.intensity);
    }
    public void SetNight()
    {
        nowHour = 24;
        sceneLight.intensity = 0;
        UpdateLocalLights(0f);
        this.transform.rotation = Quaternion.AngleAxis(255, Vector3.forward);
    }

    IEnumerator DelayRotate()
    {
        GamePanel panel = null;
        float nowGameTime = LevelMgr.Instance().GameTime;
        int timeStep = 5;
        while (true)
        {
            yield return new WaitForSeconds(0.25f);

            LevelMgr.Instance().ChangeGameTime(timeStep);


            nowGameTime += timeStep;
            nowGameTime %= 24000f;

            float dayProgress;
            float targetAngle =0;
            if(panel == null)
                panel = UIMgr.Instance().GetPanel<GamePanel>("GamePanel");
            //如果是在日出，早上阶段
            if (nowGameTime >= 22200 || nowGameTime < 6000)
            {
                dayProgress = (nowGameTime >= 22200 ? nowGameTime - 22200 : nowGameTime + 24000 - 22200) / (6000 + 24000 - 22200);
                targetAngle = Mathf.Lerp(0, 90, dayProgress);
                
                sceneLight.intensity = Mathf.Lerp(morningLight, maxIntensity, dayProgress);
                UpdateLocalLights(sceneLight.intensity);

                SetSunMoonShowHide(true, false);
                


                if (panel != null)
                {
                    if (nowGameTime < 6000 && nowGameTime % 500 == 0)
                        panel.SetClockSprite();
                    else if (nowGameTime >= 6000 && nowGameTime % 225 == 0)
                        panel.SetClockSprite();
                }

            }
            //下午，日落阶段
            else if (nowGameTime >= 6000 && nowGameTime < 13800)
            {
                dayProgress = (nowGameTime - 6000) / (13800 - 6000);
                targetAngle = Mathf.Lerp(90, 180, dayProgress);

                sceneLight.intensity = Mathf.Lerp(maxIntensity, morningLight, dayProgress);
                UpdateLocalLights(sceneLight.intensity);
                SetSunMoonShowHide(true, true);


                if (nowGameTime < 12000 && nowGameTime % 500 == 0)
                    panel.SetClockSprite();
                else if (nowGameTime >= 12000 && nowGameTime % 225 == 0)
                    panel.SetClockSprite();
            }
            //夜晚阶段
            else if (nowGameTime >= 13800 && nowGameTime < 22200)
            {
                dayProgress = (nowGameTime - 13800) / (22200 - 13800);
                targetAngle = Mathf.Lerp(180, 360, dayProgress);

                if (nowGameTime < 18000)
                {
                    sceneLight.intensity = Mathf.Lerp(0.4f, 0, ((nowGameTime - 12800) / (18000 - 12800)) * 2);
                }
                else
                {
                    sceneLight.intensity = Mathf.Lerp(0, 0.4f, ((nowGameTime - 18000) / (22200 - 18000)) /2);
                }

                UpdateLocalLights(sceneLight.intensity);
                SetSunMoonShowHide(false, true);


                
                if ( nowGameTime % 350 == 0)
                    panel.SetClockSprite();
            }
            this.transform.rotation = Quaternion.AngleAxis(targetAngle, Vector3.forward);
        }
    }

    void UpdateLocalLights(float ambientIntensity)
    {
        for (int i = localLights.Count - 1; i >= 0; i--)
        {
            if (localLights[i] == null)
            {
                localLights.RemoveAt(i);
                continue;
            }

            localLights[i].SetAmbientIntensity(ambientIntensity);
        }
    }
    void SetSunMoonShowHide(bool sunIsActive,bool moonIsActive)
    {
        if(sunIsActive != sun.gameObject.activeSelf)
            sun.gameObject.SetActive(sunIsActive);
        if (moonIsActive != moon.gameObject.activeSelf)
            moon.gameObject.SetActive(moonIsActive);
    }

}


