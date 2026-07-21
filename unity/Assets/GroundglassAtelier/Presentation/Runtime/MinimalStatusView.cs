using System;
using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Demo;
using GroundglassAtelier.Ports.View;
using GroundglassAtelier.Presentation.Rendering;
using TMPro;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Runtime
{
    /// <summary>
    /// A deliberately small, head-locked readout. It communicates state and
    /// capability truth without becoming the visual subject of the instrument.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MinimalStatusView : MonoBehaviour
    {
        private const string DefaultClearCue =
            "Groundglass Atelier\nBefore one learns to draw, one first learns to look.\nPress A to enter the Atelier.";
        private const string RestoreClearCue =
            "Clear View\nThe instrument has withdrawn.\nPress A to restore controls.";
        private const string RegularFontResource =
            "GroundglassAtelier/Fonts/EBGaramond-Regular-SDF";
        private const string MediumFontResource =
            "GroundglassAtelier/Fonts/EBGaramond-Medium-SDF";
        private static readonly Vector3 RestingPanelPosition = new Vector3(0f, -0.22f, 0.95f);
        // Keep Tools close to the visual centre so the Y shortcut never opens
        // in the far-left periphery. The panel remains slightly below the
        // horizon to preserve the artist's working view.
        private static readonly Vector3 ToolsPanelPosition = new Vector3(0.08f, -0.16f, 0.95f);
        private TextMeshPro titleText;
        private TextMeshPro bodyText;
        private TextMeshPro clearCue;
        private GameObject panelVisual;
        private GameObject clearCuePanelVisual;
        private GroundglassAppController app;
        private DemoDirector demo;
        private QuestPassthroughService passthrough;
        private string currentInstrument = "Direct View";
        private string currentStep = "Untreated passthrough";
        private string latestStatus = "Ready";
        private bool menuVisible;
        private bool instrumentNoteVisible;
        private InstrumentNote instrumentNote;
        private int menuSelection;
        private string[] menuItems = new string[0];
        private Mesh panelMesh;
        private Material panelMaterial;
        private Mesh clearCuePanelMesh;
        private Material clearCuePanelMaterial;
        private GameObject dividerVisual;
        private Mesh dividerMesh;
        private Material dividerMaterial;
        private TMP_FontAsset regularFontAsset;
        private TMP_FontAsset mediumFontAsset;

        public bool IsClearCueVisible => clearCue != null && clearCue.gameObject.activeSelf;
        public bool IsMainPanelVisible => panelVisual != null && panelVisual.activeSelf;
        public bool IsTitleVisible => titleText != null && titleText.gameObject.activeSelf;
        public bool IsBodyVisible => bodyText != null && bodyText.gameObject.activeSelf;
        public bool IsClearCuePanelVisible => clearCuePanelVisual != null && clearCuePanelVisual.activeSelf;
        public string ClearCueText => clearCue == null ? string.Empty : clearCue.text;
        public string TitleText => titleText == null ? string.Empty : titleText.text;
        public string BodyText => bodyText == null ? string.Empty : bodyText.text;
        public Vector2 TitlePivot =>
            titleText == null ? Vector2.zero : titleText.rectTransform.pivot;
        public Vector2 BodyPivot =>
            bodyText == null ? Vector2.zero : bodyText.rectTransform.pivot;
        public float TitleFontSize => titleText == null ? 0f : titleText.fontSize;
        public float BodyFontSize => bodyText == null ? 0f : bodyText.fontSize;
        public Vector3 PanelLocalPosition => transform.localPosition;

        public void Initialize(
            Transform head,
            GroundglassAppController controller,
            DemoDirector director,
            QuestPassthroughService passthroughService)
        {
            app = controller;
            demo = director;
            passthrough = passthroughService;

            transform.SetParent(head, false);
            transform.localPosition = RestingPanelPosition;
            transform.localRotation = Quaternion.identity;
            BuildVisuals();

            if (app != null) app.StatusChanged += OnStatusChanged;
            if (app != null) app.ClearViewChanged += OnClearViewChanged;
            if (demo != null) demo.StepChanged += OnDemoStepChanged;
            if (passthrough != null) passthrough.StatusChanged += OnPassthroughChanged;
            Refresh();
            ApplyClearViewState(app != null && app.IsClearViewLatched, string.Empty);
        }

        public void SetCurrentInstrument(string label)
        {
            currentInstrument = string.IsNullOrWhiteSpace(label) ? "Direct View" : label;
            Refresh();
        }

        public void SetInstrumentMenu(bool visible, int selection, string[] items)
        {
            instrumentNoteVisible = false;
            menuVisible = visible;
            menuItems = items ?? new string[0];
            menuSelection = menuItems.Length == 0 ? 0 : Mathf.Clamp(selection, 0, menuItems.Length - 1);
            transform.localPosition = menuVisible ? ToolsPanelPosition : RestingPanelPosition;
            ApplyPanelLayout(menuVisible);
            Refresh();
        }

        public void ShowInstrumentNote(InstrumentNote note)
        {
            instrumentNote = note;
            instrumentNoteVisible = true;
            menuVisible = false;
            transform.localPosition = ToolsPanelPosition;
            ApplyInstrumentNoteLayout();
            Refresh();
        }

        public void ShowStatus(string message)
        {
            if (!string.IsNullOrWhiteSpace(message)) latestStatus = message;
            Refresh();
        }

        public void ShowClearCue(string message)
        {
            if (clearCue == null || string.IsNullOrWhiteSpace(message)) return;
            clearCue.text = "Clear View\n" + Wrap(message, 46);
        }

        private void BuildVisuals()
        {
            if (titleText != null) return;
            EnsureTypography();

            var panel = new GameObject("Quiet Status Ground");
            panelVisual = panel;
            panel.transform.SetParent(transform, false);
            var filter = panel.AddComponent<MeshFilter>();
            var renderer = panel.AddComponent<MeshRenderer>();
            panelMesh = BuildQuad(0.64f, 0.25f);
            filter.sharedMesh = panelMesh;
            renderer.sortingOrder = 10;

            var shader = Shader.Find("Groundglass Atelier/Quiet Line");
            if (shader != null)
            {
                panelMaterial = new Material(shader) { name = "Quiet Status Ground (Runtime)" };
                var colour = GroundglassTheme.TransparentSmoke;
                colour.a = 0.78f;
                panelMaterial.color = colour;
                renderer.sharedMaterial = panelMaterial;
            }

            var clearPanel = new GameObject("Clear View Ground");
            clearCuePanelVisual = clearPanel;
            clearPanel.transform.SetParent(transform, false);
            var clearFilter = clearPanel.AddComponent<MeshFilter>();
            var clearRenderer = clearPanel.AddComponent<MeshRenderer>();
            clearCuePanelMesh = BuildQuad(0.72f, 0.29f);
            clearFilter.sharedMesh = clearCuePanelMesh;
            clearRenderer.sortingOrder = 10;
            if (shader != null)
            {
                clearCuePanelMaterial = new Material(shader) { name = "Clear View Ground (Runtime)" };
                var clearColour = GroundglassTheme.TransparentSmoke;
                clearColour.a = 0.90f;
                clearCuePanelMaterial.color = clearColour;
                clearRenderer.sharedMaterial = clearCuePanelMaterial;
            }
            clearCuePanelVisual.SetActive(false);

            dividerVisual = new GameObject("Atelier Divider");
            dividerVisual.transform.SetParent(transform, false);
            dividerVisual.transform.localPosition = new Vector3(0f, 0.054f, -0.0045f);
            var dividerFilter = dividerVisual.AddComponent<MeshFilter>();
            var dividerRenderer = dividerVisual.AddComponent<MeshRenderer>();
            dividerMesh = BuildQuad(0.52f, 0.0015f);
            dividerFilter.sharedMesh = dividerMesh;
            dividerRenderer.sortingOrder = 15;
            if (shader != null)
            {
                dividerMaterial = new Material(shader) { name = "Atelier Divider (Runtime)" };
                var dividerColour = GroundglassTheme.RawUmber;
                dividerColour.a = 0.72f;
                dividerMaterial.color = dividerColour;
                dividerRenderer.sharedMaterial = dividerMaterial;
            }

            titleText = CreateText("Title", new Vector3(-0.29f, 0.094f, -0.004f), 204f, mediumFontAsset);
            titleText.color = GroundglassTheme.WarmIvory;
            bodyText = CreateText("Body", new Vector3(-0.29f, 0.040f, -0.005f), 156f, regularFontAsset);
            bodyText.color = GroundglassTheme.SoftChalk;
            clearCue = CreateText("Clear View Cue", new Vector3(-0.32f, 0.098f, -0.005f), 184f, mediumFontAsset);
            clearCue.color = GroundglassTheme.WarmPaper;
            clearCue.text = DefaultClearCue;
            clearCue.gameObject.SetActive(false);
        }

        private void EnsureTypography()
        {
            if (regularFontAsset != null && mediumFontAsset != null) return;

            regularFontAsset = Resources.Load<TMP_FontAsset>(RegularFontResource);
            mediumFontAsset = Resources.Load<TMP_FontAsset>(MediumFontResource);
            if (regularFontAsset == null || mediumFontAsset == null)
                throw new InvalidOperationException(
                    "Serialized EB Garamond SDF resources are missing.");

            ValidateFontAsset(regularFontAsset, "Regular");
            ValidateFontAsset(mediumFontAsset, "Medium");
        }

        private static void ValidateFontAsset(TMP_FontAsset asset, string style)
        {
            var atlas = asset.atlasTextures;
            if (asset.material == null ||
                atlas == null ||
                atlas.Length == 0 ||
                atlas[0] == null ||
                atlas[0].width <= 1 ||
                asset.characterTable == null ||
                asset.characterTable.Count == 0)
            {
                throw new InvalidOperationException(
                    "EB Garamond " + style + " SDF has no renderable serialized atlas.");
            }
        }

        private TextMeshPro CreateText(
            string label,
            Vector3 localPosition,
            float fontSize,
            TMP_FontAsset fontAsset)
        {
            var child = new GameObject(label);
            child.SetActive(false);
            var text = child.AddComponent<TextMeshPro>();
            var rect = text.rectTransform;
            rect.SetParent(transform, false);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(760f, 540f);
            rect.localPosition = localPosition;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one * 0.0011f;
            text.font = fontAsset;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.fontSize = fontSize;
            text.richText = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.margin = Vector4.zero;
            var renderer = text.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sortingOrder = 20;
            child.SetActive(true);
            return text;
        }

        private void Refresh()
        {
            if (titleText == null || bodyText == null) return;
            titleText.text = instrumentNoteVisible
                ? "Notes  /  " + instrumentNote.Title
                : "Groundglass Atelier  /  " + (menuVisible ? "Tools" : currentInstrument);

            if (instrumentNoteVisible)
            {
                bodyText.text = Wrap(instrumentNote.DisplayText, 48) +
                                "\n\nA or X Return  /  Y Close";
                return;
            }

            if (menuVisible)
            {
                bodyText.text = BuildMenuText();
                return;
            }

            bodyText.text =
                Wrap(currentStep, 48) + "\n" +
                Wrap(latestStatus, 48) + "\n\n" +
                ControlHint(currentInstrument);
        }

        private string BuildMenuText()
        {
            var text = string.Empty;
            for (var index = 0; index < menuItems.Length; index++)
                text += menuItems[index] + (index == menuSelection ? "  \u2014" : string.Empty) + "\n";

            var choice = (InstrumentChoice)Mathf.Clamp(menuSelection, 0, 7);
            var notesControl = InstrumentNotesCatalog.TryGet(choice, out _)
                ? "  /  X Notes"
                : string.Empty;
            return text + "\n" + Wrap(MenuHint(menuSelection), 48) +
                   "\nLeft stick Browse  /  A Choose" + notesControl + "  /  Y Close";
        }

        private static string ControlHint(string instrument)
        {
            switch (instrument)
            {
                case "Place Study":
                    return "Right stick Move  /  Left stick Scale or turn\n" +
                           "Right grip Fine  /  A Fix  /  X Begin Again  /  Menu Cancel";
                case "Working View":
                    return "Right trigger Show Study  /  B Clear View  /  Y Tools";
                case "Set Ground":
                    return "A Mark  /  X Undo  /  Menu Cancel or accept";
                case "Mural":
                    return "Right stick Select section  /  Right trigger Show Study\n" +
                           "B Clear View  /  Y Tools";
                case "Combined Optics":
                    return "Right stick Adjust or choose layer  /  Right trigger Show Study\n" +
                           "B Clear View  /  Y Tools";
                case "Camera Lucida":
                case "Camera Obscura":
                case "Claude Glass":
                    return "Right stick Adjust  /  Right trigger Show Study\n" +
                           "B Clear View  /  Y Tools";
                default:
                    return "A Continue  /  X Return  /  Y Tools  /  B Clear View";
            }
        }

        private static string MenuHint(int selection)
        {
            switch ((InstrumentChoice)Mathf.Clamp(selection, 0, 7))
            {
                case InstrumentChoice.SetGround: return "Register the A2 drawing surface.";
                case InstrumentChoice.StudyPlacement: return "Move, scale and rotate the Study.";
                case InstrumentChoice.CameraLucida: return "A light reference for placement and proportion.";
                case InstrumentChoice.CameraObscura:
                    return "The 3 × 3 guide follows the rule-of-thirds tradition of framed optical composition.";
                case InstrumentChoice.ClaudeGlassFrozen: return "Compare the Study as simplified values.";
                case InstrumentChoice.CombinedOptics: return "Use the optical layers together.";
                case InstrumentChoice.Mural:
                    return "Historic squaring transfers a design section by section; six near-square sections aid comparison.";
                default: return "Let the instrument withdraw.";
            }
        }

        private void ApplyPanelLayout(bool expanded)
        {
            if (panelMesh == null || titleText == null || bodyText == null) return;
            SetQuadDimensions(panelMesh, expanded ? 0.78f : 0.64f, expanded ? 0.50f : 0.25f);
            titleText.transform.localPosition = expanded
                ? new Vector3(-0.35f, 0.224f, -0.004f)
                : new Vector3(-0.29f, 0.094f, -0.004f);
            bodyText.transform.localPosition = expanded
                ? new Vector3(-0.35f, 0.158f, -0.005f)
                : new Vector3(-0.29f, 0.040f, -0.005f);
            bodyText.fontSize = expanded ? 168f : 156f;
            if (dividerVisual != null)
                dividerVisual.transform.localPosition = new Vector3(0f, expanded ? 0.159f : 0.054f, -0.0045f);
            if (dividerMesh != null)
                SetQuadDimensions(dividerMesh, expanded ? 0.70f : 0.56f, 0.0015f);
        }

        private void ApplyInstrumentNoteLayout()
        {
            if (panelMesh == null || titleText == null || bodyText == null) return;
            SetQuadDimensions(panelMesh, 0.82f, 0.64f);
            titleText.transform.localPosition = new Vector3(-0.37f, 0.292f, -0.004f);
            bodyText.transform.localPosition = new Vector3(-0.37f, 0.218f, -0.005f);
            bodyText.fontSize = 156f;
            if (dividerVisual != null)
                dividerVisual.transform.localPosition = new Vector3(0f, 0.248f, -0.0045f);
            if (dividerMesh != null)
                SetQuadDimensions(dividerMesh, 0.74f, 0.0015f);
        }

        private static void SetQuadDimensions(Mesh mesh, float width, float height)
        {
            var halfWidth = width * 0.5f;
            var halfHeight = height * 0.5f;
            mesh.vertices = new[]
            {
                new Vector3(-halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, -halfHeight, 0f),
                new Vector3(-halfWidth, -halfHeight, 0f)
            };
            mesh.RecalculateBounds();
        }

        private static string Wrap(string value, int width)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length <= width) return value ?? string.Empty;
            var remaining = value.Trim();
            var result = string.Empty;
            while (remaining.Length > width)
            {
                var breakAt = remaining.LastIndexOf(' ', width);
                if (breakAt <= 0) breakAt = width;
                result += remaining.Substring(0, breakAt).TrimEnd() + "\n";
                remaining = remaining.Substring(breakAt).TrimStart();
            }
            return result + remaining;
        }

        private static Mesh BuildQuad(float width, float height)
        {
            var halfWidth = width * 0.5f;
            var halfHeight = height * 0.5f;
            var mesh = new Mesh { name = "Quiet Status Ground" };
            mesh.vertices = new[]
            {
                new Vector3(-halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, halfHeight, 0f),
                new Vector3(halfWidth, -halfHeight, 0f),
                new Vector3(-halfWidth, -halfHeight, 0f)
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            return mesh;
        }

        private void OnStatusChanged(string message)
        {
            ShowStatus(message);
        }

        private void OnDemoStepChanged(DemoStep step, string label)
        {
            currentStep = label;
            Refresh();
        }

        private void OnPassthroughChanged(PassthroughStatus status)
        {
            if (status != null)
                latestStatus = string.IsNullOrWhiteSpace(status.Reason)
                    ? "Passthrough state: " + status.State
                    : status.Reason;
            Refresh();
        }

        private void OnClearViewChanged(bool active, string reason)
        {
            ApplyClearViewState(active, reason);
        }

        private void ApplyClearViewState(bool active, string reason)
        {
            if (panelVisual != null) panelVisual.SetActive(!active);
            if (titleText != null) titleText.gameObject.SetActive(!active);
            if (bodyText != null) bodyText.gameObject.SetActive(!active);
            if (dividerVisual != null) dividerVisual.SetActive(!active);
            if (clearCuePanelVisual != null) clearCuePanelVisual.SetActive(active);
            if (clearCue != null)
            {
                if (active) clearCue.text = BuildClearCue(reason);
                clearCue.gameObject.SetActive(active);
            }
        }

        private string BuildClearCue(string reason)
        {
            if (app != null && string.Equals(app.TrackingStateLabel, "Unsafe", StringComparison.Ordinal))
            {
                var detail = string.IsNullOrWhiteSpace(reason)
                    ? "Head tracking is not ready."
                    : Wrap(reason, 46);
                return "Tracking Paused\n" + detail + "\nPress A when tracking is stable.";
            }

            if (app != null && !app.PreciseOverlayAllowed)
                return DefaultClearCue;

            return RestoreClearCue;
        }

        private void OnDestroy()
        {
            if (app != null) app.StatusChanged -= OnStatusChanged;
            if (app != null) app.ClearViewChanged -= OnClearViewChanged;
            if (demo != null) demo.StepChanged -= OnDemoStepChanged;
            if (passthrough != null) passthrough.StatusChanged -= OnPassthroughChanged;
            DestroyOwned(panelMesh);
            DestroyOwned(panelMaterial);
            DestroyOwned(clearCuePanelMesh);
            DestroyOwned(clearCuePanelMaterial);
            DestroyOwned(dividerMesh);
            DestroyOwned(dividerMaterial);
        }

        private static void DestroyOwned(UnityEngine.Object value)
        {
            if (value == null) return;
            if (Application.isPlaying) Destroy(value);
            else DestroyImmediate(value);
        }
    }
}
