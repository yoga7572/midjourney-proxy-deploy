# midjourney-proxy hyphen fix (v12.2.2)

A one-line fix for the prompt parser of [trueai-org/midjourney-proxy](https://github.com/trueai-org/midjourney-proxy), packaged as a patch, a regression test and a Dockerfile that overlays the rebuilt assembly on the official `v12.2.2` image.

> **You probably do not need this repository.** The same fix is already upstream and is part of the `v12.2.3` tag. Upgrade to `v12.2.3` or later if you can. This repository is only useful if you have to stay on `v12.2.2`.

## The problem

In `v12.2.2`, `MjPromptParser.Parse` uses a regular expression that does not allow `-` inside a parameter value:

```
--([a-zA-Z]+)(?:\s+([^-]+?))?(?=\s+--|$)
```

Reference image URLs often contain hyphens in the host or path. When they do, `--edit`, `--sref` or `--oref` and the URL are not removed from `CleanPrompt`.

That matters because Discord echoes the prompt back with shortened links, and the proxy compares the two clean prompts to find the task a message belongs to. The start message of a V8 `--edit` job arrives as a message update rather than a message creation, so prompt matching is the only way to bind it. With a hyphenated URL the match fails and the task stays in `SUBMITTED` until it times out, although Midjourney has finished the image.

## The fix

[`mj-proxy-hyphen.patch`](mj-proxy-hyphen.patch) lets a value contain single hyphens. A value now ends only at the next ` --parameter` or at the end of the prompt.

Known limit: a double hyphen inside a value (for example `a--b.png`) is still not parsed. This was also the case before the patch.

## Apply and verify

You need git and the .NET 8 SDK. Run from the root of this repository:

```bash
git clone --depth 1 --branch v12.2.2 https://github.com/trueai-org/midjourney-proxy mjp
git -C mjp apply ../mj-proxy-hyphen.patch
cp tests/MjPromptParserHyphenTests.cs mjp/src/Midjourney.Tests/
dotnet test mjp/src/Midjourney.Tests/Midjourney.Tests.csproj \
  --filter FullyQualifiedName~MjPromptParserHyphenTests
```

To see the test catch the bug, skip the `git apply` step: both tests then fail.

## Build the overlay image

```bash
dotnet build mjp/src/Midjourney.Base/Midjourney.Base.csproj -c Release
cp mjp/src/Midjourney.Base/bin/Release/net8.0/Midjourney.Base.dll .
docker build -t midjourney-proxy:v12.2.2-hyphenfix .
```

The [`Dockerfile`](Dockerfile) only replaces `/app/Midjourney.Base.dll` in the official image. Run the result the way you run the official one; see the upstream documentation for configuration.

If you pack the sources on macOS to build them on another machine, use `COPYFILE_DISABLE=1 tar --no-xattrs`. Otherwise the `._*` files end up in the archive and break the build.

## License

[GPL-3.0](LICENSE), the license of the upstream project. The patch is a derivative work of midjourney-proxy, which belongs to its authors. Upstream's own [`LICENSE`](https://github.com/trueai-org/midjourney-proxy/blob/v12.2.2/LICENSE) appends a section of additional terms on lawful use; read it before you use or redistribute a patched build. This repository is not affiliated with trueai-org or Midjourney.
