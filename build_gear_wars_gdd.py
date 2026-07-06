from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.section import WD_SECTION
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.text import WD_BREAK
from pathlib import Path

OUT = Path(r"D:\G\Gear_Wars_Comprehensive_Game_Design.docx")
NAVY = "172433"; STEEL = "34505F"; ORANGE = "E56A2B"; PALE = "EEF2F4"; LIGHT = "F6F7F8"; WHITE = "FFFFFF"; GRAY = "5E6870"; RED = "9A2F2F"

doc = Document()
sec = doc.sections[0]
sec.top_margin = sec.bottom_margin = sec.left_margin = sec.right_margin = Inches(1)
sec.header_distance = sec.footer_distance = Inches(.492)

styles = doc.styles
normal = styles['Normal']; normal.font.name='Calibri'; normal.font.size=Pt(11); normal.font.color.rgb=RGBColor.from_string(NAVY)
normal.paragraph_format.space_after=Pt(6); normal.paragraph_format.line_spacing=1.25
for name,size,color,before,after in [('Title',30,NAVY,0,8),('Subtitle',15,STEEL,0,18),('Heading 1',16,ORANGE,18,10),('Heading 2',13,STEEL,14,7),('Heading 3',12,NAVY,10,5)]:
    s=styles[name]; s.font.name='Calibri'; s.font.size=Pt(size); s.font.color.rgb=RGBColor.from_string(color); s.font.bold=name!='Subtitle'
    s.paragraph_format.space_before=Pt(before); s.paragraph_format.space_after=Pt(after); s.paragraph_format.keep_with_next=True
for n in ['List Bullet','List Number']:
    s=styles[n]; s.font.name='Calibri'; s.font.size=Pt(11); s.paragraph_format.left_indent=Inches(.375); s.paragraph_format.first_line_indent=Inches(-.188); s.paragraph_format.space_after=Pt(4); s.paragraph_format.line_spacing=1.25

def shade(cell, fill):
    tcPr=cell._tc.get_or_add_tcPr(); shd=tcPr.find(qn('w:shd'))
    if shd is None: shd=OxmlElement('w:shd'); tcPr.append(shd)
    shd.set(qn('w:fill'), fill)

def margins(cell, top=80, start=120, bottom=80, end=120):
    tc=cell._tc.get_or_add_tcPr(); mar=tc.first_child_found_in('w:tcMar')
    if mar is None: mar=OxmlElement('w:tcMar'); tc.append(mar)
    for tag,val in [('top',top),('start',start),('bottom',bottom),('end',end)]:
        x=mar.find(qn('w:'+tag))
        if x is None: x=OxmlElement('w:'+tag); mar.append(x)
        x.set(qn('w:w'),str(val)); x.set(qn('w:type'),'dxa')

def set_repeat(row):
    trPr=row._tr.get_or_add_trPr(); e=OxmlElement('w:tblHeader'); e.set(qn('w:val'),'true'); trPr.append(e)

def table(headers, rows, widths):
    t=doc.add_table(rows=1, cols=len(headers)); t.alignment=WD_TABLE_ALIGNMENT.CENTER; t.autofit=False
    tPr=t._tbl.tblPr; tw=tPr.find(qn('w:tblW')); tw.set(qn('w:w'),'9360'); tw.set(qn('w:type'),'dxa')
    ind=OxmlElement('w:tblInd'); ind.set(qn('w:w'),'120'); ind.set(qn('w:type'),'dxa'); tPr.append(ind)
    grid=t._tbl.tblGrid; [grid.remove(c) for c in list(grid)]
    for w in widths: c=OxmlElement('w:gridCol'); c.set(qn('w:w'),str(w)); grid.append(c)
    for i,h in enumerate(headers):
        c=t.rows[0].cells[i]; c.width=Inches(widths[i]/1440); shade(c,STEEL); margins(c); c.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
        p=c.paragraphs[0]; p.paragraph_format.space_after=Pt(0); r=p.add_run(h); r.bold=True; r.font.color.rgb=RGBColor(255,255,255); r.font.size=Pt(9.5)
    set_repeat(t.rows[0])
    for ri,row in enumerate(rows):
        cells=t.add_row().cells
        for i,v in enumerate(row):
            c=cells[i]; c.width=Inches(widths[i]/1440); margins(c); c.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
            if ri%2: shade(c,LIGHT)
            p=c.paragraphs[0]; p.paragraph_format.space_after=Pt(0); p.paragraph_format.line_spacing=1.08; r=p.add_run(str(v)); r.font.size=Pt(9.2)
    doc.add_paragraph().paragraph_format.space_after=Pt(0)
    return t

