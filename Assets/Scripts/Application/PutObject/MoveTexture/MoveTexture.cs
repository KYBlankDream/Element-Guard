using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTexture : MonoBehaviour
{

    protected float speed = 0.05f;

    public float interval = 0.128f;

    public float timer;

    public Renderer render;
    public Material[] materials;

    [HideInInspector]
    public bool isMoreMaterial = true;
    [HideInInspector]
    public bool isOne = false;

    public virtual void Start()
    {
        
        render = GetComponent<MeshRenderer>();

        if (render == null)
            render = GetComponent<SkinnedMeshRenderer>();

        SetRender(render);


    }
    void SetRender(Renderer render)
    {
        isMoreMaterial = render.materials.Length > 1 ? true : false;
        isOne = materials.Length > 1 ? false : true;

        if (!isMoreMaterial)
        {
            materials = new Material[] { render.material };
            return;
        }
        else
        {
            materials = new Material[render.materials.Length];

            for (int i = 0; i < render.materials.Length; i++)
            {
                materials[i] = render.materials[i];
            }
        }

        timer = 0;
    }


    public virtual void Update()
    {
        timer += Time.deltaTime;

        while (timer >= interval)
        {
            timer -= interval;
            if(isMoreMaterial)
                MoreMaterialMove();
            else
                OneMaterialMove();
        }
    }

    public virtual void MoreMaterialMove()
    {

    }
    public virtual void OneMaterialMove()
    {
        materials[0].mainTextureOffset += new Vector2(speed, -speed);
    }
       
}

