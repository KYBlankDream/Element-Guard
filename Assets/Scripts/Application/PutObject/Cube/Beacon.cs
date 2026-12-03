using UnityEngine;

public class Beacon : MonoBehaviour
{
    private void Start()
    {
        // Beacon.cs 挂在光柱子物体上，需要定位到父物体“信标”本体，才能同时点亮底座核心与光柱
        Transform beaconRoot = (transform.parent != null && transform.parent.name.Contains("信标"))
            ? transform.parent
            : transform;

        LocalEmissiveLight emissive = beaconRoot.GetComponent<LocalEmissiveLight>();
        if (emissive == null)
            emissive = beaconRoot.gameObject.AddComponent<LocalEmissiveLight>();

        emissive.lightColor = new Color(0.88f, 0.96f, 1f);
        emissive.dayIntensity = 0.6f;
        emissive.nightIntensity = 2.6f;
        emissive.lightRange = 8f;
        emissive.lightOffset = new Vector3(0f, 0.65f, 0f);
        emissive.flicker = true;
        emissive.flickerAmount = 0.06f;
        emissive.flickerSpeed = 2.2f;
        emissive.RefreshSettings();

        // 统一使用原贴图作为 _EmissionMap：内核亮、光柱带原纹理发亮、玻璃边框微透亮（透明处仍完全通透），只跳过黑曜石底座
        Renderer[] renderers = beaconRoot.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null)
                continue;

            Material[] mats = renderers[i].materials;
            for (int m = 0; m < mats.Length; m++)
            {
                if (mats[m] == null || !mats[m].HasProperty("_EmissionColor"))
                    continue;

                string matName = mats[m].name;
                if (matName.Contains("黑曜石") || matName.Contains("底座"))
                    continue;

                mats[m].EnableKeyword("_EMISSION");
                if (mats[m].HasProperty("_MainTex") && mats[m].HasProperty("_EmissionMap"))
                    mats[m].SetTexture("_EmissionMap", mats[m].GetTexture("_MainTex"));

                if (matName.Contains("玻璃"))
                    mats[m].SetColor("_EmissionColor", new Color(0.35f, 0.45f, 0.52f));
                else if (matName.Contains("光柱"))
                    mats[m].SetColor("_EmissionColor", new Color(0.85f, 0.95f, 1.0f));
                else
                    mats[m].SetColor("_EmissionColor", new Color(0.9f, 0.95f, 1.0f));
            }
        }
    }

    private void Update()
    {
        this.transform.rotation = Quaternion.AngleAxis(0.75f, Vector3.up) * this.transform.rotation;
    }
}
