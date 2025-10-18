using System.Collections;
using UnityEngine;

namespace PantheonOfPharloom
{
    public class Fireworks : MonoBehaviour
    {
        public float Size = 1f;
        public Color Color = Color.white;
        ParticleSystem ps;

        public static GameObject CreateFirework(Vector3 position, float size, Color color, Transform parent = null)
        {
            var go = new GameObject("CodeFirework");
            if (parent != null) go.transform.SetParent(parent, worldPositionStays: true);
            go.transform.position = position;

            var fw = go.AddComponent<Fireworks>();
            fw.Size = Mathf.Max(0.01f, size);
            fw.Color = color;
            return go;
        }

        void Awake()
        {
            ps = gameObject.AddComponent<ParticleSystem>();
            var renderer = gameObject.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.World;
            renderer.sortMode = ParticleSystemSortMode.OldestInFront;

            var main = ps.main;
            main.loop = false;
            main.duration = 1.2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f * Size, 8f * Size);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f * Size, 0.18f * Size);
            main.startColor = Color;
            main.gravityModifier = 0.0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1000;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
            new ParticleSystem.Burst(0f, (short)(60 * Size), (short)(120 * Size), 1, 0f)
        });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f * Size;

            var colorOverLifetime = ps.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color, 0f), new GradientColorKey(Color, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(g);

            var trails = ps.trails;
            trails.enabled = true;
            trails.mode = ParticleSystemTrailMode.Ribbon;
            trails.ratio = 1f;
            trails.lifetime = 0.35f * Size;

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.Local;
            vel.x = new ParticleSystem.MinMaxCurve(-2f * Size, 2f * Size);
            vel.y = new ParticleSystem.MinMaxCurve(-2f * Size, 2f * Size);
            vel.z = new ParticleSystem.MinMaxCurve(-2f * Size, 2f * Size);

            try
            {
                var defaultMat = new Material(Shader.Find("Sprites/Default"));
                defaultMat.SetFloat("_Mode", 0f);
                defaultMat.SetColor("_TintColor", Color);
                renderer.material = defaultMat;
            }
            catch { }
        }

        IEnumerator Start()
        {
            yield return null;

            if (ps == null) yield break;

            var main = ps.main;
            main.startColor = Color;

            ps.Play();

            while (ps != null && ps.IsAlive(true))
                yield return null;

            Destroy(gameObject);
        }

        public static Color ParseColor(string htmlColor, Color fallback)
        {
            if (string.IsNullOrEmpty(htmlColor)) return fallback;
            Color parsed;
            if (ColorUtility.TryParseHtmlString(htmlColor, out parsed)) return parsed;
            return fallback;
        }
    }
}