# midjourney-proxy v12.2.2 with the prompt-parser hyphen fix (upstream MjPromptParser.Parse).
# Upstream ships the same fix since v12.2.3; use this overlay only if you must stay on v12.2.2.
# Patch: mj-proxy-hyphen.patch
FROM ghcr.io/trueai-org/midjourney-proxy:v12.2.2
COPY Midjourney.Base.dll /app/Midjourney.Base.dll
