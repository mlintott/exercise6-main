using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.Events;

/// <summary>
/// Menu item to set up the maze scene in one click. Creates Grid/Tilemap, MazeController with both generators,
/// and a Canvas with a Regenerate button. You still need to create two Tiles (Create > 2D > Tiles > Tile)
/// and assign Wall Tile and Floor Tile on the TilemapMazeRenderer.
/// </summary>
public static class MazeSetupEditor
{
    [MenuItem("Maze/Setup Maze Scene")]
    public static void SetupMazeScene()
    {
        // 1. Grid + Tilemap (same as GameObject > 2D Object > Tilemap > Rectangular)
        GameObject gridGo = new GameObject("Grid");
        Grid grid = gridGo.AddComponent<Grid>();
        GameObject tilemapGo = new GameObject("Tilemap");
        tilemapGo.transform.SetParent(gridGo.transform, false);
        Tilemap tilemap = tilemapGo.AddComponent<Tilemap>();
        tilemapGo.AddComponent<TilemapRenderer>();
        TilemapMazeRenderer mazeRenderer = tilemapGo.AddComponent<TilemapMazeRenderer>();
        mazeRenderer.Tilemap = tilemap;

        // 2. MazeController with generator children
        GameObject controllerGo = new GameObject("MazeController");
        MazeController controller = controllerGo.AddComponent<MazeController>();

        GameObject dfsGo = new GameObject("DFS Generator");
        dfsGo.transform.SetParent(controllerGo.transform, false);
        MazeDFSGenerator dfsGen = dfsGo.AddComponent<MazeDFSGenerator>();

        GameObject primGo = new GameObject("Prim Generator");
        primGo.transform.SetParent(controllerGo.transform, false);
        MazePrimGenerator primGen = primGo.AddComponent<MazePrimGenerator>();

        GameObject caGo = new GameObject("CA Generator");
        caGo.transform.SetParent(controllerGo.transform, false);
        MazeCAGenerator caGen = caGo.AddComponent<MazeCAGenerator>();

        controller.TilemapMazeRenderer = mazeRenderer;
        controller.Generator1 = dfsGen;
        controller.Generator2 = primGen;
        controller.Generator3 = caGen;
        // Assign Main Camera so it centers on the maze when playing
        Camera mainCam = Object.FindObjectOfType<Camera>();
        if (mainCam != null)
            controller.CameraToCenter = mainCam;

        // 3. Canvas + Right-side Control Panel
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        GameObject panelGo;
        Dropdown dropdown;
        Slider widthSlider, heightSlider, stepDelaySlider;
        Text widthValueText, heightValueText, stepDelayValueText, seedValueText;
        Toggle animateToggle, useRandomSeedToggle;
        Button button;
        CreateControlPanelUnder(canvasGo.transform, controller, out panelGo, out dropdown, out widthSlider, out heightSlider, out stepDelaySlider, out widthValueText, out heightValueText, out stepDelayValueText, out animateToggle, out useRandomSeedToggle, out seedValueText, out button);

        MazeControlPanel controlPanel = panelGo.AddComponent<MazeControlPanel>();
        controlPanel.MazeController = controller;
        controlPanel.AlgorithmDropdown = dropdown;
        controlPanel.WidthSlider = widthSlider;
        controlPanel.HeightSlider = heightSlider;
        controlPanel.StepDelaySlider = stepDelaySlider;
        controlPanel.WidthValueText = widthValueText;
        controlPanel.HeightValueText = heightValueText;
        controlPanel.StepDelayValueText = stepDelayValueText;
        controlPanel.AnimateToggle = animateToggle;
        controlPanel.UseRandomSeedToggle = useRandomSeedToggle;
        controlPanel.SeedValueText = seedValueText;

        // EventSystem (required for UI)
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();
        }

