# 개발 가이드

Unity 프로젝트 경로는 `Break Out/`입니다. 실행 순서는 [README](../readme.md#에디터에서-실행)를 참고하세요.

## 코드와 에셋 위치

| 수정할 기능 | Unity 프로젝트 내 위치 |
| --- | --- |
| 빌드 진입 씬 | `Assets/Scenes/Play.unity`, `ProjectSettings/EditorBuildSettings.asset` |
| 플레이어 이동과 공 충돌 | `Assets/Scripts/BreakOut/Control/`, `Assets/Scripts/BreakOut/Ball/` |
| 캐릭터, 체력, 적 | `Assets/Scripts/BreakOut/Character/` |
| 게임 진행과 화면 | `Assets/Scripts/BreakOut/GameManager.cs`, `Assets/Scripts/BreakOut/UI/` |
| 페이즈와 퀘스트 | `Assets/Scripts/BreakOut/Phase/`, `Assets/Scripts/BreakOut/QuestSystem/` |
| 프리팹과 오브젝트 풀 | `Assets/Prefab/`, `Assets/Scripts/ObjectPool/` |
| 공용 코드 | `Assets/Scripts/EasyH/` |
| 패키지 의존성 | `Packages/manifest.json`, `Packages/packages-lock.json` |

페이즈를 수정할 때는 `Assets/Resources/Data/PhaseData/`의 페이즈 에셋과 `Assets/Resources/Data/PoolCreateData/Phase/`의 풀 설정을 함께 확인하세요. 씬이나 에셋을 이동할 때는 Unity의 Project 창을 사용하고, 변경된 `.meta` 파일을 함께 커밋합니다.

## 디자인 지침

### 파츠 아이콘

- 네온사인처럼 구부러진 튜브를 표현한다. 밝은 중심선, 둥근 끝, 얇은 색 번짐으로 형태를 잡고 픽셀 계단이나 격자 질감은 사용하지 않는다.
- 상점과 장착 카드의 작은 크기에서도 형태로 효과를 구분할 수 있게 한다. 시작 공은 공과 더하기, 체력은 하트, 포탑은 위쪽을 향한 포신, 안전망은 공을 받는 그물, 뱅크샷 코일은 벽에서 꺾이는 궤적으로 표현한다.
- 투명한 정사각형 PNG를 사용한다. 심볼을 가운데에 배치하고 여백과 선 굵기를 세트 전체에서 맞춘다. 글자와 배경 장식은 카드에 맡기고 빛 번짐이 심볼의 빈 공간을 메우지 않게 한다.
- 스프라이트는 `Assets/Resources/PartIcons/`에 저장한다. Unity에서 Sprite (2D and UI), Single, Bilinear를 적용하고 알파를 보존한다.

## 리더보드

점수전은 Firebase Realtime Database의 `SeasonLeaders/Season1/<UID>`에 UID당 최고점 한 건을 저장합니다. 기존 `Leader` 경로는 이전 기록으로 보관합니다. 타이틀에서 입력한 표시 이름은 기기에 저장되며 이후 제출에 사용됩니다. 브라우저 데이터를 지우거나 설치를 초기화하면 익명 계정이 달라질 수 있습니다.

배포 전에 테스트용 Firebase에서 Anonymous 로그인과 다음 규칙을 적용해 확인하세요. 기존 규칙의 관련 경로와 병합하고, 상위 경로에 광범위한 쓰기 허용 규칙이 있는지도 확인하세요.

```json
{
  "SeasonLeaders": {
    "$season": {
      ".read": true,
      "$uid": {
        ".write": "auth != null && auth.uid === $uid && newData.exists()",
        ".validate": "newData.hasChildren(['userId', 'displayName', 'score'])",
        "userId": { ".validate": "newData.val() === $uid" },
        "displayName": { ".validate": "newData.isString() && newData.val().length > 0 && newData.val().length <= 20" },
        "score": { ".validate": "newData.isNumber() && newData.val() > 0 && (!data.exists() || newData.val() >= data.val())" },
        "$other": { ".validate": false }
      }
    }
  }
}
```

에디터와 네이티브에서는 Firebase Unity SDK, WebGL에서는 [Firebase 템플릿](../Break%20Out/Assets/WebGLTemplates/Firebase/index.html)의 브라우저 SDK를 사용합니다. 두 환경에서 이름 변경, 최고점보다 낮은 점수 제출, 동시 제출, 익명 UID 재접속을 확인합니다.

## 수동 확인

- `Play.unity`에서 시작 화면이 뜨고 게임을 시작할 수 있는지 확인합니다.
- 포인터 이동과 이동 범위, 공 반사와 적 충돌을 확인합니다.
- 적 탄에 맞거나 모든 공을 놓쳤을 때 체력이 갱신되는지 확인합니다.
- 페이즈 전환, 게임 종료, 결과 화면에서 다시 시작하는 흐름을 확인합니다.
- WebGL에 영향을 주는 변경은 브라우저에서도 확인합니다. [WebGL 빌드 및 배포](webgl.md)