def p(text='', bold=False, italic=False, color=None, align=None, after=6):
    q=doc.add_paragraph(); q.paragraph_format.space_after=Pt(after)
    if align is not None: q.alignment=align
    r=q.add_run(text); r.bold=bold; r.italic=italic
    if color: r.font.color.rgb=RGBColor.from_string(color)
    return q

def bullets(items):
    for x in items: doc.add_paragraph(x, style='List Bullet')

def callout(label,text,fill=PALE):
    t=doc.add_table(rows=1,cols=1); t.autofit=False; t.alignment=WD_TABLE_ALIGNMENT.CENTER
    c=t.cell(0,0); c.width=Inches(6.5); shade(c,fill); margins(c,140,180,140,180)
    q=c.paragraphs[0]; q.paragraph_format.space_after=Pt(0); a=q.add_run(label+'  '); a.bold=True; a.font.color.rgb=RGBColor.from_string(ORANGE); q.add_run(text)
    doc.add_paragraph().paragraph_format.space_after=Pt(0)

def page(): doc.add_page_break()
def h1(x): doc.add_heading(x,1)
def h2(x): doc.add_heading(x,2)
def h3(x): doc.add_heading(x,3)

# Header / footer
hp=sec.header.paragraphs[0]; hp.text='GEAR WARS  |  GAME DESIGN & TECHNICAL ARCHITECTURE'; hp.style=styles['Normal']; hp.runs[0].font.size=Pt(8); hp.runs[0].font.color.rgb=RGBColor.from_string(GRAY)
fp=sec.footer.paragraphs[0]; fp.alignment=WD_ALIGN_PARAGRAPH.RIGHT
fp.add_run('CONFIDENTIAL  |  JULY 2026  |  ')
field=OxmlElement('w:fldSimple'); field.set(qn('w:instr'),'PAGE'); fp._p.append(field)
for r in fp.runs: r.font.size=Pt(8); r.font.color.rgb=RGBColor.from_string(GRAY)

# Cover
p('GAME DESIGN & TECHNICAL ARCHITECTURE',True,False,ORANGE,WD_ALIGN_PARAGRAPH.CENTER,18)
p('',after=70)
q=doc.add_paragraph(style='Title'); q.alignment=WD_ALIGN_PARAGRAPH.CENTER; q.add_run('GEAR WARS')
q=doc.add_paragraph(style='Subtitle'); q.alignment=WD_ALIGN_PARAGRAPH.CENTER; q.add_run('Competitive industrial physics combat for mobile')
p('A consolidated product vision, gameplay specification, systems architecture, delivery roadmap, and recommendation set.',False,True,GRAY,WD_ALIGN_PARAGRAPH.CENTER,40)
table(['DOCUMENT','VALUE'], [('Status','Recommended production direction'),('Audience','Game design, engineering, art, product, QA, live operations'),('Primary platform','Android first; iOS second'),('Target','60 FPS baseline; optional 120 FPS presentation on capable devices'),('Version','1.0 — July 2026')],[2300,7060])
p('',after=30)
callout('NORTH STAR','A fighting game crossed with an engineering sandbox: readable in seconds, mastered over months, and capable of producing stories about improbable machines that somehow worked.')

page(); h1('1. Executive Summary')
p('Gear Wars is a fast 1v1 arena combat game in which players assemble, launch, steer, and strategically damage modular industrial gears. Its differentiation comes from the intersection of tactile physics, localized structural failure, expressive machine-building, and competitive counterplay.')
callout('CORE RECOMMENDATION','Build a readable sector-based competitive combat game first. Treat detailed tooth destruction as visual presentation layered over authoritative gameplay state, establish networking boundaries before content production, and delay economy systems until combat retention is proven.')
h2('Product promise')
bullets(['Matches last approximately 75–120 seconds and create a clear opening, escalation, critical phase, and finish.','Player decisions—launch timing, steering, boost, braking, feints, positioning, and roster sequencing—determine outcomes.','Every component adds a strength and a visible weakness; rarity expands expression rather than raw power.','Damage changes how a gear behaves during the current fight, creating adaptation and comeback opportunities.','Ranked play is predictable and normalized; monetization remains cosmetic and convenience-neutral.'])
h2('Primary design risks')
table(['RISK','WHY IT MATTERS','DESIGN RESPONSE'],[
('Unreadable physics','Players cannot learn from wins or losses.','Strong tells, sector UI, event feed, replay, controlled hazards.'),
('Simulation over fun','Engineering accuracy can create slow or arbitrary combat.','Use authentic-feeling, deliberately tuned game physics.'),
('Build dominance','A solved meta invalidates experimentation.','Budgets, tradeoffs, counters, telemetry-driven balance.'),
('Punitive progression','Wear and repair can feel like an artificial tax.','Make maintenance optional optimization and expression.'),
('Network divergence','Rigidbody2D is not cross-platform deterministic.','Authoritative server with prediction and reconciliation.')],[1650,3300,4410])