        Selection.activeGameObject = controllerGo;
        EditorGUIUtility.PingObject(controllerGo);
        Debug.Log("Maze scene set up. Create two Tiles (Right-click in Project > Create > 2D > Tiles > Tile), then assign Wall Tile and Floor Tile on the Tilemap's TilemapMazeRenderer.");
    }

    [MenuItem("Maze/Repair Control Panel")]
    public static void RepairControlPanel()
    {
        MazeController controller = Object.FindObjectOfType<MazeController>();
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (controller == null)
        {
            Debug.LogError("Maze/Repair Control Panel: No MazeController in scene. Run Maze > Setup Maze Scene first.");
            return;
        }
        if (canvas == null)
        {
            Debug.LogError("Maze/Repair Control Panel: No Canvas in scene. Run Maze > Setup Maze Scene first.");
            return;
        }

        Transform canvasTransform = canvas.transform;
        Transform existingPanel = canvasTransform.Find("Control Panel");
        bool panelMissing = existingPanel == null;
        bool panelIncomplete = !panelMissing && (
            existingPanel.Find("Algorithm Dropdown") == null ||
            existingPanel.Find("Width Slider") == null ||
            existingPanel.Find("Height Slider") == null ||
            existingPanel.Find("Step Delay Slider") == null);

        if (panelMissing || panelIncomplete)
        {
            if (existingPanel != null)
                Object.DestroyImmediate(existingPanel.gameObject);

            GameObject panelGo;
            Dropdown dropdown;
            Slider widthSlider, heightSlider, stepDelaySlider;
            Text widthValueText, heightValueText, stepDelayValueText, seedValueText;
            Toggle animateToggle, useRandomSeedToggle;
            Button button;
            CreateControlPanelUnder(canvasTransform, controller, out panelGo, out dropdown, out widthSlider, out heightSlider, out stepDelaySlider, out widthValueText, out heightValueText, out stepDelayValueText, out animateToggle, out useRandomSeedToggle, out seedValueText, out button);

            MazeControlPanel controlPanel = panelGo.GetComponent<MazeControlPanel>();
            if (controlPanel == null)
                controlPanel = panelGo.AddComponent<MazeControlPanel>();
            controlPanel.MazeController = controller;
            controlPanel.AlgorithmDropdown = dropdown;
            controlPanel.WidthSlider = widthSlider;
            controlPanel.HeightSlider = heightSlider;
            controlPanel.StepDelaySlider = stepDelaySlider;
            controlPanel.WidthValueText = widthValueText;
            controlPanel.HeightValueText = heightValueText;
            controlPanel.StepDelayValueText = stepDelayValueText;
            controlPanel.AnimateToggle = animateToggle;
            controlPanel.UseRandomSeedToggle = useRandomSeedToggle;
            controlPanel.SeedValueText = seedValueText;

            Selection.activeGameObject = panelGo;
            EditorGUIUtility.PingObject(panelGo);
            Debug.Log("Control panel repaired. Algorithm dropdown and sliders are now available.");
        }
        else
        {
            Debug.Log("Control panel already has all controls. No repair needed.");
        }
    }

    private static void CreateControlPanelUnder(Transform parent, MazeController controller,
        out GameObject panelGo, out Dropdown dropdown, out Slider widthSlider, out Slider heightSlider, out Slider stepDelaySlider,
        out Text widthValueText, out Text heightValueText, out Text stepDelayValueText,
        out Toggle animateToggle, out Toggle useRandomSeedToggle, out Text seedValueText, out Button regenerateButton)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Color labelColor = new Color(1f, 1f, 1f);
        float rowHeight = 24f;
        float spacing = 2f;
        float padding = 10f;

        panelGo = new GameObject("Control Panel");
        panelGo.transform.SetParent(parent, false);
        RectTransform panelRect = panelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.75f, 0f);
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = new Vector2(10f, 10f);
        panelRect.offsetMax = new Vector2(-10f, -10f);
        panelGo.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 0.92f);

        GameObject contentGo = new GameObject("Content");
        contentGo.transform.SetParent(panelGo.transform, false);
        RectTransform contentRect = contentGo.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.offsetMin = new Vector2(padding, padding);
        contentRect.offsetMax = new Vector2(-padding, -padding);

        VerticalLayoutGroup layout = contentGo.AddComponent<VerticalLayoutGroup>();
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        layout.spacing = spacing;
        layout.padding = new RectOffset(0, 0, 0, 0);
        ContentSizeFitter fitter = contentGo.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        DefaultControls.Resources resources = new DefaultControls.Resources();

        GameObject AddLabel(string name, string text, Transform p)
        {
            var go = new GameObject(name);
            go.transform.SetParent(p, false);
            var rt = go.AddComponent<RectTransform>();
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = rowHeight;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = font;
            t.fontSize = 11;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = labelColor;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            return go;
        }

        void ApplyLayoutElement(GameObject go, float preferredHeight)
        {
            var le = go.GetComponent<LayoutElement>();
            if (le == null)
                le = go.AddComponent<LayoutElement>();
            le.preferredHeight = preferredHeight;
        }

        /// <summary>Replaces the default Slider with SliderNoArrowKeys so arrow keys don't change the value. Returns the new Slider reference.</summary>
        Slider ReplaceSliderWithNoArrowKeys(GameObject sliderGo)
        {
            Slider oldSlider = sliderGo.GetComponent<Slider>();
            if (oldSlider == null) return null;
            var fillRect = oldSlider.fillRect;
            var handleRect = oldSlider.handleRect;
            float minValue = oldSlider.minValue;
            float maxValue = oldSlider.maxValue;
            float value = oldSlider.value;
            bool wholeNumbers = oldSlider.wholeNumbers;
            Object.DestroyImmediate(oldSlider);
            var newSlider = sliderGo.AddComponent<SliderNoArrowKeys>();
            newSlider.fillRect = fillRect;
            newSlider.handleRect = handleRect;
            newSlider.minValue = minValue;
            newSlider.maxValue = maxValue;
            newSlider.value = value;
            newSlider.wholeNumbers = wholeNumbers;
            return newSlider;
        }

        void ApplySliderColors(GameObject sliderGo)
        {
            var slider = sliderGo.GetComponent<Slider>();
            if (slider == null) return;
            var bg = sliderGo.transform.Find("Background");
            if (bg != null)
            {
                var bgImage = bg.GetComponent<Image>();
                if (bgImage != null)
                    bgImage.color = new Color(0.22f, 0.22f, 0.22f);
            }
            if (slider.fillRect != null)
            {
                var fillImage = slider.fillRect.GetComponent<Image>();
                if (fillImage != null)
                    fillImage.color = new Color(0.2f, 0.5f, 0.9f);
            }
            if (slider.handleRect != null)
            {
                var handleImage = slider.handleRect.GetComponent<Image>();
                if (handleImage != null)
                    handleImage.color = Color.white;
            }
        }

        void ApplyToggleColors(GameObject toggleGo)
        {
            var toggle = toggleGo.GetComponent<Toggle>();
            if (toggle == null) return;
            if (toggle.graphic != null)
                toggle.graphic.color = new Color(0.2f, 0.7f, 0.2f);
            if (toggle.targetGraphic != null && toggle.targetGraphic is Image bg)
                bg.color = new Color(0.9f, 0.9f, 0.9f);
        }

        Text AddSliderValueText(Transform parent, string name, string initialValue, Font font, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 18f;
            var t = go.AddComponent<Text>();
            t.text = initialValue;
            t.font = font;
            t.fontSize = 11;
            t.alignment = TextAnchor.MiddleRight;
            t.color = color;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            return t;
        }

        AddLabel("Algorithm Label", "Algorithm", contentGo.transform);
        GameObject dropdownGo = DefaultControls.CreateDropdown(resources);
        dropdownGo.name = "Algorithm Dropdown";
        dropdownGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(dropdownGo, 28f);
        dropdown = dropdownGo.GetComponent<Dropdown>();
        dropdown.options.Clear();
        dropdown.options.Add(new Dropdown.OptionData("Depth-First Search"));
        dropdown.options.Add(new Dropdown.OptionData("Prim's Algorithm"));
        dropdown.options.Add(new Dropdown.OptionData("Cellular Automata"));
        if (dropdown.captionText != null)
        {
            dropdown.captionText.font = font;
            dropdown.captionText.color = Color.black;
            RectTransform captionRect = dropdown.captionText.GetComponent<RectTransform>();
            if (captionRect != null)
            {
                captionRect.anchorMin = Vector2.zero;
                captionRect.anchorMax = Vector2.one;
                captionRect.offsetMin = new Vector2(10f, 2f);
                captionRect.offsetMax = new Vector2(-25f, -2f);
            }
        }
        if (dropdown.itemText != null)
        {
            dropdown.itemText.font = font;
            dropdown.itemText.color = Color.black;
        }
        dropdown.RefreshShownValue();
        foreach (Text t in dropdownGo.GetComponentsInChildren<Text>(true))
        {
            t.color = Color.black;
        }

        AddLabel("Width Label", "Width", contentGo.transform);
        GameObject widthSliderGo = DefaultControls.CreateSlider(resources);
        widthSliderGo.name = "Width Slider";
        widthSliderGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(widthSliderGo, rowHeight);
        widthSlider = widthSliderGo.GetComponent<Slider>();
        widthSlider.minValue = 11f;
        widthSlider.maxValue = 61f;
        widthSlider.value = 32f;
        widthSlider.wholeNumbers = true;
        widthSlider = ReplaceSliderWithNoArrowKeys(widthSliderGo);
        ApplySliderColors(widthSliderGo);
        widthValueText = AddSliderValueText(contentGo.transform, "Width Value", "32", font, labelColor);

        AddLabel("Height Label", "Height", contentGo.transform);
        GameObject heightSliderGo = DefaultControls.CreateSlider(resources);
        heightSliderGo.name = "Height Slider";
        heightSliderGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(heightSliderGo, rowHeight);
        heightSlider = heightSliderGo.GetComponent<Slider>();
        heightSlider.minValue = 11f;
        heightSlider.maxValue = 61f;
        heightSlider.value = 32f;
        heightSlider.wholeNumbers = true;
        heightSlider = ReplaceSliderWithNoArrowKeys(heightSliderGo);
        ApplySliderColors(heightSliderGo);
        heightValueText = AddSliderValueText(contentGo.transform, "Height Value", "32", font, labelColor);

        AddLabel("Step Delay Label", "Step Delay", contentGo.transform);
        GameObject stepDelaySliderGo = DefaultControls.CreateSlider(resources);
        stepDelaySliderGo.name = "Step Delay Slider";
        stepDelaySliderGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(stepDelaySliderGo, rowHeight);
        stepDelaySlider = stepDelaySliderGo.GetComponent<Slider>();
        stepDelaySlider.minValue = 0.01f;
        stepDelaySlider.maxValue = 0.5f;
        stepDelaySlider.value = 0.01f;
        stepDelaySlider.wholeNumbers = false;
        stepDelaySlider = ReplaceSliderWithNoArrowKeys(stepDelaySliderGo);
        ApplySliderColors(stepDelaySliderGo);
        stepDelayValueText = AddSliderValueText(contentGo.transform, "Step Delay Value", "0.01", font, labelColor);

        GameObject animateToggleGo = DefaultControls.CreateToggle(resources);
        animateToggleGo.name = "Animate Toggle";
        animateToggleGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(animateToggleGo, rowHeight);
        animateToggle = animateToggleGo.GetComponent<Toggle>();
        animateToggle.isOn = true;
        var animateLabel = animateToggleGo.GetComponentInChildren<Text>();
        if (animateLabel != null)
        {
            animateLabel.text = "Animate";
            animateLabel.font = font;
            animateLabel.color = labelColor;
        }
        ApplyToggleColors(animateToggleGo);

        GameObject useRandomSeedToggleGo = DefaultControls.CreateToggle(resources);
        useRandomSeedToggleGo.name = "Use Random Seed Toggle";
        useRandomSeedToggleGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(useRandomSeedToggleGo, rowHeight);
        useRandomSeedToggle = useRandomSeedToggleGo.GetComponent<Toggle>();
        useRandomSeedToggle.isOn = true;
        var seedLabel = useRandomSeedToggleGo.GetComponentInChildren<Text>();
        if (seedLabel != null)
        {
            seedLabel.text = "Use Random Seed";
            seedLabel.font = font;
            seedLabel.color = labelColor;
        }
        ApplyToggleColors(useRandomSeedToggleGo);

        GameObject buttonGo = DefaultControls.CreateButton(resources);
        buttonGo.name = "Regenerate Button";
        buttonGo.transform.SetParent(contentGo.transform, false);
        ApplyLayoutElement(buttonGo, 32f);
        regenerateButton = buttonGo.GetComponent<Button>();
        var buttonText = buttonGo.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.text = "Regenerate";
            buttonText.font = font;
        }
        UnityEventTools.AddPersistentListener(regenerateButton.onClick, new UnityAction(controller.Regenerate));

        GameObject seedLabelGo = AddLabel("Seed Label", "Seed: " + controller.Seed.ToString(), contentGo.transform);
        var seedText = seedLabelGo.GetComponent<Text>();
        seedValueText = seedText;
    }

    private static GameObject CreateSlider(Transform parent, string name, Font font, float padding, ref float y, float min, float max, float defaultValue, bool wholeNumbers)
    {
        float rowHeight = 28f;
        float spacing = 8f;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.offsetMin = new Vector2(padding, 0f);
        rt.offsetMax = new Vector2(-padding, 0f);
        rt.sizeDelta = new Vector2(0f, rowHeight);
        y -= rowHeight + spacing;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = new Color(0.15f, 0.15f, 0.2f);
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        var fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRect.offsetMin = new Vector2(5f, 0f);
        fillAreaRect.offsetMax = new Vector2(-5f, 0f);
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.2f, 0.5f, 0.8f);
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(go.transform, false);
        var handleAreaRect = handleArea.AddComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(10f, 0f);
        handleAreaRect.offsetMax = new Vector2(-10f, 0f);
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        var handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(20f, 20f);
        handle.AddComponent<Image>().color = Color.white;
        Slider slider = go.AddComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = defaultValue;
        slider.wholeNumbers = wholeNumbers;
        return go;
    }

    private static GameObject CreateToggle(Transform parent, string name, string labelText, Font font, float padding, ref float y)
    {
        float rowHeight = 28f;
        float spacing = 8f;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.offsetMin = new Vector2(padding, 0f);
        rt.offsetMax = new Vector2(-padding, 0f);
        rt.sizeDelta = new Vector2(0f, rowHeight);
        y -= rowHeight + spacing;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 0.5f);
        bgRect.anchorMax = new Vector2(0f, 0.5f);
        bgRect.pivot = new Vector2(0f, 0.5f);
        bgRect.anchoredPosition = Vector2.zero;
        bgRect.sizeDelta = new Vector2(20f, 20f);
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.25f);
        GameObject check = new GameObject("Checkmark");
        check.transform.SetParent(bg.transform, false);
        var checkRect = check.AddComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.offsetMin = Vector2.zero;
        checkRect.offsetMax = Vector2.zero;
        Toggle toggle = go.AddComponent<Toggle>();
        toggle.targetGraphic = bgImage;
        toggle.graphic = check.AddComponent<Image>();
        GameObject labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(28f, 0f);
        labelRect.offsetMax = new Vector2(-5f, 0f);
        Text label = labelGo.AddComponent<Text>();
        label.text = labelText;
        label.font = font;
        label.fontSize = 12;
        label.color = new Color(0.9f, 0.9f, 0.9f);
        return go;
    }

    [MenuItem("Maze/Setup Player and Win UI")]
    public static void SetupPlayerAndWinUI()
    {
        MazeController controller = Object.FindObjectOfType<MazeController>();
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        if (controller == null)
        {
            Debug.LogError("Maze/Setup Player and Win UI: No MazeController in scene. Run Maze > Setup Maze Scene first.");
            return;
        }
        if (canvas == null)
        {
            Debug.LogError("Maze/Setup Player and Win UI: No Canvas in scene. Run Maze > Setup Maze Scene first.");
            return;
        }

        // 1. Player with SpriteRenderer and PlayerController
        GameObject playerGo = new GameObject("Player");
        playerGo.transform.position = new Vector3(1.5f, 1.5f, 0f);
        playerGo.transform.localScale = new Vector3(2f, 2f, 1f);
        SpriteRenderer sr = playerGo.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 10;
        sr.color = new Color(0.5f, 0f, 0f);
        Sprite defaultSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        if (defaultSprite != null)
            sr.sprite = defaultSprite;
        PlayerController playerController = playerGo.AddComponent<PlayerController>();
        playerController.MazeController = controller;

        // 2. Win Panel under Canvas (hidden by default)
        GameObject winPanelGo = new GameObject("Win Panel");
        winPanelGo.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = winPanelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        Image panelImage = winPanelGo.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.7f);
        winPanelGo.SetActive(false);

        GameObject winTextGo = new GameObject("You Win Text");
        winTextGo.transform.SetParent(winPanelGo.transform, false);
        RectTransform winTextRect = winTextGo.AddComponent<RectTransform>();
        winTextRect.anchorMin = new Vector2(0.5f, 0.6f);
        winTextRect.anchorMax = new Vector2(0.5f, 0.6f);
        winTextRect.pivot = new Vector2(0.5f, 0.5f);
        winTextRect.anchoredPosition = Vector2.zero;
        winTextRect.sizeDelta = new Vector2(400f, 80f);
        Text winText = winTextGo.AddComponent<Text>();
        winText.text = "You Win";
        winText.alignment = TextAnchor.MiddleCenter;
        winText.fontSize = 48;
        winText.color = Color.white;
        winText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject playAgainButtonGo = new GameObject("Play Again Button");
        playAgainButtonGo.transform.SetParent(winPanelGo.transform, false);
        RectTransform playAgainRect = playAgainButtonGo.AddComponent<RectTransform>();
        playAgainRect.anchorMin = new Vector2(0.5f, 0.35f);
        playAgainRect.anchorMax = new Vector2(0.5f, 0.35f);
        playAgainRect.pivot = new Vector2(0.5f, 0.5f);
        playAgainRect.anchoredPosition = Vector2.zero;
        playAgainRect.sizeDelta = new Vector2(160f, 40f);
        Button playAgainButton = playAgainButtonGo.AddComponent<Button>();
        Image playAgainImage = playAgainButtonGo.AddComponent<Image>();
        playAgainImage.color = new Color(0.2f, 0.6f, 0.2f);
        GameObject playAgainTextGo = new GameObject("Text");
        playAgainTextGo.transform.SetParent(playAgainButtonGo.transform, false);
        RectTransform playAgainTextRect = playAgainTextGo.AddComponent<RectTransform>();
        playAgainTextRect.anchorMin = Vector2.zero;
        playAgainTextRect.anchorMax = Vector2.one;
        playAgainTextRect.offsetMin = Vector2.zero;
        playAgainTextRect.offsetMax = Vector2.zero;
        Text playAgainText = playAgainTextGo.AddComponent<Text>();
        playAgainText.text = "Play Again";
        playAgainText.alignment = TextAnchor.MiddleCenter;
        playAgainText.color = Color.white;
        playAgainText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        playAgainText.fontSize = 18;

        // 3. WinUI on Canvas and wire references
        WinUI winUI = canvas.gameObject.GetComponent<WinUI>();
        if (winUI == null)
            winUI = canvas.gameObject.AddComponent<WinUI>();
        winUI.MazeController = controller;
        winUI.WinPanel = winPanelGo;
        winUI.ResetButton = playAgainButton;

        playerController.WinUI = winUI;

        Selection.activeGameObject = playerGo;
        EditorGUIUtility.PingObject(playerGo);
        Debug.Log("Player and Win UI set up. Assign a Sprite to the Player's SpriteRenderer if the player is not visible. Create a Goal Tile and assign it on the Tilemap's Tilemap Maze Renderer.");
    }
}
