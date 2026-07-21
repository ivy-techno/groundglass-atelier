import http from "node:http";
import { CANONICAL_OBSERVATIONS, assertObservationalResponse, sanitizeRequest } from "./policy.mjs";

const host = process.env.GROUNDGLASS_GUIDE_HOST ?? "127.0.0.1";
const port = Number.parseInt(process.env.GROUNDGLASS_GUIDE_PORT ?? "8787", 10);
const apiKey = process.env.OPENAI_API_KEY;
const clientToken = process.env.GROUNDGLASS_GUIDE_TOKEN;

if (!apiKey) {
  throw new Error("OPENAI_API_KEY is required. Keep it on this server; never place it in the Quest application.");
}

const instructions = `You are the optional Atelier Guide inside Groundglass Atelier, an observational instrument for artists.
Remain silent unless asked. Strengthen observation without deciding what should be painted.
Choose exactly one sentence from the observation enum. Use an interrupt sentence only for a factual tracking/alignment fault.
Never generate images, compositions, brush strokes, palettes, finished art, or imitation of named artists.
Never call a composition correct. Never equate geometric accuracy with artistic merit.
Do not prescribe colours or tell the artist what to paint.
Prefer inviting the artist to compare horizon, proportion, connected value masses, viewpoint, or the Veil.
If tracking is unreliable, you may factually recommend Clear View or re-registration.
Return only the requested structured object.`;

const responseSchema = {
  type: "object",
  additionalProperties: false,
  required: ["observation", "suggestedAction", "shouldInterrupt"],
  properties: {
    observation: {
      type: "string",
      enum: CANONICAL_OBSERVATIONS,
      description: "One allowlisted observational question or factual alignment statement."
    },
    suggestedAction: {
      type: ["string", "null"],
      enum: [
        null,
        "Show Study",
        "Reduce Veil",
        "Increase Veil",
        "Pause Veil",
        "Resume Veil",
        "Return to Mark",
        "Re-register",
        "Clear View"
      ],
      description: "An optional allowlisted instrument action, never an artwork edit."
    },
    shouldInterrupt: {
      type: "boolean",
      description: "True only for a clear technical alignment or tracking issue."
    }
  }
};

const server = http.createServer(async (request, response) => {
  try {
    if (request.method === "GET" && request.url === "/health") {
      return sendJson(response, 200, { ok: true, service: "atelier-guide", model: "gpt-5.6" });
    }

    if (request.method !== "POST" || request.url !== "/v1/observe") {
      return sendJson(response, 404, { error: "Not found." });
    }

    if (clientToken && request.headers.authorization !== `Bearer ${clientToken}`) {
      return sendJson(response, 401, { error: "Unauthorized." });
    }

    const body = sanitizeRequest(JSON.parse(await readBody(request, 16_384)));
    const upstream = await fetch("https://api.openai.com/v1/responses", {
      method: "POST",
      headers: {
        "Authorization": `Bearer ${apiKey}`,
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        model: "gpt-5.6",
        reasoning: { effort: "low" },
        instructions,
        input: JSON.stringify(body),
        store: false,
        text: {
          format: {
            type: "json_schema",
            name: "atelier_observation",
            strict: true,
            schema: responseSchema
          }
        }
      })
    });

    const upstreamPayload = await upstream.json();
    if (!upstream.ok) {
      const message = upstreamPayload?.error?.message ?? "OpenAI request failed.";
      throw new Error(message);
    }

    const outputText = extractOutputText(upstreamPayload);
    const observation = assertObservationalResponse(JSON.parse(outputText));
    return sendJson(response, 200, {
      source: "GPT-5.6",
      model: upstreamPayload.model ?? "gpt-5.6",
      ...observation
    });
  } catch (error) {
    const isInputError = error instanceof SyntaxError
      || error instanceof TypeError
      || error instanceof RangeError;
    return sendJson(response, isInputError ? 400 : 502, {
      error: isInputError ? error.message : "Online guide unavailable. Use the local observational fallback."
    });
  }
});

server.listen(port, host, () => {
  process.stdout.write(`Atelier Guide listening on http://${host}:${port}\n`);
});

function extractOutputText(payload) {
  for (const item of payload.output ?? []) {
    if (item.type !== "message") continue;
    for (const content of item.content ?? []) {
      if (content.type === "output_text" && typeof content.text === "string") {
        return content.text;
      }
    }
  }
  throw new Error("The model response did not contain output text.");
}

async function readBody(request, maximumBytes) {
  const chunks = [];
  let size = 0;
  for await (const chunk of request) {
    size += chunk.length;
    if (size > maximumBytes) throw new RangeError("Request is too large.");
    chunks.push(chunk);
  }
  return Buffer.concat(chunks).toString("utf8");
}

function sendJson(response, status, body) {
  const payload = JSON.stringify(body);
  response.writeHead(status, {
    "Content-Type": "application/json; charset=utf-8",
    "Content-Length": Buffer.byteLength(payload),
    "Cache-Control": "no-store"
  });
  response.end(payload);
}
