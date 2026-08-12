using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E_Buff 
{
    
}


public enum E_BuffType
{
    伤害型,
    功能型
}

public enum E_BuffAddUpdate
{
    直接添加时间,//直接添加时间
    覆盖时间,//覆盖时间
    添加层级并且重置时间//添加层级，并且重置时间
}

public enum E_BuffRemoveUpdate
{
    直接全部清除,//直接全部清除
    一层一层减少//一层一层减少
}

