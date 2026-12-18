# Senior Citizen

거대한 저택에서 **손전등으로 독거노인이 탈옥한 강도들을 찾아내는 2D 탐색 게임**입니다. Unity로 혼자 만든 첫 개인 프로젝트입니다. (2024.05 ~ 2024.06)

> 스크린샷/플레이 영상: 추가 예정

## 게임 소개

- 마우스 방향으로 손전등을 비추며 맵을 돌아다닙니다.
- 빛에 닿은 탈옥수는 잡히고, 스테이지의 탈옥수를 모두 잡으면 다음 스테이지로 넘어갑니다.
- 스테이지마다 제한 시간(기본 120초)이 있고, 시간이 다 되면 처음으로 돌아갑니다.
- 총 5스테이지이며, 뒤로 갈수록 숨은 탈옥수가 늘어납니다. (1 → 2 → 3 → 4 → 6명)

## 기술 스택

- Unity 2022.3, C#, URP 2D (2D Light)
- Tilemap, TextMesh Pro

## 폴더 구조

```
Solo/Assets/
├── 01. Scenes/   GameStart, Stage1~5, Clear
├── 02 Script/
│   ├── Input/    IPlayerInputSource와 레거시 Input 구현 (입력 교체 지점)
│   ├── Flow/     씬 이름, 씬 이동(ISceneNavigator), 게임 오버 흐름
│   ├── Core/     타이머(만료 이벤트), 타이머 매니저
│   ├── Prisoner/ 탈옥수 공통 로직(Prisoner)과 스테이지별 설정
│   ├── UI/       씬 전환 버튼, 텍스트 연출
│   └── ...       이동, 손전등, 플레이어 렌더러
└── 05 Tilemap/   스테이지 타일맵
```

## 실행 방법

1. Unity Hub에서 `Solo` 폴더를 **Unity 2022.3.25f1**로 엽니다.
2. `Assets/01. Scenes/GameStart.unity`를 열고 Play 합니다.
