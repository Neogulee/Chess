# 기획 노트

다음 작업자(사람이든 AI든)가 맥락 없이 이어받을 수 있도록 기획 판단과 실험 결과를 모아 둔다.

| 문서 | 내용 |
|---|---|
| [direction.md](direction.md) | 현재 문제 진단, 벤치마크, 재미 기준(측정 지표) |
| [ideas.md](ideas.md) | 아이디어 백로그와 상태 (채택/보류/기각) |
| [cycles.md](cycles.md) | 반복 사이클 로그: 무엇을 바꿨고 지표가 어떻게 변했는지 |
| [art.md](art.md) | 아트 방향과 생성형 AI 메모 |

## 작업 방식

1. 규칙 변형을 `DotNetTests/Chess.Sim`의 시뮬레이터로 수백 판씩 돌린다 (AI 대 AI, 실제 규칙 코드).
2. `direction.md`의 지표로 비교해 채택안을 고른다.
3. 채택안을 게임 코드/데이터에 반영하고 `cycles.md`에 기록, 커밋한다.
4. 사람 플레이테스트 피드백이 오면 지표 목표를 고친다. 숫자는 재미의 대리 지표일 뿐이다.

## 시뮬레이터 실행

로컬: `dotnet run --project DotNetTests/Chess.Sim -c Release -- [옵션]` (옵션은 `--help`).
CI: PR에 푸시하면 `.NET` 잡이 기본 실험 세트를 돌려 PR 댓글에 결과표를 남긴다.
