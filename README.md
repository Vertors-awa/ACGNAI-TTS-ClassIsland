# ACGNAI TTS for ClassIsland

[![Build](https://github.com/Vertors-awa/ACGNAI-TTS-ClassIsland/actions/workflows/build.yml/badge.svg)](https://github.com/Vertors-awa/ACGNAI-TTS-ClassIsland/actions/workflows/build.yml)

将 ACGNAI 提供的 OpenAI 兼容 TTS API 接入 ClassIsland 原生语音服务。

> 本项目是独立插件仓库。原仓库 `Vertors-awa/voice` 保持不变。

## 功能

- 作为 ClassIsland 原生 Speech Provider 工作，由 ClassIsland 管理提醒触发和朗读文本。
- 支持 API Key、Base URL、模型 ID、角色音色和 WAV/MP3 输出格式。
- 在线获取模型列表，也支持手动填写模型 ID。
- 支持 JSON 扩展参数。
- 顺序语音队列、清空队列和本地音频缓存。
- 面向 ClassIsland 的 Liquid Glass 风格设置界面。

## 运行环境

- ClassIsland 2.0.x（插件 API 2.0.0.0）
- .NET 8
- ClassIsland.PluginSdk 2.0.0.*

## 安装

从 [Releases](https://github.com/Vertors-awa/ACGNAI-TTS-ClassIsland/releases) 下载最新的 `.cipx` 文件，在 ClassIsland 插件管理中安装。

## 配置与 API 说明

完整配置步骤、API 参数和常见问题见 [插件 README](./AcgnaiTtsClassIsland/README.md)。

## 验证状态

此插件的前身已由用户在 ClassIsland 2.0.1.1 环境验证可正常运行。本仓库是独立迁移与界面整理版本；每次发布仍以对应 GitHub Actions 构建结果为准。

## License

GPL-3.0-or-later
