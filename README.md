# QuestSystem

게임의 퀘스트·업적 진행을 판정하는 순수 C# 라이브러리입니다.
기획 데이터만으로 일반 퀘스트, 일일·주간 퀘스트, 이벤트 퀘스트, 업적을 만들 수 있고,
게임은 "무슨 일이 일어났는지"만 알리면 됩니다.

- **데이터 주도:** 조건 유형, 대상 그룹, 초기화 시각, 이벤트 기간이 모두 기획 데이터입니다.
- **엔진 비의존:** netstandard2.1 / C# 9. Unity(C# 9)에서 쓸 수 있도록 맞췄습니다.
- **테스트로 검증:** NUnit 테스트 43개. 시간 경계값과 설정 변경 같은 운영 상황을 포함합니다.

## 실행 방법

.NET 9 SDK가 필요합니다. 라이브러리 자체는 netstandard2.1이고, 테스트 프로젝트만 net9.0입니다.

```
dotnet test
```

## 사용 예시

```csharp
const int KillType = 1;     // 몬스터 처치
const int LevelType = 2;    // 캐릭터 레벨
const int BossGroupId = 900;
const int Player = 0;

var data = new QuestData(
    conditionTypes: new[]
    {
        new ConditionTypeDef(KillType, CounterOp.Add, isAlwaysRecord: true),
        new ConditionTypeDef(LevelType, CounterOp.SetMax, isAlwaysRecord: false),
    },
    groups: new[] { new TargetGroupDef(BossGroupId, new[] { 2001, 2002 }) },
    quests: new[]
    {
        // 일일: 보스 아무나 3마리
        new QuestDef(1, new Condition(ConditionKey.ForGroup(KillType, BossGroupId), 3), rewardId: 500,
            cycle: ResetCycle.Daily),

        // 업적: 1번 보상을 받으면 열리고, 레벨 30 달성 (해금 전 기록도 인정)
        new QuestDef(2, new Condition(ConditionKey.ForTarget(LevelType, Player), 30), rewardId: 501,
            unlocks: new[] { new Condition(ConditionKey.ForTarget(Reserved.QuestRewardedType, 1), 1) },
            isCumulative: true),
    },
    reset: new ResetConfig(5, TimeSpan.FromHours(9), DayOfWeek.Monday));   // 매일 05시(KST), 주간은 월요일

var quests = new QuestSystem(data, serverClock, rewardGranter);

quests.Report(KillType, 2001, 2);   // 보스 2001을 2마리 처치
quests.Report(KillType, 2002, 1);

QuestView view = quests.GetQuest(1);   // State = Completed, Progress = 3
ClaimResult result = quests.Claim(1);  // Success → 2번 업적 해금
```

게임이 구현하는 인터페이스는 두 개입니다.

| 인터페이스 | 약속 |
|---|---|
| `IClock` | 서버와 동기화된 시각을 준다. 기기 시계를 쓰면 시계 조작으로 일일 퀘스트를 반복할 수 있다. |
| `IRewardGranter` | `Grant(rewardId, key)`는 성공하면 true. **같은 `key`로 다시 불리면 중복 지급 없이 true**. |

## 구조

```
src/QuestSystem/
├─ QuestSystem.cs          공개 API (Report, GetQuest, Claim)와 상태 전이
├─ IClock.cs               시각 주입
├─ IRewardGranter.cs       보상 지급 위임
├─ Data/                   기획 데이터 (읽기 전용)
│   QuestData, QuestDef, Condition, ConditionKey, ConditionTypeDef,
│   TargetGroupDef, ResetConfig, EventDef, Reserved, ...
├─ State/                  진행 상태와 결과
│   QuestState, QuestView, ClaimResult, RewardKey, QuestRecord(internal)
└─ Logic/                  QuestSystem과 분리해 단독으로 테스트하는 로직 (internal)
    CounterStore           공유 카운터
    PeriodCalculator       일일·주간 기간 계산
tests/QuestSystem.Tests/   NUnit 테스트
```

### 퀘스트 상태

