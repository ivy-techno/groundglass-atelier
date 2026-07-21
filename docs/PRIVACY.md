# Privacy

## Privacy position

Groundglass Atelier is local-first. The competition baseline uses Quest compositor passthrough to let the artist see the environment, but does not acquire, upload, or retain raw passthrough camera frames.

Saving a reference, recording, casting, sharing, cloud guidance, and any future visual input to GPT are separate deliberate actions. They are never implied by simply entering the working view.

## Baseline data flow

    Quest tracking and compositor passthrough
      -> on-device runtime
      -> environmental view and local registered overlays

    Bundled or deliberately imported reference
      -> local application sandbox
      -> local Lucida and Claude processing

    Structured textual Study context
      -> optional owner-controlled guide backend
      -> OpenAI API
      -> policy-validated short observation

Compositor passthrough pixels do not enter the Study, the local guide, the optional backend, telemetry, or crash reports.

## Data classes

| Data | Default location | Leaves device by default? | Artist action |
| --- | --- | --- | --- |
| Study JSON | Application sandbox | No | Create or save Study |
| Imported/frozen reference | Application sandbox | No | Deliberate selection or capture |
| Bundled Demo reference | Application package/sandbox | No | Load Demo |
| Device calibration | Application sandbox | No | Set Ground or verify |
| Head/controller pose | Runtime memory; calibration subset local | No | Use active instrument |
| Raw passthrough frame | Not acquired by baseline | No | Not available |
| GPT textual request | Optional backend and provider | Yes, only on request | Summon online guide |
| Camera image for GPT | Not implemented | No | Requires future separate consent |
| Recording/casting | Quest/system storage or selected receiver | Only when invoked | Deliberate record/cast action |
| Logs | Local, minimized | No by default | Explicit export if implemented |

## Passthrough and camera access

The baseline:

- uses compositor passthrough for direct environmental sight;
- does not request a raw passthrough camera permission;
- does not process the live environmental field with Claude Glass;
- does not save scene imagery automatically;
- respects mandatory Quest camera, casting, and recording indicators;
- does not suppress system boundary or safety UI.

If a future implementation acquires raw frames, that is a material privacy change. It requires:

- a new architecture decision;
- feature-specific permission copy;
- visible camera-active state;
- purpose limitation;
- local-processing analysis;
- retention and deletion design;
- threat model and privacy tests;
- explicit opt-in for any remote use.

## References

A reference is stored only when the artist deliberately imports, captures, or saves it. Every visible source is labelled Live, Frozen, Imported, or Demo reference. A Frozen reference cannot update silently.

Bundled competition assets require:

- creator and rights provenance;
- permitted uses, including video and source distribution;
- checksum and version;
- removal procedure if rights change.

The product does not scrape, generate, or silently substitute imagery.

## Study and calibration storage

Study and calibration records are separate:

- shared Study contains artistic state;
- local calibration contains device geometry and confidence.

Both remain in the application sandbox. Saves use validated atomic replacement. Unsupported future schemas are not overwritten.

Calibration is potentially sensitive because it can describe a physical surface and local pose. It is therefore:

- stored locally;
- keyed to a Study and device identity;
- excluded from GPT requests;
- excluded from default logs;
- deletable separately or with the Study;
- invalidated for rendering when tracking origin or confidence no longer matches.

Optional location and compass metadata are absent by default and require deliberate enablement before any future implementation.

## Artist controls

The product must provide:

- Delete Study;
- Delete Local References;
- Delete Calibration for This Instrument;
- inspect source label and saved status;
- cancel recording or casting through the system path;
- choose Local observational fallback;
- cancel an online guide request;
- a clear notice before any data leaves the device;
- a way to export data only if an export feature is intentionally implemented.

Deletion copy states what is removed and whether system recordings or external cast receivers must be cleared separately.

## GPT-5.6 guide

### Default request

The optional online guide receives the minimum structured textual context necessary, for example:

- requested observation type;
- crop or horizon relationship;
- active mode and Veil state;
- tracking or alignment status;
- artist-authored notes explicitly included for the request.

It does not receive:

- passthrough imagery;
- a continuous sensor stream;
- device calibration matrices;
- precise location;
- unrelated Studies;
- an API key from the client.

### Consent

