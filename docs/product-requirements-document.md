# 기술 데모 애플리케이션 요구사항 정의서 (v1)

## 0. 문서 목적
Microsoft.Extensions.AI SDK를 기반으로 **여러 LLM Provider를 일관된 방식으로 연결하고 비교**하는 기술 데모의 범위, 제약, 기능/비기능 요구, UI 흐름, 구성/배포, 위험요소와 수용 기준을 정의한다.

---

## 1. 목표 및 비전
- **핵심 목표**: 단일 앱에서 다수의 LLM 제공자를 동일한 추상화로 호출하고, **동기식/스트리밍 채팅 완성**을 제공하며, **동시에 최대 2개 모델에 동일 프롬프트를 전송**하여 결과를 나란히 비교할 수 있게 한다.
- **비전**: 프로바이더별 SDK 차이를 내부 어댑터로 흡수하고, 사용자는 모델·파라미터 선택만으로 **일관된 사용자 경험**을 얻는다.

---

## 2. 범위(스코프)
### 2.1 In-Scope
- 모달리티: 텍스트 기반 채팅(동기식 응답, 스트리밍 응답)
- 프로바이더 어댑터(아래 3.1 참조)와 모델 전환 UI
- 단일 대화 세션 뷰, **최대 10개**(사용자/어시스턴트 합산) 메시지 히스토리 표시
- **동시 2모델** 선택 시 분할 화면으로 동일 질문 전송
- API 키 관리: `dotnet user-secrets`
- 대상 런타임: **.NET 9**

### 2.2 Out-of-Scope
- 함수 호출/툴 콜링, RAG(임베딩, 벡터DB), 사용자 인증/인가
- 과금/쿼터 보호, 성능 지표 수집, 고급 관측성
- 대화 세션 목록/과거 세션 열람(현 세션만 표시)

---

## 3. 호환성 및 어댑터
### 3.1 대상 프로바이더 및 패키지
- OpenAI: `Microsoft.Extensions.AI.OpenAI (9.7.1-preview.1.25365.4)` *(Connected)*, `Betalgo.Ranul.OpenAI (9.1.0)`
- Azure OpenAI: `Microsoft.Extensions.AI.AzureAIInference (9.7.1-preview.1.25365.4)`
- Anthropic: `Anthropic (3.7.1)` *(비공식)*, `Anthropic.SDK (5.5.0)` *(자동생성)*
- AWS Bedrock: `AWSSDK.Extensions.Bedrock.MEAI (4.0.2)` *(Connected)*
- DeepSeek: `DeepSeek.NET (1.2.0)`
- Google: `Google_GenerativeAI (3.0.0)` *(Connected)*
- Hugging Face: `HuggingFace (0.4.0)` *(Inference/Hub 연동 범위 내)*
- Llama 로컬: `LLamaSharp (0.24.0)`
- Ollama 로컬: `OllamaSharp (5.3.3)`
- Mistral: `Mistral (0.0.0-dev.45)`, `Mistral.SDK (2.2.0)`
- Mscc: `Mscc.GenerativeAI (2.6.8)`

> *주: “모든” 프로바이더를 엄밀히 커버하기보다는 상기 목록을 1차 대상군으로 확정. 추가는 동일 어댑터 패턴을 따름.*

### 3.2 어댑터 설계 원칙
- **공통 인터페이스**: `IChatClient`(또는 동등한 MEAI 추상화)에 연동하는 ProviderAdapter
- **기능 교집합 우선**: 시스템 메시지/유저 메시지, `temperature`/`top_p`/`max_tokens`/`stop`의 공통 파라미터만 노출
- **스트리밍 계약**: provider 별 토큰 이벤트를 `IAsyncEnumerable<ChatToken>` 유사 형태로 표준화
- **오류 표준화**: 인증 에러, 레이트리밋/쿼터, 파라미터 유효성, 타임아웃을 도메인 예외로 매핑

