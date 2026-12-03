using System.Collections;
using UnityEngine;

public class Pig : Monster
{
    bool sixtySix;//百分之66
    bool thirtyThree;//百分之33

    bool isRecover;//正在恢复

    AudioSource source;
    Coroutine recoverCoroutine;
    ParticleSystem healParticles;
    Material healParticleMat;

    private const float RecoverDuration = 2.0f;
    private const int HealTicks = 8;
    private const float TotalHealPercent = 0.15f; // 2 秒内累计回复 15% 最大生命值

    private void FixedUpdate()
    {
        if (isRecover)
        {
            if (source != null && !source.isPlaying)
            {
                MusicMgr.Instance().ChangeSoundClip(this.source, "吃", 3);
                this.source.Play();
            }
        }
    }

    public override void Move()
    {
        base.Move();
    }

    public override void ChangeHp(float hp, bool isPercentOrValue, bool isMaxOrCurrent, bool isTriggerAnimation, bool isHasSound = true, float defPenetration = 0, float shieldExtraDamage = 0)
    {
        base.ChangeHp(hp, isPercentOrValue, isMaxOrCurrent, isTriggerAnimation, isHasSound, defPenetration, shieldExtraDamage);

        if (CurrentHp <= 0)
            return;

        if (!sixtySix && CurrentHp <= MaxHp * 0.66f)
        {
            IsCanMove = false;
            sixtySix = true;
            animator.SetBool("Recover", true);
        }

        if (!sixtySix)
            return;

        if (!thirtyThree && CurrentHp <= MaxHp * 0.33f)
        {
            IsCanMove = false;
            thirtyThree = true;
            animator.SetBool("Recover", true);
        }
    }

    public void Recover()
    {
        if (CurrentHp <= 0)
            return;

        if (recoverCoroutine != null)
            StopCoroutine(recoverCoroutine);

        isRecover = true;
        EnsureHealParticles();
        if (healParticles != null)
            healParticles.Play();

        //播放吃的音效
        MusicMgr.Instance().PlaySound("吃", 3, (source) =>
        {
            this.source = source;
            MusicMgr.Instance().SetSoundNoPlayingRemove(false);
        });

        recoverCoroutine = StartCoroutine(YieldMove());
    }

    IEnumerator YieldMove()
    {
        float tickInterval = RecoverDuration / HealTicks;
        float healPerTick = TotalHealPercent / HealTicks;

        for (int i = 0; i < HealTicks; i++)
        {
            yield return new WaitForSeconds(tickInterval);

            if (this.CurrentHp <= 0 || !gameObject.activeInHierarchy)
                break;

            // 分段持续回血，血条与回血高亮反馈持续可见
            ChangeHp(healPerTick, true, true, false);
        }

        StopRecoverVisualAndAudio();

        //动画的恢复变成false
        if (animator != null)
            animator.SetBool("Recover", false);

        //可以移动
        if (this.CurrentHp > 0)
            IsCanMove = true;

        recoverCoroutine = null;
    }

    private void StopRecoverVisualAndAudio()
    {
        isRecover = false;

        if (healParticles != null)
            healParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        if (source != null)
        {
            MusicMgr.Instance().RemoveSound(source);
            source = null;
        }
        MusicMgr.Instance().SetSoundNoPlayingRemove(true);
    }

    /// <summary>
    /// 代码生成 MC 方块风格的上升绿色回血粒子（无需手动配置预制体）
    /// </summary>
    private void EnsureHealParticles()
    {
        if (healParticles != null)
            return;

        GameObject go = new GameObject("HealParticles");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 0.6f, 0f);

        healParticles = go.AddComponent<ParticleSystem>();
        healParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = healParticles.main;
        main.duration = RecoverDuration;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.65f, 1.0f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.18f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.25f, 1f, 0.42f, 1f),
            new Color(0.65f, 1f, 0.72f, 1f)
        );
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 32;

        var emission = healParticles.emission;
        emission.rateOverTime = 14f;

        var shape = healParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(0.75f, 0.35f, 0.75f);

        var velocity = healParticles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);

        var colorOverLifetime = healParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.3f, 1f, 0.45f), 0f),
                new GradientColorKey(new Color(0.75f, 1f, 0.8f), 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.2f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = grad;

        var psRenderer = go.GetComponent<ParticleSystemRenderer>();
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            healParticleMat = new Material(shader);
            psRenderer.sharedMaterial = healParticleMat;
        }
        psRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        psRenderer.receiveShadows = false;
    }

    public override void Death()
    {
        if (recoverCoroutine != null)
        {
            StopCoroutine(recoverCoroutine);
            recoverCoroutine = null;
        }
        StopRecoverVisualAndAudio();
        base.Death();
    }

    public override void OnDisable()
    {
        base.OnDisable();

        if (recoverCoroutine != null)
        {
            StopCoroutine(recoverCoroutine);
            recoverCoroutine = null;
        }

        sixtySix = false;
        thirtyThree = false;
        StopRecoverVisualAndAudio();
    }

    private void OnDestroy()
    {
        if (healParticleMat != null)
            Destroy(healParticleMat);
    }
}
