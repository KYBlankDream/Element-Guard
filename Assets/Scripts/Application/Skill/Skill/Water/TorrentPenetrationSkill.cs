using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/// <summary>
/// 激流贯穿
/// </summary>
public class TorrentPenetrationSkill : SkillBase
{
    float slowDownPenetration;
    float duration;

    ShootObj shootObj;
    Quaternion rotation;
    public TorrentPenetrationSkill(SkillInfo skillInfo, float slowDownPenetration, float duration) : base(skillInfo)
    {
        this.slowDownPenetration = slowDownPenetration;
        this.duration = duration;
    }

    protected override void HitContent(Character createrList, List<Monster> targetList)
    {
        throw new System.NotImplementedException();
    }

    protected override void SkillContent()
    {
        SkillRelease(Vector3.zero);
    }


    public override void Self(Character thisChar)
    {
        base.Self(thisChar);

        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "指向箭头", (o) =>
        {
            MouseRotateDirection mrd = o.transform.GetComponent<MouseRotateDirection>();
            if (mrd == null)
                mrd = o.transform.AddComponent<MouseRotateDirection>();

            mrd.InitInfo(thisChar.transform.position);
            mrd.SetSkill((isOn,rotation) =>
            {
                if (isOn)
                {
                    this.rotation = rotation;
                    AtkWall atkWall = (thisChar as AtkWall);
                    atkWall.Shoot((obj) =>
                    {
                        shootObj = obj.GetComponent<ShootObj>();
                        shootObj.hitAction = HitAction;
                    });
                }
            });
        });

    }

    void HitAction()
    {
        PoolMgr.Instance().OnEnter(Consts.Res_Skill + "水流减速区域", (o) =>
        {
            WaterSlowDownArea wsda = o.GetComponent<WaterSlowDownArea>();

            if (wsda == null)
                wsda = o.AddComponent<WaterSlowDownArea>();
            wsda.InitInfo(shootObj.transform.position, rotation,3, slowDownPenetration, duration,2);

            shootObj.hitAction -= HitAction;
        });
    }
}