### 3.3 최소 Capability 매트릭스
| Provider | Sync Chat | Streaming | System Message | Params(temperature/top_p/max_tokens/stop) | 모델목록 조회 |
|---|---|---|---|---|---|
| OpenAI (MEAI) | ✅ | ✅ | ✅ | ✅ | 선택적 |
| Azure OpenAI | ✅ | ✅ | ✅ | ✅ | 선택적 |
| Anthropic | ✅ | ✅ | ✅ | 일부 제약 | 선택적 |
| AWS Bedrock | ✅ | ✅ | ✅ | ✅(모델별 상이) | 선택적 |
| DeepSeek | ✅ | ✅ | ✅ | ✅ | 미정 |
| Google (Gemini) | ✅ | ✅ | ✅ | 일부 차이 | 선택적 |
| Hugging Face | ✅ | ⚠︎(엔드포인트별) | ✅ | 엔드포인트별 | 미정 |
| LlamaSharp | ✅ | ⚠︎(토큰 스트림 옵션) | ✅ | 로컬 설정 | N/A |
| Ollama | ✅ | ✅ | ✅ | ✅ | ✅ |
| Mistral | ✅ | ✅ | ✅ | ✅ | 선택적 |
| Mscc | ✅ | 미정 | ✅ | 미정 | 미정 |

> *세부 호환성은 구현 시 README의 Provider별 노트에 정리. 스트리밍 이벤트/중단 토큰 동작은 SDK별 차이를 흡수.*

---

## 4. 기능 요구사항
### 4.1 대화 및 세션
- [FR-01] **단일 세션 뷰**만 제공한다. 앱 실행 시 새로운 익명 세션이 자동 시작된다.
- [FR-02] 세션 내 **최근 10개 메시지**만 보관·표시(사용자/어시스턴트 합산). 11개째부터는 오래된 순으로 제거(soft cap).
- [FR-03] 메시지 역할: `user`, `assistant`, (옵션) `system`. 시스템 메시지는 프로바이더가 지원하지 않아도 내부적으로 프롬프트에 접두사 결합.

### 4.2 전송 및 응답
- [FR-04] 입력 창에 질문 작성 후 **전송 버튼** 클릭으로 요청 보내기. `Enter` 단일키 전송은 v1에서 미지원(선택).
- [FR-05] 어시스턴트 응답 시작 전 **로딩 스피너** 표시.
- [FR-06] **스트리밍 모드**가 가능할 때는 토큰 단위로 화면에 추가 렌더; 미지원일 경우 완료 후 일괄 렌더.
- [FR-07] **동시 2모델** 선택 시, 동일 사용자 질문을 두 모델로 병렬 전송하고, **좌/우 분할 영역**에 각각 스트리밍 렌더.
- [FR-08] 메시지 버블: 사용자(우측 정렬), 어시스턴트(좌측 정렬). 타임스탬프는 로컬 시간.

### 4.3 모델/프로바이더 선택
- [FR-09] 상단 툴바 또는 사이드바에서 Provider, Model을 선택. (단일/이중 선택 토글)
- [FR-10] 파라미터(temperature, max_tokens, top_p, stop) 최소셋 제공. 미지원 파라미터는 비활성화 또는 툴팁 안내.

### 4.4 구성/비밀정보
- [FR-11] 각 Provider의 API 키/엔드포인트는 **`dotnet user-secrets`**로 주입. 앱은 존재 여부만 확인.
- [FR-12] 설정 미존재/부적합 시 친절한 에러배너와 Provider 비활성화 처리.

### 4.5 오류/예외 처리
- [FR-13] 네트워크 오류, 인증 실패, 레이트리밋(가능 시), 타임아웃에 대해 **사용자 친화적 배너**와 재시도 버튼 제공.
- [FR-14] 스트리밍 중단/취소 버튼 제공(각 패널 독립적으로 동작).

---

## 5. 비기능 요구사항
- [NFR-01] **.NET 9** 기반 단일 Web 프로젝트(서버-렌더 또는 WASM은 선택)로 구성.
- [NFR-02] 로컬 개발(Windows/macOS/Linux)과 Docker 컨테이너 실행 지원.
- [NFR-03] 기본 로깅(Console, Debug)만 활성. PII/Secret 로그 금지.
- [NFR-04] 2모델 동시 스트리밍 시에도 UI 프리즈 없이 60FPS 근접 스무스 렌더(권장). 지연에 민감하면 버퍼링 모드 제공.
- [NFR-05] 국제화는 v1 비범위. UI 텍스트는 한글 고정.

---

