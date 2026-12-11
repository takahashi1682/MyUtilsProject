using MyUtils.GamepadRumble;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Projects._05_ゲームパッドの振動
{
    /// <summary>
    /// GamepadRumbler のデモ用スクリプト。
    /// ゲームパッドには左右2つのモーターがあり、強さを 0〜1 で指定する。
    /// ・左モーター(low frequency): 重く、ゆっくりした振動
    /// ・右モーター(high frequency): 軽く、細かい振動
    ///
    /// 操作:
    /// ・画面のボタン / L1・R1: 決まった強さと長さで振動させる
    /// ・L2・R2トリガー: 押し込んだ分だけ、左右のモーターが振動する
    /// </summary>
    public class GamepadRumbleDemo : MonoBehaviour
    {
        [SerializeField] private GamepadRumbler _rumbler;

        // 「ドッ、ドッ、ドーン」と振動させるパターン(Inspector で変えられる)
        [SerializeField] private RumbleStep[] _pattern =
        {
            new(1, 0, 0.1f),
            new(0, 0, 0.1f),
            new(1, 0, 0.1f),
            new(0, 0, 0.2f),
            new(1, 1, 0.6f),
        };

        [SerializeField] private TextMeshProUGUI _statusText;
        [SerializeField] private TextMeshProUGUI _motorText; // いまの振動の強さ

        [SerializeField] private Slider _lowSlider;
        [SerializeField] private TextMeshProUGUI _lowText;
        [SerializeField] private Slider _highSlider;
        [SerializeField] private TextMeshProUGUI _highText;
        [SerializeField] private Slider _secondsSlider;
        [SerializeField] private TextMeshProUGUI _secondsText;

        [SerializeField] private Button _playButton;
        [SerializeField] private Button _patternButton;
        [SerializeField] private Button _stopButton;

        private void Start()
        {
            _playButton.onClick.AddListener(PlaySliderValue);
            _patternButton.onClick.AddListener(PlayPattern);
            _stopButton.onClick.AddListener(_rumbler.Stop);
        }

        private void Update()
        {
            _lowText.text = $"左モーター(重い振動): {_lowSlider.value:F2}";
            _highText.text = $"右モーター(軽い振動): {_highSlider.value:F2}";
            _secondsText.text = $"長さ: {_secondsSlider.value:F1}秒";
            _motorText.text = $"いまの振動   左: {_rumbler.Low:F2}   右: {_rumbler.High:F2}";

            var gamepad = Gamepad.current;
            if (gamepad == null)
            {
                _statusText.text = "ゲームパッドがつながっていません";
                return;
            }

            _statusText.text = $"つながっているゲームパッド: {gamepad.displayName}";

            // ゲームパッドのボタンでも振動させられる
            if (gamepad.leftShoulder.wasPressedThisFrame) PlaySliderValue();
            if (gamepad.rightShoulder.wasPressedThisFrame) PlayPattern();

            // ボタンで振動させていないときは、トリガーを押し込んだ分だけ振動させる
            if (!_rumbler.IsPlaying)
                _rumbler.SetMotorSpeeds(gamepad.leftTrigger.ReadValue(), gamepad.rightTrigger.ReadValue());
        }

        // スライダーの強さと長さで振動させる
        private void PlaySliderValue() => _rumbler.Play(_lowSlider.value, _highSlider.value, _secondsSlider.value);

        private void PlayPattern() => _rumbler.Play(_pattern);
    }
}