page(); h1('2. Vision, Audience, and Design Pillars')
h2('Fantasy and tone')
p('The player is a combat engineer operating brutal, precision-built machines in living industrial arenas. The visual world is heavy and credible: furnaces, steel, hydraulics, oil, vibration, white-hot metal, and showers of sparks. The experience must not resemble a toy-spinner fantasy.')
h2('Target audience')
table(['SEGMENT','MOTIVATION','DESIGN NEED'],[
('Competitive action players','Mechanical mastery and ranked progression','Responsive controls, fairness, readable counters, replays.'),
('Buildcrafters','Discovering unusual synergies','Low-cost experimentation, deep tradeoffs, build sharing.'),
('Physics-sandbox players','Emergent outcomes and spectacle','Plausible reactions, breakage, debris, unusual arenas.'),
('Collectors/social players','Identity and community recognition','Cosmetics, mastery, clubs, showcases, seasonal themes.')],[1900,3000,4460])
h2('Four enforceable pillars')
h3('1. Readable mechanical combat'); p('Every hit, state change, hazard, and counter is legible on a phone-sized screen. Spectacle reinforces information rather than hiding it.')
h3('2. Skill over statistics'); p('Input timing, trajectory, energy management, positioning, damage-sector protection, and roster decisions outweigh collection level.')
h3('3. Expressive engineering'); p('Components create behavior, not merely numbers. Powerful properties always carry exploitable weaknesses.')
h3('4. Competitive integrity'); p('Server authority, normalized ranked rules, predictable hazards, audit-friendly simulation events, and cosmetic monetization protect trust.')
h2('Explicit non-goals')
bullets(['Literal material-science simulation at the expense of feel or readability.','Pay-to-win parts, repair timers, or selling relief from deliberately imposed friction.','Untelegraphed instant-kill hazards in ranked play.','A production-scale economy before the combat and build systems demonstrate retention.'])

page(); h1('3. Core Experience and Match Structure')
h2('Core loop')
p('Fight → recover salvage → analyze performance → modify a build → test → choose a roster → compete. Each stage should feed the next without preventing immediate rematches.')
h2('Match format')
table(['PHASE','TIME','PLAYER EXPERIENCE','SYSTEM PURPOSE'],[
('Roster reveal','5–8 s','See opposing archetypes and arena conditions.','Creates informed anticipation without exposing exact tuning.'),
('Launch','3–5 s','Aim, rev, and release inside a precision window.','Establishes opening trajectory and controlled advantage.'),
('Engagement','30–50 s','Steer, boost, brake, feint, grind, reposition.','Primary mastery loop and localized damage.'),
('Critical','15–25 s','Armor opens, heat rises, handling degrades.','Escalation, adaptation, comeback potential.'),
('Resolution','5–10 s','Core break, ring failure, ring-out, or objective.','Clear finish and causal summary.'),
('Redeploy','5–8 s','Choose next gear and one tactical adjustment.','Connects the three-gear roster into one strategic match.')],[1250,950,3500,3660])
h2('Victory conditions')
bullets(['Primary ranked condition: destroy two of the opponent’s three gear cores.','Secondary resolution: ring-out or objective completion in modes that explicitly support it.','Sudden death: shrinking safe operating area plus universal overdrive—not arbitrary damage ticks.','Ties resolve through remaining core integrity, controlled objective time, then dealt structural damage.'])
callout('MATCH PRINCIPLE','The player should be able to explain the decisive mistake or adaptation within ten seconds of the result screen.')

