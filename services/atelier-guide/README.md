# Atelier Guide service

This optional service keeps the OpenAI API key out of the Quest application. The primary Demo Mode does not depend on it; the headset client must identify its deterministic fallback as `Local observational fallback`.

## Run locally

Requires Node.js 20 or newer.

1. Copy `.env.example` values into your process environment. Do not commit `.env`.
2. Set `OPENAI_API_KEY` on the server only.
3. Optionally set `GROUNDGLASS_GUIDE_TOKEN` so callers must supply a bearer token.
4. Run `npm test`, then `npm start`.

The server binds to `127.0.0.1` by default. A Quest-accessible deployment must use HTTPS, authentication, rate limits, and an explicit deployment review. Merely changing the host to `0.0.0.0` is not a production deployment plan.

To exercise the online path in the Unity Demo, edit
`unity/Assets/GroundglassAtelier/Resources/GroundglassGuideConfig.json`, set
`enabled` to `true`, and point `endpoint` at the deployed HTTPS
`/v1/observe` route. `bearerToken` is an optional, short-lived client token;
it is not an OpenAI key, is extractable from an APK, must never grant broader
authority, and should be rotated after the demonstration. Keep
`OPENAI_API_KEY` exclusively on the server.

## API

`POST /v1/observe`

```json
{
  "question": "What should I compare?",
  "context": {
    "studyTitle": "Wall study",
    "referenceStatus": "Demo",
    "activeLayers": ["CameraLucida"],
    "veilOpacity": 0.25,
    "trackingState": "Tracking"
  }
}
```

Only a small allowlist of textual and numeric Study state is forwarded. Image fields are discarded. Requests use the Responses API with `store: false` and a strict JSON schema, followed by a local policy check.

The service never generates images and does not expose OpenAI tools to the model.
