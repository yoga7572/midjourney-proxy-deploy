# midjourney-proxy v12.2.2 with the prompt-parser hyphen fix (upstream MjPromptParser.Parse).
# Drop this overlay once upstream ships the fix. Patch: mj-proxy-hyphen.patch
FROM ghcr.io/trueai-org/midjourney-proxy:v12.2.2
COPY Midjourney.Base.dll /app/Midjourney.Base.dll
