# ⚔️ Unity 2D Action Platformer Prototype

**Unity 2D 물리 엔진과 애니메이션 시스템을 활용한 횡스크롤 액션 플랫포머 프로젝트입니다.**

### 📄 Project Overview (프로젝트 개요)

이 프로젝트는 2D 플랫포머 게임의 핵심 메커니즘인 **플레이어 이동(물리 기반), 콤보 공격 시스템, 그리고 적(Enemy) 클래스의 상속 구조**를 구현하는 데 중점을 둔 학습용 프로토타입입니다. Unity의 `Rigidbody2D`를 이용한 정교한 조작감과 `Animator` 상태 머신을 연동하여 자연스러운 캐릭터 동작을 구현했습니다.

* **개발 목표**: 2D 물리 이동 구현, 애니메이션 이벤트 처리, OOP(상속)를 통한 적 캐릭터 설계
* **주요 기능**: 2단 콤보 공격, 레이캐스트(Raycast) 기반 접지 판정, 카메라 추적

### 🛠 Tech Stack (기술 스택)

| Category | Stack |
| :--- | :--- |
| **Engine** | Unity 2D |
| **Language** | C# |
| **Physics** | BoxCollider2D, Rigidbody2D, Raycast |
| **Animation** | Mecanim (Animator Controller) |

### ✨ Key Features (핵심 기능)

#### 1. 🏃‍♂️ 물리 기반 플레이어 컨트롤러 (`PlayerMove.cs`)
* **기능**: 키보드 입력을 받아 가속, 점프, 낙하 등의 물리 동작을 수행합니다.
* **구현**:
    * `Rigidbody2D.velocity`를 직접 제어하여 부드러운 이동과 멈춤 구현.
    * `Physics2D.Raycast`를 사용하여 바닥(Platform)과의 거리를 감지, 정확한 착지(Ground Check) 및 점프/낙하 상태 전환.
    * `FixedUpdate` 내에서 이동 로직을 처리하여 물리 연산의 안정성 확보.

#### 2. 🗡️ 콤보 공격 및 애니메이션 시스템
* **기능**: 연속적인 공격 입력에 따라 다른 모션이 나가는 콤보 시스템입니다.
* **구현**:
    * `attackMotion` 변수(Integer)를 사용하여 1타, 2타 공격을 구분.
    * `Animation Event` (`AlertObservers`)를 활용하여 공격 애니메이션이 끝나는 시점을 코드로 전달받아 상태 초기화.
    * 걷기, 점프, 낙하, 공격 등의 상태를 `Bool` 파라미터로 관리하여 애니메이터 상태 전이(Transition) 제어.

#### 3. 👾 OOP 기반의 적(Enemy) 설계 (`Enemy.cs`, `Slime.cs`)
* **기능**: 다양한 적을 쉽게 추가할 수 있도록 부모 클래스를 설계했습니다.
* **구현**:
    * **Base Class (`Enemy`)**: HP, 공격 속도, 방어력 등 모든 적이 공통으로 가지는 스탯과 `Attack()`, `Death()` 등의 가상 함수(Virtual Method) 정의.
    * **Derived Class (`Slime`)**: `Enemy`를 상속받아 슬라임 고유의 HP 설정 및 피격 로직 구현 (Override).

#### 4. 🎥 카메라 트래킹 (`CameraMovement.cs`)
* **기능**: 플레이어가 이동함에 따라 카메라가 부드럽게 따라갑니다.
* **구현**: 플레이어의 X 좌표가 특정 지점을 넘어갈 때 카메라의 위치를 업데이트하여 맵 진행 방향으로 시야 확보.

### 📂 File Structure (주요 스크립트 구조)

* `PlayerMove.cs`: 플레이어의 이동, 점프, 공격 입력 및 애니메이션 동기화를 담당하는 핵심 컨트롤러.
* `Enemy.cs`: 모든 적 캐릭터의 부모 클래스로, 공통 스탯과 메서드를 정의.
* `Slime.cs`: `Enemy`를 상속받은 구체적인 몬스터 클래스. 체력 관리 및 사망 로직 포함.
* `CameraMovement.cs`: 플레이어를 추적하는 카메라 스크립트.
* `PlayerAtk.cs` / `Spell.cs`: 공격 및 스킬 시스템을 위한 구조.
