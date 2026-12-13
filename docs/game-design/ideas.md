# Ideas Parking Lot

Uncommitted ideas captured so they are not forgotten. **Not binding** on active programs—an idea only enters scope when promoted to a program's `steering.md` or [`docs/decisions.md`](../decisions.md).

## IDEA-001 — Voice Companion Sofi (2026-12-13)

- **Core idea:** Let the player talk with Sofi by voice—steering where she goes, asking her to inspect objects or nudge Pluto, and wondering/learning STEM concepts together through live conversation instead of text menus.
- **Why it fits:** Keeps Pluto silent, simple, and visual (`D-021`), while Sofi becomes a curious voice you explore with.
- **Open design questions:**
  - **Perspective:** Today the greybox rig is first-person at 1.0 m (`D-027`). Steering and conversing *with* Sofi may fit third-person or a walkie-talkie friend framing better—revisit alongside Program 07 camera work.
  - **Tone:** Ground responses in the current room state and VIRAC facts so Sofi wonders and asks questions back rather than lecturing like an encyclopedia (`D-017`, `D-018`).
  - **Offline contract (`D-004`):** Must stay an optional enhancement—core play still works offline without voice.
- **Rough technical shape:** Browser `jslib` bridge in Unity WebGL2 connected to a realtime voice session with a small set of scene tools (`go_to`, `inspect`, `ask_pluto`).

### Technical Options & Own-Model Path

_Researched 2026-12-13 from vendor docs (links inline). Model names and prices move fast: re-verify before building. Latency figures marked "vendor" are vendor claims, not our measurements. Nothing here is decided; promote to a `D-NNN` row only when a program depends on it._

**Hard constraints this must respect:** no secrets in the Unity client, offline play stays a contract (`D-004`); Pluto stays silent, Sofi is the only voice (`D-021`); Unity 6000.3.x WebGL2, threading off, under 10 MB compressed (`D-024`); launch stack is web + FastAPI api + redis on one Droplet (`D-003`).

#### 1. Key finding: keep audio out of the Unity WASM

- Unity's Web audio is a limited Web Audio implementation because FMOD needs threads ([Unity: Audio in Web](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/audio)). `UnityEngine.Microphone` is not supported on 6000.3; official web microphone support only starts in 6.4+ and is still limited (cannot read data while recording, see [Unity Discussions](https://discussions.unity.com/t/microphone-input-failing-to-build-for-web/1689444/6)).
- So: mic capture, VAD, barge-in, WebRTC/WebSocket and audio playback all live in **browser JS in the page** (AudioWorklet / WebRTC), not in C#. Unity only sends and receives small JSON events through a thin `.jslib` ([Unity: interaction with browser scripting](https://docs.unity3d.com/2023.1/Documentation/Manual/webgl-interactingwithbrowserscripting.html)). Cost to the 10 MB budget: about a few KB of C#/jslib glue, zero audio code, zero SDK in WASM.

#### 2. Architecture tiers

| Tier | What | Pros | Cons / risks | Own model? |
|---|---|---|---|---|
| **1. Hosted realtime speech-to-speech (WebRTC/WebSocket)** | Browser JS talks straight to OpenAI Realtime, Grok Voice, or Gemini Live using a short-lived token minted by our `api`. | Fastest prototype (days). Native turn-taking, barge-in, tool calls. No GPU. | Per-minute cost, vendor voices only, persona only via prompt, data leaves to vendor. | No |
| **2. Modular pipeline: STT -> own LoRA LLM on vLLM -> TTS** (Pipecat or LiveKit Agents) | Browser <-> WebRTC <-> Pipecat/LiveKit worker; STT and TTS streaming; LLM is our fine-tuned Sofi adapter on vLLM (OpenAI-compatible). | Full control of persona, tools, grounding, cost and child safety. Matches the product owner's FastAPI/vLLM/LoRA/Slurm stack. Can swap each stage. | Needs a **GPU host** (the launch Droplet has none, so this would extend `D-003`). More moving parts; we own latency. | Yes (LLM, optionally TTS) |
| **2b. Shortcut: hosted voice stack + our LLM** | ElevenLabs Agents with a custom OpenAI-compatible LLM endpoint pointing at our vLLM. | Polished expressive voices and turn-taking, own LLM brain. | Docs say a custom LLM cannot be used with a Realtime model, so it is the cascaded path only. Vendor lock for voice. | Yes (LLM) |
| **3. Open-weight native audio LM** | Self-hosted full-duplex or audio-in model (NemotronLabs VoiceChat, Moshi family, Qwen3-Omni, Ultravox). | One network, very natural overlap and backchannel. | Heavy GPU (24-80 GB), tool calling immature or missing in most, speech output hard to retune. Research-grade for a game. | Partly |
| **4. Browser-local offline fallback (optional)** | Small STT/TTS (and maybe tiny LLM) in browser JS via WebGPU, lazy-downloaded after opt-in. | Honors the offline spirit; zero server cost. | Big downloads, uneven device support, weak quality. WebGPU is allowed in the page JS even though the Unity build is WebGL2 (`D-024`). Default offline behavior should simply be "voice off". | No |

