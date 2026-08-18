# Basic Multilingual Demo

이 샘플은 Canvas, TextMeshPro 텍스트, 언어 버튼을 연결하는 최소 구성을 설명합니다.

## 빠른 구성

1. 새 Canvas를 만들고 빈 오브젝트에 `UILanguageBootstrap`과 `BasicDemoController`를 추가합니다.
2. `Assets/MiareveUI/LanguageTable.asset`을 두 컴포넌트의 Language Table 슬롯에 넣습니다.
3. `Assets/MiareveUI/DefaultStyle.asset`을 BasicDemoController의 Style 슬롯에 넣습니다.
4. TextMeshPro 텍스트에 `UILocalizedText`를 추가하고 `title`, `description`, `change_language` 중 하나를 키로 입력합니다.
5. 버튼 세 개를 만들고 각각 `UILanguageButton`을 추가한 뒤 Korean, English, Japanese를 설정합니다.
6. Button의 OnClick에 해당 `UILanguageButton.ChangeLanguage()`를 연결합니다.

버튼을 누르면 별도의 씬 재로드나 비동기 작업 없이 모든 `UILocalizedText`가 즉시 갱신됩니다.
