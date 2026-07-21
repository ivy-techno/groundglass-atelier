using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace GroundglassAtelier.Presentation.Guidance
{
    [DisallowMultipleComponent]
    public sealed class OnlineAtelierGuideClient : MonoBehaviour
    {
        [SerializeField] private string endpoint = string.Empty;
        [SerializeField, Min(1)] private int timeoutSeconds = 8;

        private readonly LocalAtelierGuide localFallback = new LocalAtelierGuide();
        private string runtimeBearerToken = string.Empty;
        private Coroutine pendingRequest;
        private UnityWebRequest activeRequest;

        public bool IsConfigured => Uri.TryCreate(endpoint, UriKind.Absolute, out var uri)
            && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        public void Configure(string httpsEndpoint, string bearerToken = "")
        {
            endpoint = httpsEndpoint ?? string.Empty;
            runtimeBearerToken = bearerToken ?? string.Empty;
        }

        public void ConfigureFromResources(string resourceName = "GroundglassGuideConfig")
        {
            var asset = Resources.Load<TextAsset>(resourceName);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text)) return;

            try
            {
                var configuration = JsonUtility.FromJson<GuideClientConfiguration>(asset.text);
                if (configuration != null && configuration.enabled)
                    Configure(configuration.endpoint, configuration.bearerToken);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Atelier Guide client configuration is invalid: " + exception.Message, this);
            }
        }

        public void RequestObservation(
            string question,
            GuideContext context,
            Action<GuideReply> completed)
        {
            if (!IsConfigured)
            {
                completed?.Invoke(localFallback.Observe(context));
                return;
            }

            CancelPending();
            pendingRequest = StartCoroutine(Send(question, context, completed));
        }

        public void CancelPending()
        {
            if (activeRequest != null)
                activeRequest.Abort();
            if (pendingRequest != null)
                StopCoroutine(pendingRequest);
            if (activeRequest != null)
                activeRequest.Dispose();

            activeRequest = null;
            pendingRequest = null;
        }

        private IEnumerator Send(string question, GuideContext context, Action<GuideReply> completed)
        {
            var payload = JsonUtility.ToJson(new GuideRequest
            {
                question = string.IsNullOrWhiteSpace(question) ? "What should I compare?" : question,
                context = context ?? new GuideContext()
            });

            var request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST);
            activeRequest = request;
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(payload));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = timeoutSeconds;
            request.SetRequestHeader("Content-Type", "application/json");
            if (!string.IsNullOrEmpty(runtimeBearerToken))
                request.SetRequestHeader("Authorization", $"Bearer {runtimeBearerToken}");

            yield return request.SendWebRequest();
            activeRequest = null;
            pendingRequest = null;
            GuideReply acceptedReply = null;
            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var reply = JsonUtility.FromJson<GuideReply>(request.downloadHandler.text);
                    if (reply != null &&
                        string.Equals(reply.source, "GPT-5.6", StringComparison.Ordinal) &&
                        !string.IsNullOrWhiteSpace(reply.observation))
                    {
                        acceptedReply = reply;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Atelier Guide returned malformed JSON; using local fallback. " + exception.Message, this);
                }
            }

            request.Dispose();
            completed?.Invoke(acceptedReply ?? localFallback.Observe(context));
        }

        private void OnDisable()
        {
            CancelPending();
        }

        [Serializable]
        private sealed class GuideClientConfiguration
        {
            public bool enabled;
            public string endpoint;
            public string bearerToken;
        }
    }
}