```mermaid
stateDiagram-v2
    [*] --> Locked
    Locked --> InProgress: 해금 조건 충족<br/>(이벤트는 기간 안에서만)
    InProgress --> Completed: 목표 달성
    Completed --> Rewarded: Claim / 자동 지급

    InProgress --> Expired: 이벤트 종료
    Completed --> Expired: 이벤트 종료<br/>(자동 지급 꺼짐)

    InProgress --> InProgress: 주기 초기화
    Completed --> InProgress: 주기 초기화
    Rewarded --> InProgress: 주기 초기화
```
주기 퀘스트는 초기화 시각에 InProgress로 돌아가 새 기간을 시작합니다.


## 설계 원칙과 코드 위치

| 원칙 | 코드에서 보이는 곳 |
|---|---|
| 데이터가 콘텐츠를 만든다 | `IsCumulative` 하나로 퀘스트와 업적이 갈림. `CounterOp`, `IsAlwaysRecord`, `ResetConfig`, `EventDef` |
| 규칙은 API 입구에서 지킨다 | `Report`: 예약 유형 차단, 미정의 유형 거부, 0 이하 값 거부. 내부 상태는 `QuestView` 사본으로만 노출 |
| 같은 결과는 같은 경로로 | 해금·완료 판정은 `Evaluate`, 기간 전환은 `EndPeriod`/`StartPeriod`, 보상 지급은 `GrantReward` 한 곳. 시각은 호출당 한 번만 읽음(`_now`) |
| 로직은 분리해서 테스트한다 | `CounterStore`, `PeriodCalculator`를 `QuestSystem` 없이 단위 테스트 |
| 바뀔 때만 움직인다 | `CounterStore.Apply`가 값 변화 여부를 돌려주고, 변화가 없으면 보고 뒤 재판정을 생략 |

## 핵심 설계 결정

### 공유 카운터 + 기준점

퀘스트마다 카운터를 두지 않고 (조건 유형, 대상)마다 카운터를 하나만 쌓습니다.
퀘스트는 해금될 때 **기준점**을 저장하고, 진행도는 `현재 값 − 기준점`입니다.

- 같은 몬스터를 노리는 퀘스트가 100개여도 카운터는 하나뿐이고, 퀘스트마다 따로 더하지 않습니다.
- 일일·주간 초기화는 기준점을 다시 잡는 것으로 끝납니다.

기준점을 어떻게 잡을지는 퀘스트 데이터의 `IsCumulative` 하나로 정합니다.

| `IsCumulative` | 해금 시 기준점 | 진행도 | 쓰는 곳 |
|---|---|---|---|
| `false` (기본값) | 해금 시점의 카운터 값 | 해금 **뒤**에 쌓인 양만 | 일반 퀘스트, 일일·주간 퀘스트 |
| `true` | 0 | 해금 **전** 기록까지 포함 | 업적 |

예를 들어 해금 전에 이미 5마리를 잡았다면, 일반 퀘스트는 0부터 세고 업적은 5부터 셉니다.

### 조건 유형: Add / SetMax, 항상 기록

- 처치 수처럼 쌓이는 값은 `Add`, 레벨처럼 최고치가 의미 있는 값은 `SetMax`입니다. 게임 쪽 API는 `Report` 하나로 같습니다.
- `IsAlwaysRecord`가 꺼진 유형은 **정의가 참조하는 대상만** 저장합니다. 대상이 수천 개인 유형(아이템 획득 등)의 저장 크기를 줄이기 위해서입니다.
- 보상 수령 기록(`Reserved.QuestRewardedType`)은 나중에 추가된 퀘스트가 참조할 수 있으므로 항상 기록합니다.

### 대상 그룹

- "보스 아무나 3마리" 같은 조건은 대상 그룹 테이블로 표현합니다. 키는 (유형, Target|Group, ID)라서 몬스터 ID와 그룹 ID가 겹쳐도 섞이지 않습니다.
- '전체' 그룹(ID 0)은 모든 보고가 모이므로 저장합니다. 나머지 그룹은 저장하지 않고 멤버 값에서 계산합니다(Add는 합, SetMax는 최대).
- 그룹을 참조하면 멤버 키가 저장 대상이 됩니다. 계산 그룹의 값은 데이터에서 멤버가 빠지면 줄 수 있어서, 진행도는 `max(0, 값 − 기준점)`으로 구합니다.

