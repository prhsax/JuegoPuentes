using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Puentes.Hashi
{
    public class HashiGameController : MonoBehaviour
    {
        private const string PrefTheme = "Puentes_ThemeDark";
        private const string PrefBestPrefix = "Puentes_Best_";

        private HashiDifficulty _difficulty = HashiDifficulty.Facil;
        private HashiGameMode _mode = HashiGameMode.Clasico;
        private bool _darkTheme = true;
        private HashiTheme _theme;

        private HashiPuzzle _puzzle;
        private HashiBoardView _boardView;
        private HashiAudio _audio;
        private HashiConfetti _confetti;
        private Font _font;

        private readonly Stack<HashiSnapshot> _undoStack = new Stack<HashiSnapshot>();
        private readonly Stack<HashiSnapshot> _redoStack = new Stack<HashiSnapshot>();

        private bool _provisionalMode;
        private bool _markBlockedMode;

        private float _elapsedSeconds;
        private int _moves;
        private bool _isSolved;
        private int _streak;
        private float _countdownSeconds = 90f;
        private float _victoryDelayTimer;
        private bool _pendingVictoryPanel;

        // UI references
        private Image _screenBg;
        private Image _headerBg;
        private Image _footerBg;
        private Text _titleText;
        private Text _timerText;
        private Text _progressText;
        private Text _seedText;
        private Text _statusText;
        private Text _bestText;
        private GameObject _victoryPanel;
        private RectTransform _victoryCard;
        private CanvasGroup _victoryGroup;
        private float _victoryAnimTime;
        private Text _victoryTitle;
        private Text _victoryStats;
        private Button _nextBtn;

        private readonly Dictionary<HashiDifficulty, Button> _diffButtons = new Dictionary<HashiDifficulty, Button>();
        private readonly Dictionary<HashiGameMode, Button> _modeButtons = new Dictionary<HashiGameMode, Button>();
        private readonly List<Button> _actionButtons = new List<Button>();
        private Button _themeBtn;
        private Button _soundBtn;
        private Button _quitBtn;
        private Button _provisionalBtn;
        private Button _confirmProvBtn;
        private Button _discardProvBtn;
        private Button _markBlockedBtn;

        private void Awake()
        {
            _darkTheme = PlayerPrefs.GetInt(PrefTheme, 1) == 1;
            _theme = _darkTheme ? HashiTheme.DarkOcean : HashiTheme.LightPaper;
            _font = HashiSprites.GetBuiltinFont();
            _audio = gameObject.GetComponent<HashiAudio>();
            if (_audio == null)
                _audio = gameObject.AddComponent<HashiAudio>();

            EnsureEventSystem();
            BuildUI();
            StartNewPuzzle(HashiDifficulty.Facil, HashiGameMode.Clasico);
        }

        private void Update()
        {
            HandleKeyboardShortcuts();

            if (_pendingVictoryPanel)
            {
                _victoryDelayTimer -= Time.unscaledDeltaTime;
                if (_victoryDelayTimer <= 0f)
                {
                    _pendingVictoryPanel = false;
                    _victoryAnimTime = 0f;
                    if (_victoryGroup != null) _victoryGroup.alpha = 0f;
                    if (_victoryPanel != null) _victoryPanel.SetActive(true);
                }
            }

            if (_victoryPanel != null && _victoryPanel.activeSelf && _victoryAnimTime < 1f)
            {
                _victoryAnimTime = Mathf.Min(1f, _victoryAnimTime + Time.unscaledDeltaTime * 3.8f);
                if (_victoryGroup != null)
                    _victoryGroup.alpha = Mathf.SmoothStep(0f, 1f, _victoryAnimTime);
                if (_victoryCard != null)
                {
                    float u = _victoryAnimTime;
                    float c1 = 1.70158f;
                    float c3 = c1 + 1f;
                    float s = 0.85f + 0.15f * (1f + c3 * Mathf.Pow(u - 1f, 3f) + c1 * Mathf.Pow(u - 1f, 2f));
                    _victoryCard.localScale = new Vector3(s, s, 1f);
                }
            }

            if (_puzzle != null && !_isSolved)
            {
                if (_mode == HashiGameMode.Contrarreloj)
                {
                    _countdownSeconds -= Time.unscaledDeltaTime;
                    if (_countdownSeconds <= 0f)
                    {
                        _countdownSeconds = 0f;
                        _isSolved = true;
                        ShowTimeoutPanel();
                    }
                    UpdateTimerLabel();
                }
                else
                {
                    _elapsedSeconds += Time.unscaledDeltaTime;
                    UpdateTimerLabel();
                }
            }
        }

        private void HandleKeyboardShortcuts()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            bool ctrl = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed;
            if (ctrl && kb.zKey.wasPressedThisFrame)
            {
                Undo();
                return;
            }
            if (ctrl && kb.yKey.wasPressedThisFrame)
            {
                Redo();
                return;
            }

            if (kb.zKey.wasPressedThisFrame) Undo();
            else if (kb.yKey.wasPressedThisFrame) Redo();
            else if (kb.pKey.wasPressedThisFrame) ToggleProvisionalMode();
            else if (kb.xKey.wasPressedThisFrame) ToggleMarkBlockedMode();
            else if (kb.hKey.wasPressedThisFrame) RequestHint();
            else if (kb.rKey.wasPressedThisFrame) ResetPuzzle();
            else if (kb.nKey.wasPressedThisFrame) StartNewPuzzle(_difficulty, _mode);
            else if (kb.mKey.wasPressedThisFrame) ToggleSound();
            else if (kb.escapeKey.wasPressedThisFrame) QuitGame();
            else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) ConfirmProvisional();
            else if (kb.backspaceKey.wasPressedThisFrame) DiscardProvisional();
        }

        private void EnsureEventSystem()
        {
            var es = FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es = esGo.GetComponent<EventSystem>();
            }
            else if (es.GetComponent<InputSystemUIInputModule>() == null)
            {
                var old = es.GetComponent<StandaloneInputModule>();
                if (old != null) Destroy(old);
                es.gameObject.AddComponent<InputSystemUIInputModule>();
            }
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("HashiCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            var rootRt = canvasGo.GetComponent<RectTransform>();

            // Full-screen background
            var bgGo = CreateRect("Background", rootRt);
            Stretch(bgGo);
            _screenBg = bgGo.gameObject.AddComponent<Image>();
            _screenBg.color = _theme.Background;

            // Header bar (top)
            var header = CreateRect("Header", rootRt);
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = new Vector2(1f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.sizeDelta = new Vector2(0f, 92f);
            header.anchoredPosition = Vector2.zero;
            _headerBg = header.gameObject.AddComponent<Image>();
            _headerBg.color = _theme.HeaderBg;

            BuildHeader(header);

            // Board center area
            var boardOuter = CreateRect("BoardContainer", rootRt);
            boardOuter.anchorMin = new Vector2(0f, 0f);
            boardOuter.anchorMax = new Vector2(1f, 1f);
            boardOuter.offsetMin = new Vector2(24f, 134f);
            boardOuter.offsetMax = new Vector2(-24f, -104f);

            var boardCard = CreateRect("BoardCard", boardOuter);
            boardCard.anchorMin = new Vector2(0.5f, 0.5f);
            boardCard.anchorMax = new Vector2(0.5f, 0.5f);
            boardCard.sizeDelta = new Vector2(640f, 490f);
            var arf = boardOuter.gameObject.AddComponent<BoardSizeFitter>();
            arf.Target = boardCard;

            _boardView = boardCard.gameObject.AddComponent<HashiBoardView>();
            _boardView.Initialize(boardCard, _font, _theme);
            _boardView.OnEdgeClicked += HandleEdgeClicked;
            _boardView.OnEdgeToggleBlocked += HandleEdgeToggleBlocked;
            _boardView.OnIslandDraggedToIsland += HandleIslandDragged;

            // Footer bar (bottom, two clean rows)
            var footer = CreateRect("Footer", rootRt);
            footer.anchorMin = new Vector2(0f, 0f);
            footer.anchorMax = new Vector2(1f, 0f);
            footer.pivot = new Vector2(0.5f, 0f);
            footer.sizeDelta = new Vector2(0f, 122f);
            footer.anchoredPosition = Vector2.zero;
            _footerBg = footer.gameObject.AddComponent<Image>();
            _footerBg.color = _theme.HeaderBg;

            BuildFooter(footer);

            // Victory overlay
            BuildVictoryPanel(rootRt);

            // Subtle confetti layer on top
            _confetti = gameObject.AddComponent<HashiConfetti>();
            _confetti.Initialize(rootRt);

            ApplyTheme();
        }

        private void BuildHeader(RectTransform header)
        {
            var topRow = CreateRect("TopRow", header);
            topRow.anchorMin = new Vector2(0f, 0.5f);
            topRow.anchorMax = new Vector2(1f, 1f);
            topRow.offsetMin = new Vector2(24f, 0f);
            topRow.offsetMax = new Vector2(-24f, -4f);

            _titleText = CreateText("Title", topRow, "PUENTES", 26, FontStyle.Bold, TextAnchor.MiddleLeft);
            _titleText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _titleText.rectTransform.anchorMax = new Vector2(0.3f, 1f);
            _titleText.rectTransform.offsetMin = Vector2.zero;
            _titleText.rectTransform.offsetMax = Vector2.zero;

            var statsRow = CreateRect("Stats", topRow);
            statsRow.anchorMin = new Vector2(0.3f, 0f);
            statsRow.anchorMax = new Vector2(1f, 1f);
            statsRow.offsetMin = Vector2.zero;
            statsRow.offsetMax = Vector2.zero;
            var statsLayout = statsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            statsLayout.childAlignment = TextAnchor.MiddleRight;
            statsLayout.spacing = 24f;
            statsLayout.childControlWidth = false;
            statsLayout.childControlHeight = false;
            statsLayout.childForceExpandWidth = false;
            statsLayout.childForceExpandHeight = false;

            _seedText = CreateStatLabel(statsRow, "#0000", 110f);
            _progressText = CreateStatLabel(statsRow, "Islas: 0/0", 130f);
            _bestText = CreateStatLabel(statsRow, "Récord: --:--", 145f);
            _timerText = CreateStatLabel(statsRow, "00:00", 90f, FontStyle.Bold, 20);
            _quitBtn = CreatePillButton(statsRow, "Salir (Esc)", 106f, QuitGame);

            var subRow = CreateRect("SubRow", header);
            subRow.anchorMin = new Vector2(0f, 0f);
            subRow.anchorMax = new Vector2(1f, 0.5f);
            subRow.offsetMin = new Vector2(24f, 6f);
            subRow.offsetMax = new Vector2(-24f, -2f);

            var diffGroup = CreateRect("DifficultyGroup", subRow);
            diffGroup.anchorMin = new Vector2(0f, 0f);
            diffGroup.anchorMax = new Vector2(0.55f, 1f);
            diffGroup.offsetMin = Vector2.zero;
            diffGroup.offsetMax = Vector2.zero;
            var diffLayout = diffGroup.gameObject.AddComponent<HorizontalLayoutGroup>();
            diffLayout.spacing = 8f;
            diffLayout.childAlignment = TextAnchor.MiddleLeft;
            diffLayout.childControlWidth = false;
            diffLayout.childControlHeight = true;
            diffLayout.childForceExpandWidth = false;

            AddDifficultyButton(diffGroup, HashiDifficulty.Facil, "Fácil");
            AddDifficultyButton(diffGroup, HashiDifficulty.Media, "Media");
            AddDifficultyButton(diffGroup, HashiDifficulty.Dificil, "Difícil");
            AddDifficultyButton(diffGroup, HashiDifficulty.Experto, "Experto");

            var modeGroup = CreateRect("ModeGroup", subRow);
            modeGroup.anchorMin = new Vector2(0.55f, 0f);
            modeGroup.anchorMax = new Vector2(1f, 1f);
            modeGroup.offsetMin = Vector2.zero;
            modeGroup.offsetMax = Vector2.zero;
            var modeLayout = modeGroup.gameObject.AddComponent<HorizontalLayoutGroup>();
            modeLayout.spacing = 8f;
            modeLayout.childAlignment = TextAnchor.MiddleRight;
            modeLayout.childControlWidth = false;
            modeLayout.childControlHeight = true;
            modeLayout.childForceExpandWidth = false;

            AddModeButton(modeGroup, HashiGameMode.Clasico, "Clásico");
            AddModeButton(modeGroup, HashiGameMode.Reparacion, "Reparación");
            AddModeButton(modeGroup, HashiGameMode.Contrarreloj, "Contrarreloj");
        }

        private void BuildFooter(RectTransform footer)
        {
            _statusText = CreateText("Status", footer, "Clic o arrastra entre islas para construir puentes.", 15, FontStyle.Normal, TextAnchor.MiddleCenter);
            _statusText.rectTransform.anchorMin = new Vector2(0f, 0.70f);
            _statusText.rectTransform.anchorMax = new Vector2(1f, 1f);
            _statusText.rectTransform.offsetMin = new Vector2(20f, 0f);
            _statusText.rectTransform.offsetMax = new Vector2(-20f, -4f);

            var row1 = CreateRect("ButtonsRow1", footer);
            row1.anchorMin = new Vector2(0f, 0.37f);
            row1.anchorMax = new Vector2(1f, 0.70f);
            row1.offsetMin = new Vector2(20f, 0f);
            row1.offsetMax = new Vector2(-20f, 0f);
            var layout1 = row1.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout1.childAlignment = TextAnchor.MiddleCenter;
            layout1.spacing = 10f;
            layout1.childControlWidth = false;
            layout1.childControlHeight = true;
            layout1.childForceExpandWidth = false;

            _actionButtons.Add(CreatePillButton(row1, "Deshacer (Z)", 122f, Undo));
            _actionButtons.Add(CreatePillButton(row1, "Rehacer (Y)", 114f, Redo));
            _provisionalBtn = CreatePillButton(row1, "Provisional (P)", 132f, ToggleProvisionalMode);
            _confirmProvBtn = CreatePillButton(row1, "Confirmar", 100f, ConfirmProvisional);
            _discardProvBtn = CreatePillButton(row1, "Descartar", 100f, DiscardProvisional);
            _markBlockedBtn = CreatePillButton(row1, "Marcar X (X)", 120f, ToggleMarkBlockedMode);

            var row2 = CreateRect("ButtonsRow2", footer);
            row2.anchorMin = new Vector2(0f, 0.05f);
            row2.anchorMax = new Vector2(1f, 0.37f);
            row2.offsetMin = new Vector2(20f, 0f);
            row2.offsetMax = new Vector2(-20f, 0f);
            var layout2 = row2.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout2.childAlignment = TextAnchor.MiddleCenter;
            layout2.spacing = 10f;
            layout2.childControlWidth = false;
            layout2.childControlHeight = true;
            layout2.childForceExpandWidth = false;

            _actionButtons.Add(CreatePillButton(row2, "Pista (H)", 106f, RequestHint));
            _actionButtons.Add(CreatePillButton(row2, "Reiniciar (R)", 120f, ResetPuzzle));
            _actionButtons.Add(CreatePillButton(row2, "Nuevo (N)", 106f, () => StartNewPuzzle(_difficulty, _mode)));
            _soundBtn = CreatePillButton(row2, _audio.IsMuted ? "Sonido: OFF" : "Sonido: ON", 116f, ToggleSound);
            _actionButtons.Add(_soundBtn);
            _themeBtn = CreatePillButton(row2, _darkTheme ? "Tema: Oscuro" : "Tema: Claro", 126f, ToggleTheme);
            _actionButtons.Add(_themeBtn);
        }

        private void BuildVictoryPanel(RectTransform root)
        {
            var overlay = CreateRect("VictoryOverlay", root);
            Stretch(overlay);
            var overlayImg = overlay.gameObject.AddComponent<Image>();
            overlayImg.color = new Color(0.03f, 0.06f, 0.10f, 0.72f);
            _victoryGroup = overlay.gameObject.AddComponent<CanvasGroup>();

            var card = CreateRect("VictoryCard", overlay);
            _victoryCard = card;
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.sizeDelta = new Vector2(420f, 260f);
            var cardImg = card.gameObject.AddComponent<Image>();
            cardImg.sprite = HashiSprites.RoundedRect;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = new Color(0.11f, 0.19f, 0.27f, 1f);

            _victoryTitle = CreateText("VictoryTitle", card, "¡Red completada!", 30, FontStyle.Bold, TextAnchor.MiddleCenter);
            _victoryTitle.rectTransform.anchorMin = new Vector2(0.05f, 0.65f);
            _victoryTitle.rectTransform.anchorMax = new Vector2(0.95f, 0.92f);
            _victoryTitle.rectTransform.offsetMin = Vector2.zero;
            _victoryTitle.rectTransform.offsetMax = Vector2.zero;
            _victoryTitle.color = new Color(0.32f, 0.88f, 0.74f, 1f);

            _victoryStats = CreateText("VictoryStats", card, "", 18, FontStyle.Normal, TextAnchor.MiddleCenter);
            _victoryStats.rectTransform.anchorMin = new Vector2(0.08f, 0.32f);
            _victoryStats.rectTransform.anchorMax = new Vector2(0.92f, 0.65f);
            _victoryStats.rectTransform.offsetMin = Vector2.zero;
            _victoryStats.rectTransform.offsetMax = Vector2.zero;
            _victoryStats.color = Color.white;

            var btnHolder = CreateRect("VictoryBtnHolder", card);
            btnHolder.anchorMin = new Vector2(0.2f, 0.10f);
            btnHolder.anchorMax = new Vector2(0.8f, 0.28f);
            btnHolder.offsetMin = Vector2.zero;
            btnHolder.offsetMax = Vector2.zero;
            _nextBtn = CreatePillButton(btnHolder, "Siguiente puzle", 220f, () => StartNewPuzzle(_difficulty, _mode));
            var btnRt = _nextBtn.GetComponent<RectTransform>();
            Stretch(btnRt);

            _victoryPanel = overlay.gameObject;
            _victoryPanel.SetActive(false);
        }

        private void AddDifficultyButton(RectTransform parent, HashiDifficulty diff, string label)
        {
            var btn = CreatePillButton(parent, label, 84f, () => StartNewPuzzle(diff, _mode));
            _diffButtons[diff] = btn;
        }

        private void AddModeButton(RectTransform parent, HashiGameMode mode, string label)
        {
            var btn = CreatePillButton(parent, label, 114f, () => StartNewPuzzle(_difficulty, mode));
            _modeButtons[mode] = btn;
        }

        private Text CreateStatLabel(RectTransform parent, string text, float width, FontStyle style = FontStyle.Normal, int fontSize = 15)
        {
            var t = CreateText("Stat", parent, text, fontSize, style, TextAnchor.MiddleRight);
            var le = t.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            return t;
        }

        private Button CreatePillButton(RectTransform parent, string label, float width, Action onClick)
        {
            var rt = CreateRect($"Btn_{label}", parent);
            rt.sizeDelta = new Vector2(width, 32f);
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.preferredHeight = 32f;

            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = HashiSprites.RoundedRect;
            img.type = Image.Type.Sliced;
            img.color = _theme.ButtonBg;

            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var t = CreateText("Label", rt, label, 14, FontStyle.Bold, TextAnchor.MiddleCenter);
            Stretch(t.rectTransform);
            t.color = _theme.ButtonText;
            return btn;
        }

        private Text CreateText(string objName, RectTransform parent, string value, int size, FontStyle style, TextAnchor anchor)
        {
            var rt = CreateRect(objName, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = _font;
            t.text = value;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
            t.raycastTarget = false;
            return t;
        }

        private static RectTransform CreateRect(string objName, Transform parent)
        {
            var go = new GameObject(objName, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public void StartNewPuzzle(HashiDifficulty difficulty, HashiGameMode mode)
        {
            _difficulty = difficulty;
            _mode = mode;
            _isSolved = false;
            _moves = 0;
            _elapsedSeconds = 0f;
            _countdownSeconds = GetCountdownLimit(difficulty);
            _undoStack.Clear();
            _redoStack.Clear();
            _provisionalMode = false;
            _markBlockedMode = false;
            _pendingVictoryPanel = false;
            _victoryDelayTimer = 0f;
            if (_confetti != null) _confetti.Clear();

            int seed = UnityEngine.Random.Range(1000, 999999);
            _puzzle = HashiGenerator.Generate(difficulty, mode, seed);
            _boardView.SetPuzzle(_puzzle);

            if (_victoryPanel != null) _victoryPanel.SetActive(false);

            _seedText.text = $"#{seed}";
            UpdateProgressLabel();
            UpdateBestLabel();
            UpdateTimerLabel();
            UpdateButtonHighlights();

            SetStatus(mode == HashiGameMode.Reparacion
                ? "Modo Reparación: completa o corrige los puentes hasta conectar toda la red."
                : mode == HashiGameMode.Contrarreloj
                    ? $"Contrarreloj (racha {_streak}): ¡resuelve antes de que acabe el tiempo!"
                    : "Clic izq./arrastrar añade puente, clic der. quita puente.");
        }

        private float GetCountdownLimit(HashiDifficulty difficulty)
        {
            switch (difficulty)
            {
                case HashiDifficulty.Facil: return 75f;
                case HashiDifficulty.Media: return 110f;
                case HashiDifficulty.Dificil: return 150f;
                default: return 190f;
            }
        }

        private void HandleEdgeClicked(int edgeId, int delta)
        {
            if (_puzzle == null || _isSolved) return;
            var kb = Keyboard.current;
            bool ctrlHeld = kb != null && (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed);
            if (_markBlockedMode || ctrlHeld)
            {
                HandleEdgeToggleBlocked(edgeId);
                return;
            }
            var edge = _puzzle.Edges[edgeId];
            int next = (edge.Count + delta + 3) % 3;
            TryApplyEdgeCount(edgeId, next);
        }

        private void HandleEdgeToggleBlocked(int edgeId)
        {
            if (_puzzle == null || _isSolved) return;
            var before = _puzzle.SnapshotState();
            if (!_puzzle.ToggleBlocked(edgeId))
            {
                SetStatus("Primero quita el puente para poder marcar una X en este hueco.");
                return;
            }
            bool nowBlocked = _puzzle.Edges[edgeId].IsBlocked;
            _undoStack.Push(before);
            _redoStack.Clear();
            _boardView.TriggerEdgePop(edgeId);
            _boardView.RefreshAll();
            _audio.PlayMarkX(nowBlocked);
            SetStatus(nowBlocked ? "Hueco marcado como prohibido (×)." : "Marca de prohibido eliminada.");
        }

        private void HandleIslandDragged(int fromIsland, int toIsland)
        {
            if (_puzzle == null || _isSolved) return;
            var edge = _puzzle.FindEdge(fromIsland, toIsland);
            if (edge == null) return;
            int next = edge.Count < 2 ? edge.Count + 1 : 0;
            TryApplyEdgeCount(edge.Id, next);
        }

        private void TryApplyEdgeCount(int edgeId, int newCount)
        {
            var edge = _puzzle.Edges[edgeId];
            if (newCount > 0 && _puzzle.HasActiveCrossing(edge))
            {
                _boardView.FlashBlockedEdge(edgeId);
                _audio.PlayError();
                SetStatus("No se puede cruzar un puente existente.");
                return;
            }

            int oldCount = edge.Count;
            bool wasAComplete = _puzzle.Islands[edge.IslandA].IsComplete;
            bool wasBComplete = _puzzle.Islands[edge.IslandB].IsComplete;
            bool wasAOver = _puzzle.Islands[edge.IslandA].IsOverfilled;
            bool wasBOver = _puzzle.Islands[edge.IslandB].IsOverfilled;

            var before = _puzzle.SnapshotState();
            var kb = Keyboard.current;
            bool shiftHeld = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
            bool useProvisional = _provisionalMode || shiftHeld;

            if (!_puzzle.SetBridgeState(edgeId, newCount, useProvisional))
                return;

            var islandA = _puzzle.Islands[edge.IslandA];
            var islandB = _puzzle.Islands[edge.IslandB];

            if (newCount > oldCount)
            {
                _boardView.TriggerEdgePop(edgeId);
                _audio.PlayBridgeAdd(newCount, useProvisional);
            }
            else
            {
                _audio.PlayBridgeRemove();
            }

            bool completedAny = (!wasAComplete && islandA.IsComplete) || (!wasBComplete && islandB.IsComplete);
            bool overfilledAny = (!wasAOver && islandA.IsOverfilled) || (!wasBOver && islandB.IsOverfilled);

            if (!wasAComplete && islandA.IsComplete) _boardView.TriggerIslandPunch(islandA.Id);
            if (!wasBComplete && islandB.IsComplete) _boardView.TriggerIslandPunch(islandB.Id);
            if (!wasAOver && islandA.IsOverfilled) _boardView.TriggerIslandShake(islandA.Id);
            if (!wasBOver && islandB.IsOverfilled) _boardView.TriggerIslandShake(islandB.Id);

            if (overfilledAny) _audio.PlayError();
            else if (completedAny) _audio.PlayIslandComplete();

            _undoStack.Push(before);
            _redoStack.Clear();
            _moves++;
            _boardView.ClearHint();
            _boardView.RefreshAll();
            UpdateProgressLabel();
            UpdateProvisionalButtons();
            CheckCompletion();
        }

        private void CheckCompletion()
        {
            if (_puzzle.IsSolved())
            {
                _puzzle.ConfirmProvisionalBridges();
                _boardView.RefreshAll();
                UpdateProvisionalButtons();
                _isSolved = true;
                _streak++;
                float scoreTime = _mode == HashiGameMode.Contrarreloj
                    ? GetCountdownLimit(_difficulty) - _countdownSeconds
                    : _elapsedSeconds;

                SaveBestTime(scoreTime);
                UpdateBestLabel();

                _victoryTitle.text = "¡Red completada!";
                _victoryTitle.color = _theme.Accent;
                _victoryStats.text =
                    $"Dificultad: {_difficulty}\n" +
                    $"Tiempo: {FormatTime(scoreTime)}\n" +
                    $"Movimientos: {_moves}\n" +
                    (_mode == HashiGameMode.Contrarreloj ? $"Racha: {_streak}" : $"Islas: {_puzzle.Islands.Count}");

                // Let the shimmer wave and confetti shine briefly before showing the card.
                _boardView.StartVictoryWave();
                if (_confetti != null) _confetti.Burst(56);
                _pendingVictoryPanel = true;
                _victoryDelayTimer = 0.65f;
                _audio.PlayVictory();
                SetStatus("¡Puzle completado!");
            }
            else if (_puzzle.IsAllDegreesExact())
            {
                int components = _puzzle.GetConnectedComponentCount();
                if (components > 1)
                    SetStatus($"Todas las islas cuadran, pero hay {components} grupos separados. Conéctalos en una sola red.");
            }
        }

        private void ShowTimeoutPanel()
        {
            _streak = 0;
            _victoryTitle.text = "¡Tiempo agotado!";
            _victoryTitle.color = new Color(0.95f, 0.40f, 0.36f, 1f);
            _victoryStats.text = $"Dificultad: {_difficulty}\nIslas completas: {_puzzle.GetCompletedIslandCount()}/{_puzzle.Islands.Count}";
            _victoryAnimTime = 0f;
            if (_victoryGroup != null) _victoryGroup.alpha = 0f;
            _victoryPanel.SetActive(true);
            _audio.PlayError();
            SetStatus("Se acabó el tiempo. ¡Inténtalo de nuevo!");
        }

        public void Undo()
        {
            if (_undoStack.Count == 0 || _isSolved) return;
            _redoStack.Push(_puzzle.SnapshotState());
            _puzzle.RestoreState(_undoStack.Pop());
            _boardView.ClearHint();
            _boardView.RefreshAll();
            UpdateProgressLabel();
            UpdateProvisionalButtons();
            SetStatus("Movimiento deshecho.");
        }

        public void Redo()
        {
            if (_redoStack.Count == 0 || _isSolved) return;
            _undoStack.Push(_puzzle.SnapshotState());
            _puzzle.RestoreState(_redoStack.Pop());
            _boardView.ClearHint();
            _boardView.RefreshAll();
            UpdateProgressLabel();
            UpdateProvisionalButtons();
            SetStatus("Movimiento rehecho.");
        }

        public void ToggleProvisionalMode()
        {
            _provisionalMode = !_provisionalMode;
            if (_provisionalMode) _markBlockedMode = false;
            UpdateProvisionalButtons();
            SetStatus(_provisionalMode
                ? "Modo provisional ACTIVO: los nuevos puentes se marcarán en ámbar para probar hipótesis."
                : "Modo provisional desactivado: los nuevos puentes serán definitivos.");
        }

        public void ToggleMarkBlockedMode()
        {
            _markBlockedMode = !_markBlockedMode;
            if (_markBlockedMode) _provisionalMode = false;
            UpdateProvisionalButtons();
            SetStatus(_markBlockedMode
                ? "Modo Marcar X ACTIVO: haz clic en huecos vacíos para marcar dónde NO puede ir puente (también Ctrl+clic)."
                : "Modo Marcar X desactivado.");
        }

        public void ConfirmProvisional()
        {
            if (_puzzle == null || _isSolved) return;
            if (!_puzzle.HasProvisionalBridges())
            {
                SetStatus("No hay puentes provisionales que confirmar.");
                return;
            }
            _undoStack.Push(_puzzle.SnapshotState());
            _redoStack.Clear();
            int count = _puzzle.ConfirmProvisionalBridges();
            _provisionalMode = false;
            _boardView.RefreshAll();
            UpdateProvisionalButtons();
            _audio.PlayConfirm();
            SetStatus($"Se confirmaron {count} puente(s) provisional(es).");
        }

        public void DiscardProvisional()
        {
            if (_puzzle == null || _isSolved) return;
            if (!_puzzle.HasProvisionalBridges())
            {
                SetStatus("No hay puentes provisionales que descartar.");
                return;
            }
            _undoStack.Push(_puzzle.SnapshotState());
            _redoStack.Clear();
            int removed = _puzzle.ClearProvisionalBridges();
            _boardView.RefreshAll();
            UpdateProgressLabel();
            UpdateProvisionalButtons();
            _audio.PlayDiscard();
            SetStatus($"Se descartaron {removed} puente(s) provisional(es).");
        }

        public void RequestHint()
        {
            if (_puzzle == null || _isSolved) return;
            var hint = _puzzle.GetHint();
            if (hint.IsValid)
            {
                _boardView.ShowHint(hint.EdgeId);
                _audio.PlayHint();
                SetStatus($"Pista: {hint.Message}");
            }
            else
            {
                SetStatus(hint.Message);
            }
        }

        public void ResetPuzzle()
        {
            if (_puzzle == null) return;
            _undoStack.Push(_puzzle.SnapshotState());
            _redoStack.Clear();
            _puzzle.ClearBridges();
            _isSolved = false;
            _pendingVictoryPanel = false;
            _victoryDelayTimer = 0f;
            if (_confetti != null) _confetti.Clear();
            _boardView.StopVictoryWave();
            if (_victoryPanel != null) _victoryPanel.SetActive(false);
            _boardView.ClearHint();
            _boardView.RefreshAll();
            UpdateProgressLabel();
            UpdateProvisionalButtons();
            SetStatus("Tablero reiniciado.");
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ToggleSound()
        {
            _audio.ToggleMute();
            if (_soundBtn != null)
                _soundBtn.GetComponentInChildren<Text>().text = _audio.IsMuted ? "Sonido: OFF" : "Sonido: ON";
            SetStatus(_audio.IsMuted ? "Sonido silenciado." : "Sonido activado.");
        }

        private void ToggleTheme()
        {
            _darkTheme = !_darkTheme;
            PlayerPrefs.SetInt(PrefTheme, _darkTheme ? 1 : 0);
            _theme = _darkTheme ? HashiTheme.DarkOcean : HashiTheme.LightPaper;
            _themeBtn.GetComponentInChildren<Text>().text = _darkTheme ? "Tema: Oscuro" : "Tema: Claro";
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (_screenBg != null) _screenBg.color = _theme.Background;
            if (_headerBg != null) _headerBg.color = _theme.HeaderBg;
            if (_footerBg != null) _footerBg.color = _theme.HeaderBg;
            if (_titleText != null) _titleText.color = _theme.TextPrimary;
            if (_timerText != null) _timerText.color = _theme.Accent;
            if (_progressText != null) _progressText.color = _theme.TextMuted;
            if (_seedText != null) _seedText.color = _theme.TextMuted;
            if (_bestText != null) _bestText.color = _theme.TextMuted;
            if (_statusText != null) _statusText.color = _theme.TextMuted;

            if (_boardView != null)
                _boardView.SetTheme(_theme);

            foreach (var btn in _actionButtons)
                StyleButton(btn, false);

            if (_nextBtn != null)
                StyleButton(_nextBtn, true);

            if (_quitBtn != null)
            {
                var img = _quitBtn.GetComponent<Image>();
                if (img != null)
                    img.color = new Color(0.68f, 0.25f, 0.25f, 1f);
                var t = _quitBtn.GetComponentInChildren<Text>();
                if (t != null)
                    t.color = Color.white;
            }

            UpdateButtonHighlights();
            UpdateProvisionalButtons();
        }

        private void UpdateProvisionalButtons()
        {
            bool hasProv = _puzzle != null && _puzzle.HasProvisionalBridges();

            if (_provisionalBtn != null)
            {
                var img = _provisionalBtn.GetComponent<Image>();
                if (img != null)
                    img.color = _provisionalMode ? _theme.BridgeProvisional : _theme.ButtonBg;

                var t = _provisionalBtn.GetComponentInChildren<Text>();
                if (t != null)
                {
                    t.text = _provisionalMode ? "Provisional: ON" : "Provisional (P)";
                    t.color = _provisionalMode ? new Color(0.10f, 0.08f, 0.04f, 1f) : _theme.ButtonText;
                }
            }

            if (_confirmProvBtn != null)
            {
                _confirmProvBtn.interactable = hasProv;
                StyleButton(_confirmProvBtn, hasProv);
            }

            if (_discardProvBtn != null)
            {
                _discardProvBtn.interactable = hasProv;
                var img = _discardProvBtn.GetComponent<Image>();
                if (img != null)
                    img.color = hasProv ? new Color(0.76f, 0.28f, 0.28f, 1f) : _theme.ButtonBg;
                var t = _discardProvBtn.GetComponentInChildren<Text>();
                if (t != null)
                    t.color = hasProv ? Color.white : new Color(_theme.ButtonText.r, _theme.ButtonText.g, _theme.ButtonText.b, 0.45f);
            }

            if (_markBlockedBtn != null)
            {
                var img = _markBlockedBtn.GetComponent<Image>();
                if (img != null)
                    img.color = _markBlockedMode ? _theme.BlockedColor : _theme.ButtonBg;
                var t = _markBlockedBtn.GetComponentInChildren<Text>();
                if (t != null)
                {
                    t.text = _markBlockedMode ? "Marcar X: ON" : "Marcar X (X)";
                    t.color = _markBlockedMode ? Color.white : _theme.ButtonText;
                }
            }
        }

        private void UpdateButtonHighlights()
        {
            foreach (var kv in _diffButtons)
                StyleButton(kv.Value, kv.Key == _difficulty);
            foreach (var kv in _modeButtons)
                StyleButton(kv.Value, kv.Key == _mode);
        }

        private void StyleButton(Button btn, bool active)
        {
            var img = btn.GetComponent<Image>();
            if (img != null)
                img.color = active ? _theme.ButtonActiveBg : _theme.ButtonBg;

            var t = btn.GetComponentInChildren<Text>();
            if (t != null)
                t.color = active ? Color.white : _theme.ButtonText;
        }

        private void UpdateProgressLabel()
        {
            if (_puzzle == null || _progressText == null) return;
            _progressText.text = $"Islas: {_puzzle.GetCompletedIslandCount()}/{_puzzle.Islands.Count}";
        }

        private void UpdateTimerLabel()
        {
            if (_timerText == null) return;
            float val = _mode == HashiGameMode.Contrarreloj ? _countdownSeconds : _elapsedSeconds;
            _timerText.text = FormatTime(val);
            if (_mode == HashiGameMode.Contrarreloj && _countdownSeconds < 15f)
                _timerText.color = new Color(0.96f, 0.36f, 0.34f, 1f);
            else
                _timerText.color = _theme.Accent;
        }

        private void UpdateBestLabel()
        {
            if (_bestText == null) return;
            string key = GetBestKey();
            if (PlayerPrefs.HasKey(key))
                _bestText.text = $"Récord: {FormatTime(PlayerPrefs.GetFloat(key))}";
            else
                _bestText.text = "Récord: --:--";
        }

        private void SaveBestTime(float seconds)
        {
            string key = GetBestKey();
            if (!PlayerPrefs.HasKey(key) || seconds < PlayerPrefs.GetFloat(key))
                PlayerPrefs.SetFloat(key, seconds);
        }

        private string GetBestKey() => $"{PrefBestPrefix}{_mode}_{_difficulty}";

        private void SetStatus(string msg)
        {
            if (_statusText != null)
                _statusText.text = msg;
        }

        private static string FormatTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }

    public class BoardSizeFitter : MonoBehaviour
    {
        public RectTransform Target;
        private RectTransform _self;
        private Vector2 _lastSize;

        private void Awake()
        {
            _self = GetComponent<RectTransform>();
        }

        private void Update()
        {
            if (Target == null || _self == null) return;
            var size = _self.rect.size;
            if ((size - _lastSize).sqrMagnitude < 1f) return;
            _lastSize = size;

            float side = Mathf.Clamp(Mathf.Min(size.x, size.y), 240f, 920f);
            Target.sizeDelta = new Vector2(side, side);
        }
    }
}
