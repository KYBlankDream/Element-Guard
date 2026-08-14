using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Timeline.Actions.MenuPriority;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// 根深蒂固
/// </summary>
public class EntangleAreaSkill : SkillBase
{
    EntangleBuff entangleBuff;
    List<Monster> monsterList = new List<Monster>();
    public EntangleAreaSkill(SkillInfo skillInfo) : base(skillInfo)
    {
    }

    void NewEntangleBuff(Character creater,Monster target)
    {
        //entangleBuff = new EntangleBuff(skillInfo.buffIdList);
        entangleBuff.SetCreateTarget(creater, target);
        entangleBuff.SetDuration(skillInfo.duration);
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "根深蒂固", (o) =>
        {
            MouseFollowSkillRange mfsr = o.transform.GetComponent<MouseFollowSkillRange>();
            if (mfsr == null)
                mfsr = o.transform.AddComponent<MouseFollowSkillRange>();

            mfsr.SetSize(skillInfo.radius);

            mfsr.SetSkill((isOn, pos) =>
            {
                if (isOn)
                {
                    Collider[] colls = Physics.OverlapSphere(pos, skillInfo.radius, 1 << LayerMask.NameToLayer("Monster"));
                    
                    foreach (Collider coll in colls)
                    {
                        Monster monster = coll.GetComponentInParent<Monster>();
                        if (monsterList.Contains(monster))
                            continue;
                        monsterList.Add(monster);

                        BuffHandler buffHandler = monster.GetComponent<BuffHandler>();

                        foreach (Buff item in buffHandler.buffList)
                        {
                            if (item is EntangleBuff)
                            {
                                buffHandler.AddBuff(item);
                                return;
                            }
                        }
                        NewEntangleBuff(null, monster);
                        buffHandler.AddBuff(entangleBuff);
                    }
                    PoolMgr.Instance().OnDisable(o);
                }
            });
        });
    }

}
