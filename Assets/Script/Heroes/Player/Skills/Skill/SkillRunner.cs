using Skill;
using System;
using System.Collections;
using UnityEngine;

public class SkillRunner : MonoBehaviour, ISkillRunner
{
    public void WaitTime(float time, Action callback)
    {
        StartCoroutine(WaitTimeCoroutine(time, callback));
    }

    private IEnumerator WaitTimeCoroutine(float time, Action callback)
    {
        yield return new WaitForSeconds(time);
        callback();
        yield break;
    }
}