page(); h1('4. Controls, Resources, and Counterplay')
h2('Mobile control vocabulary')
table(['INPUT','ACTION','COST / COMMITMENT','READABLE COUNTER'],[
('Drag','Aim before launch; apply limited torque while active','Low kinetic-energy drain','Pressure direction or deny space.'),
('Release','Launch at current trajectory and RPM','Commits opening vector','Brake, evade, or intercept.'),
('Swipe','Hydraulic boost toward swipe direction','High KE; brief vulnerable recovery','Sidestep, armored brake, punish flank.'),
('Hold','Magnetic braking / guard','KE drain, heat gain, position loss','Feint, grind, reposition behind.'),
('Short reverse swipe','Feint impulse','Small KE cost; minimal damage','Delay reaction and retain pressure.'),
('Sector tap','Bias guarding toward a damaged sector','Reduces protection elsewhere','Change attack angle.')],[1450,2450,2600,2860])
h2('Kinetic Energy')
p('KE is a rapidly regenerating tactical resource shared by steering, boost, brake, and sector guarding. Shared cost prevents action spam and makes every exchange an economic choice. Regeneration slows while overheated or grinding continuously.')
h2('Counter structure')
table(['ACTION','BEATS','LOSES TO'],[
('Boost','Passive repositioning; exposed brittle sectors','Brake, sidestep, post-boost punish'),('Brake','Committed frontal boost','Feint, heat pressure, rear attack'),('Feint','Early brake reaction','Patient defense, low-energy response'),('Sustained grind','Armor and low-friction builds','Displacement, thermal venting'),('Reposition','Protects critical sectors','Zone denial and arena control')],[2200,3580,3580])
h2('Launch design')
p('The rev-and-release mechanic should reward precision without deciding the match. A perfect launch grants a modest temporary torque and wear-efficiency benefit. Over-rev creates visible heat and slower early KE recovery. Accessibility options may widen timing windows without changing maximum outcomes.')

page(); h1('5. Damage, Heat, and Physical Behavior')
h2('Recommended simulation granularity')
p('Use 8–16 authoritative structural sectors per gear. Individual teeth remain visual instances mapped to sector state. This preserves localized breakage while reducing network state, balancing complexity, callback-order sensitivity, and mobile CPU cost.')
table(['SECTOR STATE','GAMEPLAY EFFECT','PLAYER FEEDBACK'],[
('Integrity','At thresholds, armor cracks and the core becomes exposed.','Fracture lines, material loss, clear state icon.'),
('Temperature','Lowers strength and alters friction response.','Black → red → orange/white shader ramp; heat audio.'),
('Teeth remaining','Reduces grind grip and impact reliability.','Missing silhouettes, asymmetric spark rhythm.'),
('Mass contribution','Loss changes balance and wobble.','Visible eccentric rotation and handling drift.'),
('Exposure','Allows direct core damage.','Distinct color, warning pulse, directional UI marker.')],[2000,3800,3560])
h2('Physical consequences')
bullets(['Missing teeth reduce traction during sustained contact.','Uneven mass creates a predictable wobble that skilled players can exploit.','Bearing damage increases angular drag and KE costs.','Ring fractures expose the hub and may detach bounded visual fragments.','Motor damage reduces acceleration rather than disabling input.','Stress relaxes over time unless cracks become permanent; heat dissipates continuously.'])
h2('Thermal model')
p('Friction heat per simulation step should use ΔQ = η μ Fₙ |vₜ| Δt. Impact damage should derive from effective impulse/energy, material response, attack angle, and sector condition. Material curves should be authored and tunable rather than inferred from real-world values alone.')
callout('IMPLEMENTATION RULE','Gameplay state owns mass distribution. Recalculate mass, inertia, and center of mass from surviving sectors at controlled simulation boundaries; never accumulate arbitrary offsets inside collision callbacks.')

page(); h1('6. Modular Gear Assembly and Balance')
h2('Build slots')
bullets(['Hub: baseline mass distribution, core durability, and attachment capacity.','Ring: radius, tooth count, armor profile, and sector allocation.','Bearings: drag, shock tolerance, and thermal behavior.','Drive core: torque curve, maximum RPM, heat generation, and KE regeneration.','Teeth / edge: impact, grinding, fracture, and friction characteristics.','Attachment: one rule-changing utility such as magnetic pulse, vent, anchor, or shield.'])
h2('Material archetypes')
table(['MATERIAL','ADVANTAGE','EXPLOITABLE WEAKNESS'],[
('Steel','Reliable, durable, repairable','Heavy; moderate thermal ceiling.'),('Titanium','High strength-to-mass; responsive','Lower grinding grip; costly energy profile.'),('Brass','High friction and heat transfer','Softens rapidly; moderate integrity.'),('Carbon composite','Light; fast acceleration','Brittle under concentrated impact.'),('Tungsten alloy','Extreme stored momentum','Slow acceleration; bearing shock and poor recovery.'),('Ceramic','Heat resistant; sharp edge retention','Catastrophic brittle fracture under shock.')],[1900,3630,3830])
h2('Build budgets')
p('Every ranked build must satisfy weight, power, heat, and complexity budgets. Increasing one property consumes capacity elsewhere. Rarity unlocks alternate behaviors, tuning ranges, cosmetic treatments, or sidegrades—not superior baseline efficiency.')
h2('Reference archetypes')
table(['ARCHETYPE','WIN CONDITION','COUNTERPLAY'],[
('Flywheel','Build momentum, then land one decisive impact.','Deny acceleration, force turns, attack bearings.'),('Shredder','Match contact speed and generate sustained heat.','Displace, vent, use low-friction armor.'),('Wobbler','Time eccentric hammer impacts around defenses.','Track cadence, attack unstable recovery window.'),('Anchor','Absorb frontal force and control space.','Feint, flank, overheat, win objectives.'),('Skirmisher','Accelerate quickly and rotate attacks across sectors.','Trap against geometry; punish low mass.')],[1900,3700,3760])

