using UnityEngine;

namespace Slot3x3
{
    public enum Ease { Linear, InSine, OutSine, InCirc, OutBounce }

    /// <summary>Easing curves that map a normalized time t (0..1) to a normalized progress (0..1).</summary>
    public static class Easing
    {
        public static float Evaluate(Ease ease, float progress)
        {
            progress = Mathf.Clamp01(progress);
            switch (ease)
            {
                case Ease.InSine:
                    return 1f - Mathf.Cos(progress * Mathf.PI * 0.5f);
                case Ease.OutSine:
                    return Mathf.Sin(progress * Mathf.PI * 0.5f);
                case Ease.InCirc:
                    return 1f - Mathf.Sqrt(1f - progress * progress);
                case Ease.OutBounce:
                    return OutBounce(progress);
                default:
                    return progress;
            }
        }

        private static float OutBounce(float progress)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (progress < 1f / d1)
            {
                return n1 * progress * progress;
            }

            if (progress < 2f / d1)
            {
                progress -= 1.5f / d1;
                return n1 * progress * progress + 0.75f;
            }
            if (progress < 2.5f / d1)
            {
                progress -= 2.25f / d1;
                return n1 * progress * progress + 0.9375f;
            }
            progress -= 2.625f / d1;
            return n1 * progress * progress + 0.984375f;
        }
    }
}
