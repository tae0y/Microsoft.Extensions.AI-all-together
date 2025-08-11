# src_old(Demo.ConsoleApp)와 src(OpenChat.*) 프로젝트 구조 가이드

---
## 1. Demo.ConsoleApp (src_old/Demo.ConsoleApp) 구조 및 주요 기능

### 1) 주요 파일 및 폴더
- Program.cs: 콘솔 앱의 진입점, 주요 실행 로직 포함
- Providers/
  - AnthropicProvider.cs, BedrockProvider.cs, GoogleAIProvider.cs, OpenAIProvider.cs: 다양한 AI/LLM API 연동 Provider 클래스
- Properties/
  - appsettings.json: 환경설정 파일(API 키, 엔드포인트 등)
  - reliable-vector-468013-q0-7495d7e7a66a.key.json: 인증/비밀키 파일 (로그, 커밋 등에 절대 포함금지!!)

### 2) 핵심 클래스 및 흐름
- Program.cs에서 사용자 입력을 받아 Provider를 통해 AI 응답을 출력
- 각 Provider는 공통 인터페이스(추정: IProvider 등)를 구현, 다양한 LLM 서비스와 통신
- 설정 파일을 통해 API 키, 엔드포인트 등 외부 의존성 관리

---

## 2. OpenChat.* (src/OpenChat.AppHost, src/OpenChat.Web 등) 구조 및 구현 상태

### 1) 주요 파일 및 폴더
- OpenChat.AppHost/
  - Program.cs: ASP.NET Core 기반 백엔드 앱 진입점
  - appsettings.json, appsettings.Development.json: 환경설정
- OpenChat.Web/
  - Program.cs: Blazor WebAssembly/Server 앱 진입점
  - Components/Pages: UI 컴포넌트 및 페이지(채팅, 메시지, 입력 등)
  - Services/: IngestedChunk, IngestedDocument, SemanticSearch 등 서비스 계층
  - wwwroot/: 정적 파일, 예제 PDF, JS/CSS 라이브러리

### 2) 구현 방식
- ASP.NET Core 기반의 웹/서버 앱 구조
- Blazor 컴포넌트 기반 UI
- 서비스 계층에서 문서 인덱싱, 시맨틱 검색 등 구현
- appsettings.json 등으로 환경설정 관리

---

## 3. 유사점 및 차이점

| 항목                | Demo.ConsoleApp (src_old)         | OpenChat.* (src)                |
|---------------------|-----------------------------------|----------------------------------|
| 진입점              | Program.cs (콘솔)                 | Program.cs (웹/서버)             |
| 주요 기능           | LLM API 연동, 콘솔 대화           | 웹 기반 채팅, 문서 인덱싱/검색   |
| Provider 구조       | 다양한 LLM Provider 직접 구현      | (아직 Provider 직접 구현 없음)    |
| 환경설정            | appsettings.json, key 파일         | appsettings.json 등              |
| UI                  | 콘솔 입력/출력                    | Blazor 컴포넌트(웹 UI)           |
| 서비스 계층         | Provider 중심                     | 서비스(문서, 검색 등) 중심       |
| 네임스페이스        | Demo.ConsoleApp, Providers         | OpenChat.AppHost, OpenChat.Web   |

---

## 4. 코드 이전/통합 시 참고 및 제안

### 1) 참고/이전 가능한 부분
- Providers/의 LLM 연동 로직: OpenAI, Google, Anthropic 등 API 호출 코드
- appsettings.json의 API 키/엔드포인트 관리 방식
- Provider 인터페이스 및 DI(의존성 주입) 패턴

### 2) 구체적 이전/통합 방안
- src의 OpenChat.Web 또는 AppHost에 Providers/ 폴더를 신규 추가
- 각 Provider를 서비스(예: IChatProvider)로 등록, DI 컨테이너에 연결
- 기존 콘솔 입력/출력 로직은 Blazor UI 이벤트로 대체
- appsettings.json 구조를 통일, 필요한 설정값 이전
- 네임스페이스를 OpenChat.Providers 등으로 일관성 있게 변경

### 3) 유의사항
- 네임스페이스: Demo.ConsoleApp → OpenChat.*로 변경 필요
- 의존성: .NET 버전, NuGet 패키지 호환성 확인
- 환경설정: API 키 등 민감 정보는 User Secrets 또는 환경변수로 관리 권장
- DI/서비스 등록: ASP.NET Core의 DI 패턴에 맞게 Provider 등록
- UI/입력 방식: 콘솔 → 웹 UI로 전환(입력/출력 방식 차이 반영)
- 예외 처리 및 비동기 처리: 웹 환경에 맞게 Task/async 패턴 적용

---

## 5. 산출물

### (1) 구조 요약
- src_old/Demo.ConsoleApp: LLM API Provider 중심의 콘솔 데모
- src/OpenChat.*: 웹/서버 기반 채팅 및 문서 검색 서비스, UI/서비스 계층 분리

---