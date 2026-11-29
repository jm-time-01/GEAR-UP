
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;


public class RepairPrototypeController : MonoBehaviour
{
    private Canvas canvas;
    private RectTransform root;

    private GameObject menuPanel;
    private GameObject batteryPanel;
    private GameObject tirePanel;
    private GameObject resultPanel;

    private TMP_Text instructionText;
    private TMP_Text timerText;

    private bool repairRunning;
    private float startTime;
    private int errors;

    private int totalPoints;
    private int rewardMoney;
    private int rewardXP;

    private readonly Color navy = new Color(0.055f, 0.09f, 0.16f);
    private readonly Color panelBlue = new Color(0.10f, 0.16f, 0.25f);
    private readonly Color blue = new Color(0.12f, 0.55f, 0.95f);
    private readonly Color cyan = new Color(0.15f, 0.85f, 0.95f);
    private readonly Color yellow = new Color(1f, 0.72f, 0.12f);
    private readonly Color red = new Color(0.95f, 0.20f, 0.25f);
    private readonly Color green = new Color(0.15f, 0.8f, 0.43f);
    private readonly Color white = Color.white;

    private Image positiveLine;
    private Image negativeLine;

    private RectTransform positiveHandle;
    private RectTransform negativeHandle;

    private RectTransform positiveTerminal;
    private RectTransform negativeTerminal;

    private Vector2 positiveOrigin;
    private Vector2 negativeOrigin;

    private bool positiveConnected;
    private bool negativeConnected;
    private bool draggingPositive;
    private bool draggingNegative;

    private Image[] nuts = new Image[4];
    private RectTransform[] nutRects = new RectTransform[4];
    private float[] nutRotation = new float[4];
    private bool[] nutFinished = new bool[4];

    private int finishedNuts;
    private bool tightening;
    private bool wheelRemoved;
    private bool wheelInstalled;

    private RectTransform wheelBody;
    private RectTransform replacementWheel;
    private Vector2 wheelStartPosition;
    private Vector2 replacementStartPosition;
    private Vector2 dragStartPosition;
    private bool draggingWheel;
    private bool draggingReplacement;
    private float wheelDragDistance;

    private const float NUT_ROTATION_REQUIRED = 280f;
    private const float WHEEL_DRAG_REQUIRED = 170f;

    private void Start()
    {
        CreateEventSystem();
        CreateCanvas();
        CreateMenu();
    }

    private void Update()
    {
        if (repairRunning && timerText != null)
        {
            timerText.text = "TEMPO  " + FormatTime(Time.time - startTime);
        }
    }

    private void CreateEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
            return;

