using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Base class for every screen (main menu, settings, HUD...).
    /// Each screen builds its own UI once in OnBuild and refreshes in OnShow.
    /// </summary>
    public abstract class UIScreen : MonoBehaviour
    {
        protected UIManager ui;

        public bool IsVisible { get { return gameObject.activeSelf; } }

        public void Build(UIManager manager)
        {
            ui = manager;
            OnBuild();
        }

        public void Show()
        {
            gameObject.SetActive(true);
            OnShow();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        protected abstract void OnBuild();
        protected virtual void OnShow() { }

        protected static GameManager Game { get { return GameManager.Instance; } }
    }
}
