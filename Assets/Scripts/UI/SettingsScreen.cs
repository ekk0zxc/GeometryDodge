using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>Music / SFX volume, fullscreen, resolution, controls and progress reset.</summary>
    public class SettingsScreen : UIScreen
    {
        Slider musicSlider, sfxSlider;
        Text musicValue, sfxValue, fullscreenLabel, resolutionLabel, resetLabel;
        List<Vector2Int> resolutions;
        int resolutionIndex;
        bool resetArmed;
        float lastSfxPreview;

        const float LabelWidth = 340f;
        const float RowWidth = 1000f;

        protected override void OnBuild()
        {
            Image bg = UIFactory.CreateImage(transform, "Background", ColorPalette.Background);
            UIFactory.Stretch(bg.rectTransform);

            RectTransform card = UIFactory.CreateCard(transform, 1120f, 960f);
            card.GetComponent<VerticalLayoutGroup>().spacing = 16f;

            Text title = UIFactory.CreateText(card, "SETTINGS", 72, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(title, 4f);
            UIFactory.SetSize(title, RowWidth, 90f);

            // Music volume
            RectTransform row = UIFactory.CreateRow(card, RowWidth, 60f, 24f);
            Label(row, "Music Volume");
            musicSlider = UIFactory.CreateSlider(row, SettingsManager.MusicVolume, ColorPalette.ButtonBlue, OnMusicChanged);
            UIFactory.SetSize(musicSlider, 500f, 44f);
            musicValue = Value(row);

            // Sound effects volume
            row = UIFactory.CreateRow(card, RowWidth, 60f, 24f);
            Label(row, "Sound Effects");
            sfxSlider = UIFactory.CreateSlider(row, SettingsManager.SfxVolume, ColorPalette.ButtonBlue, OnSfxChanged);
            UIFactory.SetSize(sfxSlider, 500f, 44f);
            sfxValue = Value(row);

            // Fullscreen toggle
            row = UIFactory.CreateRow(card, RowWidth, 70f, 24f);
            Label(row, "Fullscreen");
            Button fullscreen = UIFactory.CreateButton(row, "", ColorPalette.ButtonGray, ToggleFullscreen, 30);
            UIFactory.SetSize(fullscreen, 200f, 64f);
            fullscreenLabel = UIFactory.ButtonLabel(fullscreen);

            // Resolution picker
            row = UIFactory.CreateRow(card, RowWidth, 70f, 16f);
            Label(row, "Resolution");
            UIFactory.SetSize(UIFactory.CreateButton(row, "<", ColorPalette.ButtonGray, () => StepResolution(-1), 34), 64f, 64f);
            resolutionLabel = UIFactory.CreateText(row, "", 32, Color.white);
            UIFactory.SetSize(resolutionLabel, 230f, 64f);
            UIFactory.SetSize(UIFactory.CreateButton(row, ">", ColorPalette.ButtonGray, () => StepResolution(1), 34), 64f, 64f);
            UIFactory.SetSize(UIFactory.CreateButton(row, "APPLY", ColorPalette.ButtonBlue, ApplyResolution, 28), 150f, 64f);

            // Controls
            Text controlsTitle = UIFactory.CreateText(card, "CONTROLS", 36, ColorPalette.ButtonYellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.SetSize(controlsTitle, RowWidth, 50f);
            Text controls = UIFactory.CreateText(card,
                "Move:  W A S D  or  Arrow Keys\n" +
                "Pause:  Esc  or  P          Restart level:  R\n" +
                "Collect every yellow coin, avoid the blue dots, then reach the green finish.\n" +
                "Checkpoints save your position and the coins you have so far.",
                28, ColorPalette.TextDim);
            UIFactory.SetSize(controls, RowWidth, 150f);

            // Bottom buttons
            row = UIFactory.CreateRow(card, RowWidth, 84f, 24f);
            row.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            Button reset = UIFactory.CreateButton(row, "RESET PROGRESS", ColorPalette.ButtonRed, ResetProgress, 28);
            UIFactory.SetSize(reset, 340f, 76f);
            resetLabel = UIFactory.ButtonLabel(reset);
            UIFactory.SetSize(UIFactory.CreateButton(row, "BACK", ColorPalette.ButtonGreen, () => ui.CloseSettings()), 300f, 76f);
        }

        void Label(Transform row, string text)
        {
            Text t = UIFactory.CreateText(row, text, 34, Color.white, TextAnchor.MiddleLeft);
            UIFactory.SetSize(t, LabelWidth, 60f);
        }

        Text Value(Transform row)
        {
            Text t = UIFactory.CreateText(row, "", 32, ColorPalette.TextDim, TextAnchor.MiddleLeft);
            UIFactory.SetSize(t, 110f, 60f);
            return t;
        }

        protected override void OnShow()
        {
            musicSlider.SetValueWithoutNotify(SettingsManager.MusicVolume);
            sfxSlider.SetValueWithoutNotify(SettingsManager.SfxVolume);
            UpdateVolumeLabels();
            fullscreenLabel.text = SettingsManager.Fullscreen ? "ON" : "OFF";

            resolutions = SettingsManager.GetResolutions();
            Vector2Int current = SettingsManager.CurrentResolution();
            resolutionIndex = resolutions.IndexOf(current);
            if (resolutionIndex < 0)
            {
                resolutions.Add(current);
                resolutionIndex = resolutions.Count - 1;
            }
            UpdateResolutionLabel();

            resetArmed = false;
            resetLabel.text = "RESET PROGRESS";
        }

        void OnMusicChanged(float value)
        {
            SettingsManager.SetMusicVolume(value);
            UpdateVolumeLabels();
        }

        void OnSfxChanged(float value)
        {
            SettingsManager.SetSfxVolume(value);
            UpdateVolumeLabels();
            // Short preview so the player hears the new volume (not on every tiny drag step).
            if (Time.unscaledTime - lastSfxPreview > 0.25f && AudioManager.Instance != null)
            {
                lastSfxPreview = Time.unscaledTime;
                AudioManager.Instance.PlayCoin();
            }
        }

        void UpdateVolumeLabels()
        {
            musicValue.text = Mathf.RoundToInt(SettingsManager.MusicVolume * 100f) + "%";
            sfxValue.text = Mathf.RoundToInt(SettingsManager.SfxVolume * 100f) + "%";
        }

        void ToggleFullscreen()
        {
            SettingsManager.SetFullscreen(!SettingsManager.Fullscreen);
            fullscreenLabel.text = SettingsManager.Fullscreen ? "ON" : "OFF";
        }

        void StepResolution(int direction)
        {
            resolutionIndex = (resolutionIndex + direction + resolutions.Count) % resolutions.Count;
            UpdateResolutionLabel();
        }

        void UpdateResolutionLabel()
        {
            Vector2Int r = resolutions[resolutionIndex];
            resolutionLabel.text = r.x + " x " + r.y;
        }

        void ApplyResolution()
        {
            Vector2Int r = resolutions[resolutionIndex];
            SettingsManager.SetResolution(r.x, r.y); // has no visible effect inside the Unity editor
        }

        void ResetProgress()
        {
            if (!resetArmed)
            {
                resetArmed = true;
                resetLabel.text = "CLICK AGAIN";
                return;
            }
            ProgressManager.ResetAll();
            resetArmed = false;
            resetLabel.text = "PROGRESS RESET";
        }
    }
}