The artist summons the online guide explicitly. Before first online use, the interface identifies:

- that structured Study information will leave the headset;
- the receiving service;
- the purpose;
- that the local fallback remains available;
- that no camera image is included.

Consent for text does not imply consent for images.

### Backend

A minimal owner-controlled backend:

- stores the OpenAI API key outside the APK;
- authenticates the application request through a revocable mechanism;
- validates input size and allowed fields;
- applies request rate limits;
- sends only the approved structured payload;
- validates the model response against observational policy;
- avoids retaining prompts or responses beyond operational need;
- keeps secrets out of client logs and build artifacts.

Final hosting, retention, and regional settings must be documented before enabling the service in a public build.

### Fallback honesty

When the service, network, model, or validator fails, the application uses deterministic local rules and displays:

> Local observational fallback

It never reuses a cached online answer as if it were current and never implies that GPT saw the scene.

## Recording, casting, and submission

Recording and casting are user-initiated system actions with visible indicators. Before a rehearsal or public capture:

- obtain consent from every identifiable person;
- clear private material from the physical environment;
- avoid private notifications and account details;
- confirm where the file or stream is stored;
- record only the prepared demonstration area;
- review audio as well as video;
- remove failed takes according to the production policy;
- preserve the accepted take only for the agreed competition and portfolio uses.

Application telemetry must not infer that system recording is consent to application cloud upload.

## Logging and diagnostics

Default logs may include:

- application and schema versions;
- command names without artistic content;
- capability transitions;
- error codes;
- frame-performance aggregates;
- save success/failure;
- Demo step and reset outcome.

Default logs must exclude:

- image pixels or thumbnails;
- Study titles and notes;
- full file paths containing personal names;
- API keys, tokens, or authorization headers;
- precise head/controller traces;
- calibration matrices;
- spoken content;
- GPT payload text;
- persistent device advertising identifiers.

Crash reporting and telemetry are off unless separately reviewed and deliberately enabled. Any external diagnostic export must show the artist what will be shared.

## Permissions

Request the smallest permissions required by the accepted Quest build. Each requested permission must map to a documented feature and denial path.

Expected baseline categories require verification against the final manifest:

- ordinary Quest/OpenXR tracking and controller access;
- compositor passthrough/runtime declarations;
- local application storage;
- network only if the optional online guide is enabled.

Do not request microphone, raw camera, contacts, location, photos, or broad external storage access unless a separately authorised feature requires it. Reference import should use the narrowest system picker available.

The final APK permission manifest is part of the release evidence.

## Retention

- Studies remain until the artist deletes them.
- Local references remain until deleted or until their owning Study cleanup rule is confirmed by the artist.
- Device calibration remains until deleted, reset, or invalidated; invalid data may be retained for recovery but is visibly stale.
- Demo working copies are disposable and reset without affecting ordinary Studies.
- Backend request retention defaults to none beyond transient processing, subject to verified provider and hosting configuration.
- Competition recordings follow the owner's production retention policy.

Do not state a provider retention promise until the deployed configuration is verified.

## Threat and misuse cases

| Case | Control |
| --- | --- |
| API key extracted from APK | Never ship it; use minimal backend and secret scanning |
| Stale spatial data shown as current | Separate calibration, verify confidence, hide precise overlays |
| Camera imagery uploaded accidentally | Do not acquire frames; allowlisted structured payload |
| Recording captures bystanders or private work | Prepared set, consent, visible indicator, review before sharing |
| Logs reveal Study content | Structured minimal logging and explicit export |
| Another Study receives the wrong reference | Content checksum and Study identifier validation |
| Local fallback presented as GPT | Mandatory source label |
| Future instrument inherits Quest geometry | Device-specific calibration key and forced verification |
| Deleted Study leaves assets behind | Transactional deletion summary and orphan cleanup |

## Privacy acceptance

Before submission:

1. inspect the final manifest;
2. inspect the APK/build artifacts for secrets;
3. verify no raw image or thumbnail leaves the device during ordinary use;
4. exercise permission denial;
5. exercise online guide consent and cancellation;
6. force offline fallback and verify its label;
7. delete a Study, reference, and calibration;
8. review logs;
9. inspect recording/casting indicators;
10. document deployed backend retention and access if online guidance is enabled.

