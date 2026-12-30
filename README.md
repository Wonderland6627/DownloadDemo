# DownloadDemo

## 主要功能

- 使用 `UnityWebRequest` 按 URL 下载文件，并报告下载总量、已下载量和进度。
- 暂停时保留临时文件，并尝试从已有文件长度处续传；续传需要服务器支持 HTTP Range 请求。
- 提供多个下载任务的开始与暂停操作，并在 Unity Console 输出状态信息。
