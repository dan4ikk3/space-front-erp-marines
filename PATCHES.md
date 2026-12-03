# PATCHES.md — реестр изменений САМОСБОРА относительно ванильного SS14 (space-wizards)

База: vanilla SS14, build 88a12d6b52d684cdf9b04686e330310885324813 (engine 297.0.1, 30.11.2026).

Правило: свой код — только в папках _Samosbor
(Content.Server/_Samosbor, Content.Shared/_Samosbor, Content.Client/_Samosbor,
Resources/Prototypes/_Samosbor, Resources/Textures/_Samosbor, Resources/Audio/_Samosbor,
Resources/Maps/_Samosbor, Resources/Locale/ru-RU/_samosbor).
Правки чужих файлов — только через маркеры // Samosbor-start / // Samosbor-end
(# Samosbor-start / # Samosbor-end в .yml/.ftl) + регистрация в этом файле.

## 1. РУССКАЯ ЛОКАЛИЗАЦИЯ (03.12.2026)
- Источник: Corvax (github.com/space-syndicate/space-station-14), папка Resources/Locale/ru-RU.
- Лицензия: MIT (Copyright (c) 2021-2026 Corvax; Copyright (c) 2017-2026 Space Wizards Federation).
- Установлено: server/Resources/Locale/ru-RU и client/Locale/ru-RU (полная копия дерева ru-RU).
- Добивка 155 ключей (списки имён боргов/дефматчей, значения из en-US):
  Locale/ru-RU/_samosbor/ru-missing-keys.ftl.
- Атрибуция: Locale/ru-RU/_samosbor/README-LICENSE.txt.
- Покрытие ванильных ключей: 99.45% → 100% после добивки.

## 2. СЕРВЕРНАЯ РАЗДАЧА КОНТЕНТА
- server_config.toml: [build] download_url = "" — сервер раздаёт свой (локализованный)
  контент через ACZ вместо стокового архива с CDN визардов.

## 3. ПРАВКА КОДА: язык по умолчанию ru-RU (03.12.2026)
- Файл (чужой): Content.Shared/Localizations/ContentLocalizationManager.cs
- СУТЬ ПРОБЛЕМЫ: ваниль хардкодит Culture = "en-US" — он грузится первым и становится
  языком по умолчанию; SetDefaultCulture() в ванильном коде вообще нигде не вызывается,
  поэтому игра всегда английская, сколько ru-RU ни добавляй.
- ПРАВКА (маркеры Samosbor-start/end, по образцу Corvax):
  1) Culture = "ru-RU" + FallbackCulture = "en-US";
  2) LoadCulture(fallback) + SetFallbackCulture(en-US) после загрузки ru-RU;
  3) AddFunction(ru-RU, "MANY", FormatMany) — требуется авто-сгенерированными локалями.
- Пересборка: Content.Shared/Client/Server -c Release (коммит 88a12d6b, движок 297.0.1).
- Задеплоено: server/Resources/Assemblies/*, client/Assemblies/*, D:\Samosbor\bin\Content.Client (ACZ).
- Оригиналы DLL: Assemblies.orig рядом с соответствующими папками.

## 4. TTS-СИСТЕМА (Корвакс, MIT) + анти-спам (03.12.2026)
- Источник кода: Corvax (space-syndicate/space-station-14), лицензия MIT.
- СВОИ файлы: Content.Server/_Samosbor/TTS/* (6), Content.Shared/_Samosbor/TTS/* (8),
  Content.Client/_Samosbor/TTS/* (5), _Samosbor/Options/UI/Tabs/* (3),
  _Samosbor/Lobby/UI/HumanoidProfileEditor.TTS.cs, Content.Shared/_Samosbor/CCCVars/CCCVars.cs.
- Голоса: Resources/Prototypes/_Samosbor/TTS/tts-voices.yml — 275 голосов NTTS
  (взяты из SpaceFront, проверены под API ntts.fdev.team). Локали вкладок:
  Locale/ru-RU/_samosbor/tts/tts-ui.ftl + tts-voices.ftl (из SpaceFront).
- Дефолт-голос: father_grigori; анонсы: glados.
- Анти-спам (порт из SpaceFront): нельзя говорить, пока озвучка играет
  (предоценка len/12 мин 1.2с → точная длительность ogg + 300мс; попап «Подожди!»,
  ключ tts-speak-cooldown). Плюс серверный rate-limit превью (tts.rate_limit_*).
- Правки ванильных файлов (маркеры Samosbor-start/end): HumanoidCharacterProfile,
  HumanoidProfileComponent/System/ExportV1, EntryPoint, AudioTab.xaml(.cs),
  HumanoidProfileEditor.xaml.cs/Appearance/Traits, SharedChatEvents,
  ChatSystem.PrivateAPI, VoiceMask* (5 файлов), InventorySystem.Relay,
  BorgTypePrototype, SharedBorgSwitchableTypeSystem, TelephoneSystem,
  ServerContentIoC, CreditsWindow, ServerDbBase, ServerPreferencesManager,
  Model.cs (+колонка ttsvoice, ALTER TABLE вручную, без EF-миграций),
  ModelSqlite/ModelPostgres (Ignore PendingModelChangesWarning).
- Конфиг: [tts] enabled/api_url (ntts.fdev.team)/api_token.
- Удалена спонсорская логика Корвакса из TTSTab (все голоса доступны всем).
- Известный стоковый шум (был с первого запуска, не наш): ERRO
  RadioChannelPrototype DeviceFrequency — часть радиоканалов не парсится в
  ванильном билде 88a12d6b (расхождение CDN-контента и кода).

## 5. TTS-компонент на игроке (03.12.2026, фикс «не говорит»)
- Причина тишины: у людей не было TTSComponent — обработчик OnEntitySpoke
  (Entity<TTSComponent>) просто не срабатывал.
- Правка: в MobHuman (Prototypes/Body/Species/human.yml + объединённые yml контента)
  добавлен "- type: TTS" (маркеры Samosbor-start/end).
- Плюс: TTSManager переписан под НОВЫЙ API NTTS (GET /api/v1/tts?speaker&text&ext=ogg,
  Authorization: Bearer <token>, ответ — сырые ogg; старый POST+JSON больше не работает).
- Плюс: RestrictedNameRegex разрешает кириллицу (фикс пустого имени в лобби).

## 6. Финальные фиксы TTS (03.12.2026)
- Голос профиля теперь ВСЕГДА применяется к TTSComponent при спавне/смене персонажа
  (у Корвакса — только при голосе "Taskmaster", которого в NTTS нет → озвучка молчала).
- Дефолт TTSComponent: father_grigori (вместо Taskmaster).
- SSML отключён полностью (новый NTTS-API читает теги вслух) — в API уходит чистый текст.
- Старые персонажи с пустым голосом: сменить/пересоздать персонажа (профиль пересохраняется).
- Диагностика: Logger.Info "Samosbor diag: ..." в OnEntitySpoke/HandleSay.
