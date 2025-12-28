using UnityEngine;

public class AnimationPlayer : MonoBehaviour
{
    public ModdingInspector moddingInspector;

    private voicePacks selectedAnimationPack;

    private void Start()
    {
        selectedAnimationPack = moddingInspector.GetSelectedAnimationPack();
    }

    public void PlayAnimation()
    {
        //GetComponent<Animation>().Play(selectedAnimationPack.animationClip.name);
        GetComponent<AudioSource>().PlayOneShot(selectedAnimationPack.voiceClip);
    }
}