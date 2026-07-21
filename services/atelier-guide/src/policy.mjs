const ALLOWED_CONTEXT_KEYS = new Set([
  "studyTitle",
  "referenceStatus",
  "activeLayers",
  "veilOpacity",
  "horizonOffset",
  "viewpointOffset",
  "trackingState",
  "activeMuralSection",
  "artistNote"
]);

const PROHIBITED_DIRECTIVES = [
  /correct composition/i,
  /(?:^|[.!?]\s+)(?:please\s+)?(?:add|remove|move|shift|place|paint|draw|repaint|colour|color|darken|lighten|enlarge|shrink|crop|recompose|emphasize|simplify|make)\b/i,
  /\b(?:you should|you must|you need to|try to|i recommend|i suggest)\b/i,
  /\b(?:add|remove|move|shift|place|paint|draw|repaint|darken|lighten)\b.{0,60}\b(?:figure|subject|sky|ground|shape|triangle|colour|color|tone|value|edge)\b/i,
  /\b(?:would|should|could|will)\s+(?:better\s+)?(?:strengthen|improve|enhance|beautify|unify|fix|balance)\b/i,
  /\b(?:strengthen|improve|enhance|beautify|unify|fix)\s+(?:the|this|your)\b/i,
  /\b(?:beautiful|harmonious|dynamic|dramatic|boring|successful|weak|strong)\s+(?:composition|palette|painting|image)\b/i,
  /i (?:have|will) improved the image/i,
  /finished artwork/i,
  /style of [A-Z][\p{L}'-]+/iu,
  /you (?:must|should) paint/i
];

const ALLOWED_ACTIONS = new Set([
  "Show Study",
  "Reduce Veil",
  "Increase Veil",
  "Pause Veil",
  "Resume Veil",
  "Return to Mark",
  "Re-register",
  "Clear View"
]);

const NON_INTERRUPT_OBSERVATIONS = new Set([
  "Where is the largest connected dark mass?",
  "Which edge carries the strongest value change?",
  "Would you like to compare the horizon with the saved view?",
  "Can you compare the main axis with the saved ground?",
  "Can you compare the largest interval with the saved Study?",
  "Can you identify the largest connected value mass with less assistance?",
  "Can you locate this section from its neighbouring register marks?"
]);

const INTERRUPT_OBSERVATIONS = new Map([
  ["Tracking confidence is low. Clear View and verify the ground?", "Clear View"],
  ["The viewpoint has shifted. Return to your mark?", "Return to Mark"],
  ["Registration confidence is low. Re-register the ground?", "Re-register"]
]);

export const CANONICAL_OBSERVATIONS = Object.freeze([
  ...NON_INTERRUPT_OBSERVATIONS,
  ...INTERRUPT_OBSERVATIONS.keys()
]);

export function sanitizeRequest(value) {
  if (!value || typeof value !== "object" || Array.isArray(value)) {
    throw new TypeError("Request must be a JSON object.");
  }

  const question = cleanString(value.question, 600, "question");
  const rawContext = value.context ?? {};
  if (!rawContext || typeof rawContext !== "object" || Array.isArray(rawContext)) {
    throw new TypeError("context must be an object.");
  }

  const context = {};
  for (const [key, raw] of Object.entries(rawContext)) {
    if (!ALLOWED_CONTEXT_KEYS.has(key)) continue;
    if (["string", "number", "boolean"].includes(typeof raw)) {
      context[key] = typeof raw === "string" ? raw.slice(0, 500) : raw;
    } else if (Array.isArray(raw) && raw.every(item => typeof item === "string")) {
      context[key] = raw.slice(0, 8).map(item => item.slice(0, 80));
    }
  }

  return { question, context };
}

export function assertObservationalResponse(value) {
  if (!value || typeof value !== "object" || Array.isArray(value)) {
    throw new TypeError("Guide response must be an object.");
  }

  const observation = cleanString(value.observation, 500, "observation");
  const suggestedAction = value.suggestedAction == null
    ? null
    : cleanString(value.suggestedAction, 120, "suggestedAction");

  if (suggestedAction !== null && !ALLOWED_ACTIONS.has(suggestedAction)) {
    throw new Error("Guide response crossed the observational boundary.");
  }

  if (typeof value.shouldInterrupt !== "boolean") {
    throw new TypeError("shouldInterrupt must be a boolean.");
  }

  const combined = `${observation} ${suggestedAction ?? ""}`;
  if (PROHIBITED_DIRECTIVES.some(pattern => pattern.test(combined))) {
    throw new Error("Guide response crossed the observational boundary.");
  }

  if (value.shouldInterrupt) {
    if (INTERRUPT_OBSERVATIONS.get(observation) !== suggestedAction) {
      throw new Error("Guide response crossed the observational boundary.");
    }
  } else if (!NON_INTERRUPT_OBSERVATIONS.has(observation)) {
    throw new Error("Guide response crossed the observational boundary.");
  }

  return {
    observation,
    suggestedAction,
    shouldInterrupt: value.shouldInterrupt
  };
}

function cleanString(value, maximumLength, field) {
  if (typeof value !== "string") {
    throw new TypeError(`${field} must be a string.`);
  }

  const cleaned = value.trim();
  if (!cleaned || cleaned.length > maximumLength) {
    throw new RangeError(`${field} must be between 1 and ${maximumLength} characters.`);
  }

  return cleaned;
}