#### 3. Hosted realtime options (Tier 1), verified against current docs

- **OpenAI Realtime** - server mints an ephemeral client secret at `POST /v1/realtime/client_secrets`, browser connects by WebRTC (SDP via `/v1/realtime/calls`); docs sample uses `gpt-realtime-2.1`; tools/interruptions handled in-session. [WebRTC guide](https://developers.openai.com/api/docs/guides/voice-webrtc?api=realtime), [Realtime overview](https://developers.openai.com/api/docs/guides/realtime).
- **xAI Grok Voice Agent API** - `wss://api.x.ai/v1/realtime?model=grok-voice-latest` (alias of `grok-voice-3.0`). Browsers cannot set WebSocket headers, so pass an **ephemeral token** (prefix `xai-client-secret.`) as the WebSocket subprotocol. `session.update` takes `instructions`, `voice` (built-in or custom voice ID), `tools` (supports `function`, `mcp`, search tools), `turn_detection` (server VAD). Event model is OpenAI-Realtime-compatible with listed gaps; docs include a WebRTC agent example. [Speech to Speech](https://docs.grok.com/developers/model-capabilities/audio/speech-to-speech), [Voice overview](https://docs.grok.com/developers/model-capabilities/audio/voice).
- **Gemini Live** - WebSocket; `gemini-3.8-live` (GA, 24 kHz audio out, async non-blocking tool calls, polite barge-in) or older `gemini-live-2.5-flash-native-audio`. Ephemeral tokens: 1 minute to open a new session, 30 minutes of messages by default; they work only with Live API. [3.8 Live guide](https://docs.cloud.google.com/gemini/platform/models/guides/gemini-3-8-live), [Ephemeral tokens](https://aistudio.google.com/docs/live-api/ephemeral-tokens), [Tool use](https://aistudio.google.com/docs/live-api/tools).
- **ElevenLabs Agents** - custom LLM must expose OpenAI `/v1/chat/completions` or `/v1/responses`; tools via client/server/webhook tools. [Custom LLM](https://elevenlabs.io/docs/eleven-agents/customization/llm/custom-llm), [Tools](https://elevenlabs.io/docs/eleven-agents/customization/tools).

Takeaway: all three speech-to-speech vendors share the same shape (backend mints short-lived token, browser connects directly, function calls come back as events), so **one thin JS adapter + one FastAPI token route can hide the vendor** and let us A/B them cheaply.

#### 4. Bridge diagram (zero secrets, zero WASM bloat)

```
 Browser page (not in Unity WASM)                         Our server                   Provider / own GPU
 +--------------------------------------+
 | Unity WebGL2 (C#, < 10 MB)           |
 |  SofiVoiceBridge.cs                  |
 |   - SofiSay/Listen toggles           |   POST /api/voice/session
 |   - applies tool_call to scene       |   (player session, rate limit,   +--------------------+
 |        ^ SendMessage(json)  | jslib  |    quota in redis)               | FastAPI api        |
 +--------|--------------------|--------+ -------------------------------> |  - holds API keys  |
 | window.SofiVoice (plain JS)          | <------------------------------- |  - mints ephemeral |
 |  - getUserMedia + AudioWorklet       |   { token | SDP answer, ttl }    |    token (<=1 min) |
 |  - VAD / barge-in / playback         |                                  |  - scene tool      |
 |  - WebRTC or WebSocket client        |                                  |    schema + prompt |
 |  - JSON events <-> Unity             |                                  +---------+----------+
 +------------------|-------------------+                                            |
                    | audio + events (direct, token-authenticated)                   | Tier 2: dispatch
                    v                                                                v
      Tier 1: hosted realtime API                         Tier 2: Pipecat/LiveKit worker -> STT -> vLLM (Sofi LoRA) -> TTS
```

- **Unity -> JS (jslib):** `SofiVoice_Start()`, `SofiVoice_Stop()`, `SofiVoice_SendSceneState(json)`, `SofiVoice_SendToolResult(callId, json)`.
- **JS -> Unity (SendMessage to a `SofiVoiceBridge` GameObject):** `OnVoiceState(json)`, `OnToolCall(json)`, `OnTranscript(json)`.
- Event shapes (compact): `{"type":"tool_call","id":"c1","name":"go_to","args":{"target":"console_a"}}`; `{"type":"scene_state","room":"control_room","near":["console_a"],"visible":["dish_view"],"affordances":{"console_a":["inspect"]}}`.
- **Security (`D-004`):** provider keys only in `api` env; client holds a token valid about a minute; `api` rate-limits per session via redis, and the token session is pinned to our model, tools and voice server-side where the provider allows it. Unity validates every tool call against the current scene (unknown IDs are ignored), so a jailbroken model cannot do more than the game already allows.
- **Offline (`D-004`):** the bridge is feature-detected; no network or no token means the mic button is hidden and the game plays as today.
- Page-level JS lives in the WebGL template/`web` app, not in the Unity build; keep it as one small, separately cached file.

#### 5. Tier 2 detail: own fine-tuned model in a modular pipeline

**Orchestrator** - Pipecat: Python pipeline of transport -> VAD/turn analyzer -> STT -> LLM context -> TTS, with swappable transports including open-source `SmallWebRTCTransport` (peer-to-peer, no extra media server), Silero VAD, ML Smart Turn detection and interruptions on by default ([speech input](https://docs.pipecat.ai/pipecat/learn/speech-input), [SmallWebRTC](https://docs.pipecat.ai/api-reference/server/services/transport/small-webrtc), [interruptions](https://docs.pipecat.ai/pipecat/fundamentals/interruptions), [smart turn](https://docs.pipecat.ai/api-reference/server/utilities/turn-detection/smart-turn-overview)). LiveKit Agents instead makes the agent a participant in a LiveKit room and needs a LiveKit server (dispatch, reconnection, SFU scale) ([comparison, Sept 2026](https://trembit.com/blog/pipecat-vs-livekit-agents/), [LiveKit overview](https://livekit.com/blog/best-open-source-voice-and-video-ai-agent-frameworks)). **Recommendation: Pipecat** for one player per session and a Python/FastAPI team; choose LiveKit only if we need rooms, SFU scale or telephony-grade ops. Either way plan a TURN server for WebRTC behind NAT.

**STT** (streaming, pick by language - see open question below):
- Hosted: Deepgram Nova-3 (see [measuring streaming latency](https://developers.deepgram.com/docs/measuring-streaming-latency)); AssemblyAI Universal-Streaming (not re-verified this pass).
- Self-hosted: Kyutai STT `stt-1b-en_fr` (0.5 s delay, semantic VAD, CC-BY 4.0, English/French only; [repo](https://github.com/kyutai-labs/delayed-streams-modeling/), [site](https://kyutai.org/stt/)); NVIDIA Parakeet TDT 0.6B v2 and Whisper-family (faster-whisper) are the usual open cascade picks ([Dograh comparison](https://www.dograh.com/hub/blogs/open-source-speech-to-speech-models)).

**LLM serving (the product owner's home turf)** - vLLM OpenAI-compatible server on a GPU host: base 7-9B instruct model, **LoRA adapter served per request** via `--enable-lora --lora-modules sofi=<path>` ([LoRA adapters](https://docs.vllm.ai/en/stable/features/lora/)); tool calling via `--enable-auto-tool-choice --tool-call-parser <parser>` with parser matching the model's chat template ([tool calling](https://docs.vllm.ai/en/latest/features/tool_calling/), [serve flags](https://docs.vllm.ai/en/stable/cli/serve/)). Put LiteLLM in front if we want fallback to a hosted model. Use prefix caching so the long static system prompt costs nothing per turn. Pipecat's LLM service just points at `/v1/chat/completions`.

**TTS** (streaming, first audio target under about 200 ms):

| Option | Type | Notes |
|---|---|---|
| Cartesia Sonic 3.6 | Hosted | Vendor: under 90 ms, WebSocket streaming, cloning; roughly 37-50 USD per 1M characters ([Agentpedia 2026 roundup](https://agentpedia.codes/blog/best-text-to-speech-apis-2026)). |
| ElevenLabs Flash / Agents voices | Hosted | Most expressive character voices; pairs with Tier 2b. |
| Kokoro-82M | Open | Tiny, default English pick, voice mixing only (no cloning) ([Cartesia open-source TTS guide](https://www.cartesia.ai/learn/open-source-tts), [Kokoro vs Orpheus](https://www.dograh.com/hub/blogs/kokoro-vs-orpheus)). Fast and cheap; slightly flat. |
| Orpheus 3B | Open (gated) | More expressive, claimed about 200 ms streaming, clone by prompting; heavier ([Bland roundup](https://www.bland.ai/blog/open-source-tts-compared)). |
| Chatterbox / Chatterbox-Turbo | Open, MIT | 500M / 350M, cloning, vendor claims sub-200 ms for Turbo ([Dograh TTS comparison](https://www.dograh.com/feeds/blog/open-source-tts-comparison)). |

Sesame CSM and CosyVoice were in the brief but not verified in this pass; check before shortlisting.

**Voice identity:** design a synthetic, clearly fictional young voice (voice mixing or a licensed/consenting adult voice actor, optionally pitch-shaped). Do **not** clone a real child. Treat any audio from a likely-child player as sensitive: no raw audio storage, transcripts off by default, and get a privacy/consent review before any public release (flagged, not researched here).

#### 6. Tier 3 detail: open-weight native audio models (watch, do not start here)

| Model | License | Size / GPU | Tools? | Fine-tune | Notes |
|---|---|---|---|---|---|
| NemotronLabs VoiceChat | OpenMDW 1.1 | 11B; A100/H100 class; about 4 streams per 80 GB H100 (paper) | **Yes** | Not verified | Full duplex, vLLM serving ([paper](https://arxiv.org/html/2609.21967)). Most relevant newcomer for tool-calling S2S. |
| Moshi (Kyutai) | Code MIT/Apache, weights CC-BY 4.0 | 7B; about 24 GB (L4 class) | No | LoRA via [moshi-finetune](http://github.com/kyutai-labs/moshi-finetune) | Full duplex root of the family; PersonaPlex is a fine-tune of it. |
| Qwen3-Omni 30B-A3B | Apache-2.0 | about 79 GB BF16 (model card) | Not tested | Possible, but the Talker voice encoder was not released so new voices cannot be trained ([community note](https://github.com/elpsykongloo/qwen3-omni-talker-finetune)) | Turn-taking, not full duplex. Too heavy. |
| Ultravox (Fixie) | MIT weights | Audio in, text out | Via the text LLM | LoRA on the LLM side | Half-cascade: still needs a separate TTS. A reasonable bridge between Tier 2 and 3. |

Overview of the field: [Infornce: native audio models](https://www.infornce.com/writing/native-audio-models), [Dograh: open S2S models](https://www.dograh.com/hub/blogs/open-source-speech-to-speech-models). Verdict: Tier 3 does not yet give us a controllable, child-safe, tool-calling character at game budgets; revisit after Phase B.

#### 7. Own-model training and grounding blueprint

**Weights (LoRA) vs runtime context:**

| Put in LoRA weights (stable behavior) | Put in runtime context / RAG (changing facts) |
|---|---|
| Sofi's cadence: curious, seven-year-old wonder, short spoken turns (1-2 sentences), asks a question back | Live `scene_state`: room, nearby objects, what Pluto can do right now |
| "Wonder over Wikipedia": think aloud, never lecture, admits not knowing (`D-017`, `D-018`) | VIRAC facts retrieved from `corpus/viraclatvia/` (top 2-4 short chunks per turn) |
| Strict tool-call JSON format and when to call vs just talk | Allowed tool targets as an enum of current IDs (so no hallucinated targets) |
| Child-safe boundaries and gentle refusals; stays in character; Pluto is never given speech (`D-021`) | Session memory summary (what Sofi and the player already found) |
| No Cyrillic output (`D-017`); no real names | Language setting, difficulty/age hint |

**Tool schema (initial, small on purpose):** `go_to(target_id)`, `inspect(object_id)`, `ask_pluto(action_id)`, `look_at(target_id)`; each returns `{ok, reason}` from Unity so Sofi can react ("it is too high for Pluto, hm"). Enums come from the per-turn scene state.

**Latency budget (target under 700 ms from end of player speech to first Sofi audio; planning estimates, to be measured):**

| Stage | Budget |
|---|---|
| End-of-turn detection (VAD + smart turn) | 150-250 ms |
| STT finalization (streaming) | 80-150 ms |
| LLM time to first token (7-9B, prefix cache, RAG already pre-fetched) | 120-200 ms |
| TTS time to first audio (streamed from first sentence fragment) | 100-200 ms |
| Network and playback buffer | 50-100 ms |

Tricks: stream LLM tokens into TTS at clause boundaries, start RAG retrieval while STT is still finalizing, keep tool calls non-blocking (Sofi can say "let's see" while walking), keep replies short.

**Training path (HPC / Slurm):**
1. **Data** - write 30-50 hand-made gold dialogues with the product owner (Sofi voice, tool use, refusals), then expand to roughly 2-5k synthetic multi-turn dialogues using a strong teacher model with scene states and VIRAC chunks injected; filter by script (length, JSON validity, banned words, no Cyrillic) plus spot review. Public examples of the pattern: [character SFT set "Buddy Chat"](https://huggingface.co/datasets/ybashir/buddy-chat), [personality + tool-calling 9B set](https://huggingface.co/datasets/ToastyPigeon/personality-assistant-9b-data), [persona SFT+DPO eval repo](https://github.com/brijrajgohil/persona_chat_finetuning-).
2. **SFT with LoRA** on a 7-9B instruct model of the Qwen family (re-check the current best small open model at training time) using the base model's own chat/tool template so the vLLM parser works unchanged. One Slurm job on 1-2 GPUs.
3. **DPO** pairs: chosen = short, curious, in-character; rejected = lecturing, too long, wrong tool or format, off-tone. Keep a held-out eval set (tool-call validity rate, persona rubric, length, refusal behavior, hallucinated-ID rate) and gate adapters on it.
4. **Serve** the adapter next to the base on vLLM; keep the base model as an A/B and fallback; version adapters (`sofi-v1`, `sofi-v2`).
5. **Voice** - start with an off-the-shelf TTS voice; only fine-tune/clone TTS (Chatterbox/Orpheus class) once the text behavior is good and the voice design is approved.

#### 8. Recommended phased path

- **Phase A - "does voice feel magical?" (about 1 week, no GPU):** Tier 1 with one provider behind the thin JS adapter and one FastAPI token route (try Grok Voice and OpenAI Realtime, optionally Gemini Live; same adapter shape). Use the 4 tools above and a hand-written Sofi prompt plus a few hard-coded VIRAC facts. Measure: time to first audio, interruption feel, how often she misuses tools, cost per play-minute. Goal is a feel verdict from the product owner, not production quality. Collect (opt-in, dev only) transcripts as seed data for training.
- **Phase B - own Sofi (after Phase A says yes):** Pipecat worker + vLLM with `sofi-v1` LoRA + streaming TTS (start hosted Cartesia/ElevenLabs, move to Kokoro/Chatterbox if cost or control demands). Keep the same browser adapter and event schema so the game does not change. Needs a GPU host and likely a new decision row extending `D-003`.
- **Phase C (optional):** voice-off offline default, opt-in local fallback (Tier 4), re-evaluate open native audio models (Tier 3).

**Open questions to settle before Phase A:**
- **Language:** which language does Sofi speak (English only, or Latvian too)? This drives STT/TTS choice; Kyutai STT is English/French only, and Latvian quality of each option was **not verified** in this research.
- **Perspective:** first-person rig vs a companion beside the player (see above).
- **Budget:** acceptable cost per play-minute and who pays (free tier, rate limits).
- **Child privacy:** audio retention, consent, and age gating review before any public build.
- **GPU host:** where Phase B runs (HPC reservation vs rented GPU) and how `api` reaches it.
