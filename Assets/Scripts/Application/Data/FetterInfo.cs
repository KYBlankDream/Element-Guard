using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FetterInfo
{
    [DisplayName("î¿°íÃû×Ö")]
    public string fetterName;

    [DisplayName("î¿°íÁĞ±í")]
    public Dictionary<string, int> fetterDic = new Dictionary<string, int>();

    [HideInEditor]
    public bool isActivate;

    [DisplayName("ÃèÊö")]
    public string description;
}
