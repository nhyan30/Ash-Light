using System.Collections;
using UnityEngine;

public class UnstablePlatform : Trap
{
    public float triggerDelay;
    public float selfDestroyDelay;

    private Animator _animator;
    private int _originalLayer;
    private bool _isTriggered;

    private void Start()
    {
        _animator = gameObject.GetComponent<Animator>();
        _originalLayer = gameObject.layer;
        _isTriggered = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject != GlobalController.Instance.player)
            return;

        trigger();
    }

    public override void trigger()
    {
        if (_isTriggered) return;
        _isTriggered = true;
        StartCoroutine(selfDestroyCoroutine());
    }

    private IEnumerator selfDestroyCoroutine()
    {
        yield return new WaitForSeconds(triggerDelay);
        _animator.SetTrigger("trigger");
        gameObject.layer = LayerMask.NameToLayer("Decoration");
        yield return new WaitForSeconds(selfDestroyDelay);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Called by RespawnManager to restore this platform
    /// so the player can try again.
    /// </summary>
    public void ResetPlatform()
    {
        // 1. Stop any running coroutines
        StopAllCoroutines();

        // 2. Reset state
        _isTriggered = false;
        gameObject.layer = _originalLayer;

        // 3. Re-enable the object FIRST — animator can't reset while inactive
        gameObject.SetActive(true);

        // 4. Clear the trigger so the animator doesn't immediately
        //    re-transition into the collapse animation
        _animator.ResetTrigger("trigger");

        // 5. Force the animator back to its default (intact) state
        _animator.Rebind();
        _animator.Update(0f);
    }
}