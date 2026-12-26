# ACGNAI TTS for ClassIsland

ACGNAI OpenAI 兼容 TTS API 的 ClassIsland 原生语音服务插件。

## 定位

本插件实现的是 **Speech Provider（语音服务提供方）**，不是提醒提供方。提醒触发、提醒内容和朗读文本仍由 ClassIsland 管理；插件将 ClassIsland 交付的文本发送到 ACGNAI 合成音频，再通过 ClassIsland 的 `IAudioService` 播放。

## 使用

1. 在 ClassIsland 插件管理中安装本插件。
2. 在提醒/语音服务设置中选择 **ACGNAI TTS**。
3. 填写 API Base URL 与 API Key。
4. 获取模型列表并选择模型，或手动填写模型 ID。
5. 填写音色，保存后使用 ClassIsland 的测试语音功能验证。

## API 配置

默认 Base URL：

```text
https://www.acgnai.top/tts/v1
```

也支持填写 `https://www.acgnai.top/tts`，插件会自动补充 `/v1`。

- **API Key**：在 ACGNAI APIKEY 管理中创建，通常以 `aih_` 开头。
- **模型 ID**：通过“获取模型”读取 `GET /models`，也可以手动输入。
- **音色**：格式为 `角色名#声音ID`，例如 `芙宁娜#42`。
- **输出格式**：`wav` 或 `mp3`，默认 WAV。
- **扩展参数**：填写 JSON 对象，字段会合并到请求体顶层，例如 `{"textLanguage":"zh"}`。

## API

| 方法 | 路径 | 用途 |
|---|---|---|
| GET | `/models` | 获取可用模型 |
| POST | `/audio/speech` | 合成语音 |

鉴权使用 `Authorization: Bearer <API Key>`。请求字段包括 `model`、`input`、`voice`、`response_format`。扩展参数不能覆盖这些保留字段。

单次文本长度上限为 4096 字符。合成结果为音频二进制文件，写入插件本地缓存。队列按顺序处理，清空队列时会请求取消当前合成或播放。

## 兼容性

- ClassIsland 2.0.x，插件 API 2.0.0.0
- .NET 8
- ClassIsland.PluginSdk 2.0.0.*

## 验证说明

前身插件已由用户在 ClassIsland 2.0.1.1 环境验证可正常运行。本仓库进行了独立程序集/插件标识迁移和设置界面重构。新仓库构建产物仍应在目标设备上安装验收；不同音频格式的兼容性可能受宿主音频后端影响，建议优先使用 WAV。

## 故障排查

- **模型列表失败**：检查 Base URL、API Key 和网络连接。
- **合成失败**：检查模型 ID、音色格式、账户可用额度及扩展 JSON。
- **无声音**：先将输出格式设为 WAV，再使用 ClassIsland 自带的测试语音功能。
- **文本未朗读**：确认 ClassIsland 已启用提醒内容朗读，并选择本插件作为语音服务。

## 隐私与安全

API Key 保存在 ClassIsland 插件配置目录的本地设置文件中。不要将 API Key 提交到 Git 仓库、截图或公开日志中。
