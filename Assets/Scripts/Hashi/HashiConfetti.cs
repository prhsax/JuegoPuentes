using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Puentes.Hashi
{
    public class HashiConfetti : MonoBehaviour
    {
        private class Piece
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Position;
            public Vector2 Velocity;
            public float AngularVel;
            public float SwayPhase;
            public float SwayAmp;
            public float Age;
            public float Lifetime;
            public Color BaseColor;
        }

        private static readonly Color[] Palette =
        {
            new Color(0.24f, 0.82f, 0.68f, 1f), // Esmeralda
            new Color(0.98f, 0.76f, 0.24f, 1f), // Ámbar
            new Color(0.36f, 0.74f, 0.96f, 1f), // Cian
            new Color(0.95f, 0.45f, 0.45f, 1f), // Coral
            new Color(0.68f, 0.50f, 0.96f, 1f), // Violeta
            new Color(0.96f, 0.95f, 0.90f, 1f), // Marfil
        };

        private RectTransform _container;
        private readonly List<Piece> _pieces = new List<Piece>();

        public void Initialize(RectTransform parent)
        {
            var go = new GameObject("ConfettiLayer", typeof(RectTransform));
            _container = go.GetComponent<RectTransform>();
            _container.SetParent(parent, false);
            _container.anchorMin = Vector2.zero;
            _container.anchorMax = Vector2.one;
            _container.offsetMin = Vector2.zero;
            _container.offsetMax = Vector2.zero;
            _container.SetAsLastSibling();
        }

        public void Burst(int count = 56)
        {
            if (_container == null) return;
            Clear();

            var rect = _container.rect;
            float w = rect.width > 10f ? rect.width : 1280f;
            float h = rect.height > 10f ? rect.height : 720f;

            for (int i = 0; i < count; i++)
            {
                bool isDot = (i % 4) == 0;
                var go = new GameObject($"Confetti_{i}", typeof(RectTransform), typeof(Image));
                var rt = go.GetComponent<RectTransform>();
                rt.SetParent(_container, false);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);

                float pw = isDot ? Random.Range(6f, 9f) : Random.Range(7f, 12f);
                float ph = isDot ? pw : Random.Range(4f, 7f);
                rt.sizeDelta = new Vector2(pw, ph);

                var img = go.GetComponent<Image>();
                img.sprite = isDot ? HashiSprites.Circle : HashiSprites.RoundedRect;
                img.raycastTarget = false;

                var color = Palette[Random.Range(0, Palette.Length)];
                img.color = color;

                // Spawn softly across the top-middle band with gentle outward fan.
                Vector2 startPos = new Vector2(
                    Random.Range(-w * 0.28f, w * 0.28f),
                    Random.Range(h * 0.10f, h * 0.36f));

                float angle = Random.Range(35f, 145f) * Mathf.Deg2Rad;
                float speed = Random.Range(150f, 380f);
                Vector2 vel = new Vector2(Mathf.Cos(angle) * speed * 1.15f, Mathf.Sin(angle) * speed * 0.85f);

                rt.anchoredPosition = startPos;
                rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                _pieces.Add(new Piece
                {
                    Rect = rt,
                    Image = img,
                    Position = startPos,
                    Velocity = vel,
                    AngularVel = Random.Range(-220f, 220f),
                    SwayPhase = Random.Range(0f, Mathf.PI * 2f),
                    SwayAmp = Random.Range(18f, 44f),
                    Age = 0f,
                    Lifetime = Random.Range(2.2f, 3.4f),
                    BaseColor = color
                });
            }
        }

        public void Clear()
        {
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (_pieces[i].Rect != null)
                    Destroy(_pieces[i].Rect.gameObject);
            }
            _pieces.Clear();
        }

        private void Update()
        {
            if (_pieces.Count == 0) return;

            float dt = Time.unscaledDeltaTime;
            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                var p = _pieces[i];
                p.Age += dt;
                if (p.Age >= p.Lifetime)
                {
                    if (p.Rect != null) Destroy(p.Rect.gameObject);
                    _pieces.RemoveAt(i);
                    continue;
                }

                // Air drag + gentle gravity.
                p.Velocity.y -= 420f * dt;
                p.Velocity.x *= Mathf.Exp(-1.2f * dt);
                p.Position += p.Velocity * dt;

                float sway = Mathf.Sin(p.Age * 5.5f + p.SwayPhase) * p.SwayAmp * dt;
                p.Position.x += sway;

                p.Rect.anchoredPosition = p.Position;
                p.Rect.Rotate(0f, 0f, p.AngularVel * dt);

                float fadeStart = p.Lifetime * 0.62f;
                float alpha = p.Age < fadeStart ? 1f : 1f - Mathf.Clamp01((p.Age - fadeStart) / (p.Lifetime - fadeStart));
                var c = p.BaseColor;
                c.a = alpha * 0.92f;
                p.Image.color = c;
            }
        }
    }
}
