using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Projects._05_ゲームパッドの振動
{
    /// <summary>
    /// ゲームパッドを振動させるデモ。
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

        private CancellationTokenSource _cts; // ボタンで振動させている間だけ使う
        private Gamepad _gamepad; // 最後に振動させたゲームパッド
        private float _low = -1;
        private float _high = -1;

        private void Start()
        {
            _playButton.onClick.AddListener(PlaySliderValue);
            _patternButton.onClick.AddListener(PlayPattern);
            _stopButton.onClick.AddListener(Stop);
            SetMotor(0, 0);
        }

        private void Update()
        {
            _lowText.text = $"左モーター(重い振動): {_lowSlider.value:F2}";
            _highText.text = $"右モーター(軽い振動): {_highSlider.value:F2}";
            _secondsText.text = $"長さ: {_secondsSlider.value:F1}秒";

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
            if (_cts == null) SetMotor(gamepad.leftTrigger.ReadValue(), gamepad.rightTrigger.ReadValue());
        }

        // ゲームパッドは、振動を止める命令を送るまで振動し続ける。画面を閉じたときなどに必ず止める
        private void OnDisable()
        {
            Stop();
            InputSystem.ResetHaptics(); // つながっている、すべてのゲームパッドの振動を止める
        }

        // スライダーの強さと長さで振動させる
        private void PlaySliderValue()
            => PlayAsync((_lowSlider.value, _highSlider.value, _secondsSlider.value)).Forget();

        // 「ドッ、ドッ、ドーン」と振動させる
        private void PlayPattern()
            => PlayAsync((1, 0, 0.1f), (0, 0, 0.1f), (1, 0, 0.1f), (0, 0, 0.2f), (1, 1, 0.6f)).Forget();

        // (左の強さ, 右の強さ, 秒数) を順番に再生する
        private async UniTaskVoid PlayAsync(params (float low, float high, float seconds)[] steps)
        {
            Stop(); // 再生中の振動があれば止める
            _cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            var token = _cts.Token;

            foreach (var (low, high, seconds) in steps)
            {
                SetMotor(low, high);

                // TimeScale が0でも止まらないように ignoreTimeScale にする
                var canceled = await UniTask.Delay(TimeSpan.FromSeconds(seconds), ignoreTimeScale: true, cancellationToken: token)
                    .SuppressCancellationThrow();
                if (canceled) return;
            }

            Stop();
        }

        private void Stop()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            SetMotor(0, 0);
        }

        private void SetMotor(float low, float high)
        {
            // 最後に触ったゲームパッドが Gamepad.current になる。
            // 別のゲームパッドに切り替わったら、前のゲームパッドの振動を止める(止めないと振動し続ける)
            var gamepad = Gamepad.current;
            if (_gamepad != gamepad)
            {
                if (_gamepad is { added: true }) _gamepad.ResetHaptics();
                _gamepad = gamepad;
                _low = _high = -1; // 新しいゲームパッドには、必ず送る
            }

            if (Mathf.Approximately(low, _low) && Mathf.Approximately(high, _high)) return; // 同じ値なら送らない
            _low = low;
            _high = high;

            gamepad?.SetMotorSpeeds(low, high);
            _motorText.text = $"いまの振動   左: {low:F2}   右: {high:F2}";
        }
    }
}