page(); h1('7. Rosters, Arenas, and Modes')
h2('Three-gear roster')
p('The roster is one strategic match, not three disconnected rounds. After a gear is destroyed, the player selects the next gear with knowledge of arena state and may make one bounded adjustment. Defeated gears leave persistent, low-cost debris or field effects that create team sequencing.')
bullets(['Reveal archetypes but conceal exact tuning.','Let support-oriented gears cool, magnetize, clear, or prepare the arena for successors.','Use a roster-wide weight or power budget to prevent three maximal builds.','Prevent hard-lock counterpicks by ensuring every archetype has at least one execution-based escape route.'])
h2('Arena rules')
table(['POOL','DESIGN STANDARD','EXAMPLES'],[
('Ranked','Symmetric, telegraphed, learnable, low-variance','Timed furnace lanes, controllable magnet zones.'),('Casual','Higher spectacle and environmental disruption','Molten drops, crushing clockwork, oil floods.'),('Event','Temporary experimental rules','Low gravity, shared reactor, unstable materials.')],[1700,4000,3660])
h2('Hazard principles')
bullets(['Telegraph activation several seconds ahead using shape, sound, and UI.','Use fixed or learnable cycles; randomness may vary placement but not warning quality.','Prefer player-triggered hazards over passive coin flips.','Exclude unreliable instant kills from ranked.','Reveal arena conditions before roster lock whenever those conditions change viable builds.'])
h2('Mode roadmap')
table(['MODE','OBJECTIVE','ROLE'],[
('Core Break','Destroy opposing cores','Primary ranked mode.'),('King of the Cog','Hold a moving control zone','Tests positioning and displacement.'),('Salvage Run','Secure valuable debris and extract','Creates risk/reward routing.'),('Reactor Relay','Charge nodes with kinetic impacts','Rewards controlled momentum.'),('Gearbox 2v2','Coordinate setup and impact','Social expansion after 1v1 stability.')],[1700,3800,3860])

page(); h1('8. Progression, Economy, and Live Service')
h2('Progression principles')
bullets(['Never prevent play because a favorite gear is worn or under repair.','Ranked normalizes performance-affecting upgrade levels.','Salvage unlocks blueprints and expression; it does not transfer an opponent’s rare power directly.','Experimentation is cheap: duplicate, revert, simulate, and share builds instantly.','Monetization cannot sell statistical advantage or relief from manufactured inconvenience.'])
h2('Recommended progression layers')
table(['LAYER','REWARD','RETENTION PURPOSE'],[
('Account','Modes, systems, quality-of-life tools','Onboarding and breadth.'),('Blueprint discovery','New sidegrades and behavior options','Exploration and collection.'),('Archetype mastery','Cosmetics, badges, telemetry insights','Long-term identity and competence.'),('Ranked season','Tier, title, banner, end-of-season cosmetics','Competitive goals.'),('Battle pass','Trails, shaders, fracture effects, garage themes','Predictable cosmetic value.'),('Club / community','Shared challenges and showcases','Social belonging and creation.')],[1800,3780,3780])
h2('Maintenance redesign')
p('Maintenance becomes an optional tuning ritual: clean a machine for presentation, apply a temporary experimental modifier in unranked modes, or inspect wear patterns for learning. It never blocks matchmaking, removes owned parts, or creates a paid bypass.')
h2('Social retention')
bullets(['Build codes, replay sharing, and opponent build inspection after matches.','Weekly constrained-build contests and “Machine of the Week” voting.','Clubs with collaborative engineering challenges.','Asynchronous ghost battles against recorded input traces.','Spectator overlays that explain heat, sector integrity, KE use, and decisive impacts.'])

