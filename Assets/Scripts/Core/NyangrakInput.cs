using UnityEngine;
using UnityEngine.InputSystem;

namespace Nyangrak
{
    /// <summary>
    /// Unity 6 InputActionAsset(Resources/Data/NyangrakInput.inputactions) 기반 중앙 입력 매니저.
    /// 코드 내 Keyboard.current/Mouse.current 직접 하드코딩을 제거하고,
    /// 런타임 리바인딩·게임패드 지원·UI 단축키 라벨 자동 동기화를 제공한다.
    /// </summary>
    public static class NyangrakInput
    {
        private static InputActionAsset _asset;
        private static InputActionMap _playerMap;
        private static InputActionMap _shopMap;
        private static InputActionMap _uiMap;

        private static InputAction _move;
        private static InputAction _look;
        private static InputAction _jump;
        private static InputAction _dodge;
        private static InputAction _useTuna;
        private static InputAction _attack;
        private static InputAction _heavyKick;
        private static InputAction _skillFlurry;
        private static InputAction _skillLaser;
        private static InputAction _skillSlam;
        private static InputAction _skillParry;
        private static InputAction _skillHurricane;
        private static InputAction _skillUltimate;
        private static InputAction _interact;
        private static InputAction _pause;

        private static InputAction _shopClose;
        private static InputAction _shopNavigateUp;
        private static InputAction _shopNavigateDown;
        private static InputAction _shopConfirm;
        private static InputAction[] _shopQuickBuy;

        private static InputAction _uiSubmit;
        private static InputAction _uiCancel;

        private static bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            if (_asset != null)
            {
                _asset.Disable();
                if (Application.isPlaying) Object.Destroy(_asset);
                else Object.DestroyImmediate(_asset);
            }

            _asset = null;
            _playerMap = null;
            _shopMap = null;
            _uiMap = null;
            _move = null;
            _look = null;
            _jump = null;
            _dodge = null;
            _useTuna = null;
            _attack = null;
            _heavyKick = null;
            _skillFlurry = null;
            _skillLaser = null;
            _skillSlam = null;
            _skillParry = null;
            _skillHurricane = null;
            _skillUltimate = null;
            _interact = null;
            _pause = null;
            _shopClose = null;
            _shopNavigateUp = null;
            _shopNavigateDown = null;
            _shopConfirm = null;
            _shopQuickBuy = null;
            _uiSubmit = null;
            _uiCancel = null;
            _initialized = false;
        }

        private static InputAction FindRequiredAction(InputActionMap map, string actionName)
        {
            if (map == null) return null;
            InputAction action = map.FindAction(actionName, false);
            if (action == null)
            {
                Debug.LogWarning($"[NyangrakInput] Missing action '{map.name}/{actionName}' in InputActionAsset.");
            }
            return action;
        }

        private static void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;

            InputActionAsset loaded = Resources.Load<InputActionAsset>(NyangrakResourcePaths.InputActionsAssetPath);
            if (loaded != null)
            {
                _asset = Object.Instantiate(loaded);
            }
            else
            {
                Debug.LogWarning($"[NyangrakInput] Missing InputActionAsset at Resources/{NyangrakResourcePaths.InputActionsAssetPath}; creating runtime fallback map.");
                _asset = BuildFallbackAsset();
            }

            _playerMap = _asset.FindActionMap("Player", false);
            _shopMap = _asset.FindActionMap("Shop", false);
            _uiMap = _asset.FindActionMap("UI", false);

