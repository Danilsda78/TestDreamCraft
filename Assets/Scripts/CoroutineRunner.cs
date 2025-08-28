using System.Collections;
using UnityEngine;

public static class CoroutineRunner
{
    private class Runner : MonoBehaviour { }

    private static Runner _runner;

    private static Runner GetRunner()
    {
        if (_runner == null)
        {
            GameObject go = new GameObject("[CoroutineRunner]");
            _runner = go.AddComponent<Runner>();
        }
        return _runner;
    }

    public static Coroutine StartCoroutine(IEnumerator routine)
    {
        return GetRunner().StartCoroutine(routine);
    }

    public static void StopCoroutine(Coroutine coroutine)
    {
        if (_runner != null)
            _runner.StopCoroutine(coroutine);
    }

    public static void StopAllCoroutines()
    {
        if (_runner != null)
            _runner.StopAllCoroutines();
    }
}