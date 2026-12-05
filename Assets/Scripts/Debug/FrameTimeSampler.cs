using System.Collections.Generic;
using UnityEngine;

public class FrameTimeSampler : MonoBehaviour
{
    [SerializeField] private float windowSeconds = 10f;

    private readonly List<float> _ms = new(4096);
    private float _elapsed;

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        _ms.Add(dt * 1000f);
        _elapsed += dt;

        if (_elapsed < windowSeconds)
            return;

        _ms.Sort();

        float sum = 0f;

        foreach (float v in _ms)
            sum += v;

        float p99 = _ms[(int)((_ms.Count - 1) * 0.99f)];

        Debug.Log($"FT avg {sum / _ms.Count:F2} ms p99 {p99:F2} ms");

        _ms.Clear();
        _elapsed = 0f;
    }
}