            if (_playerMap != null)
            {
                _move = FindRequiredAction(_playerMap, "Move");
                _look = FindRequiredAction(_playerMap, "Look");
                _jump = FindRequiredAction(_playerMap, "Jump");
                _dodge = FindRequiredAction(_playerMap, "Dodge");
                _useTuna = FindRequiredAction(_playerMap, "UseTuna");
                _attack = FindRequiredAction(_playerMap, "Attack");
                _heavyKick = FindRequiredAction(_playerMap, "HeavyKick");
                _skillFlurry = FindRequiredAction(_playerMap, "SkillFlurry");
                _skillLaser = FindRequiredAction(_playerMap, "SkillLaser");
                _skillSlam = FindRequiredAction(_playerMap, "SkillSlam");
                _skillParry = FindRequiredAction(_playerMap, "SkillParry");
                _skillHurricane = FindRequiredAction(_playerMap, "SkillHurricane");
                _skillUltimate = FindRequiredAction(_playerMap, "SkillUltimate");
                _interact = FindRequiredAction(_playerMap, "Interact");
                _pause = FindRequiredAction(_playerMap, "Pause");
            }
            else
            {
                Debug.LogWarning("[NyangrakInput] Missing 'Player' action map in InputActionAsset.");
            }

            if (_shopMap != null)
            {
                _shopClose = FindRequiredAction(_shopMap, "Close");
                _shopNavigateUp = FindRequiredAction(_shopMap, "NavigateUp");
                _shopNavigateDown = FindRequiredAction(_shopMap, "NavigateDown");
                _shopConfirm = FindRequiredAction(_shopMap, "Confirm");
                _shopQuickBuy = new[]
                {
                    FindRequiredAction(_shopMap, "QuickBuy1"),
                    FindRequiredAction(_shopMap, "QuickBuy2"),
                    FindRequiredAction(_shopMap, "QuickBuy3"),
                    FindRequiredAction(_shopMap, "QuickBuy4")
                };
            }
            else
            {
                Debug.LogWarning("[NyangrakInput] Missing 'Shop' action map in InputActionAsset.");
            }

            if (_uiMap != null)
            {
                _uiSubmit = FindRequiredAction(_uiMap, "Submit");
                _uiCancel = FindRequiredAction(_uiMap, "Cancel");
            }

