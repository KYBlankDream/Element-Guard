using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public interface I_Effect
{
    
}

public interface I_Blast
{
    public float BlastRadius { get; set; }//±¬Õ¨·¶Î§
    public void Blast();
}



