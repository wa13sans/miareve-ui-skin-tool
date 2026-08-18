# Miareve UI Skin Tool

**현재 버전: 1.0.0v**

Unity 2022.3 LTS 이상 및 VCC 프로젝트를 위한 **간단한 UI/Skin 커스텀 툴**입니다. 한국어·영어·일본어 텍스트를 하나의 테이블에서 관리하고, 언어 변경 버튼을 누르면 씬의 UI가 즉시 갱신됩니다.

> 이 프로젝트는 무료 배포 프로젝트입니다. 개인 학습과 비상업적 사용을 환영하지만, 이 프로젝트 또는 수정본을 판매하는 것은 금지됩니다.

## 주요 기능

| 기능 | 내용 |
|---|---|
| 다국어 텍스트 | 한국어, 영어, 일본어 번역 데이터를 키-값 형태로 관리합니다. |
| 즉시 언어 변경 | 버튼 클릭 시 전체 `UILocalizedText`가 자동으로 새 언어를 표시합니다. |
| 런타임 지원 | `UILanguageBootstrap`, `UILocalizedText`, `UILanguageButton`을 제공합니다. |
| 간단한 스킨 | 배경색, 기본색, 보조색, 텍스트색 등의 스타일을 `UIStyleSheet`로 관리합니다. |
| Editor 일괄 적용 | `Miareve > UI Skin Tool` 창에서 열린 씬의 UI를 한 번에 갱신합니다. |
| 스타터 에셋 생성 | 메뉴에서 기본 번역표와 스타일 프리셋을 자동 생성합니다. |

## 설치

VCC 프로젝트의 `Packages` 폴더 안에 `com.miareve.ui-skin-tool` 폴더를 복사하거나, Git URL을 사용해 Unity Package Manager에 추가하세요.

이 패키지는 Unity `2022.3`을 최소 기준으로 선언하며 Unity UI와 TextMeshPro를 사용합니다. VCC 프로젝트에 설치된 TextMeshPro 버전이 우선 적용됩니다.

설치 후 Unity에서 다음 메뉴를 실행합니다.

`Assets > Create > Miareve UI Skin > Create Starter Assets`

그러면 `Assets/MiareveUI/LanguageTable.asset`과 `Assets/MiareveUI/DefaultStyle.asset`이 생성됩니다.

## 런타임 설정

씬에 빈 GameObject를 만들고 `UILanguageBootstrap`을 추가한 후 `Language Table`과 초기 언어를 지정합니다. 번역할 Text 또는 TextMeshPro 오브젝트에는 `UILocalizedText`를 추가하고 `key`를 Language Table의 키와 동일하게 입력합니다.

언어 버튼에는 `UILanguageButton`을 추가하고 각각 다음 값을 지정합니다.

| 버튼 | Language 값 |
|---|---|
| 한국어 버튼 | `Korean` |
| 영어 버튼 | `English` |
| 일본어 버튼 | `Japanese` |

그 다음 각 버튼의 `Button > On Click()`에 해당 오브젝트의 `UILanguageButton.ChangeLanguage()`를 연결하면 됩니다. 별도의 씬 재로드 없이 전체 텍스트가 즉시 변경됩니다.

## 스킨 설정

UI 오브젝트 또는 Canvas에 `UISkinTarget`을 추가하고 `Style Sheet`와 `Role`을 설정하세요. `Role`은 `Background`, `Primary`, `Secondary`, `Text`, `TextOnPrimary` 중 하나를 선택할 수 있습니다.

Editor에서는 `Miareve > UI Skin Tool`을 열고 Style Sheet와 Language Table을 지정한 다음 `Apply To Open Scene`을 누르면 됩니다. 적용 전 Unity Undo 기록이 생성됩니다.

## 권장 UI 구조

```text
Canvas
├── Background              (UISkinTarget: Background)
├── Header                  (UISkinTarget: Secondary)
│   ├── Title               (UILocalizedText: title)
│   └── LanguageButtons
│       ├── Korean          (UILanguageButton: Korean)
│       ├── English         (UILanguageButton: English)
│       └── Japanese        (UILanguageButton: Japanese)
└── Content
    └── Description         (UILocalizedText: description)
```

## 폴더 구성

| 경로 | 설명 |
|---|---|
| `Packages/com.miareve.ui-skin-tool/Runtime` | 런타임 언어·스킨 코드 |
| `Packages/com.miareve.ui-skin-tool/Editor` | Unity Editor용 일괄 적용 창과 에셋 생성 메뉴 |
| `Packages/com.miareve.ui-skin-tool/Samples~` | BasicDemo 안내와 예제 컨트롤러 |
| `LICENSE.md` | 무료 사용·수정·배포 및 판매 금지 조건 |

## 저작권 및 라이선스

Copyright (c) 2026 Miareve.

이 프로젝트는 **Miareve UI Skin Tool License**에 따라 배포됩니다. 개인 학습, 연구, 비상업적 프로젝트에서 무료로 사용할 수 있으며, 비상업적 목적에 한해 수정할 수 있습니다.

단, 다음은 금지됩니다.

- 원본 또는 수정본의 판매.
- 유료 에셋, 유료 패키지, 유료 강의 자료, 구독 상품 또는 유료 다운로드에 포함하는 행위.
- 수정본을 무료가 아닌 방식으로 배포하는 행위.
- 저작권자와의 제휴나 공식 지원을 허위로 표시하는 행위.

수정본을 공개할 때에는 원본 저장소 주소, `LICENSE.md`, 저작권 고지를 함께 제공하고 수정 사실을 명확히 밝혀야 합니다. 자세한 내용은 [LICENSE.md](./LICENSE.md)를 확인하세요.

## 면책

이 프로젝트는 "있는 그대로" 제공됩니다. Unity 버전, VCC 구성, TextMeshPro 버전 및 사용 중인 프로젝트 설정에 따라 추가 조정이 필요할 수 있습니다. 저작권자는 프로젝트 호환성이나 오류가 없음을 보증하지 않습니다.
