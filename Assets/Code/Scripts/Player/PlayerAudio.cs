using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    Global g;

    SoundEffect running;

    void Start()
    {
        g = Global.Instance;
    }

    public void PlayDash()
    {
        g.sound_manager.PlaySFX(SFX.Dash, false, 1f, 1f);
    }

    public void PlayRunning()
    {
        running = g.sound_manager.PlaySFX(SFX.Footsteps, true, 1f, 1f);
    }

    public void StopRunning()
    {
        running.audioSource.Stop();
    }

    public void PlayAttack1()
    {
        g.sound_manager.PlaySFX(SFX.Attack1, false, 1f, 1f);
    }

    public void PlayerAttack2()
    {
        g.sound_manager.PlaySFX(SFX.Attck2, false, 1f, 1f);
    }

    public void PlayerAttack3()
    {
        g.sound_manager.PlaySFX(SFX.Attack3, false, 1f, 1f);
    }

    public void PlayShoot()
    {
        g.sound_manager.PlaySFX(SFX.GunShoot, false, 1f, 1f);
    }

    public void PlayGrappleShoot()
    {
        g.sound_manager.PlaySFX(SFX.GrappleShoot, false, 1f, 1f);
    }

    public void PlayPullStart()
    {
        g.sound_manager.PlaySFX(SFX.PullStart, false, 1f, 1f);
    }

    public void PlayerPullMiddle()
    {
        g.sound_manager.PlaySFX(SFX.PullLoop, true, 1f, 1f);
    }
    
    public void PlayerPullEnd()
    {
        g.sound_manager.PlaySFX(SFX.PullEnd, false, 1f, 1f);
    }

    public void PlayerPush()
    {
        g.sound_manager.PlaySFX(SFX.Push, false, 1f, 1f);
    }

    public void PlayHitStunned()
    {

    }

    public void PlayLedging()
    {

    }

    public void PlayImpact()
    {
        g.sound_manager.PlaySFX(SFX.ImpactDirt  , false, 1f, 1f);
    }
}