## 6. UI/UX 요구사항
### 6.1 핵심 화면(단일 페이지)
- 상단: Provider/Model 선택기(단일/이중), 파라미터 미니패널
- 본문: 단일모델 시 **중앙 채팅 타임라인**, 이중모델 시 **좌/우 분할 타임라인**
- 하단: 입력창 + **보내기 버튼**. 멀티라인 입력 지원(Shift+Enter 줄바꿈)
- 로딩/에러: 전송 중 상단 미니 인디케이터, 각 패널 별 스피너/에러배너

### 6.2 컴포넌트 동작
- 메시지 버블: 사용자(우측), 어시스턴트(좌측), 최대 10개 유지
- 스트리밍: 토큰이 들어올 때마다 텍스트 이어붙이기
- 분할 모드: 두 패널 독립 상태(로딩, 취소, 에러)

---

## 7. 구성 및 배포
- **구성**: `appsettings.json`(비민감 기본값), `dotnet user-secrets`(민감키), 환경변수(컨테이너)
- **로컬 실행**: `dotnet run` 전 `user-secrets`로 키 설정
- **Docker**: 키는 런타임 환경변수로 주입; 컨테이너 내 user-secrets 미사용 권장

---

## 8. 테스트 & 데모 시나리오
- [DS-01] 단일 모델 스트리밍 데모(3개 Provider)
- [DS-02] 동일 프롬프트를 **2모델 병렬 비교**(OpenAI vs Google, Bedrock vs Mistral 등)
- [DS-03] 미구성 Provider 선택 시 에러배너 확인
- [DS-04] 스트리밍 중 **취소** 동작 및 부분응답 유지 확인
- [DS-05] 11개째 메시지 전송 시 가장 오래된 메시지 제거 확인(10개 유지)

---

## 9. 위험요소 및 대응
- [R-01] 각 SDK의 **스트리밍 API 표면 차이** → 내부 스트림 어댑터/버퍼 계층으로 표준화
- [R-02] 프리뷰 패키지 버전 변동 → **버전 핀(Exact)** 및 주 단위 업데이트 윈도우
- [R-03] 일부 Provider의 파라미터/포맷 상이 → **파라미터 매핑 테이블**과 비지원 파라미터 UI 비활성화
- [R-04] 로컬 모델 성능/메모리 제약 → 샘플 모델 권장치 안내(README)

---

## 10. 수용(완료) 기준
- [AC-01] 최소 5개 이상의 Provider에서 **동기식/스트리밍** 중 1가지 이상 정상 동작
- [AC-02] **2모델 분할 비교**가 동작하고, 동일 입력에 대해 두 패널이 독립 스트리밍/취소/에러 처리
- [AC-03] 최근 **10개 메시지 제한**이 정확히 적용
- [AC-04] `dotnet user-secrets` 미설정 시 사용자 가이드 및 Provider 비활성화 노출
- [AC-05] Docker로 빌드/실행이 성공하고, 키 주입 방식이 문서화됨

---

## 11. 용어
- **스트리밍**: 모델 응답을 토큰 단위로 순차 전송/렌더링
- **어댑터**: 특정 Provider SDK를 공통 인터페이스로 매핑하는 계층

---

## 부록 A. 설정 키 예시(가안)
```jsonc
{
  "Providers": {
    "OpenAI": { "ApiKey": "${OPENAI_API_KEY}", "Model": "gpt-4o-mini" },
    "AzureOpenAI": { "Endpoint": "...", "ApiKey": "...", "Deployment": "..." },
    "Anthropic": { "ApiKey": "..." },
    "Bedrock": { "Region": "ap-northeast-2", "Profile": "default" },
    "Google": { "ApiKey": "..." },
    "Ollama": { "Endpoint": "http://localhost:11434", "Model": "llama3" }
  },
  "Defaults": { "Temperature": 0.7, "MaxTokens": 512, "TopP": 1.0 }
}
```

## 부록 B. UI 상태 전이(개요)
- `Idle` → (Send) → `WaitingForFirstToken`(로딩 스피너) → `Streaming`(토큰 렌더) → `Completed` 또는 `Error` 또는 `Canceled`
- 분할 모드에서는 각 패널이 독립 상태 머신을 가진다.
