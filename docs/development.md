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

신규 시즌은 2026-12-17 00:00 UTC에 시작하며, 72시간마다 전환합니다. 신규 시즌의 첫 표시 이름은 Season 2입니다. 기존 `SeasonLeaders/Season1`은 읽기 전용으로 보존합니다. 마감 전 발급한 판은 마감 후 24시간 동안 해당 시즌에 제출할 수 있습니다. 정산 함수는 5분마다 유예가 끝난 시즌을 확정합니다.

랭킹 서버와 데이터베이스 설정은 `firebase/`에 있습니다. Firebase 프로젝트에서 Anonymous 로그인, Firestore, Realtime Database, Cloud Functions 및 Cloud Scheduler를 준비합니다. 기존 데이터베이스 규칙에 다른 기능의 권한이 있으면 보존하면서 랭킹 경로의 직접 쓰기 권한을 제거합니다. 상위 경로의 허용 규칙도 확인합니다.

```sh
cd firebase/functions
npm install
npm test
cd ..
firebase deploy --project superpongbros --only firestore,database,functions
```

네이티브에서는 Firebase Unity SDK, WebGL에서는 [Firebase 템플릿](../Break%20Out/Assets/WebGLTemplates/Firebase/index.html)의 브라우저 SDK로 로그인합니다. 두 클라이언트는 `DatabaseManager`의 동일한 HTTPS 랭킹 API를 사용합니다. 스테이징 프로젝트에서 검증할 때는 `DatabaseManager`의 함수 주소, 인증 설정 및 서버의 기존 기록 조회 주소도 스테이징 프로젝트에 맞춥니다.

판 ID 발급에 실패하면 점수전은 로컬 플레이로 진행합니다. 발급받은 판의 결과 전송에 실패하면 기기에 보관하며, 랭킹 화면의 Retry 버튼에서 다시 보낼 수 있습니다. 프로필의 시즌 크레딧은 제출된 판의 플레이 보상만 집계합니다. 잔액과 상점 구매는 기존 로컬 인벤토리가 처리합니다.

## 수동 확인

- `Play.unity`에서 시작 화면이 뜨고 게임을 시작할 수 있는지 확인합니다.
- 포인터 이동과 이동 범위, 공 반사와 적 충돌을 확인합니다.
- 적 탄에 맞거나 모든 공을 놓쳤을 때 체력이 갱신되는지 확인합니다.
- 페이즈 전환, 게임 종료, 결과 화면에서 다시 시작하는 흐름을 확인합니다.
- WebGL에 영향을 주는 변경은 브라우저에서도 확인합니다. [WebGL 빌드 및 배포](webgl.md)
