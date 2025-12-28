using UnityEngine;

public class ModdingInspector : MonoBehaviour
{
    public CharacterSettings animationPackList;

    private int selectedAnimationPackIndex;

    // Code to select an animation pack goes here

    public voicePacks GetSelectedAnimationPack()
    {
        return animationPackList.voicePacks[selectedAnimationPackIndex];
    }
}