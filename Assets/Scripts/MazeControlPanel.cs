using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Syncs the right-side control panel UI (dropdown, sliders, toggles) with MazeController.
/// Assign references in the Inspector; callbacks update the controller when the user changes the UI.
/// </summary>
public class MazeControlPanel : MonoBehaviour
{
    public MazeController MazeController;
    public Dropdown AlgorithmDropdown;
    public Slider WidthSlider;
    public Slider HeightSlider;
    public Slider StepDelaySlider;
    public Text WidthValueText;
    public Text HeightValueText;
    public Text StepDelayValueText;
    public Toggle AnimateToggle;
    public Toggle UseRandomSeedToggle;
    public Text SeedValueText;

    private const int MinSize = 11;
    private const int MaxSize = 61;
    private const float MinStepDelay = 0.01f;
    private const float MaxStepDelay = 0.5f;
    private static readonly string[] AlgorithmOptions = { "Depth-First Search", "Prim's Algorithm", "Cellular Automata" };

    private void Start()
    {
        if (MazeController == null)
            return;

        EnsureAlgorithmOptions();
        SyncControllerToUI();
        RefreshSliderValueLabels();
        ApplyAlgorithmDropdownColors();
        RefreshSeedLabel();

        if (AlgorithmDropdown != null)
            AlgorithmDropdown.onValueChanged.AddListener(OnAlgorithmChanged);
        if (WidthSlider != null)
            WidthSlider.onValueChanged.AddListener(OnWidthChanged);
        if (HeightSlider != null)
            HeightSlider.onValueChanged.AddListener(OnHeightChanged);
        if (StepDelaySlider != null)
            StepDelaySlider.onValueChanged.AddListener(OnStepDelayChanged);
        if (AnimateToggle != null)
            AnimateToggle.onValueChanged.AddListener(OnAnimateChanged);
        if (UseRandomSeedToggle != null)
            UseRandomSeedToggle.onValueChanged.AddListener(OnUseRandomSeedChanged);
    }

    private void Update()
    {
        RefreshSeedLabel();
    }

    private void ApplyAlgorithmDropdownColors()
    {
        if (AlgorithmDropdown == null) return;
        if (AlgorithmDropdown.captionText != null)
            AlgorithmDropdown.captionText.color = Color.black;
        if (AlgorithmDropdown.itemText != null)
            AlgorithmDropdown.itemText.color = Color.black;
        foreach (Text t in AlgorithmDropdown.GetComponentsInChildren<Text>(true))
            t.color = Color.black;
    }

    private void EnsureAlgorithmOptions()
    {
        if (AlgorithmDropdown == null)
            return;

        bool needsRefresh = AlgorithmDropdown.options.Count != AlgorithmOptions.Length;
        if (!needsRefresh)
        {
            for (int i = 0; i < AlgorithmOptions.Length; i++)
            {
                if (AlgorithmDropdown.options[i].text != AlgorithmOptions[i])
                {
                    needsRefresh = true;
                    break;
                }
            }
        }

        if (needsRefresh)
        {
            AlgorithmDropdown.options.Clear();
            foreach (string option in AlgorithmOptions)
                AlgorithmDropdown.options.Add(new Dropdown.OptionData(option));
            AlgorithmDropdown.RefreshShownValue();
        }
    }

    private void SyncControllerToUI()
    {
        if (AlgorithmDropdown != null)
            AlgorithmDropdown.value = Mathf.Clamp(MazeController.AlgorithmIndex, 0, 2);
        if (WidthSlider != null)
            WidthSlider.value = Mathf.Clamp(MazeController.Width, MinSize, MaxSize);
        if (HeightSlider != null)
            HeightSlider.value = Mathf.Clamp(MazeController.Height, MinSize, MaxSize);
        if (StepDelaySlider != null)
            StepDelaySlider.value = Mathf.Clamp(MazeController.StepDelay, MinStepDelay, MaxStepDelay);
        if (AnimateToggle != null)
            AnimateToggle.isOn = MazeController.Animate;
        if (UseRandomSeedToggle != null)
            UseRandomSeedToggle.isOn = MazeController.UseRandomSeed;
        RefreshSliderValueLabels();
        RefreshSeedLabel();
    }

    private void RefreshSliderValueLabels()
    {
        if (WidthValueText != null && WidthSlider != null)
            WidthValueText.text = Mathf.RoundToInt(WidthSlider.value).ToString();
        if (HeightValueText != null && HeightSlider != null)
            HeightValueText.text = Mathf.RoundToInt(HeightSlider.value).ToString();
        if (StepDelayValueText != null && StepDelaySlider != null)
            StepDelayValueText.text = StepDelaySlider.value.ToString("F2");
    }

    private void OnAlgorithmChanged(int value)
    {
        if (MazeController != null)
            MazeController.SetAlgorithmIndex(value);
    }

    private void OnWidthChanged(float value)
    {
        int v = Mathf.RoundToInt(value);
        if (MazeController != null)
            MazeController.Width = v;
        if (WidthValueText != null)
            WidthValueText.text = v.ToString();
    }

    private void OnHeightChanged(float value)
    {
        int v = Mathf.RoundToInt(value);
        if (MazeController != null)
            MazeController.Height = v;
        if (HeightValueText != null)
            HeightValueText.text = v.ToString();
    }

    private void OnStepDelayChanged(float value)
    {
        if (MazeController != null)
            MazeController.StepDelay = value;
        if (StepDelayValueText != null)
            StepDelayValueText.text = value.ToString("F2");
    }

    private void OnAnimateChanged(bool value)
    {
        if (MazeController != null)
            MazeController.Animate = value;
    }

    private void OnUseRandomSeedChanged(bool value)
    {
        if (MazeController != null)
            MazeController.UseRandomSeed = value;
    }

    private void RefreshSeedLabel()
    {
        if (SeedValueText == null || MazeController == null)
            return;

        SeedValueText.text = "Seed: " + MazeController.Seed.ToString();
    }
}