page(); h1('9. UX, Feedback, Accessibility, and Onboarding')
h2('Combat information hierarchy')
table(['PRIORITY','INFORMATION','PRESENTATION'],[
('Immediate','Threat direction, boost/brake state, exposed sector','World-space tells plus edge indicators.'),('Tactical','KE, heat, active damage, hazard countdown','Compact HUD; color and shape redundant.'),('Strategic','Opponent archetype, remaining roster, arena phase','Top-level persistent match strip.'),('Post-match','Decisive exchanges and build performance','Timeline, damage map, replay bookmarks.')],[1300,3900,4160])
h2('Feedback language')
bullets(['Impact: brief hit-stop, directional camera impulse, pitch-scaled metal transient, bounded particles.','Grinding: continuous spark stream tied to tangential speed and friction, not arbitrary intensity.','Heat: shader ramp, audio distortion, UI pulse, and optional haptic cadence.','Fracture: silhouette change first; debris supports the event but never obscures it.','Defense: distinct magnetic field and low-frequency response so braking cannot be mistaken for lag.'])
h2('Onboarding sequence')
table(['STEP','PLAYER LEARNS','SUCCESS CHECK'],[
('1','Aim, rev, release','Land a controlled launch.'),('2','Steer and conserve KE','Reach a marked zone.'),('3','Boost versus brake','Win a scripted exchange.'),('4','Read heat and exposed sectors','Attack the highlighted weakness.'),('5','Modify one component','Explain the gained strength and weakness.'),('6','Complete first bot match','Identify the decisive event on result screen.')],[900,4050,4410])
h2('Accessibility')
bullets(['Color-blind-safe palettes with shape and animation redundancy.','Adjustable shake, flash, particles, haptics, and audio compression.','Wider launch windows and optional aim stabilization without higher outcome ceilings.','Left/right-handed layouts, scalable HUD, remappable gestures, and reduced-motion menus.'])

page(); h1('10. Technical Architecture')
h2('Simulation strategy')
callout('DECISION','Use authoritative server physics for online competition. Clients predict local controls, interpolate remote state, and reconcile against authoritative snapshots. Do not claim cross-platform determinism from Rigidbody2D plus FixedUpdate.')
h2('Layered assemblies')
table(['ASSEMBLY','RESPONSIBILITY','DEPENDENCY RULE'],[
('GearWars.Domain','Immutable definitions, value types, commands, events','No Unity or infrastructure references.'),('GearWars.Simulation','Combat rules, sectors, thermal/damage resolution','Depends on Domain only.'),('GearWars.Application','Match flow, roster, modes, use cases','Depends on Domain and Simulation.'),('GearWars.Networking','Command transport, snapshots, reconciliation','Adapts Application contracts; no presentation logic.'),('GearWars.UnityAdapters','Input, Rigidbody2D bridge, rendering, audio, lifecycle','Converts Unity events to/from application state.'),('GearWars.Presentation','UI presenters, HUD, menus, effects orchestration','Reads view models/events; never decides combat.'),('GearWars.Persistence','Inventory, account, local/cloud save adapters','Implements domain/application ports.'),('GearWars.Tests','Unit, deterministic scenario, soak, latency tests','May reference all testable layers.')],[2200,4200,2960])
h2('Runtime state separation')
bullets(['GearSimulationState: authoritative position, velocity, KE, temperature, sectors, status.','GearMassDistribution: derived mass, inertia, and center of mass.','ImpactResolver: order-stable collision event resolution.','SectorDamageSystem and ThermalSystem: pure, testable rules.','GearPhysicsAdapter: Unity integration only.','GearEffectsPresenter: pooled particles, audio, haptics, and shaders from events.'])
h2('Data authoring')
p('ScriptableObjects are authoring assets. At load time, validate and convert them into immutable runtime definitions with stable IDs and version hashes. Save data stores IDs and tuning versions rather than Unity object references.')

page(); h1('11. Networking, Security, and Replays')
h2('Authoritative flow')
table(['STAGE','SERVER','CLIENT'],[
('Input','Validate sequence, time window, energy, and rate.','Sample, timestamp, send, and predict.'),('Simulation','Resolve motion, abilities, impacts, damage, and match state.','Run presentation prediction for owned gear.'),('Snapshot','Send compressed state plus event IDs.','Buffer, interpolate, reconcile without duplicate effects.'),('Collision','Own final impulse and damage outcome.','Show predicted contact, correct authoritative result.'),('Result','Sign final match record and rewards.','Display causal summary and request replay data.')],[1500,3920,3940])
h2('Snapshot contents')
bullets(['Tick, transform, linear/angular velocity, KE, global heat summary.','Sector integrity/temperature deltas and exposure bitmasks.','Ability state, arena phase, roster state, and authoritative event sequence.','Build definition hash and simulation tuning version.'])
h2('Latency strategy')
p('Begin with a 60 Hz server simulation and profile. Send snapshots at a lower measured rate, interpolate remote actors, and keep input commands compact. Increase simulation frequency only when collision quality demonstrably requires it. Test at 40–250 ms latency, jitter, packet loss, and mobile reconnect conditions.')
h2('Security')
bullets(['Server validates build budgets, cooldowns, KE, motion envelopes, ownership, and rewards.','Client heartbeat and speed checks are signals, not the source of truth.','Economy transactions are idempotent, server-issued, and audit logged.','Do not trust client collision damage, match results, clock time, or inventory counts.'])
h2('Replay model')
p('Store authoritative input commands, periodic correction keyframes, simulation version, build hashes, arena seed, and event markers. Replays must remain viewable after tuning changes by retaining compatible simulation versions or baking state snapshots.')