        GameObject obj = new GameObject(
            "EventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule)
        );
    }

    private void CreateCanvas()
    {
        GameObject obj = new GameObject(
            "RepairPrototypeCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = obj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        root = MakeRect(obj.transform, "Root",
            new Vector2(1920, 1080), Vector2.zero);

        MakeImage(root, "Background", Vector2.zero,
            new Vector2(1920, 1080), navy);
    }

    private RectTransform MakeRect(
        Transform parent,
        string name,
        Vector2 size,
        Vector2 position)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        return rect;
    }

    private Image MakeImage(
        Transform parent,
        string name,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        RectTransform rect = MakeRect(parent, name, size, position);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private TMP_Text MakeText(
        Transform parent,
        string name,
        string value,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        RectTransform rect = MakeRect(parent, name, size, position);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();

        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.raycastTarget = false;

        if (TMP_Settings.defaultFontAsset != null)
            text.font = TMP_Settings.defaultFontAsset;

        return text;
    }

    private Button MakeButton(
        Transform parent,
        string name,
        string label,
        Vector2 position,
        Vector2 size,
        Color color,
        UnityEngine.Events.UnityAction action)
    {
        RectTransform rect = MakeRect(parent, name, size, position);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        MakeText(rect, "Label", label, Vector2.zero,
            size, 24, white);

        return button;
    }

    private GameObject MakeScreen(string name)
    {
        RectTransform rect = MakeRect(root, name,
            new Vector2(1120, 790), Vector2.zero);

        MakeImage(rect, "Card", Vector2.zero,
            new Vector2(1120, 790), panelBlue);

        MakeImage(rect, "TopAccent", new Vector2(0, 382),
            new Vector2(1120, 12), cyan);

        return rect.gameObject;
    }

    private void HideScreens()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (batteryPanel != null) batteryPanel.SetActive(false);
        if (tirePanel != null) tirePanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void CreateMenu()
    {
        menuPanel = MakeScreen("MainMenu");

        MakeText(menuPanel.transform, "Logo",
            "GEAR UP",
            new Vector2(0, 275), new Vector2(850, 110),
            76, yellow);

        MakeText(menuPanel.transform, "Subtitle",
            "REPAIR LAB  //  OFICINA DE TESTES",
            new Vector2(0, 195), new Vector2(850, 55),
            25, cyan);

        MakeButton(menuPanel.transform, "BatteryButton",
            "🔋  REPARAR BATERIA",
            new Vector2(0, 65), new Vector2(500, 105),
            blue, StartBattery);

        MakeButton(menuPanel.transform, "TireButton",
            "🛞  TROCAR PNEU",
            new Vector2(0, -75), new Vector2(500, 105),
            new Color(0.12f, 0.58f, 0.37f), StartTire);

        MakeText(menuPanel.transform, "Footer",
            "PROTÓTIPO INTERATIVO  •  VERSÃO 02",
            new Vector2(0, -300), new Vector2(850, 45),
            19, new Color(0.65f, 0.75f, 0.85f));
    }

    private void StartService()
    {
        errors = 0;
        startTime = Time.time;
        repairRunning = true;
    }

    private void CreateHeader(Transform parent, string title)
    {
        MakeText(parent, "Title", title,
            new Vector2(0, 315), new Vector2(950, 65),
            40, yellow);

        timerText = MakeText(parent, "Timer",
            "TEMPO  00:00",
            new Vector2(0, 260), new Vector2(500, 40),
            23, cyan);
    }

    // BATERIA

    private void StartBattery()
    {
        HideScreens();
        if (batteryPanel != null) Destroy(batteryPanel);

        batteryPanel = MakeScreen("BatteryMinigame");
        StartService();

        positiveConnected = false;
        negativeConnected = false;
        draggingPositive = false;
        draggingNegative = false;

        CreateHeader(batteryPanel.transform, "DESAFIO: BATERIA");

        instructionText = MakeText(
            batteryPanel.transform,
            "Instruction",
            "ARRASTE O CABO VERMELHO ATÉ O TERMINAL POSITIVO",
            new Vector2(0, 205),
            new Vector2(950, 55),
            23, white
        );

        MakeImage(batteryPanel.transform, "BatteryShadow",
            new Vector2(0, -8), new Vector2(500, 230),
            new Color(0.025f, 0.04f, 0.07f));

        MakeImage(batteryPanel.transform, "BatteryBody",
            new Vector2(0, 8), new Vector2(470, 210),
            new Color(0.19f, 0.28f, 0.38f));

        MakeImage(batteryPanel.transform, "BatteryStripe",
            new Vector2(0, 72), new Vector2(470, 18), yellow);

        MakeText(batteryPanel.transform, "BatteryBrand",
            "GEAR POWER  |  12V",
            new Vector2(0, 5), new Vector2(420, 75),
            35, white);

        MakeText(batteryPanel.transform, "BatteryDetails",
            "AUTOMOTIVE BATTERY",
            new Vector2(0, -60), new Vector2(400, 40),
            18, cyan);

        positiveTerminal = MakeRect(
            batteryPanel.transform,
            "PositiveTerminal",
            new Vector2(100, 50),
            new Vector2(-130, 145)
        );

        Image posImage = positiveTerminal.gameObject.AddComponent<Image>();
        posImage.color = red;

        MakeText(positiveTerminal, "PositiveLabel", "+",
            Vector2.zero, new Vector2(100, 50), 34, white);

        negativeTerminal = MakeRect(
            batteryPanel.transform,
            "NegativeTerminal",
            new Vector2(100, 50),
            new Vector2(130, 145)
        );

        Image negImage = negativeTerminal.gameObject.AddComponent<Image>();
        negImage.color = new Color(0.12f, 0.16f, 0.22f);

        MakeText(negativeTerminal, "NegativeLabel", "-",
            Vector2.zero, new Vector2(100, 50), 34, white);

        positiveOrigin = new Vector2(-300, -190);
        negativeOrigin = new Vector2(300, -190);

        positiveLine = MakeImage(
            batteryPanel.transform, "RedCable",
            positiveOrigin, new Vector2(1, 16), red
        );

        negativeLine = MakeImage(
            batteryPanel.transform, "BlackCable",
            negativeOrigin, new Vector2(1, 16),
            new Color(0.02f, 0.025f, 0.035f)
        );

        positiveHandle = MakeCableHandle(
            "RedCableHandle", positiveOrigin, red, true
        );

        negativeHandle = MakeCableHandle(
            "BlackCableHandle", negativeOrigin,
            new Color(0.02f, 0.025f, 0.035f), false
        );

        MakeText(batteryPanel.transform, "RedLabel",
            "CABO POSITIVO",
            new Vector2(-300, -250), new Vector2(260, 35),
            19, red);

        MakeText(batteryPanel.transform, "BlackLabel",
            "CABO NEGATIVO",
            new Vector2(300, -250), new Vector2(260, 35),
            19, cyan);

        MakeButton(batteryPanel.transform, "Back",
            "VOLTAR AO MENU",
            new Vector2(0, -330), new Vector2(300, 65),
            blue, BackToMenu);
    }

    private RectTransform MakeCableHandle(
        string name,
        Vector2 position,
        Color color,
        bool isPositive)
    {
        RectTransform rect = MakeRect(
            batteryPanel.transform, name,
            new Vector2(75, 75), position
        );

        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;

        MakeText(rect, "CableSymbol",
            isPositive ? "+" : "-",
            Vector2.zero, new Vector2(75, 75),
            34, white);

        EventTrigger trigger = rect.gameObject.AddComponent<EventTrigger>();

        AddTrigger(trigger, EventTriggerType.BeginDrag,
            data => BeginCableDrag(isPositive));

        AddTrigger(trigger, EventTriggerType.Drag,
            data => DragCable(isPositive, (PointerEventData)data));

        AddTrigger(trigger, EventTriggerType.EndDrag,
            data => EndCableDrag(isPositive, (PointerEventData)data));

        return rect;
    }

    private void AddTrigger(
        EventTrigger trigger,
        EventTriggerType eventType,
        Action<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = eventType;
        entry.callback.AddListener(data => callback(data));
        trigger.triggers.Add(entry);
    }

    private void BeginCableDrag(bool positive)
    {
        if (positive && !positiveConnected)
            draggingPositive = true;

        if (!positive && positiveConnected && !negativeConnected)
            draggingNegative = true;
    }

    private void DragCable(bool positive, PointerEventData data)
    {
        if (positive && draggingPositive)
        {
            MoveHandle(positiveHandle, data.position);
            DrawCable(positiveLine, positiveOrigin, data.position);
        }
        else if (!positive && draggingNegative)
        {
            MoveHandle(negativeHandle, data.position);
            DrawCable(negativeLine, negativeOrigin, data.position);
        }
    }

    private void MoveHandle(RectTransform handle, Vector2 screenPosition)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            batteryPanel.GetComponent<RectTransform>(),
            screenPosition, null, out Vector2 local))
        {
            handle.anchoredPosition = local;
        }
    }

    private void DrawCable(Image line, Vector2 origin, Vector2 screenPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            batteryPanel.GetComponent<RectTransform>(),
            screenPosition, null, out Vector2 destination);

        Vector2 direction = destination - origin;

        line.rectTransform.anchoredPosition = (origin + destination) / 2f;
        line.rectTransform.sizeDelta = new Vector2(direction.magnitude, 16);
        line.rectTransform.localRotation = Quaternion.Euler(
            0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg
        );
    }

    private void EndCableDrag(bool positive, PointerEventData data)
    {
        if (positive && draggingPositive)
        {
            draggingPositive = false;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                positiveTerminal, data.position, null))
            {
                positiveConnected = true;
                ConnectCable(positiveLine, positiveHandle,
                    positiveOrigin, positiveTerminal);

                instructionText.text =
                    "POSITIVO CONECTADO! AGORA ARRASTE O CABO PRETO.";
                instructionText.color = green;
            }
            else
            {
                errors++;
                ResetCable(positiveLine, positiveHandle, positiveOrigin);
                instructionText.text =
                    "OPS! TENTE CONECTAR NO TERMINAL POSITIVO.";
                instructionText.color = yellow;
            }
        }
        else if (!positive && draggingNegative)
        {
            draggingNegative = false;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                negativeTerminal, data.position, null))
            {
                negativeConnected = true;
                ConnectCable(negativeLine, negativeHandle,
                    negativeOrigin, negativeTerminal);

                instructionText.text = "BATERIA CONECTADA!";
                instructionText.color = green;
                FinishRepair();
            }
            else
            {
                errors++;
                ResetCable(negativeLine, negativeHandle, negativeOrigin);
                instructionText.text =
                    "OPS! TENTE CONECTAR NO TERMINAL NEGATIVO.";
                instructionText.color = yellow;
            }
        }
    }

    private void ConnectCable(
        Image line,
        RectTransform handle,
        Vector2 origin,
        RectTransform terminal)
    {
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(
            null, terminal.position);

        DrawCable(line, origin, screen);
        MoveHandle(handle, screen);
        handle.GetComponent<Image>().raycastTarget = false;
    }

    private void ResetCable(
        Image line,
        RectTransform handle,
        Vector2 origin)
    {
        handle.anchoredPosition = origin;
        line.rectTransform.anchoredPosition = origin;
        line.rectTransform.sizeDelta = new Vector2(1, 16);
    }

    // PNEU

    private void StartTire()
    {
        HideScreens();
        if (tirePanel != null) Destroy(tirePanel);

        tirePanel = MakeScreen("TireMinigame");
        StartService();

        finishedNuts = 0;
        tightening = false;
        wheelRemoved = false;
        wheelInstalled = false;
        draggingWheel = false;
        draggingReplacement = false;

        Array.Clear(nutRotation, 0, nutRotation.Length);
        Array.Clear(nutFinished, 0, nutFinished.Length);

        CreateHeader(tirePanel.transform, "DESAFIO: TROCA DE PNEU");

        instructionText = MakeText(
            tirePanel.transform,
            "Instruction",
            "SEGURE E ARRASTE OS PARAFUSOS PARA GIRÁ-LOS",
            new Vector2(0, 205), new Vector2(950, 55),
            23, white
        );

        CreateWheelVisual();

        MakeButton(tirePanel.transform, "Back",
            "VOLTAR AO MENU",
            new Vector2(0, -330), new Vector2(300, 65),
            blue, BackToMenu);
    }

    private void CreateWheelVisual()
    {
        wheelBody = MakeRect(
            tirePanel.transform,
            "Wheel",
            new Vector2(350, 350),
            new Vector2(0, 10)
        );

        Image wheelImage = wheelBody.gameObject.AddComponent<Image>();
        wheelImage.color = new Color(0.055f, 0.07f, 0.09f);

        MakeImage(wheelBody, "Rim",
            Vector2.zero, new Vector2(245, 245),
            new Color(0.48f, 0.56f, 0.65f));

        MakeImage(wheelBody, "RimInner",
            Vector2.zero, new Vector2(155, 155),
            new Color(0.16f, 0.22f, 0.30f));

        MakeText(wheelBody, "WheelBrand",
            "GEAR",
            Vector2.zero, new Vector2(145, 65),
            31, yellow);

        wheelStartPosition = wheelBody.anchoredPosition;

        Vector2[] positions =
        {
            new Vector2(-65, 65),
            new Vector2(65, 65),
            new Vector2(-65, -65),
            new Vector2(65, -65)
        };

        for (int i = 0; i < 4; i++)
        {
            int index = i;

            nutRects[i] = MakeRect(
                tirePanel.transform,
                "LugNut_" + i,
                new Vector2(54, 54),
                positions[i]
            );

            nuts[i] = nutRects[i].gameObject.AddComponent<Image>();
            nuts[i].color = yellow;

            MakeText(nutRects[i], "NutSymbol",
                "✦", Vector2.zero,
                new Vector2(54, 54), 28, navy);

            EventTrigger trigger =
                nutRects[i].gameObject.AddComponent<EventTrigger>();

            AddTrigger(trigger, EventTriggerType.BeginDrag,
                data => BeginNutDrag(index));

            AddTrigger(trigger, EventTriggerType.Drag,
                data => DragNut(index, (PointerEventData)data));

            AddTrigger(trigger, EventTriggerType.EndDrag,
                data => EndNutDrag(index));
        }

        EventTrigger wheelTrigger =
            wheelBody.gameObject.AddComponent<EventTrigger>();

        AddTrigger(wheelTrigger, EventTriggerType.BeginDrag,
            data => BeginWheelDrag((PointerEventData)data));

        AddTrigger(wheelTrigger, EventTriggerType.Drag,
            data => DragWheel((PointerEventData)data));

        AddTrigger(wheelTrigger, EventTriggerType.EndDrag,
            data => EndWheelDrag());

        // Os textos e detalhes decorativos não devem bloquear o arrasto.
        foreach (Graphic graphic in wheelBody.GetComponentsInChildren<Graphic>())
        {
            if (graphic.gameObject != wheelBody.gameObject &&
                !graphic.gameObject.name.StartsWith("LugNut"))
                graphic.raycastTarget = false;
        }
    }
    private void EndNutDrag(int index)
    {
        // O arraste da porca terminou.
        // A rotação acumulada já foi processada durante DragNut().
        // O índice identifica qual parafuso foi solto.
        if (index < 0 || index >= nutFinished.Length)
            return;
    }

    private void BeginNutDrag(int index)
    {
        if (!wheelInstalled && !wheelRemoved)
        {
            if (tightening || nutFinished[index])
                return;
        }
        else if (!wheelInstalled || !tightening || nutFinished[index])
        {
            return;
        }

        instructionText.text = tightening
            ? "GIRE PARA APERTAR O PARAFUSO!"
            : "GIRE PARA SOLTAR O PARAFUSO!";
    }

    private void DragNut(int index, PointerEventData data)
    {
        if (!wheelInstalled && !wheelRemoved && !tightening)
        {
            RotateNut(index, data.delta.x, false);
        }
        else if (wheelInstalled && tightening)
        {
            RotateNut(index, data.delta.x, true);
        }
    }

    private void RotateNut(int index, float delta, bool tighteningDirection)
    {
        if (nutFinished[index])
            return;

        float direction = tighteningDirection ? -1f : 1f;

        nutRotation[index] += Mathf.Abs(delta);
        nutRects[index].Rotate(0, 0, delta * direction);

        float progress = Mathf.Clamp01(
            nutRotation[index] / NUT_ROTATION_REQUIRED
        );

        nuts[index].color = Color.Lerp(
            yellow, green, progress
        );

        if (nutRotation[index] >= NUT_ROTATION_REQUIRED)
        {
            nutFinished[index] = true;
            finishedNuts++;

            nuts[index].color = green;
            instructionText.text =
                "PARAFUSOS: " + finishedNuts + "/4";

            if (finishedNuts == 4 && !tightening)
            {
                instructionText.text =
                    "TODOS SOLTOS! AGORA ARRASTE A RODA PARA FORA.";
                EnableWheelRemoval();
            }
            else if (finishedNuts == 4 && tightening)
            {
                instructionText.text = "PNEU INSTALADO COM SUCESSO!";
                FinishRepair();
            }
        }
    }

    private void EnableWheelRemoval()
    {
        wheelBody.GetComponent<Image>().color = yellow;
        instructionText.text =
            "SEGURE E ARRASTE A RODA PARA A DIREITA PARA RETIRÁ-LA.";
    }

    private void BeginWheelDrag(PointerEventData data)
    {
        if (finishedNuts < 4 || wheelRemoved || wheelInstalled)
            return;

        draggingWheel = true;
        wheelDragDistance = 0;
        dragStartPosition = wheelBody.anchoredPosition;
    }

    private void DragWheel(PointerEventData data)
    {
        if (!draggingWheel)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            tirePanel.GetComponent<RectTransform>(),
            data.position, null, out Vector2 local
        );

        wheelBody.anchoredPosition = local;
        wheelDragDistance = Vector2.Distance(
            dragStartPosition, local
        );
    }

    private void EndWheelDrag()
    {
        if (!draggingWheel)
            return;

        draggingWheel = false;

        if (wheelDragDistance >= WHEEL_DRAG_REQUIRED)
        {
            wheelRemoved = true;
            wheelBody.gameObject.SetActive(false);
            CreateReplacementWheel();

            instructionText.text =
                "RODA RETIRADA! ARRASTE A NOVA RODA PARA O CENTRO.";
        }
        else
        {
            wheelBody.anchoredPosition = wheelStartPosition;
        }
    }

    private void CreateReplacementWheel()
    {
        replacementWheel = MakeRect(
            tirePanel.transform,
            "ReplacementWheel",
            new Vector2(260, 260),
            new Vector2(330, -180)
        );

        Image image = replacementWheel.gameObject.AddComponent<Image>();
        image.color = new Color(0.10f, 0.65f, 0.42f);

        MakeText(replacementWheel, "NewWheelLabel",
            "NOVA\nRODA",
            Vector2.zero, new Vector2(220, 120),
            28, white);

        replacementStartPosition = replacementWheel.anchoredPosition;

        EventTrigger trigger =
            replacementWheel.gameObject.AddComponent<EventTrigger>();

        AddTrigger(trigger, EventTriggerType.BeginDrag,
            data => BeginReplacementDrag());

        AddTrigger(trigger, EventTriggerType.Drag,
            data => DragReplacement((PointerEventData)data));

        AddTrigger(trigger, EventTriggerType.EndDrag,
            data => EndReplacementDrag((PointerEventData)data));
    }

    private void BeginReplacementDrag()
    {
        if (wheelInstalled)
            return;

        draggingReplacement = true;
    }

    private void DragReplacement(PointerEventData data)
    {
        if (!draggingReplacement)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            tirePanel.GetComponent<RectTransform>(),
            data.position, null, out Vector2 local
        );

        replacementWheel.anchoredPosition = local;
    }

    private void EndReplacementDrag(PointerEventData data)
    {
        if (!draggingReplacement)
            return;

        draggingReplacement = false;

        if (Vector2.Distance(
            replacementWheel.anchoredPosition,
            wheelStartPosition) < 180f)
        {
            InstallReplacementWheel();
        }
        else
        {
            replacementWheel.anchoredPosition =
                replacementStartPosition;
        }
    }

    private void InstallReplacementWheel()
    {
        wheelInstalled = true;
        tightening = true;
        finishedNuts = 0;

        replacementWheel.gameObject.SetActive(false);
        wheelBody.gameObject.SetActive(true);
        wheelBody.anchoredPosition = wheelStartPosition;

        wheelBody.GetComponent<Image>().color =
            new Color(0.055f, 0.07f, 0.09f);

        for (int i = 0; i < 4; i++)
        {
            nutFinished[i] = false;
            nutRotation[i] = 0;

            nuts[i].color = yellow;
            nutRects[i].localRotation = Quaternion.identity;
        }

        instructionText.text =
            "RODA INSTALADA! AGORA GIRE OS QUATRO PARAFUSOS PARA APERTAR.";
    }

    // RESULTADO

    private void FinishRepair()
    {
        repairRunning = false;

        float elapsed = Time.time - startTime;

        totalPoints = Mathf.Max(
            100,
            1000 - errors * 100 - Mathf.RoundToInt(elapsed * 3)
        );

        rewardMoney = 100 + totalPoints / 10;
        rewardXP = 20 + totalPoints / 50;

        HideScreens();

        if (resultPanel != null)
            Destroy(resultPanel);

        resultPanel = MakeScreen("ResultScreen");

        string rating =
            totalPoints >= 850 ? "MECÂNICO DE OURO" :
            totalPoints >= 600 ? "MUITO BOM" :
            totalPoints >= 350 ? "BOM TRABALHO" : "SERVIÇO CONCLUÍDO";

        MakeText(resultPanel.transform, "ResultTitle",
            "SERVIÇO CONCLUÍDO!",
            new Vector2(0, 265), new Vector2(900, 85),
            48, green);

        MakeText(resultPanel.transform, "Rating",
            rating,
            new Vector2(0, 185), new Vector2(850, 55),
            31, yellow);

        MakeText(resultPanel.transform, "Details",
            "PONTUAÇÃO: " + totalPoints +
            "\nTEMPO: " + FormatTime(elapsed) +
            "\nERROS: " + errors +
            "\n\nDINHEIRO: R$ " + rewardMoney +
            "\nEXPERIÊNCIA: " + rewardXP + " XP",
            new Vector2(0, -5), new Vector2(800, 320),
            29, white);

        MakeButton(resultPanel.transform, "MenuButton",
            "VOLTAR AO MENU",
            new Vector2(0, -270), new Vector2(350, 75),
            blue, BackToMenu);
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        return minutes.ToString("00") + ":" +
               seconds.ToString("00");
    }

    private void BackToMenu()
    {
        repairRunning = false;
        HideScreens();

        if (menuPanel != null)
            menuPanel.SetActive(true);
    }
}
