# midjourney-proxy 部署補丁

上游：https://github.com/trueai-org/midjourney-proxy （GPL-3.0），基於 tag `v12.2.2`。

## 補丁

`mj-proxy-hyphen.patch`：`MjPromptParser.Parse` 的參數值不能含 `-`。參考圖網址（主機名或路徑）一帶連字號，`--edit`／`--sref`／`--oref` 的參數就剝不乾淨；V8 `--edit` 的開始訊息是 UPDATE 而非 CREATE，只能靠提示詞比對，結果任務一直停在 SUBMITTED 到超時（2026-11-09 實測）。

`tests/MjPromptParserHyphenTests.cs`：放進上游 `src/Midjourney.Tests/` 的回歸測試。

## 重建

```bash
git clone --depth 1 --branch v12.2.2 https://github.com/trueai-org/midjourney-proxy mjp
git -C mjp apply ../mj-proxy-hyphen.patch
cp tests/MjPromptParserHyphenTests.cs mjp/src/Midjourney.Tests/
docker run --rm -v $PWD/mjp:/src -w /src mcr.microsoft.com/dotnet/sdk:8.0 sh -c \
  "dotnet test src/Midjourney.Tests/Midjourney.Tests.csproj --filter FullyQualifiedName~MjPromptParserHyphenTests && \
   dotnet build src/Midjourney.Base/Midjourney.Base.csproj -c Release"
cp mjp/src/Midjourney.Base/bin/Release/net8.0/Midjourney.Base.dll .
docker build -t midjourney-proxy:v12.2.2-hyphenfix-<date> .
```

在 macOS 打包上傳時用 `COPYFILE_DISABLE=1 tar --no-xattrs`，否則 `._*` 檔會讓編譯失敗。

## 部署

必須 `--user root`（否則 SQLite 唯讀），埠只綁本機：

```bash
docker run -d --name midjourney-proxy --user root --restart always \
  --network app-network --network-alias midjourney-proxy \
  -p 127.0.0.1:8086:8080 --env-file /srv/midjourney-proxy/secrets/proxy.env \
  -v /srv/midjourney-proxy/data:/app/data \
  -v /srv/midjourney-proxy/attachments:/app/wwwroot/attachments \
  -v /srv/midjourney-proxy/ephemeral-attachments:/app/wwwroot/ephemeral-attachments \
  -v /srv/midjourney-proxy/logs:/app/logs midjourney-proxy:v12.2.2-hyphenfix-<date>
```

上游合入修正後改回官方映像，並刪除本倉庫的覆蓋層。