page(); h1('12. Performance and Production Budgets')
h2('Targets')
table(['AREA','BASELINE','MEASUREMENT'],[
('Frame rate','Stable 60 FPS on named mid-range Android reference devices','Frame-time percentiles during worst-case combat.'),('Premium display','Optional 120 FPS presentation','Thermal/battery-aware dynamic mode.'),('Simulation','Start at 60 Hz','Collision quality and server cost comparison.'),('Managed memory','Zero allocations in simulation/collision hot paths','Profiler capture across complete match.'),('Visual effects','Fixed pool and per-frame spawn cap','Worst-case fracture + hazard scene.'),('Networking','Explicit bytes/sec and snapshot budgets','Real-device relay sessions under loss/jitter.'),('Loading','Addressable cosmetic streaming outside critical play','Cold and warm launch telemetry.')],[1800,3300,4260])
h2('Optimization order')
bullets(['Measure representative gameplay before introducing DOTS, Burst, or Jobs.','Keep authoritative state compact and contiguous. Burst sector evaluation only when profiling justifies it.','Pool particles, fragments, decals, UI markers, and audio voices.','Batch or instance visual teeth; never create one network object per tooth.','Scale particles, heat distortion, shadows, and debris independently.','Separate rendering frame rate from simulation tick rate.'])
h2('Reference-device matrix')
p('Before optimization gates are accepted, name at least one low, two mid-range, and one premium Android device, plus supported iPhone generations. Track CPU/GPU frame time, thermal throttling, memory pressure, battery drain, and network behavior over repeated 20-minute sessions.')

page(); h1('13. Delivery Roadmap and Exit Criteria')
table(['PHASE','DELIVERABLE','EXIT CRITERIA'],[
('0 — Combat proof','Offline gray-box: two gears, five actions, sectors, heat, fracture, one arena, bots.','Players understand outcomes; controls feel responsible; three archetypes counter one another.'),
('1 — Competitive simulation','Separated simulation/presentation, commands, snapshots, reconciliation, automated scenarios.','Repeatable server outcomes; acceptable correction behavior under latency tests.'),
('2 — Modular assembly','Slots, budgets, analyzer, sandbox, build codes, roster rules.','No dominant all-purpose build; experimentation is fast and explainable.'),
('3 — Feedback/content','Damage visuals, heat shader, pooled VFX/audio, accessibility, arena variants.','Readable on target phones at performance budget.'),
('4 — Multiplayer product slice','Matchmaking, reconnect, surrender, spectate, replay, telemetry.','Reliable complete sessions under mobile network conditions.'),
('5 — Progression/live ops','Inventory, blueprints, mastery, ranked season, cosmetics, cloud save.','Economy is fair, recoverable, observable, and does not distort ranked power.'),
('6 — Scale/polish','Optimization, security hardening, content pipeline, launch operations.','Device, soak, security, store, and live-operations gates pass.')],[1500,4200,3660])
h2('Vertical-slice content boundary')
bullets(['One ranked arena and one casual hazard variant.','Five build archetypes using a deliberately small component library.','One complete three-gear roster match.','Bot difficulty sufficient for repeatable testing—not production AI breadth.','One polished damage/heat feedback set.','No battle pass, store, crafting economy, or broad content catalog.'])
h2('Decision gates')
bullets(['Gate A — Fun: repeat play without external rewards.','Gate B — Readability: players explain outcomes accurately.','Gate C — Net viability: corrections remain acceptable under target latency.','Gate D — Build health: multiple archetypes and counter-strategies remain viable.','Gate E — Performance: worst-case scenes meet reference-device budgets.'])

