using UnityEngine;
using Ink.Runtime;

public class InkExternalFunctions
{
    private Animator emoteAnimator;

    public void Bind(Story story, Animator animator)
    {
        emoteAnimator = animator;
        story.BindExternalFunction<string>("playEmote", PlayEmote);
    }

    public void Unbind(Story story)
    {
        story.UnbindExternalFunction("playEmote");
    }

    private void PlayEmote(string emoteName)
    {
        if (emoteAnimator != null)
        {
            emoteAnimator.Play(emoteName);
        }
        else
        {
            Debug.LogWarning("Emote animator tidak ditemukan.");
        }
    }
}