            _asset.Enable();
        }

        // ── Player Actions ──
        public static Vector2 Move => ReadVector2(_move);
        public static Vector2 Look => ReadVector2(_look);
        public static bool JumpPressed => WasPressed(_jump);
        public static bool JumpReleased => WasReleased(_jump);
        public static bool JumpHeld => IsHeld(_jump);
        public static bool DodgePressed => WasPressed(_dodge);
        public static bool UseTunaPressed => WasPressed(_useTuna);
        public static bool AttackPressed => WasPressed(_attack);
        public static bool HeavyKickPressed => WasPressed(_heavyKick);
        public static bool FlurryPressed => WasPressed(_skillFlurry);
        public static bool LaserPressed => WasPressed(_skillLaser);
        public static bool SlamPressed => WasPressed(_skillSlam);
        public static bool ParryPressed => WasPressed(_skillParry);
        public static bool HurricanePressed => WasPressed(_skillHurricane);
        public static bool UltimatePressed => WasPressed(_skillUltimate);
        public static bool InteractPressed => WasPressed(_interact);
        public static bool PausePressed => WasPressed(_pause);

        // ── Shop Actions ──
        public static bool ShopClosePressed => WasPressed(_shopClose);
        public static bool ShopNavigateUpPressed => WasPressed(_shopNavigateUp);
        public static bool ShopNavigateDownPressed => WasPressed(_shopNavigateDown);
        public static bool ShopConfirmPressed => WasPressed(_shopConfirm);

        public static bool ShopQuickBuyPressed(int slotIndex)
        {
            EnsureInitialized();
            if (_shopQuickBuy == null || slotIndex < 0 || slotIndex >= _shopQuickBuy.Length) return false;
            return _shopQuickBuy[slotIndex] != null && _shopQuickBuy[slotIndex].WasPressedThisFrame();
        }

        // ── UI Actions ──
        public static bool UiSubmitPressed => WasPressed(_uiSubmit);
        public static bool UiCancelPressed => WasPressed(_uiCancel);

        /// <summary>
        /// UI 안내 문구용 현재 바인딩 표시 문자열을 InputActionAsset에서 직접 조회한다.
        /// </summary>
        public static string GetDisplayLabel(string actionName, string fallback)
        {
            EnsureInitialized();
            InputAction action = _playerMap != null ? _playerMap.FindAction(actionName, false) : null;
            if (action == null && _shopMap != null) action = _shopMap.FindAction(actionName, false);
            if (action == null && _uiMap != null) action = _uiMap.FindAction(actionName, false);
            if (action == null) return fallback;

            string display = action.GetBindingDisplayString(
                InputBinding.DisplayStringOptions.DontIncludeInteractions,
                group: "Keyboard&Mouse");

            if (string.IsNullOrWhiteSpace(display)) return fallback;

            int sep = display.IndexOf('|');
            if (sep > 0) display = display.Substring(0, sep).Trim();
            if (display.Equals("Left Shift", System.StringComparison.OrdinalIgnoreCase)) return "Shift";
            if (display.Equals("Left Button", System.StringComparison.OrdinalIgnoreCase)) return "LMB";
            if (display.Equals("Right Button", System.StringComparison.OrdinalIgnoreCase)) return "RMB";
            if (display.Equals("Escape", System.StringComparison.OrdinalIgnoreCase)
                || display.Equals("Esc", System.StringComparison.OrdinalIgnoreCase)) return "ESC";
            if (display.Equals("Return", System.StringComparison.OrdinalIgnoreCase)) return "Enter";
            return display;
        }

        /// <summary>
        /// 현재 바인딩에 대응하는 UI 키캡 아이콘 리소스 이름을 반환한다.
        /// 매칭되는 아이콘이 없으면 fallbackIcon을 반환한다.
        /// </summary>
        public static string GetKeyIconName(string actionName, string fallbackIcon)
        {
            string label = GetDisplayLabel(actionName, string.Empty);
            if (string.IsNullOrWhiteSpace(label)) return fallbackIcon;

            switch (label.Trim().ToUpperInvariant())
            {
                case "LMB": return "key_lmb";
                case "RMB": return "key_rmb";
                case "SPACE": return "key_space";
                case "SHIFT": return "key_shift";
                case "Q": return "key_q";
                case "E": return "key_e";
                case "R": return "key_r";
                case "C": return "key_c";
                case "V": return "key_v";
                case "F": return "key_f";
                case "G": return "key_g";
                case "1": return "key_1";
                default: return fallbackIcon;
            }
        }

        public static InputActionAsset Asset
        {
            get
            {
                EnsureInitialized();
                return _asset;
            }
        }

        private static Vector2 ReadVector2(InputAction action)
        {
            EnsureInitialized();
            return action != null ? action.ReadValue<Vector2>() : Vector2.zero;
        }

        private static bool WasPressed(InputAction action)
        {
            EnsureInitialized();
            return action != null && action.WasPressedThisFrame();
        }

        private static bool WasReleased(InputAction action)
        {
            EnsureInitialized();
            return action != null && action.WasReleasedThisFrame();
        }

        private static bool IsHeld(InputAction action)
        {
            EnsureInitialized();
            return action != null && action.IsPressed();
        }

        private static InputActionAsset BuildFallbackAsset()
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap player = asset.AddActionMap("Player");

            InputAction move = player.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick");

            InputAction look = player.AddAction("Look", InputActionType.Value);
            look.AddBinding("<Pointer>/delta", groups: "Keyboard&Mouse");
            look.AddBinding("<Gamepad>/rightStick", processors: "ScaleVector2(x=12,y=12)", groups: "Gamepad");

            InputAction jump = player.AddAction("Jump", InputActionType.Button);
            jump.AddBinding("<Keyboard>/space", groups: "Keyboard&Mouse");
            jump.AddBinding("<Gamepad>/buttonSouth", groups: "Gamepad");

            InputAction dodge = player.AddAction("Dodge", InputActionType.Button);
            dodge.AddBinding("<Keyboard>/leftShift", groups: "Keyboard&Mouse");
            dodge.AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");

            InputAction useTuna = player.AddAction("UseTuna", InputActionType.Button);
            useTuna.AddBinding("<Keyboard>/1", groups: "Keyboard&Mouse");
            useTuna.AddBinding("<Gamepad>/dpad/up", groups: "Gamepad");

            InputAction attack = player.AddAction("Attack", InputActionType.Button);
            attack.AddBinding("<Mouse>/leftButton", groups: "Keyboard&Mouse");
            attack.AddBinding("<Gamepad>/buttonWest", groups: "Gamepad");

            InputAction heavyKick = player.AddAction("HeavyKick", InputActionType.Button);
            heavyKick.AddBinding("<Mouse>/rightButton", groups: "Keyboard&Mouse");
            heavyKick.AddBinding("<Gamepad>/buttonNorth", groups: "Gamepad");

            InputAction flurry = player.AddAction("SkillFlurry", InputActionType.Button);
            flurry.AddBinding("<Keyboard>/q", groups: "Keyboard&Mouse");
            flurry.AddBinding("<Gamepad>/leftShoulder", groups: "Gamepad");

            InputAction laser = player.AddAction("SkillLaser", InputActionType.Button);
            laser.AddBinding("<Keyboard>/e", groups: "Keyboard&Mouse");
            laser.AddBinding("<Gamepad>/rightShoulder", groups: "Gamepad");

            InputAction slam = player.AddAction("SkillSlam", InputActionType.Button);
            slam.AddBinding("<Keyboard>/r", groups: "Keyboard&Mouse");
            slam.AddBinding("<Gamepad>/leftTrigger", groups: "Gamepad");

            InputAction parry = player.AddAction("SkillParry", InputActionType.Button);
            parry.AddBinding("<Keyboard>/c", groups: "Keyboard&Mouse");
            parry.AddBinding("<Gamepad>/rightTrigger", groups: "Gamepad");

            InputAction hurricane = player.AddAction("SkillHurricane", InputActionType.Button);
            hurricane.AddBinding("<Keyboard>/v", groups: "Keyboard&Mouse");
            hurricane.AddBinding("<Gamepad>/dpad/right", groups: "Gamepad");

            InputAction ultimate = player.AddAction("SkillUltimate", InputActionType.Button);
            ultimate.AddBinding("<Keyboard>/f", groups: "Keyboard&Mouse");
            ultimate.AddBinding("<Gamepad>/select", groups: "Gamepad");

            InputAction interact = player.AddAction("Interact", InputActionType.Button);
            interact.AddBinding("<Keyboard>/g", groups: "Keyboard&Mouse");
            interact.AddBinding("<Gamepad>/dpad/down", groups: "Gamepad");

            InputAction pause = player.AddAction("Pause", InputActionType.Button);
            pause.AddBinding("<Keyboard>/escape", groups: "Keyboard&Mouse");
            pause.AddBinding("<Gamepad>/start", groups: "Gamepad");

            InputActionMap shop = asset.AddActionMap("Shop");
            InputAction close = shop.AddAction("Close", InputActionType.Button);
            close.AddBinding("<Keyboard>/g", groups: "Keyboard&Mouse");
            close.AddBinding("<Keyboard>/escape", groups: "Keyboard&Mouse");
            close.AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");

            InputAction navUp = shop.AddAction("NavigateUp", InputActionType.Button);
            navUp.AddBinding("<Keyboard>/w", groups: "Keyboard&Mouse");
            navUp.AddBinding("<Keyboard>/upArrow", groups: "Keyboard&Mouse");
            navUp.AddBinding("<Gamepad>/dpad/up", groups: "Gamepad");

            InputAction navDown = shop.AddAction("NavigateDown", InputActionType.Button);
            navDown.AddBinding("<Keyboard>/s", groups: "Keyboard&Mouse");
            navDown.AddBinding("<Keyboard>/downArrow", groups: "Keyboard&Mouse");
            navDown.AddBinding("<Gamepad>/dpad/down", groups: "Gamepad");

            InputAction confirm = shop.AddAction("Confirm", InputActionType.Button);
            confirm.AddBinding("<Keyboard>/enter", groups: "Keyboard&Mouse");
            confirm.AddBinding("<Keyboard>/numpadEnter", groups: "Keyboard&Mouse");
            confirm.AddBinding("<Keyboard>/space", groups: "Keyboard&Mouse");
            confirm.AddBinding("<Gamepad>/buttonSouth", groups: "Gamepad");

            InputAction qb1 = shop.AddAction("QuickBuy1", InputActionType.Button);
            qb1.AddBinding("<Keyboard>/1", groups: "Keyboard&Mouse");
            qb1.AddBinding("<Keyboard>/numpad1", groups: "Keyboard&Mouse");

            InputAction qb2 = shop.AddAction("QuickBuy2", InputActionType.Button);
            qb2.AddBinding("<Keyboard>/2", groups: "Keyboard&Mouse");
            qb2.AddBinding("<Keyboard>/numpad2", groups: "Keyboard&Mouse");

            InputAction qb3 = shop.AddAction("QuickBuy3", InputActionType.Button);
            qb3.AddBinding("<Keyboard>/3", groups: "Keyboard&Mouse");
            qb3.AddBinding("<Keyboard>/numpad3", groups: "Keyboard&Mouse");

            InputAction qb4 = shop.AddAction("QuickBuy4", InputActionType.Button);
            qb4.AddBinding("<Keyboard>/4", groups: "Keyboard&Mouse");
            qb4.AddBinding("<Keyboard>/numpad4", groups: "Keyboard&Mouse");

            InputActionMap ui = asset.AddActionMap("UI");
            InputAction uiNav = ui.AddAction("Navigate", InputActionType.PassThrough);
            uiNav.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w", groups: "Keyboard&Mouse")
                .With("Down", "<Keyboard>/s", groups: "Keyboard&Mouse")
                .With("Left", "<Keyboard>/a", groups: "Keyboard&Mouse")
                .With("Right", "<Keyboard>/d", groups: "Keyboard&Mouse");
            uiNav.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow", groups: "Keyboard&Mouse")
                .With("Down", "<Keyboard>/downArrow", groups: "Keyboard&Mouse")
                .With("Left", "<Keyboard>/leftArrow", groups: "Keyboard&Mouse")
                .With("Right", "<Keyboard>/rightArrow", groups: "Keyboard&Mouse");
            uiNav.AddBinding("<Gamepad>/dpad", groups: "Gamepad");
            uiNav.AddBinding("<Gamepad>/leftStick", groups: "Gamepad");

            InputAction uiSubmit = ui.AddAction("Submit", InputActionType.Button);
            uiSubmit.AddBinding("<Keyboard>/enter", groups: "Keyboard&Mouse");
            uiSubmit.AddBinding("<Keyboard>/numpadEnter", groups: "Keyboard&Mouse");
            uiSubmit.AddBinding("<Keyboard>/space", groups: "Keyboard&Mouse");
            uiSubmit.AddBinding("<Gamepad>/buttonSouth", groups: "Gamepad");

            InputAction uiCancel = ui.AddAction("Cancel", InputActionType.Button);
            uiCancel.AddBinding("<Keyboard>/escape", groups: "Keyboard&Mouse");
            uiCancel.AddBinding("<Gamepad>/buttonEast", groups: "Gamepad");

            ui.AddAction("Point", InputActionType.PassThrough).AddBinding("<Mouse>/position", groups: "Keyboard&Mouse");
            ui.AddAction("Click", InputActionType.PassThrough).AddBinding("<Mouse>/leftButton", groups: "Keyboard&Mouse");
            ui.AddAction("ScrollWheel", InputActionType.PassThrough).AddBinding("<Mouse>/scroll", groups: "Keyboard&Mouse");
            ui.AddAction("MiddleClick", InputActionType.PassThrough).AddBinding("<Mouse>/middleButton", groups: "Keyboard&Mouse");
            ui.AddAction("RightClick", InputActionType.PassThrough).AddBinding("<Mouse>/rightButton", groups: "Keyboard&Mouse");

            return asset;
        }
    }
}
