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

## 리더보드

`Assets/Scripts/BreakOut/Data/DatabaseManager.cs`가 Firebase Realtime Database의 `Leader` 경로에서 점수를 조회하고 저장합니다. 에디터와 WebGL 이외의 빌드는 `FirebaseConnector`를 사용하고, WebGL 빌드는 브라우저 연동용 `FirebaseWebGLConnector`를 사용합니다.

연결을 확인할 때는 에디터 및 네이티브 빌드 쪽의 Firebase 구성과 WebGL 쪽의 [Firebase 템플릿](../Break%20Out/Assets/WebGLTemplates/Firebase/index.html)을 각각 확인합니다. 조회는 리더보드 화면에서 확인하고, 점수 제출을 검증할 때는 테스트용 데이터베이스를 사용하세요.

## 수동 확인

- `Play.unity`에서 시작 화면이 뜨고 게임을 시작할 수 있는지 확인합니다.
- 포인터 이동과 이동 범위, 공 반사와 적 충돌을 확인합니다.
- 적 탄에 맞거나 모든 공을 놓쳤을 때 체력이 갱신되는지 확인합니다.
- 페이즈 전환, 게임 종료, 결과 화면에서 다시 시작하는 흐름을 확인합니다.
- WebGL에 영향을 주는 변경은 브라우저에서도 확인합니다. [WebGL 빌드 및 배포](webgl.md)
