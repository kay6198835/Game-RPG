using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace UIFlow
{
    /// <summary>
    /// Phát một AnimationClip dạng sprite lên UI Image. Dùng chung cho item, class, ...:
    ///   UIClipPlayer.For(image).Play(clip, firstFrame);
    /// Clip phải đổi m_Sprite của SpriteRenderer nằm ngay trên object gắn Animator (path rỗng).
    /// Image không nhận được curve đó, nên clip chạy trên một SpriteRenderer ẩn rồi chép frame sang Image.
    /// </summary>
    [RequireComponent(typeof(Image))]
    [DisallowMultipleComponent]
    public class UIClipPlayer : MonoBehaviour
    {
        private Image _image;
        private SpriteRenderer _driver;
        private Animator _animator;
        private AnimationClip _clip;
        private PlayableGraph _graph;

        /// <summary>Lấy player của Image, tự gắn nếu chưa có → không cần nối gì trong Inspector.</summary>
        public static UIClipPlayer For(Image image) =>
            image.TryGetComponent(out UIClipPlayer player) ? player : image.gameObject.AddComponent<UIClipPlayer>();

        /// <summary>Phát clip từ đầu. Clip null → chỉ hiện firstFrame như ảnh tĩnh.</summary>
        public void Play(AnimationClip clip, Sprite firstFrame)
        {
            EnsureDriver();
            DestroyGraph();
            _clip = clip;
            _image.sprite = firstFrame;
            _driver.sprite = firstFrame;
            if (isActiveAndEnabled) StartGraph();
        }

        /// <summary>Dừng clip, giữ nguyên sprite đang hiện. Panel ẩn bằng CanvasGroup nên phải gọi khi đóng panel.</summary>
        public void Stop()
        {
            _clip = null;
            DestroyGraph();
        }

        private void OnEnable() => StartGraph();

        private void OnDisable() => DestroyGraph();

        private void LateUpdate()
        {
            if (_graph.IsValid()) _image.sprite = _driver.sprite;
        }

        private void StartGraph()
        {
            if (_clip == null || _graph.IsValid()) return;
            _graph = PlayableGraph.Create(nameof(UIClipPlayer));
            _graph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);   // Panel mở thì timeScale = 0
            AnimationPlayableOutput output = AnimationPlayableOutput.Create(_graph, "Sprite", _animator);
            output.SetSourcePlayable(AnimationClipPlayable.Create(_graph, _clip));
            _graph.Play();
        }

        private void DestroyGraph()
        {
            if (_graph.IsValid()) _graph.Destroy();
        }

        private void EnsureDriver()
        {
            if (_driver != null) return;
            _image = GetComponent<Image>();
            var driverObject = new GameObject("ClipDriver");
            driverObject.transform.SetParent(transform, false);
            _driver = driverObject.AddComponent<SpriteRenderer>();
            _driver.enabled = false;
            _animator = driverObject.AddComponent<Animator>();
            _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;   // Renderer tắt nên không bao giờ "visible"
            _animator.fireEvents = false;
        }
    }
}