page(); h1('14. Telemetry, Testing, and Balance Operations')
h2('Core telemetry')
table(['QUESTION','METRIC / EVENT'],[
('Are controls responsive?','Input-to-action latency, failed gesture rate, correction magnitude.'),('Are outcomes readable?','Post-match reason selection versus authoritative decisive event.'),('Is the meta healthy?','Pick/win rates by archetype, matchup, skill band, arena, and patch.'),('Are hazards fair?','Damage/deaths by warning exposure and escape opportunity.'),('Is progression healthy?','Build experimentation rate, blueprint adoption, return cadence.'),('Is networking acceptable?','RTT, jitter, loss, reconnect, reconciliation count and distance.')],[2600,6760])
h2('Automated tests')
bullets(['Golden combat scenarios with fixed inputs and expected state/event sequences.','Property tests for non-negative integrity, bounded heat, valid mass, and budget compliance.','Collision-order and duplicate-event tests.','Long soak matches for leaks, allocation drift, and numerical instability.','Network simulations across latency, jitter, loss, duplication, and reordering.','Save migration, offline conflict, inventory idempotency, and account recovery tests.'])
h2('Balance cadence')
p('Prefer small, interpretable tuning changes. Publish behavior-level notes, monitor high-skill and median cohorts separately, and retain build/version hashes for replay and analytics. Emergency changes should disable problematic configurations server-side without invalidating owned cosmetics or saves.')

page(); h1('15. Prioritized Recommendations')
table(['PRIORITY','RECOMMENDATION','EXPECTED IMPACT'],[
('P0','Prototype readable boost–brake–feint–reposition counterplay.','Determines whether the core fight has mastery.'),('P0','Use sector simulation with visual teeth.','Makes networking, balance, UX, and mobile performance tractable.'),('P0','Establish authoritative simulation boundaries in Phase 1.','Avoids expensive multiplayer redesign.'),('P0','Remove mandatory maintenance and direct rarity power.','Protects retention and competitive trust.'),('P1','Add handling consequences for damage.','Turns health loss into evolving tactics.'),('P1','Connect all three roster gears through sequencing and arena state.','Creates match-level strategy.'),('P1','Make ranked arenas predictable and telegraphed.','Reduces random-feeling losses.'),('P1','Ship analyzer, sandbox, duplication, rollback, and build codes.','Unlocks the engineering fantasy.'),('P2','Layer social contests, clubs, ghosts, and showcases.','Adds durable community retention.'),('P2','Expand modes only after Core Break is stable.','Preserves focus and production quality.')],[1100,4970,3290])
h2('Immediate 90-day plan')
table(['WINDOW','FOCUS','OUTPUT'],[
('Weeks 1–3','Input and combat feel','Gray-box launcher, steering, KE actions, camera and feedback.'),('Weeks 4–6','Damage and readability','Sector integrity, heat, exposure, wobble, causal HUD.'),('Weeks 7–9','Build expression','Five archetypes, budgets, sandbox, bot scenarios.'),('Weeks 10–12','Competitive architecture','Server-shaped simulation API, snapshots, latency prototype, playtest report.')],[1500,3500,4360])
callout('GO / NO-GO','Do not authorize broad content, economy, or live-service production until the vertical slice passes fun, readability, network viability, build-health, and performance gates.')

page(); h1('Appendix A — Revised Technical Rules')
bullets(['FixedUpdate is a scheduling mechanism, not a determinism guarantee.','Never derive authoritative outcomes from VFX, animation, transform hierarchy, or callback order.','Angles passed to trigonometric functions must use documented units.','Heat requires accumulation, dissipation, environmental exchange, and bounded material curves.','Stress requires recovery or persistent crack state; it cannot grow forever without design intent.','Tooth or sector mass loss must reflect authored mass distribution.','Use byte/enum state in native data where layout and serialization must be explicit.','No placeholder methods in production deliverables; interfaces may have complete no-op implementations only when behavior is intentionally optional.','Constructor injection applies to plain C# objects; Unity components use explicit composition-root initialization.','Zero allocation is enforced in measured hot paths, not as an ideological constraint on all code.'])
h2('Acceptance checklist for the first playable')
bullets(['A new player can launch and intentionally redirect a gear.','Boost and brake are visually distinguishable before impact.','A feint can provoke and punish an early brake.','Damage to one sector visibly and mechanically changes the gear.','Heat rises from sustained friction and falls after disengagement.','All three reference builds possess clear advantages and exploitable weaknesses.','The result screen names the decisive event and links to a replay moment.','Simulation and presentation can run independently in tests.','No managed allocations occur in measured simulation hot paths.','The build runs at target frame rate on the chosen mid-range reference device.'])

# Keep headings from orphaning and set core properties
doc.core_properties.title='Gear Wars — Comprehensive Game Design & Technical Architecture'
doc.core_properties.subject='Consolidated design recommendations and production specification'
doc.core_properties.author='Gear Wars Development Team'
doc.save(OUT)
print(OUT)
