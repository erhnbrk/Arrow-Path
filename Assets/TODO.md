# Arrow's Path - Agile Development Backlog

## Sprint Overview
**Current Status:** Core mechanics and composition architecture ✅  
**Next Target:** Month 1 deliverables (Whispering Woods MVP)

---

## 🔥 CURRENT SPRINT - Core Foundation

### ✅ COMPLETED
- [x] Composition over inheritance architecture
- [x] Unity new Input System integration  
- [x] Modern jump mechanics (speed-based with apex gravity)
- [x] Split MovementComponent and JumpComponent
- [x] Bow draw and aim system (drag to power)
- [x] Character facing and sprite flipping
- [x] Component-based player system:
  - [x] MovementComponent (horizontal only)
  - [x] JumpComponent (with apex float)
  - [x] AimingComponent  
  - [x] ShootingComponent
  - [x] GroundDetection
  - [x] LookAtMouse
- [x] Basic Arrow ricochet physics working
- [x] Ricochet count system (1 ricochet default)

### 🚧 IN PROGRESS
- [ ] **Basic Arrow Implementation** (Priority: High)
  - [ ] Arrow physics and collision
  - [ ] Ricochet system (max 4 bounces)
  - [ ] Arrow lifetime management
  - [ ] Visual feedback for trajectory

### 📋 TODO - Sprint Backlog

#### **Player System Polish** (Story Points: 8)
- [ ] Animation integration (idle, walking, aiming, shooting)
- [ ] Ground detection refinement
- [ ] Movement feel polish (acceleration, deceleration)
- [ ] Jump feel tuning

#### **Basic Arrow Mechanics** (Story Points: 13)
- [ ] Arrow prefab with collision
- [ ] Ricochet physics (bounce angles, energy loss)
- [ ] Max ricochet count system
- [ ] Arrow cleanup (lifetime, off-screen detection)
- [ ] Visual ricochet indicators
- [ ] Sound effects (shoot, bounce, hit)

#### **UI Foundation** (Story Points: 5)
- [ ] Arrow selector wheel (1-5 keys)
- [ ] Ricochet toggle indicator (right-click)
- [ ] Trajectory preview line
- [ ] Simple HUD layout

---

## 📅 MONTH 1 ROADMAP (Week-by-Week)

### Week 1: Arrow Mechanics ⭐ CURRENT
- [ ] Complete Basic Arrow implementation
- [ ] Ricochet system working
- [ ] Player shooting integration tested

### Week 2: First Puzzles
- [ ] 3 simple ricochet puzzles created
- [ ] Reset puzzle system (R key)
- [ ] Basic collision detection

### Week 3: Rope Arrow
- [ ] Rope Arrow mechanics
- [ ] Climbable rope physics
- [ ] Wood surface detection
- [ ] 3 rope-based puzzles

### Week 4: Whispering Woods
- [ ] 6 core puzzles complete
- [ ] 1 hidden shrine
- [ ] Basic environmental art
- [ ] Month 1 demo ready

---

## 🎯 EPIC BREAKDOWN

### EPIC 1: Arrow System (Month 1)
**Acceptance Criteria:** All 5 arrow types working with unique mechanics

- [ ] **Basic Arrow** - Standard ricochet (1-4 bounces)
- [ ] **Rope Arrow** - Creates climbable ropes on wood
- [ ] **Gravity Arrow** - Creates attraction field (direct hit only)
- [ ] **Portal Arrow** - Orange/blue portal pairs (2 shots)
- [ ] **Chain Arrow** - Links 3 objects with electric chains

### EPIC 2: Puzzle Framework (Month 1-2)
**Acceptance Criteria:** Modular puzzle system supporting all mechanics

- [ ] Puzzle reset system
- [ ] Target/trigger system
- [ ] Interactive objects (doors, switches, platforms)
- [ ] Puzzle completion detection
- [ ] Progress tracking

### EPIC 3: Whispering Woods (Month 1)
**Acceptance Criteria:** Complete first biome (20 minutes gameplay)

- [ ] 6 core puzzles (Basic + Rope arrows)
- [ ] 1 hidden shrine (+1 Basic ricochet)
- [ ] Environmental storytelling
- [ ] Biome completion flow

### EPIC 4: Visual & Audio (Month 2-3)
**Acceptance Criteria:** Cohesive art style and sound design

- [ ] Character animations
- [ ] Environmental art (4 biomes)
- [ ] Arrow visual effects
- [ ] Sound design and music
- [ ] UI/UX polish

---

## 🐛 TECHNICAL DEBT & BUGS

### High Priority
- [ ] Arrow collision sometimes unreliable on fast-moving arrows
- [ ] Trajectory line not always accurate for complex ricochets
- [ ] Player facing direction conflicts with aiming in edge cases

### Medium Priority  
- [ ] Component initialization order dependencies
- [ ] Input system cleanup in PlayerInputHandler
- [ ] Memory management for arrow pooling

### Low Priority
- [ ] Code documentation
- [ ] Unit tests for arrow physics
- [ ] Performance profiling

---

## 🎨 ART & DESIGN BACKLOG

### Characters
- [ ] Sora character sprites (idle, walk, aim, shoot)
- [ ] Sora animation set
- [ ] Character expression system

### Environment - Whispering Woods
- [ ] Tileset creation (grass, wood, stone)
- [ ] Background parallax layers
- [ ] Interactive objects (targets, switches)
- [ ] Ancient ruins aesthetic
- [ ] Lighting and atmosphere

### UI Elements
- [ ] Arrow selector wheel design
- [ ] Trajectory line styling
- [ ] Ricochet indicators
- [ ] Progress tracking UI
- [ ] Settings menu

---

## 📊 DEFINITION OF DONE

### For Features:
- [ ] Code reviewed and tested
- [ ] Performance acceptable (60 FPS)
- [ ] Input responsive and intuitive
- [ ] Visual feedback clear
- [ ] Audio integrated (if applicable)
- [ ] Works on target platforms

### For Puzzles:
- [ ] Solvable in under 3 minutes
- [ ] Multiple solution paths possible
- [ ] Clear visual language
- [ ] Integrated with story/theme
- [ ] Reset functionality working
- [ ] Playtested by team member

### For Biomes:
- [ ] All puzzles complete and polished
- [ ] Environmental storytelling clear
- [ ] 15-35 minute playtime
- [ ] Hidden shrine accessible
- [ ] Smooth progression flow
- [ ] Art and audio complete

---

## 🎯 NEXT MILESTONE: Whispering Woods Demo
**Target Date:** End of Month 1  
**Scope:** Playable first biome with Basic + Rope arrows

**Success Criteria:**
- [ ] 6 puzzles + 1 shrine playable
- [ ] 15-20 minutes gameplay
- [ ] All core mechanics working
- [ ] Basic UI functional  
- [ ] Stable build on all platforms

---

## 📝 DAILY STANDUP TEMPLATE

**What did I complete yesterday?**
**What will I work on today?**  
**Any blockers or dependencies?**
**Is this sprint on track for our milestone?**

---

*Last Updated: [Current Date]*  
*Sprint Duration: 2 weeks*  
*Team: 2-3 developers*  
*Next Review: End of current sprint*