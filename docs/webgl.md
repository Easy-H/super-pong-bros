# WebGL 빌드 및 배포

## 커밋된 빌드 확인

저장소 루트에서 Python 3로 로컬 HTTP 서버를 실행합니다.

```sh
python3 -m http.server 8000 --bind 127.0.0.1 --directory build/WebGL
```

브라우저에서 `http://127.0.0.1:8000/`을 엽니다. 시작 화면이 나타나는지 보고, 로딩에 실패하면 개발자 도구의 Console과 Network에서 빌드 파일 요청을 확인합니다. 리더보드 조회도 확인할 수 있습니다.

## 새 빌드 생성

1. Unity Hub에서 **6000.3.11f1**의 **Web Build Support** 모듈을 설치합니다.
2. Unity에서 `Break Out/` 프로젝트를 열고 **File → Build Profiles**에서 Web 대상으로 전환합니다.
3. 빌드의 씬 목록에 `Assets/Scenes/Play.unity`가 활성화되어 있는지 확인합니다.
4. Web Player 설정에서 **Firebase** 템플릿을 사용합니다. 템플릿 원본은 `Break Out/Assets/WebGLTemplates/Firebase/index.html`입니다.
5. 저장소 루트의 `build/WebGL/`에 빌드하고 위의 로컬 서버로 실행합니다. `index.html`, `Build/`, `StreamingAssets/`의 변경 사항을 함께 검토합니다.

## itch.io 및 GitHub Pages에 배포

[배포 워크플로](../.github/workflows/deploy.yml)는 `deploy` 브랜치에 푸시하면 Unity 프로젝트를 새로 빌드합니다. 빌드 결과는 `webgl-output/WebGL/`에 생성되며, itch.io의 `webgl` 채널에 업로드한 뒤 같은 결과물을 GitHub Pages에 게시합니다.

- GitHub Actions 시크릿에 `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`, `BUTLER_API_KEY`를 설정합니다.
- GitHub Actions 변수에 itch.io 계정명 `ITCH_USER`와 게임 슬러그 `ITCH_GAME`을 설정합니다.
- Pages 소스는 **GitHub Actions**로 지정합니다. `github-pages` 환경에 배포 브랜치 제한을 사용한다면 `deploy`를 허용합니다.
- 수동 배포는 기본 브랜치에 워크플로가 있는 상태에서 **Run workflow**의 브랜치로 `deploy`를 선택합니다.

빌드에 필요한 Firebase 및 External Dependency Manager 패키지 파일은 `Break Out/GooglePackages/`에 있습니다. 패키지 버전을 변경할 때는 이 파일들과 `Packages/manifest.json`, `Packages/packages-lock.json`을 함께 갱신합니다.
