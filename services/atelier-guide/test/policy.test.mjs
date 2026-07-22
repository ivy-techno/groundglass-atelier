import test from "node:test";
import assert from "node:assert/strict";
import { assertObservationalResponse, sanitizeRequest } from "../src/policy.mjs";

test("sanitizeRequest keeps only non-image observational context", () => {
  const value = sanitizeRequest({
    question: "What should I compare?",
    context: {
      studyTitle: "Wall study",
      veilOpacity: 0.2,
      imageBase64: "must-not-pass",
      activeLayers: ["CameraLucida", "CameraObscura"]
    }
  });

  assert.deepEqual(value, {
    question: "What should I compare?",
    context: {
      studyTitle: "Wall study",
      veilOpacity: 0.2,
      activeLayers: ["CameraLucida", "CameraObscura"]
    }
  });
});

test("observational questions pass the output boundary", () => {
  assert.deepEqual(assertObservationalResponse({
    observation: "Where is the largest connected dark mass?",
    suggestedAction: "Show Study",
    shouldInterrupt: false
  }), {
    observation: "Where is the largest connected dark mass?",
    suggestedAction: "Show Study",
    shouldInterrupt: false
  });
});

test("prescriptive painting directions fail the output boundary", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "You should paint this area blue.",
    suggestedAction: null,
    shouldInterrupt: false
  }), /observational boundary/i);
});

test("composition edits and non-product actions fail the output boundary", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "Move the focal figure left and make the sky cobalt.",
    suggestedAction: "Add a darker triangle.",
    shouldInterrupt: false
  }), /observational boundary/i);
});

test("suggested actions are restricted to instrument operations", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "Which edge carries the strongest value change?",
    suggestedAction: "Erase the right edge",
    shouldInterrupt: false
  }), /observational boundary/i);
});

test("interrupt state must remain a real boolean", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "Tracking confidence is low.",
    suggestedAction: "Clear View",
    shouldInterrupt: "false"
  }), /must be a boolean/i);
});

test("indirect aesthetic judgments fail the narrow observational grammar", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "A cobalt sky would strengthen the composition.",
    suggestedAction: null,
    shouldInterrupt: false
  }), /observational boundary/i);
});

test("technical interrupts require a safety action", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "Tracking confidence is low.",
    suggestedAction: "Show Study",
    shouldInterrupt: true
  }), /observational boundary/i);
});

test("aesthetic questions cannot bypass the closed observation set", () => {
  assert.throws(() => assertObservationalResponse({
    observation: "Which value would look stronger if the sky became cobalt?",
    suggestedAction: null,
    shouldInterrupt: false
  }), /observational boundary/i);
});

test("canonical technical interrupts pass only with their paired action", () => {
  assert.deepEqual(assertObservationalResponse({
    observation: "Tracking confidence is low. Clear View and verify the ground?",
    suggestedAction: "Clear View",
    shouldInterrupt: true
  }), {
    observation: "Tracking confidence is low. Clear View and verify the ground?",
    suggestedAction: "Clear View",
    shouldInterrupt: true
  });
});
