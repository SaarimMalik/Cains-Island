using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    Global g;

    SoundEffect running;

    private void Start()
    {
        g = Global.Instance;
    }

    public void PlayRunning()
    {
        running = g.sound_manager.PlaySFX(SFX.Footsteps, true, 1f, 1f);
    }

    public void StopRunning()
    {
        running.audioSource.Stop();
    }

    public void PlayJump()
    {
        g.sound_manager.PlaySFX(SFX.Jump, false, 1f, 1f);
    }

    public void PlayDash()
    {
        g.sound_manager.PlaySFX(SFX.Dash, false, 1f, 1f);
    }

    public void PlayShoot()
    {
        g.sound_manager.PlaySFX(SFX.GunShoot, false, 0.25f, 1f);
    }

    public void PlayGrappleShoot()
    {
        g.sound_manager.PlaySFX(SFX.GrappleShoot, false, 0.25f, 1f);
    }

    public void PlayPullStart()
    {
        g.sound_manager.PlaySFX(SFX.PullStart, false, 1f, 1f);
    }

    public void PlayHitStunned()
    {
        g.sound_manager.PlaySFX(SFX.Hitstun, false, 1f, 1f);
    }

    public void PlayHealthPickup()
    {
        g.sound_manager.PlaySFX(SFX.HealthPickup, false, 1f, 1f);
    }

    public void PlayPullLoop()
    {

    }

    public void PlayPullEnd()
    {
        g.sound_manager.PlaySFX(SFX.PullEnd, false, 1f, 1f);
    }

    public void PlayPush()
    {
        g.sound_manager.PlaySFX(SFX.Push, false, 1f, 1f);
    }

    public void Attack1()
    {
        g.sound_manager.PlaySFX(SFX.Attack1, false, 1f, 1f);
    }

    public void Attack2()
    {
        g.sound_manager.PlaySFX(SFX.Attck2, false, 0.1f, 1f);
    }

    public void Attack3()
    {
        g.sound_manager.PlaySFX(SFX.Attack3, false, 0.1f, 1f);
    }
}