### 일일·주간 초기화

- 초기화 시각, UTC 오프셋, 주간 요일은 전역 설정(`ResetConfig`)입니다. 서머타임 영향을 받지 않도록 고정 오프셋을 씁니다.
- 퀘스트마다 **다음 초기화 시각을 저장**해 두고, 그 시각이 지났을 때만 초기화합니다.
- 다음 초기화 시각은 **기간의 중간 시점**을 기준으로 계산합니다(`PeriodCalculator.GetNextReset`). 초기화 시각을 05시에서 06시로 바꿨을 때, 시작 시점으로 계산하면 1시간 뒤에 또 초기화되지만 중간 시점으로 계산하면 다음 날 06시가 됩니다.
- 며칠 동안 호출이 없다가 들어와도 초기화는 한 번만 일어나고 현재 기간으로 건너뜁니다.

### 중복 지급 방지(멱등)

보상 지급 키는 `RewardKey(퀘스트 ID, 기간 시작)`입니다.
같은 일일 퀘스트라도 날마다 키가 달라 매일 받을 수 있고, 지급 후 저장 전에 게임이 꺼져 같은 키로 다시 호출되어도 게임 쪽에서 중복을 거를 수 있습니다.
지급이 실패하면 상태는 Completed로 남아 다시 수령할 수 있습니다.

### 이벤트 기간

- 이벤트 테이블의 기간은 `[StartAt, EndAt)` 반개방 구간입니다. `EndAt` 정각부터 종료라서, 연달아 열리는 이벤트가 경계에서 겹치거나 비지 않습니다.
- 시작 전에는 Locked이고, 시작 시각 이후 첫 호출(조회 포함)에서 보고가 없어도 해금됩니다.
- 종료 시각과 일일 초기화 시각이 같으면 **종료가 우선**합니다. 끝난 이벤트에 새 기간이 열리지 않습니다.
- 완료하고 받지 않은 보상은 `IsAutoClaimOnExpire`에 따라 자동 지급하거나 만료시킵니다.

### 조회도 시간 처리를 거친다

`GetQuest`도 `Report`, `Claim`과 마찬가지로 먼저 시간 경과 처리(초기화, 이벤트 시작·종료, 자동 지급)를 합니다.
조회가 상태를 바꾸지 않게 하면 초기화 직후 첫 보고 전까지 어제 진행도가 보이고,
상태를 바꾸지 않고 "지금이라면"을 따로 계산하면 판정 로직이 두 벌이 됩니다.
그래서 명령-조회 분리를 의도적으로 지키지 않고, 그 부수효과를 API 문서에 밝혔습니다.

`QuestView.Progress`는 화면 표시용이라 목표값을 넘지 않게 자릅니다. 판정은 내부 값으로 합니다.

## 테스트

| 파일 | 다루는 것 |
|---|---|
| `ReportTests` | 진행과 완료, 대상 구분, 입력 검증, 표시 진행도 |
| `ClaimTests` | 수령, 중복 수령, 지급 실패 후 재시도 |
| `UnlockTests` | 해금 조건, 보상 수령으로 이어지는 연쇄 해금, 예약 유형 차단 |
| `BaselineTests` | 누적형과 비누적형의 차이, 잠긴 퀘스트 진행도 |
| `CounterStoreTests` | Add / SetMax, 항상 기록, 그룹 계산 (단위 테스트) |
| `GroupTests` | 대상 그룹과 '전체' 그룹 |
| `PeriodCalculatorTests` | 기간 경계, 오프셋 변환, 주간 요일, 설정 변경 시 이중 초기화 방지 (단위 테스트) |
| `ResetTests` | 초기화 경계값, 일일 재수령, 자동 지급, 저녁에 시작된 기간 |
| `EventTests` | 이벤트 시작·종료 경계, 만료, 자동 지급, 종료와 초기화가 겹치는 경우 |
