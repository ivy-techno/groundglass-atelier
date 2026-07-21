using System;
using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Demo;
using GroundglassAtelier.Ports.View;
using GroundglassAtelier.Presentation.Rendering;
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
        private TextMesh titleText;
        private TextMesh bodyText;
        private TextMesh clearCue;
        private GameObject panelVisual;
        private GameObject clearCuePanelVisual;
        private GroundglassAppController app;
        private DemoDirector demo;
        private QuestPassthroughService passthrough;
        private string currentInstrument = "Direct View";
        private string currentStep = "Untreated passthrough";
        private string latestStatus = "Ready";
        private bool menuVisible;
        private int menuSelection;
        private string[] menuItems = new string[0];
        private Mesh panelMesh;
        private Material panelMaterial;
        private Mesh clearCuePanelMesh;
        private Material clearCuePanelMaterial;
        private GameObject dividerVisual;
        private Mesh dividerMesh;
        private Material dividerMaterial;

        public bool IsClearCueVisible => clearCue != null && clearCue.gameObject.activeSelf;
        public bool IsMainPanelVisible => panelVisual != null && panelVisual.activeSelf;
        public bool IsTitleVisible => titleText != null && titleText.gameObject.activeSelf;
        public bool IsBodyVisible => bodyText != null && bodyText.gameObject.activeSelf;
        public bool IsClearCuePanelVisible => clearCuePanelVisual != null && clearCuePanelVisual.activeSelf;
        public string ClearCueText => clearCue == null ? string.Empty : clearCue.text;
        public string TitleText => titleText == null ? string.Empty : titleText.text;
        public string BodyText => bodyText == null ? string.Empty : bodyText.text;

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
            transform.localPosition = new Vector3(0f, -0.22f, 0.95f);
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
            menuVisible = visible;
            menuItems = items ?? new string[0];
            menuSelection = menuItems.Length == 0 ? 0 : Mathf.Clamp(selection, 0, menuItems.Length - 1);
            ApplyPanelLayout(menuVisible);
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

            var panel = new GameObject("Quiet Status Ground");
            panelVisual = panel;
            panel.transform.SetParent(transform, false);
            var filter = panel.AddComponent<MeshFilter>();
            var renderer = panel.AddComponent<MeshRenderer>();
            panelMesh = BuildQuad(0.58f, 0.23f);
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
            clearCuePanelMesh = BuildQuad(0.66f, 0.26f);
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

            titleText = CreateText("Title", new Vector3(-0.26f, 0.087f, -0.004f), 72, 0.0024f);
            titleText.color = GroundglassTheme.WarmIvory;
            bodyText = CreateText("Body", new Vector3(-0.26f, 0.038f, -0.005f), 64, 0.00225f);
            bodyText.color = GroundglassTheme.SoftChalk;
            clearCue = CreateText("Clear View Cue", new Vector3(-0.28f, 0.085f, -0.005f), 72, 0.0028f);
            clearCue.color = GroundglassTheme.WarmPaper;
            clearCue.text = DefaultClearCue;
            clearCue.gameObject.SetActive(false);
        }

        private TextMesh CreateText(string label, Vector3 localPosition, int fontSize, float characterSize)
        {
            var child = new GameObject(label);
            child.transform.SetParent(transform, false);
            child.transform.localPosition = localPosition;
            child.transform.localRotation = Quaternion.identity;
            var text = child.AddComponent<TextMesh>();
            text.anchor = TextAnchor.UpperLeft;
            text.alignment = TextAlignment.Left;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.richText = false;
            var renderer = text.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sortingOrder = 20;
            return text;
        }

        private void Refresh()
        {
            if (titleText == null || bodyText == null) return;
            titleText.text = "Groundglass Atelier  /  " + (menuVisible ? "Tools" : currentInstrument);

            if (menuVisible)
            {
                bodyText.text = BuildMenuText();
                return;
            }

            bodyText.text =
                Wrap(currentStep, 48) + "\n" +
                Wrap(latestStatus, 48) + "\n\n" +
                "A Continue  /  X Return  /  Y Tools\n" +
                "B Clear View";
        }

        private string BuildMenuText()
        {
            var text = string.Empty;
            for (var index = 0; index < menuItems.Length; index++)
                text += menuItems[index] + (index == menuSelection ? "  —" : string.Empty) + "\n";

            return text + "\n" + MenuHint(menuSelection) + "\nA Choose  /  Y Close";
        }

        private static string MenuHint(int selection)
        {
            switch ((InstrumentChoice)Mathf.Clamp(selection, 0, 7))
            {
                case InstrumentChoice.SetGround: return "Register the A2 drawing surface.";
                case InstrumentChoice.StudyPlacement: return "Move, scale and rotate the Study.";
                case InstrumentChoice.CameraLucida: return "A light reference for placement and proportion.";
                case InstrumentChoice.CameraObscura: return "Frame the field with measured divisions.";
                case InstrumentChoice.ClaudeGlassFrozen: return "Compare the Study as simplified values.";
                case InstrumentChoice.CombinedOptics: return "Use the optical layers together.";
                case InstrumentChoice.Mural: return "Map a restrained proportional grid.";
                default: return "Let the instrument withdraw.";
            }
        }

        private void ApplyPanelLayout(bool expanded)
        {
            if (panelMesh == null || titleText == null || bodyText == null) return;
            SetQuadDimensions(panelMesh, expanded ? 0.66f : 0.58f, expanded ? 0.44f : 0.23f);
            titleText.transform.localPosition = expanded
                ? new Vector3(-0.30f, 0.195f, -0.004f)
                : new Vector3(-0.26f, 0.087f, -0.004f);
            bodyText.transform.localPosition = expanded
                ? new Vector3(-0.30f, 0.140f, -0.005f)
                : new Vector3(-0.26f, 0.038f, -0.005f);
            bodyText.characterSize = expanded ? 0.0020f : 0.00225f;
            if (dividerVisual != null)
                dividerVisual.transform.localPosition = new Vector3(0f, expanded ? 0.159f : 0.054f, -0.0045f);
            if (dividerMesh != null)
                SetQuadDimensions(dividerMesh, expanded ? 0.60f : 0.52f, 0.0015f);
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
