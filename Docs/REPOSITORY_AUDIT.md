# GTA-INDIA — External Repository Audit (Preliminary)

Audit date: 2027-01-01

## Decision

**Keep Unity 6 / URP as the primary engine for the current project.** The existing GTA-INDIA repository already contains a Unity-oriented C# gameplay foundation and an Editor-generated Srinagar greybox. Switching the whole project to Unreal Engine now would discard or require porting that foundation. Unreal projects may still be studied for design patterns and selected assets, subject to technical and licence review.

This is a preliminary source/metadata audit. It is not a successful build, runtime test, complete asset audit, or permission to reuse third-party content.

## Current project baseline

Repository: https://github.com/Mutayibnissar/GTA-INDIA

The README identifies Unity 6, 3D URP, Windows PC first, and a fictionalized Srinagar district as the first world slice. Existing systems include third-person movement/camera, WheelCollider vehicle handling, pedestrian walking, traffic signals/vehicles, police response, dialogue, missions, inventory, wallet, shops, save/load, wanted level, weather, time-of-day, map and HUD prototypes.

Important gaps already documented by the project: placeholder geometry/characters, no production-grade streaming, limited traffic and pedestrian AI, no full crime/combat loop, and no Unity compile/runtime validation in the repository's documented environment.

## Repositories inspected

| Repository | Engine / stack | Potential value | Preliminary decision |
|---|---|---|---|
| https://github.com/ishan-crd/gta-india | Unreal Engine 5.8, C++ and editor-Python/Blender tooling | Strong reference for Indian world-building, Varanasi and Mumbai/Dharavi setting, bikes, trains, crowds, story missions, weather, performance settings and procedural asset pipeline | **Study / selectively port concepts.** Not a direct Unity merge. Inspect all third-party asset credits and licences before reuse. |
| https://github.com/Manish9211Ram/Bharat_Blaze | Unity 3D, C#, URP, Git LFS | Existing Unity project with character/environment assets, locomotion, basic combat and minimap claims | **Inspect selectively.** Engine compatibility is favourable, but README does not establish code quality or asset rights. No repository licence was found in metadata. |
| https://github.com/vishaldev24/zhb-gta | React, Vite, TypeScript, Three.js, Blender, OpenStreetMap | Zaheerabad digital twin, OSM-derived roads/rail, procedural environment, vehicle/pedestrian visualisation, landmarks and map search | **Use as a world-data / visualisation reference.** Not a Unity gameplay module. OSM attribution and ODbL obligations must be handled if data is reused. |
| https://github.com/akshayyrathore/Gta-clone-on- | README describes generic Unity/Unreal prototype; metadata has no primary language | Possible gameplay ideas, but README uses unresolved engine/language alternatives and generic feature claims | **Low priority / verify before use.** No licence found in metadata; no code reuse until source and rights are confirmed. |

## Compatibility matrix

| System | Existing GTA-INDIA | Best external reference | Action |
|---|---|---|---|
| Player movement / camera | Present | Bharat Blaze; Unreal GTA India | Keep current Unity implementation; compare feel and animation design |
| Vehicle driving | WheelCollider prototype present | Unreal GTA India bike; ZHB car/bike explorer | Keep Unity controller; prototype a separate bike controller and benchmark |
| Pedestrians / crowds | Basic walker present | Unreal GTA India crowd and animation-budget systems; ZHB pedestrian presentation | Improve current system; design pooling, LOD and distance-based update budgets |
| Traffic | Basic route agents and signals present | ZHB road-following traffic; Unreal project | Improve lane graph, junctions, vehicle spacing and local traffic behaviour |
| World / map | Fictionalized Srinagar greybox | ZHB OSM digital twin; Unreal Varanasi/Mumbai kits | Keep Unity world; evaluate OSM pipeline and build a Kashmir-specific data pipeline |
| Missions / story | Basic mission manager and delivery loops | Unreal GTA India story/mission sequence | Expand data-driven mission authoring; do not transplant engine-specific C++ |
| Weather / time | Prototype present | Unreal monsoon and day/night systems; ZHB sun/sky | Improve visual/weather state architecture |
| UI / minimap | HUD and schematic district map present | Bharat Blaze minimap; ZHB radar/search UI | Improve navigation and readability, not copy visuals blindly |
| Combat / damage | Health and vehicle damage prototypes; no full combat loop | Bharat Blaze basic attack; generic clone README | Design a coherent original system; validate any code before adoption |

## Licence and provenance gate

No clear repository-level licence was found in the metadata for the inspected candidate projects. Public visibility does **not** grant permission to copy code, models, textures, audio, maps or other assets. Before integrating anything, record the exact source path, author, licence, attribution requirements, asset-specific terms and modifications in a third-party notices file. If rights are unclear, use the repository only as a reference and implement an original equivalent.

## Recommended integration strategy

1. Preserve the current Unity 6 project as the production baseline.
2. Finish a clean compile and playable test of the existing Srinagar greybox before adding external systems.
3. Inspect candidate source files and asset manifests in small batches; do not import entire repositories.
4. Port only independently useful, technically compatible modules. Rebuild Unreal-specific gameplay systems in C# rather than attempting a direct engine merge.
5. Treat OSM-derived data and third-party art as separately licensed inputs.
6. Add automated tests and a repeatable scene validation/build checklist before expanding the map.

## Immediate next audit targets

- Inspect Bharat Blaze scripts, Unity version, package manifest, scenes, Git LFS pointers and asset provenance.
- Inspect Unreal GTA India modules for bike handling, crowd budget, story system and procedural city pipeline as reference-only until licence review.
- Inspect ZHB GTA's scene/data-generation modules and OSM attribution.
- Verify all candidate licences and asset-level credits.
- Search for additional repositories using multiple terms and languages; this list is not exhaustive.

