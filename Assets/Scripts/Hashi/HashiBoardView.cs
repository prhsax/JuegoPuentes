using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Puentes.Hashi
{
    public struct HashiTheme
    {
        public Color Background;
        public Color BoardCard;
        public Color GridDot;
        public Color HeaderBg;
        public Color TextPrimary;
        public Color TextMuted;
        public Color IslandFill;
        public Color IslandCompleteFill;
        public Color IslandOverFill;
        public Color IslandBorder;
        public Color IslandCompleteBorder;
        public Color IslandOverBorder;
        public Color IslandText;
        public Color IslandCompleteText;
        public Color IslandOverText;
        public Color BridgeColor;
        public Color BridgeProvisional;
        public Color BlockedColor;
        public Color BridgeHover;
        public Color HintColor;
        public Color ErrorColor;
        public Color ButtonBg;
        public Color ButtonActiveBg;
        public Color ButtonText;
        public Color Accent;
        public Color Shadow;

        public static HashiTheme DarkOcean => new HashiTheme
        {
            Background = new Color(0.06f, 0.11f, 0.16f, 1f),
            BoardCard = new Color(0.09f, 0.16f, 0.23f, 1f),
            GridDot = new Color(0.20f, 0.31f, 0.41f, 0.45f),
            HeaderBg = new Color(0.05f, 0.09f, 0.14f, 0.96f),
            TextPrimary = new Color(0.93f, 0.96f, 0.99f, 1f),
            TextMuted = new Color(0.58f, 0.70f, 0.80f, 1f),
            IslandFill = new Color(0.96f, 0.95f, 0.91f, 1f),
            IslandCompleteFill = new Color(0.14f, 0.56f, 0.48f, 1f),
            IslandOverFill = new Color(0.76f, 0.28f, 0.28f, 1f),
            IslandBorder = new Color(0.38f, 0.52f, 0.64f, 1f),
            IslandCompleteBorder = new Color(0.32f, 0.84f, 0.71f, 1f),
            IslandOverBorder = new Color(0.98f, 0.50f, 0.48f, 1f),
            IslandText = new Color(0.09f, 0.14f, 0.20f, 1f),
            IslandCompleteText = new Color(0.95f, 1f, 0.98f, 1f),
            IslandOverText = new Color(1f, 0.96f, 0.96f, 1f),
            BridgeColor = new Color(0.84f, 0.91f, 0.96f, 1f),
            BridgeProvisional = new Color(0.98f, 0.72f, 0.25f, 0.88f),
            BlockedColor = new Color(0.94f, 0.42f, 0.42f, 0.92f),
            BridgeHover = new Color(0.40f, 0.78f, 0.95f, 0.30f),
            HintColor = new Color(0.98f, 0.76f, 0.24f, 1f),
            ErrorColor = new Color(0.96f, 0.34f, 0.34f, 0.85f),
            ButtonBg = new Color(0.14f, 0.22f, 0.31f, 1f),
            ButtonActiveBg = new Color(0.16f, 0.56f, 0.52f, 1f),
            ButtonText = new Color(0.92f, 0.96f, 0.99f, 1f),
            Accent = new Color(0.24f, 0.76f, 0.66f, 1f),
            Shadow = new Color(0f, 0f, 0f, 0.35f)
        };

        public static HashiTheme LightPaper => new HashiTheme
        {
            Background = new Color(0.93f, 0.91f, 0.87f, 1f),
            BoardCard = new Color(0.98f, 0.97f, 0.94f, 1f),
            GridDot = new Color(0.68f, 0.66f, 0.60f, 0.45f),
            HeaderBg = new Color(0.88f, 0.85f, 0.80f, 1f),
            TextPrimary = new Color(0.14f, 0.17f, 0.22f, 1f),
            TextMuted = new Color(0.40f, 0.44f, 0.48f, 1f),
            IslandFill = new Color(1f, 1f, 1f, 1f),
            IslandCompleteFill = new Color(0.18f, 0.58f, 0.48f, 1f),
            IslandOverFill = new Color(0.80f, 0.28f, 0.26f, 1f),
            IslandBorder = new Color(0.24f, 0.30f, 0.38f, 1f),
            IslandCompleteBorder = new Color(0.11f, 0.44f, 0.36f, 1f),
            IslandOverBorder = new Color(0.62f, 0.17f, 0.16f, 1f),
            IslandText = new Color(0.12f, 0.16f, 0.22f, 1f),
            IslandCompleteText = new Color(1f, 1f, 1f, 1f),
            IslandOverText = new Color(1f, 1f, 1f, 1f),
            BridgeColor = new Color(0.18f, 0.24f, 0.32f, 1f),
            BridgeProvisional = new Color(0.86f, 0.46f, 0.08f, 0.90f),
            BlockedColor = new Color(0.76f, 0.20f, 0.20f, 0.90f),
            BridgeHover = new Color(0.16f, 0.54f, 0.72f, 0.22f),
            HintColor = new Color(0.88f, 0.56f, 0.08f, 1f),
            ErrorColor = new Color(0.86f, 0.22f, 0.22f, 0.80f),
            ButtonBg = new Color(0.83f, 0.80f, 0.74f, 1f),
            ButtonActiveBg = new Color(0.18f, 0.55f, 0.48f, 1f),
            ButtonText = new Color(0.14f, 0.17f, 0.22f, 1f),
            Accent = new Color(0.18f, 0.58f, 0.48f, 1f),
            Shadow = new Color(0.12f, 0.10f, 0.08f, 0.18f)
        };
    }

    public class HashiBoardView : MonoBehaviour
    {
        public event Action<int, int> OnEdgeClicked;
        public event Action<int> OnEdgeToggleBlocked;
        public event Action<int, int> OnIslandDraggedToIsland;

        private RectTransform _root;
        private RectTransform _gridLayer;
        private RectTransform _edgeLayer;
        private RectTransform _islandLayer;
        private Image _boardBg;

        private HashiPuzzle _puzzle;
        private HashiTheme _theme = HashiTheme.DarkOcean;
        private Font _font;

        private readonly List<EdgeVisual> _edgeVisuals = new List<EdgeVisual>();
        private readonly List<IslandVisual> _islandVisuals = new List<IslandVisual>();
        private readonly List<Image> _gridDots = new List<Image>();

        private int _hoveredEdgeId = -1;
        private int _hintEdgeId = -1;
        private float _hintTimer;
        private int _flashEdgeId = -1;
        private float _flashTimer;
        private int _dragStartIslandId = -1;
        private float _lastCellSize = 60f;
        private Vector2 _lastBoardSize;
        private float _boardIntroTime;
        private bool _victoryWaveActive;
        private float _victoryWaveTime;

        private class EdgeVisual
        {
            public int EdgeId;
            public RectTransform HitRect;
            public Image HoverImage;
            public Image SingleLine;
            public Image DoubleLineA;
            public Image DoubleLineB;
            public RectTransform BlockedRoot;
            public Image BlockedBarA;
            public Image BlockedBarB;
            public float AnimTime = 1f;
            public float ShakeTime;
            public float WaveDelay = -1f;
            public Vector2 BasePos;
        }

        private class IslandVisual
        {
            public int IslandId;
            public RectTransform Rect;
            public Image Shadow;
            public Image Fill;
            public Image Ring;
            public Text Label;
            public float PunchTime;
            public float ShakeTime;
            public float IntroDelay;
            public Vector2 BasePos;
        }

        public void Initialize(RectTransform container, Font font, HashiTheme theme)
        {
            _root = container;
            _font = font;
            _theme = theme;

            _boardBg = _root.GetComponent<Image>();
            if (_boardBg == null)
                _boardBg = _root.gameObject.AddComponent<Image>();
            _boardBg.sprite = HashiSprites.RoundedRect;
            _boardBg.type = Image.Type.Sliced;
            _boardBg.color = _theme.BoardCard;

            _gridLayer = CreateLayer("GridLayer");
            _edgeLayer = CreateLayer("EdgeLayer");
            _islandLayer = CreateLayer("IslandLayer");
        }

        private RectTransform CreateLayer(string layerName)
        {
            var go = new GameObject(layerName, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(_root, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        public void SetTheme(HashiTheme theme)
        {
            _theme = theme;
            if (_boardBg != null)
                _boardBg.color = _theme.BoardCard;

            for (int i = 0; i < _gridDots.Count; i++)
                _gridDots[i].color = _theme.GridDot;

            RefreshAll();
        }

        public void SetPuzzle(HashiPuzzle puzzle)
        {
            _puzzle = puzzle;
            _hoveredEdgeId = -1;
            _hintEdgeId = -1;
            _flashEdgeId = -1;
            _dragStartIslandId = -1;
            _boardIntroTime = 0f;
            _victoryWaveActive = false;
            _victoryWaveTime = 0f;
            RebuildVisuals();
            LayoutVisuals();
            RefreshAll();
        }

        public void TriggerEdgePop(int edgeId)
        {
            if (edgeId >= 0 && edgeId < _edgeVisuals.Count)
                _edgeVisuals[edgeId].AnimTime = 0f;
        }

        public void TriggerIslandPunch(int islandId)
        {
            if (islandId >= 0 && islandId < _islandVisuals.Count)
                _islandVisuals[islandId].PunchTime = 0.28f;
        }

        public void TriggerIslandShake(int islandId)
        {
            if (islandId >= 0 && islandId < _islandVisuals.Count)
                _islandVisuals[islandId].ShakeTime = 0.30f;
        }

        public void StartVictoryWave()
        {
            if (_puzzle == null || _puzzle.Islands.Count == 0) return;
            _victoryWaveActive = true;
            _victoryWaveTime = 0f;

            for (int i = 0; i < _edgeVisuals.Count; i++)
                _edgeVisuals[i].WaveDelay = -1f;

            // BFS outward from island 0 so the golden shimmer travels along connected bridges.
            var visited = new bool[_puzzle.Islands.Count];
            var depth = new int[_puzzle.Islands.Count];
            var queue = new Queue<int>();
            visited[0] = true;
            depth[0] = 0;
            queue.Enqueue(0);

            while (queue.Count > 0)
            {
                int cur = queue.Dequeue();
                var island = _puzzle.Islands[cur];
                for (int i = 0; i < island.EdgeIds.Count; i++)
                {
                    var edge = _puzzle.Edges[island.EdgeIds[i]];
                    if (edge.Count <= 0) continue;

                    var ev = _edgeVisuals[edge.Id];
                    if (ev.WaveDelay < 0f)
                        ev.WaveDelay = depth[cur] * 0.085f;

                    int next = edge.Other(cur);
                    if (!visited[next])
                    {
                        visited[next] = true;
                        depth[next] = depth[cur] + 1;
                        queue.Enqueue(next);
                    }
                }
            }

            // Trigger a quick initial punch on the starting island.
            TriggerIslandPunch(0);
            RefreshEdges();
        }

        public void StopVictoryWave()
        {
            _victoryWaveActive = false;
            _victoryWaveTime = 0f;
            for (int i = 0; i < _edgeVisuals.Count; i++)
                _edgeVisuals[i].WaveDelay = -1f;
            RefreshEdges();
        }

        public void ShowHint(int edgeId)
        {
            _hintEdgeId = edgeId;
            _hintTimer = 4.5f;
            RefreshAll();
        }

        public void ClearHint()
        {
            _hintEdgeId = -1;
            _hintTimer = 0f;
            RefreshAll();
        }

        public void FlashBlockedEdge(int edgeId)
        {
            _flashEdgeId = edgeId;
            _flashTimer = 0.45f;
            if (edgeId >= 0 && edgeId < _edgeVisuals.Count)
                _edgeVisuals[edgeId].ShakeTime = 0.28f;
            RefreshAll();
        }

        private void Update()
        {
            if (_puzzle == null) return;

            float dt = Time.unscaledDeltaTime;
            _boardIntroTime += dt;

            var rect = _root.rect.size;
            if ((rect - _lastBoardSize).sqrMagnitude > 1f)
            {
                LayoutVisuals();
            }

            bool needsRefresh = false;

            if (_hintEdgeId >= 0)
            {
                _hintTimer -= dt;
                if (_hintTimer <= 0f)
                    _hintEdgeId = -1;
                needsRefresh = true;
            }

            if (_flashEdgeId >= 0)
            {
                _flashTimer -= dt;
                if (_flashTimer <= 0f)
                    _flashEdgeId = -1;
                needsRefresh = true;
            }

            if (_victoryWaveActive)
            {
                _victoryWaveTime += dt;
                needsRefresh = true;
            }

            // Animate edge stretch-in and blocked-edge wiggle.
            for (int i = 0; i < _edgeVisuals.Count; i++)
            {
                var ev = _edgeVisuals[i];
                if (ev.AnimTime < 1f)
                {
                    ev.AnimTime = Mathf.Min(1f, ev.AnimTime + dt * 7.5f);
                    needsRefresh = true;
                }

                if (ev.ShakeTime > 0f)
                {
                    ev.ShakeTime = Mathf.Max(0f, ev.ShakeTime - dt);
                    float offset = Mathf.Sin(ev.ShakeTime * 55f) * 6f * (ev.ShakeTime / 0.28f);
                    var edge = _puzzle.Edges[ev.EdgeId];
                    ev.HitRect.anchoredPosition = edge.IsHorizontal
                        ? ev.BasePos + new Vector2(0f, offset)
                        : ev.BasePos + new Vector2(offset, 0f);
                    if (ev.ShakeTime <= 0f)
                        ev.HitRect.anchoredPosition = ev.BasePos;
                }
            }

            // Animate island intro pop, completion punch, and overfill shake.
            for (int i = 0; i < _islandVisuals.Count; i++)
            {
                var iv = _islandVisuals[i];
                float scale = 1f;

                float tIntro = _boardIntroTime - iv.IntroDelay;
                if (tIntro < 0f)
                {
                    scale = 0.01f;
                }
                else if (tIntro < 0.24f)
                {
                    float u = tIntro / 0.24f;
                    // Ease-out back bounce.
                    float c1 = 1.70158f;
                    float c3 = c1 + 1f;
                    scale = 1f + c3 * Mathf.Pow(u - 1f, 3f) + c1 * Mathf.Pow(u - 1f, 2f);
                }

                if (iv.PunchTime > 0f)
                {
                    iv.PunchTime = Mathf.Max(0f, iv.PunchTime - dt);
                    float p = iv.PunchTime / 0.28f;
                    scale *= 1f + Mathf.Sin(p * Mathf.PI) * 0.22f;
                }

                iv.Rect.localScale = new Vector3(scale, scale, 1f);

                if (iv.ShakeTime > 0f)
                {
                    iv.ShakeTime = Mathf.Max(0f, iv.ShakeTime - dt);
                    float sx = Mathf.Sin(iv.ShakeTime * 50f) * 5f * (iv.ShakeTime / 0.30f);
                    iv.Rect.anchoredPosition = iv.BasePos + new Vector2(sx, 0f);
                    if (iv.ShakeTime <= 0f)
                        iv.Rect.anchoredPosition = iv.BasePos;
                }
            }

            if (needsRefresh)
                RefreshEdges();
        }

        private void ClearChildren(RectTransform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
                Destroy(parent.GetChild(i).gameObject);
        }

        private void RebuildVisuals()
        {
            ClearChildren(_gridLayer);
            ClearChildren(_edgeLayer);
            ClearChildren(_islandLayer);
            _edgeVisuals.Clear();
            _islandVisuals.Clear();
            _gridDots.Clear();

            if (_puzzle == null) return;

            // Grid dots
            for (int y = 0; y < _puzzle.Height; y++)
            {
                for (int x = 0; x < _puzzle.Width; x++)
                {
                    var go = new GameObject($"Dot_{x}_{y}", typeof(RectTransform), typeof(Image));
                    var rt = go.GetComponent<RectTransform>();
                    rt.SetParent(_gridLayer, false);
                    var img = go.GetComponent<Image>();
                    img.sprite = HashiSprites.Circle;
                    img.color = _theme.GridDot;
                    img.raycastTarget = false;
                    _gridDots.Add(img);
                }
            }

            // Edge visuals & hit targets
            for (int i = 0; i < _puzzle.Edges.Count; i++)
            {
                var edge = _puzzle.Edges[i];
                var go = new GameObject($"Edge_{edge.Id}", typeof(RectTransform), typeof(Image));
                var hitRect = go.GetComponent<RectTransform>();
                hitRect.SetParent(_edgeLayer, false);

                var hoverImg = go.GetComponent<Image>();
                hoverImg.sprite = HashiSprites.RoundedRect;
                hoverImg.type = Image.Type.Sliced;
                hoverImg.color = Color.clear;
                hoverImg.raycastTarget = true;

                var handler = go.AddComponent<HashiEdgePointerHandler>();
                int edgeId = edge.Id;
                handler.OnHoverChanged = inside =>
                {
                    if (inside)
                        _hoveredEdgeId = edgeId;
                    else if (_hoveredEdgeId == edgeId)
                        _hoveredEdgeId = -1;
                    RefreshEdges();
                };
                handler.OnClicked = button =>
                {
                    if (button == PointerEventData.InputButton.Middle)
                    {
                        OnEdgeToggleBlocked?.Invoke(edgeId);
                        return;
                    }
                    int delta = button == PointerEventData.InputButton.Right ? -1 : 1;
                    OnEdgeClicked?.Invoke(edgeId, delta);
                };

                var single = CreateBridgeLine(hitRect, "Single");
                var dblA = CreateBridgeLine(hitRect, "DoubleA");
                var dblB = CreateBridgeLine(hitRect, "DoubleB");

                var markGo = new GameObject("BlockedMark", typeof(RectTransform));
                var markRt = markGo.GetComponent<RectTransform>();
                markRt.SetParent(hitRect, false);
                markRt.anchorMin = new Vector2(0.5f, 0.5f);
                markRt.anchorMax = new Vector2(0.5f, 0.5f);
                markRt.sizeDelta = new Vector2(24f, 24f);
                markRt.anchoredPosition = Vector2.zero;

                var barA = CreateBridgeLine(markRt, "BarA");
                barA.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var barB = CreateBridgeLine(markRt, "BarB");
                barB.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
                markGo.SetActive(false);

                _edgeVisuals.Add(new EdgeVisual
                {
                    EdgeId = edge.Id,
                    HitRect = hitRect,
                    HoverImage = hoverImg,
                    SingleLine = single,
                    DoubleLineA = dblA,
                    DoubleLineB = dblB,
                    BlockedRoot = markRt,
                    BlockedBarA = barA,
                    BlockedBarB = barB
                });
            }

            // Island visuals
            for (int i = 0; i < _puzzle.Islands.Count; i++)
            {
                var island = _puzzle.Islands[i];
                var go = new GameObject($"Island_{island.Id}", typeof(RectTransform));
                var rt = go.GetComponent<RectTransform>();
                rt.SetParent(_islandLayer, false);

                var shadowGo = new GameObject("Shadow", typeof(RectTransform), typeof(Image));
                var shadowRt = shadowGo.GetComponent<RectTransform>();
                shadowRt.SetParent(rt, false);
                shadowRt.anchorMin = Vector2.zero;
                shadowRt.anchorMax = Vector2.one;
                shadowRt.offsetMin = new Vector2(0f, -4f);
                shadowRt.offsetMax = new Vector2(0f, -4f);
                var shadowImg = shadowGo.GetComponent<Image>();
                shadowImg.sprite = HashiSprites.Circle;
                shadowImg.raycastTarget = false;

                var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
                var fillRt = fillGo.GetComponent<RectTransform>();
                fillRt.SetParent(rt, false);
                fillRt.anchorMin = Vector2.zero;
                fillRt.anchorMax = Vector2.one;
                fillRt.offsetMin = Vector2.zero;
                fillRt.offsetMax = Vector2.zero;
                var fillImg = fillGo.GetComponent<Image>();
                fillImg.sprite = HashiSprites.Circle;
                fillImg.raycastTarget = true;

                var ringGo = new GameObject("Ring", typeof(RectTransform), typeof(Image));
                var ringRt = ringGo.GetComponent<RectTransform>();
                ringRt.SetParent(rt, false);
                ringRt.anchorMin = Vector2.zero;
                ringRt.anchorMax = Vector2.one;
                ringRt.offsetMin = Vector2.zero;
                ringRt.offsetMax = Vector2.zero;
                var ringImg = ringGo.GetComponent<Image>();
                ringImg.sprite = HashiSprites.Ring;
                ringImg.raycastTarget = false;

                var textGo = new GameObject("Number", typeof(RectTransform), typeof(Text));
                var textRt = textGo.GetComponent<RectTransform>();
                textRt.SetParent(rt, false);
                textRt.anchorMin = Vector2.zero;
                textRt.anchorMax = Vector2.one;
                textRt.offsetMin = Vector2.zero;
                textRt.offsetMax = Vector2.zero;
                var label = textGo.GetComponent<Text>();
                label.font = _font;
                label.text = island.TargetDegree.ToString();
                label.alignment = TextAnchor.MiddleCenter;
                label.fontStyle = FontStyle.Bold;
                label.raycastTarget = false;

                var handler = fillGo.AddComponent<HashiIslandPointerHandler>();
                int islandId = island.Id;
                handler.OnBeginDragIsland = () => _dragStartIslandId = islandId;
                handler.OnPointerEnterIsland = () =>
                {
                    if (_dragStartIslandId >= 0 && _dragStartIslandId != islandId)
                    {
                        int from = _dragStartIslandId;
                        _dragStartIslandId = islandId;
                        OnIslandDraggedToIsland?.Invoke(from, islandId);
                    }
                };
                handler.OnEndDragIsland = () => _dragStartIslandId = -1;

                _islandVisuals.Add(new IslandVisual
                {
                    IslandId = island.Id,
                    Rect = rt,
                    Shadow = shadowImg,
                    Fill = fillImg,
                    Ring = ringImg,
                    Label = label,
                    IntroDelay = Mathf.Min(0.45f, i * 0.018f)
                });
            }
        }

        private Image CreateBridgeLine(RectTransform parent, string lineName)
        {
            var go = new GameObject(lineName, typeof(RectTransform), typeof(Image));
            var img = go.GetComponent<Image>();
            img.sprite = HashiSprites.RoundedRect;
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            go.GetComponent<RectTransform>().SetParent(parent, false);
            return img;
        }

        private void LayoutVisuals()
        {
            if (_puzzle == null) return;

            var boardSize = _root.rect.size;
            if (boardSize.x < 10f || boardSize.y < 10f) return;
            _lastBoardSize = boardSize;

            float pad = Mathf.Clamp(Mathf.Min(boardSize.x, boardSize.y) * 0.06f, 20f, 44f);
            float availW = boardSize.x - pad * 2f;
            float availH = boardSize.y - pad * 2f;

            float cellW = availW / Mathf.Max(1, _puzzle.Width - 1);
            float cellH = availH / Mathf.Max(1, _puzzle.Height - 1);
            float cell = Mathf.Min(cellW, cellH);
            _lastCellSize = cell;

            float totalW = cell * (_puzzle.Width - 1);
            float totalH = cell * (_puzzle.Height - 1);
            Vector2 origin = new Vector2(-totalW * 0.5f, totalH * 0.5f);

            Vector2 CellToPos(int x, int y) => new Vector2(origin.x + x * cell, origin.y - y * cell);

            // Grid dots
            float dotSize = Mathf.Clamp(cell * 0.08f, 3f, 6f);
            int dotIdx = 0;
            for (int y = 0; y < _puzzle.Height; y++)
            {
                for (int x = 0; x < _puzzle.Width; x++)
                {
                    if (dotIdx >= _gridDots.Count) break;
                    var rt = _gridDots[dotIdx].rectTransform;
                    rt.anchoredPosition = CellToPos(x, y);
                    rt.sizeDelta = new Vector2(dotSize, dotSize);
                    dotIdx++;
                }
            }

            float islandSize = Mathf.Clamp(cell * 0.72f, 28f, 68f);
            float lineThickness = Mathf.Clamp(cell * 0.095f, 4f, 8f);
            float doubleOffset = Mathf.Clamp(cell * 0.125f, 5f, 11f);
            float hitWidth = Mathf.Clamp(cell * 0.52f, 22f, 44f);

            // Edges
            for (int i = 0; i < _edgeVisuals.Count; i++)
            {
                var ev = _edgeVisuals[i];
                var edge = _puzzle.Edges[ev.EdgeId];
                var posA = CellToPos(edge.MinX, edge.MinY);
                var posB = CellToPos(edge.MaxX, edge.MaxY);
                var center = (posA + posB) * 0.5f;
                float length = Vector2.Distance(posA, posB);

                ev.HitRect.anchoredPosition = center;
                ev.BasePos = center;
                if (edge.IsHorizontal)
                {
                    ev.HitRect.sizeDelta = new Vector2(Mathf.Max(12f, length - islandSize * 0.55f), hitWidth);
                    SetLine(ev.SingleLine, Vector2.zero, new Vector2(length, lineThickness));
                    SetLine(ev.DoubleLineA, new Vector2(0f, doubleOffset), new Vector2(length, lineThickness));
                    SetLine(ev.DoubleLineB, new Vector2(0f, -doubleOffset), new Vector2(length, lineThickness));
                }
                else
                {
                    ev.HitRect.sizeDelta = new Vector2(hitWidth, Mathf.Max(12f, length - islandSize * 0.55f));
                    SetLine(ev.SingleLine, Vector2.zero, new Vector2(lineThickness, length));
                    SetLine(ev.DoubleLineA, new Vector2(-doubleOffset, 0f), new Vector2(lineThickness, length));
                    SetLine(ev.DoubleLineB, new Vector2(doubleOffset, 0f), new Vector2(lineThickness, length));
                }

                if (ev.BlockedRoot != null)
                {
                    float markLen = Mathf.Clamp(cell * 0.34f, 16f, 28f);
                    float markThick = Mathf.Clamp(cell * 0.075f, 3.5f, 6f);
                    ev.BlockedRoot.sizeDelta = new Vector2(markLen, markLen);
                    SetLine(ev.BlockedBarA, Vector2.zero, new Vector2(markLen, markThick));
                    SetLine(ev.BlockedBarB, Vector2.zero, new Vector2(markLen, markThick));
                }
            }

            // Islands
            int fontSize = Mathf.Clamp(Mathf.RoundToInt(islandSize * 0.48f), 14, 34);
            for (int i = 0; i < _islandVisuals.Count; i++)
            {
                var iv = _islandVisuals[i];
                var island = _puzzle.Islands[iv.IslandId];
                iv.Rect.anchoredPosition = CellToPos(island.X, island.Y);
                iv.BasePos = iv.Rect.anchoredPosition;
                iv.Rect.sizeDelta = new Vector2(islandSize, islandSize);
                iv.Label.fontSize = fontSize;
            }
        }

        private static void SetLine(Image line, Vector2 pos, Vector2 size)
        {
            var rt = line.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        public void RefreshAll()
        {
            RefreshEdges();
            RefreshIslands();
        }

        private void RefreshEdges()
        {
            if (_puzzle == null) return;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f);

            for (int i = 0; i < _edgeVisuals.Count; i++)
            {
                var ev = _edgeVisuals[i];
                var edge = _puzzle.Edges[ev.EdgeId];

                bool isHovered = ev.EdgeId == _hoveredEdgeId;
                bool isHint = ev.EdgeId == _hintEdgeId;
                bool isFlash = ev.EdgeId == _flashEdgeId;
                bool isProv = edge.Count > 0 && edge.IsProvisional;

                if (isFlash)
                {
                    ev.HoverImage.color = Color.Lerp(_theme.ErrorColor, Color.clear, 1f - Mathf.Clamp01(_flashTimer / 0.45f));
                }
                else if (isHint)
                {
                    var hc = _theme.HintColor;
                    hc.a = Mathf.Lerp(0.18f, 0.52f, pulse);
                    ev.HoverImage.color = hc;
                }
                else if (isHovered)
                {
                    ev.HoverImage.color = edge.Count == 0 && _puzzle.HasActiveCrossing(edge)
                        ? new Color(_theme.ErrorColor.r, _theme.ErrorColor.g, _theme.ErrorColor.b, 0.22f)
                        : _theme.BridgeHover;
                }
                else
                {
                    ev.HoverImage.color = Color.clear;
                }

                Color lineCol = isHint
                    ? _theme.HintColor
                    : isProv
                        ? _theme.BridgeProvisional
                        : _theme.BridgeColor;

                float shimmerBoost = 0f;
                if (_victoryWaveActive && edge.Count > 0 && ev.WaveDelay >= 0f)
                {
                    float localT = _victoryWaveTime - ev.WaveDelay;
                    if (localT > 0f)
                    {
                        // Soft repeating shimmer sweep traveling across the finished network.
                        float wave = Mathf.Exp(-Mathf.Pow((localT % 2.2f) - 0.35f, 2f) * 14f);
                        shimmerBoost = wave;
                        Color settled = Color.Lerp(_theme.BridgeColor, _theme.Accent, 0.55f);
                        Color glow = Color.Lerp(_theme.HintColor, Color.white, 0.45f);
                        lineCol = Color.Lerp(settled, glow, wave);
                    }
                }

                ev.SingleLine.color = lineCol;
                ev.DoubleLineA.color = lineCol;
                ev.DoubleLineB.color = lineCol;

                // Slightly slimmer line scale for provisional bridges + smooth stretch-in + victory shimmer pulse.
                float thicknessScale = (isProv ? 0.68f : 1f) * (1f + shimmerBoost * 0.42f);
                float lengthScale = ev.AnimTime < 1f ? Mathf.SmoothStep(0.15f, 1f, ev.AnimTime) : 1f;
                if (edge.IsHorizontal)
                {
                    var s = new Vector3(lengthScale, thicknessScale, 1f);
                    ev.SingleLine.rectTransform.localScale = s;
                    ev.DoubleLineA.rectTransform.localScale = s;
                    ev.DoubleLineB.rectTransform.localScale = s;
                }
                else
                {
                    var s = new Vector3(thicknessScale, lengthScale, 1f);
                    ev.SingleLine.rectTransform.localScale = s;
                    ev.DoubleLineA.rectTransform.localScale = s;
                    ev.DoubleLineB.rectTransform.localScale = s;
                }

                ev.SingleLine.gameObject.SetActive(edge.Count == 1);
                ev.DoubleLineA.gameObject.SetActive(edge.Count == 2);
                ev.DoubleLineB.gameObject.SetActive(edge.Count == 2);

                if (ev.BlockedRoot != null)
                {
                    bool showX = edge.Count == 0 && edge.IsBlocked;
                    ev.BlockedRoot.gameObject.SetActive(showX);
                    if (showX)
                    {
                        var col = isHint ? _theme.HintColor : _theme.BlockedColor;
                        ev.BlockedBarA.color = col;
                        ev.BlockedBarB.color = col;
                        float ms = ev.AnimTime < 1f ? Mathf.SmoothStep(0.4f, 1f, ev.AnimTime) : 1f;
                        ev.BlockedRoot.localScale = new Vector3(ms, ms, 1f);
                    }
                }
            }
        }

        private static readonly Color[] NumberColors =
        {
            new Color(0.28f, 0.33f, 0.41f, 1f), // 1 - Pizarra
            new Color(0.11f, 0.31f, 0.85f, 1f), // 2 - Azul
            new Color(0.02f, 0.47f, 0.34f, 1f), // 3 - Esmeralda
            new Color(0.76f, 0.25f, 0.05f, 1f), // 4 - Naranja
            new Color(0.49f, 0.23f, 0.93f, 1f), // 5 - Violeta
            new Color(0.75f, 0.09f, 0.36f, 1f), // 6 - Magenta
            new Color(0.05f, 0.45f, 0.56f, 1f), // 7 - Turquesa
            new Color(0.73f, 0.11f, 0.11f, 1f), // 8 - Carmesí
        };

        private static Color GetNumberColor(int degree)
        {
            int idx = Mathf.Clamp(degree - 1, 0, NumberColors.Length - 1);
            return NumberColors[idx];
        }

        private void RefreshIslands()
        {
            if (_puzzle == null) return;

            for (int i = 0; i < _islandVisuals.Count; i++)
            {
                var iv = _islandVisuals[i];
                var island = _puzzle.Islands[iv.IslandId];

                iv.Shadow.color = _theme.Shadow;
                if (island.IsOverfilled)
                {
                    iv.Fill.color = _theme.IslandOverFill;
                    iv.Ring.color = _theme.IslandOverBorder;
                    iv.Label.color = _theme.IslandOverText;
                }
                else if (island.IsComplete)
                {
                    iv.Fill.color = _theme.IslandCompleteFill;
                    iv.Ring.color = _theme.IslandCompleteBorder;
                    iv.Label.color = _theme.IslandCompleteText;
                }
                else
                {
                    var numColor = GetNumberColor(island.TargetDegree);
                    iv.Fill.color = _theme.IslandFill;
                    iv.Ring.color = Color.Lerp(_theme.IslandBorder, numColor, 0.65f);
                    iv.Label.color = numColor;
                }
            }
        }
    }

    public class HashiEdgePointerHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Action<bool> OnHoverChanged;
        public Action<PointerEventData.InputButton> OnClicked;

        public void OnPointerEnter(PointerEventData eventData) => OnHoverChanged?.Invoke(true);
        public void OnPointerExit(PointerEventData eventData) => OnHoverChanged?.Invoke(false);
        public void OnPointerClick(PointerEventData eventData) => OnClicked?.Invoke(eventData.button);
    }

    public class HashiIslandPointerHandler : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler
    {
        public Action OnBeginDragIsland;
        public Action OnPointerEnterIsland;
        public Action OnEndDragIsland;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                OnBeginDragIsland?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnPointerEnterIsland?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            OnEndDragIsland?.Invoke();
        }
    }
}
