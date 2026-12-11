using MyUtils.T160000;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Projects._04_ジョイスティック
{
    /// <summary>
    /// T16000InputReader のデモ用スクリプト。スティック1本分の入力を Subscribe して画面に表示する。
    /// 左用と右用で、シーンに2つ置いている。
    /// </summary>
    public class T16000Demo : MonoBehaviour
    {
        [SerializeField] private T16000InputReader _reader;
        [SerializeField] private bool _isRight; // オンなら右、オフなら左のスティック

        [SerializeField] private TextMeshProUGUI _statusText;
        [SerializeField] private RectTransform _stickPoint; // スティックの傾きに合わせて動く点
        [SerializeField] private float _stickRange = 80; // 点が動く範囲
        [SerializeField] private TextMeshProUGUI _hatText;
        [SerializeField] private TextMeshProUGUI _twistText;
        [SerializeField] private TextMeshProUGUI _sliderText;
        [SerializeField] private Image[] _buttonLamps; // 押している間だけ光る、ボタン1〜16のランプ
        [SerializeField] private Color _onColor = Color.green;
        [SerializeField] private Color _offColor = Color.gray;

        private T16000Stick _stick;

        private void Start()
        {
            _stick = _isRight ? _reader.Right : _reader.Left;

            _stick.Stick.Subscribe(value => _stickPoint.anchoredPosition = value * _stickRange).AddTo(this);
            _stick.Hat.Subscribe(value => _hatText.text = $"ハット: {value}").AddTo(this);
            _stick.Twist.Subscribe(value => _twistText.text = $"ひねり: {value:F2}").AddTo(this);
            _stick.Slider.Subscribe(value => _sliderText.text = $"スライダー: {value:F2}").AddTo(this);

            for (var i = 0; i < _buttonLamps.Length; i++)
            {
                var lamp = _buttonLamps[i];
                _stick.Button(i + 1).Subscribe(isOn => lamp.color = isOn ? _onColor : _offColor).AddTo(this);
            }
        }

        private void Update()
        {
            var hand = _isRight ? "右" : "左";
            _statusText.text = _stick.IsConnected ? $"{hand}スティック" : $"{hand}スティック(未接続)";
        }
    }
}
