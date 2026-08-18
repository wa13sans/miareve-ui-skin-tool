# Miareve UI Skin Tool

**Current version / 현재 버전 / 現在のバージョン: 1.0.1v**

Unity 2022.3 LTS 이상 및 VCC 프로젝트를 위한 간단한 UI/Skin 커스텀 툴입니다. 한국어·영어·일본어 텍스트를 하나의 테이블에서 관리하고, 언어 변경 버튼을 누르면 씬의 UI가 즉시 갱신됩니다.

> 무료 배포 프로젝트입니다. 개인 학습과 비상업적 사용을 환영하지만, 이 프로젝트 또는 수정본을 판매하는 것은 금지됩니다.

## 초보자용 5분 적용법

### 1. 설치하기

VCC 프로젝트를 닫은 상태에서 이 저장소의 `Packages/com.miareve.ui-skin-tool` 폴더를 프로젝트의 `Packages` 폴더에 복사합니다. 이미 설치되어 있다면 **기존 `Packages/com.miareve.ui-skin-tool` 폴더를 먼저 삭제한 뒤 새 폴더를 복사**하세요. 이렇게 해야 예전 파일이 남지 않습니다.

Git URL로 설치했다면 패키지 이름이 같으므로 VCC 또는 Unity Package Manager에서 새 버전으로 갱신하면 됩니다. 수동 복사 방식에서는 Unity 메뉴의 `Miareve > UI Skin Tool > Clean Legacy Files`를 한 번 실행할 수 있습니다.

### 2. 기본 에셋 만들기

Unity를 열고 `Assets > Create > Miareve UI Skin > Create Starter Assets`를 클릭합니다. `Assets/MiareveUI` 폴더 안에 번역표와 기본 스킨이 생성됩니다.

### 3. 번역할 텍스트 연결하기

Canvas 안의 TextMeshPro 텍스트에 `UILocalizedText`를 추가합니다. `key`에 `title`, `description`, `change_language` 중 하나를 입력하면 기본 번역이 연결됩니다.

### 4. 언어 버튼 만들기

버튼 오브젝트에 `UILanguageButton`을 추가합니다. 한국어 버튼은 `Korean`, 영어 버튼은 `English`, 일본어 버튼은 `Japanese`로 설정합니다. Button 컴포넌트의 `On Click()`에 같은 오브젝트의 `UILanguageButton.ChangeLanguage()`를 연결합니다.

### 5. 실행하기

씬의 빈 오브젝트에 `UILanguageBootstrap`을 추가하고 Language Table에 `LanguageTable.asset`을 넣습니다. Play 버튼을 누른 뒤 언어 버튼을 클릭하면 별도의 씬 재로드 없이 텍스트가 즉시 변경됩니다.

## 업데이트 시 예전 파일 삭제

가장 안전한 방법은 다음 순서입니다.

| 순서 | 작업 |
|---|---|
| 1 | Unity와 VCC를 종료합니다. |
| 2 | 기존 `Packages/com.miareve.ui-skin-tool` 폴더를 삭제합니다. |
| 3 | 새 버전의 같은 폴더를 복사합니다. |
| 4 | Unity를 다시 열고 `Miareve > UI Skin Tool > Clean Legacy Files`를 실행합니다. |
| 5 | Console에 known legacy folder가 없다고 표시되면 업데이트가 완료된 것입니다. |

`Clean Legacy Files`는 이 툴이 과거에 사용할 수 있었던 알려진 경로만 확인합니다. 사용자 에셋이 들어 있을 수 있는 `Assets/MiareveUI` 전체는 자동으로 삭제하지 않습니다. 따라서 번역표와 스킨 에셋은 보존됩니다.

## 주요 기능

| 기능 | 내용 |
|---|---|
| 다국어 텍스트 | 한국어, 영어, 일본어 번역 데이터를 키-값 형태로 관리합니다. |
| 즉시 언어 변경 | 이벤트 기반으로 등록된 텍스트만 갱신하여 불필요한 씬 전체 탐색을 줄입니다. |
| 간단한 스킨 | 배경색, 기본색, 보조색, 텍스트색을 `UIStyleSheet`로 관리합니다. |
| Editor 일괄 적용 | `Miareve > UI Skin Tool` 창에서 열린 씬의 UI를 한 번에 갱신합니다. |
| 구버전 정리 | 알려진 레거시 폴더를 Editor 메뉴에서 확인하고 삭제합니다. |

## 한국어 안내

Unity 2022.3 LTS 이상을 기준으로 작성되었습니다. `UILanguageBootstrap`은 언어 테이블과 초기 언어를 설정하고, `UILocalizedText`는 키에 맞는 텍스트를 표시합니다. 언어 버튼은 `UILanguageButton`의 언어 값을 설정한 뒤 Button의 `OnClick`에 `ChangeLanguage`를 연결하면 됩니다. 판매·유료 배포·유료 상품 포함은 금지됩니다.

## English

Miareve UI Skin Tool is a lightweight multilingual UI and skin tool for Unity 2022.3 LTS or newer. It supports Korean, English, and Japanese text switching at runtime. Add `UILanguageBootstrap` to a scene, assign a `UILanguageTable`, and add `UILocalizedText` to TextMeshPro objects. Set `UILanguageButton` to Korean, English, or Japanese and connect `ChangeLanguage()` to the Button `OnClick` event.

When updating a manually copied package, close Unity, delete the old `Packages/com.miareve.ui-skin-tool` folder, copy the new folder, reopen Unity, and run `Miareve > UI Skin Tool > Clean Legacy Files`. The project is free for personal learning and non-commercial use. Selling the original project or modified versions is prohibited. See [LICENSE.md](./LICENSE.md).

## 日本語

Miareve UI Skin Toolは、Unity 2022.3 LTS以降に対応した軽量な多言語UI・スキンツールです。韓国語、英語、日本語のテキストを実行中に切り替えられます。シーンに`UILanguageBootstrap`を追加して`UILanguageTable`を設定し、TextMeshProオブジェクトに`UILocalizedText`を追加してください。`UILanguageButton`に言語を設定し、Buttonの`OnClick`へ`ChangeLanguage()`を接続します。

手動コピーで更新する場合は、Unityを終了し、古い`Packages/com.miareve.ui-skin-tool`フォルダを削除してから新しいフォルダをコピーします。Unityを再起動した後、`Miareve > UI Skin Tool > Clean Legacy Files`を実行してください。個人学習および非商用利用は無料ですが、元のプロジェクトや改変版の販売は禁止されています。詳しくは[LICENSE.md](./LICENSE.md)をご覧ください。

## 라이선스 및 저작권

Copyright (c) 2026 Miareve.

개인 학습, 연구, 비상업적 프로젝트에서 무료로 사용할 수 있고 비상업적 목적에 한해 수정할 수 있습니다. 원본 또는 수정본의 판매, 유료 에셋·유료 패키지·유료 강의·구독 상품에 포함하는 행위, 저작권자와의 제휴를 허위로 표시하는 행위는 금지됩니다. 수정본을 공개할 때에는 원본 저장소 주소, `LICENSE.md`, 저작권 고지와 수정 사실을 함께 표시해야 합니다.

자세한 조건은 [LICENSE.md](./LICENSE.md)를 확인하세요.
